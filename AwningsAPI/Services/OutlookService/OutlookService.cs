using AwningsAPI.Database;
using AwningsAPI.Dto.Outlook;
using AwningsAPI.Dto.Tasks;
using AwningsAPI.Interfaces;
using AwningsAPI.Model.Showroom;
using AwningsAPI.Model.Tasks;
using AwningsAPI.Model.Workflow;
using Microsoft.Graph;
using Microsoft.Graph.Models;
using Microsoft.Graph.Models.ODataErrors;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Primitives;
using Microsoft.EntityFrameworkCore;

namespace AwningsAPI.Services.OutlookService
{
    public class OutlookService : IOutlookService
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _configuration;
        private readonly GraphServiceClient _graphClient;
        private readonly ILogger<OutlookService> _logger;
        private readonly IMemoryCache _cache;
        private readonly ITaskService _taskService;
        // Must be static: OutlookService is registered as Scoped, so an instance field
        // would give every request its own token. The request that creates/deletes an
        // event would then cancel a token no cached entry is linked to, leaving the
        // stale calendar list in IMemoryCache until its 5-minute expiry.
        private static CancellationTokenSource _calendarCacheToken = new();

        public OutlookService(
            AppDbContext context,
            IConfiguration configuration,
            GraphServiceClient graphClient,
            ILogger<OutlookService> logger,
            IMemoryCache cache,
            ITaskService taskService)
        {
            _context = context;
            _configuration = configuration;
            _graphClient = graphClient;
            _logger = logger;
            _cache = cache;
            _taskService = taskService;
        }

        public async Task<string> CreateShowroomInviteAsync(ShowroomInviteDto dto, string currentUser)
        {
            try
            {
                var startTime = ParseTimeSlot(dto.EventDate, dto.TimeSlot);
                var endTime = dto.EndDate ?? startTime.AddHours(1);

                // A site survey happens at the customer's property: if the screen sent no
                // address, use the one on the customer record. Never fall back to the showroom.
                if (dto.IsSiteVisit && string.IsNullOrWhiteSpace(dto.Location))
                    dto.Location = await GetCustomerSiteAddressAsync(dto.CustomerId);

                var eventSubject = !string.IsNullOrEmpty(dto.EventName)
                    ? dto.EventName
                    : $"Site Survey - {dto.CustomerName}";

                // Create the calendar event (without attendees to prevent accept/decline buttons)
                var newEvent = new Event
                {
                    Subject = eventSubject,
                    Body = new ItemBody
                    {
                        ContentType = BodyType.Html,
                        Content = GenerateInviteEmailBody(dto)
                    },
                    Start = new DateTimeTimeZone
                    {
                        DateTime = startTime.ToString("yyyy-MM-ddTHH:mm:ss"),
                        TimeZone = "Europe/Dublin"
                    },
                    End = new DateTimeTimeZone
                    {
                        DateTime = endTime.ToString("yyyy-MM-ddTHH:mm:ss"),
                        TimeZone = "Europe/Dublin"
                    },
                    Location = new Location
                    {
                        DisplayName = dto.IsSiteVisit
                            ? (string.IsNullOrWhiteSpace(dto.Location) ? SiteAddressToBeConfirmed : dto.Location)
                            : _configuration["Showroom:Address"] ?? "Awnings Ireland Showroom"
                    },
                    // Removed Attendees property to prevent Outlook from adding accept/decline buttons
                    IsReminderOn = true,
                    ReminderMinutesBeforeStart = 1440
                };

                var organizerEmail = _configuration["AzureAd:OrganizerEmail"];

                var createdEvent = await _graphClient.Users[organizerEmail]
                    .Events
                    .PostAsync(newEvent);

                // Resolve the assignee picked in the Add Calendar Event popup, if any
                string? assignedToUserName = null;
                if (dto.AssignedToUserId.HasValue)
                {
                    var assignedUser = await _context.Users.FindAsync(dto.AssignedToUserId.Value);
                    assignedToUserName = assignedUser?.Username;
                }

                // Save to database
                var showroomInvite = new ShowroomInvite
                {
                    WorkflowId = dto.WorkflowId,
                    CustomerId = dto.CustomerId,
                    CustomerName = dto.CustomerName,
                    CustomerEmail = dto.CustomerEmail,
                    EventName = eventSubject,
                    Description = dto.Description ?? string.Empty,
                    EventDate = startTime,
                    EndDate = endTime,
                    TimeSlot = dto.TimeSlot,
                    EmailClient = dto.EmailClient,
                    AssignedToUserId = dto.AssignedToUserId,
                    AssignedToUserName = assignedToUserName,
                    OutlookEventId = createdEvent.Id,
                    Status = "Scheduled",
                    InviteType = dto.IsSiteVisit ? ShowroomInviteTypes.SiteVisit : ShowroomInviteTypes.Showroom,
                    DateCreated = DateTime.UtcNow,
                    CreatedBy = currentUser
                };

                _context.ShowroomInvites.Add(showroomInvite);
                await _context.SaveChangesAsync();
                // Mark the stage that was actually booked: a site survey sets up the
                // Site Visit stage, only a showroom invite completes Invite Showroom.
                var workflowQuery = _context.WorkflowStarts.Where(w => w.WorkflowId == dto.WorkflowId);
                if (dto.IsSiteVisit)
                    await workflowQuery.ExecuteUpdateAsync(s => s
                        .SetProperty(w => w.SetupSiteVisit, true)
                        .SetProperty(w => w.DateUpdated, DateTime.UtcNow)
                        .SetProperty(w => w.UpdatedBy, currentUser));
                else
                    await workflowQuery.ExecuteUpdateAsync(s => s
                        .SetProperty(w => w.InviteShowRoom, true)
                        .SetProperty(w => w.DateUpdated, DateTime.UtcNow)
                        .SetProperty(w => w.UpdatedBy, currentUser));

                // Keep the workflow's Site Visit task in sync with whoever was picked
                // as "Assigned To" on this booking — create it if it doesn't exist yet
                // so the Task Management screen and the Site Survey grid agree.
                if (dto.AssignedToUserId.HasValue)
                {
                    var task = await _taskService.GetPendingSiteVisitTaskByWorkflowIdAsync(dto.WorkflowId);
                    if (task == null)
                    {
                        task = await _taskService.CreateTaskAsync(new CreateTaskDto
                        {
                            SourceType = TaskSourceType.SiteVisit.ToString(),
                            Title = $"Site Visit – {dto.CustomerName}",
                            Category = "Site Visit",
                            Priority = "Normal",
                            WorkflowId = dto.WorkflowId,
                            CustomerName = dto.CustomerName,
                            CustomerEmail = dto.CustomerEmail,
                            CustomerId = dto.CustomerId
                        }, currentUser);
                    }

                    if (task.AssignedToUserId != dto.AssignedToUserId.Value)
                    {
                        await _taskService.AssignTaskAsync(
                            task.TaskId,
                            new AssignTaskDto { AssignedToUserId = dto.AssignedToUserId.Value },
                            currentUser);
                    }
                }

                // Send email if requested
                if (dto.EmailClient)
                {
                    await SendShowroomInviteEmailAsync(dto);
                }

                InvalidateCalendarCache();
                _logger.LogInformation($"Created showroom invite '{eventSubject}' for {dto.CustomerName} on {startTime}");

                return createdEvent.Id;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating showroom invite");
                throw;
            }
        }

        public async Task<List<CalendarEventResponseDto>> GetCalendarEventsAsync(DateTime startDate, DateTime endDate)
        {
            var key = $"cal:{startDate:yyyyMMdd}:{endDate:yyyyMMdd}";
            if (_cache.TryGetValue(key, out List<CalendarEventResponseDto> cachedEvents)) return cachedEvents!;

            // Capture before calling Graph: if an event is created/deleted while this
            // fetch is in flight, the result is already stale and must not outlive it.
            var invalidationToken = _calendarCacheToken.Token;

            try
            {
                var organizerEmail = _configuration["AzureAd:OrganizerEmail"];

                var endOfDay = endDate.TimeOfDay == TimeSpan.Zero
                    ? endDate.AddDays(1).AddSeconds(-1)
                    : endDate;

                var allEvents = new List<Microsoft.Graph.Models.Event>();

                var response = await _graphClient.Users[organizerEmail]
                    .CalendarView
                    .GetAsync(config =>
                    {
                        config.QueryParameters.StartDateTime = startDate.ToUniversalTime().ToString("o");
                        config.QueryParameters.EndDateTime = endOfDay.ToUniversalTime().ToString("o");
                        config.QueryParameters.Top = 1000;

                        config.Headers.Add("Prefer", "outlook.timezone=\"Europe/Dublin\"");
                    });

                while (response?.Value != null)
                {
                    allEvents.AddRange(response.Value);

                    if (string.IsNullOrEmpty(response.OdataNextLink))
                        break;

                    response = await _graphClient.RequestAdapter.SendAsync(
                        new Microsoft.Kiota.Abstractions.RequestInformation
                        {
                            HttpMethod = Microsoft.Kiota.Abstractions.Method.GET,
                            UrlTemplate = response.OdataNextLink
                        },
                        Microsoft.Graph.Models.EventCollectionResponse.CreateFromDiscriminatorValue
                    );
                }

                var result = allEvents
                    .OrderBy(e => e.Start?.DateTime)
                    .Select(e => new CalendarEventResponseDto
                    {
                        Id = e.Id,
                        Subject = e.Subject,
                        IsAllDay = e.IsAllDay ?? false,

                        Body = e.Body == null ? null : new EventBody
                        {
                            ContentType = e.Body.ContentType?.ToString() ?? "Text",
                            Content = e.Body.Content
                        },

                        Start = e.Start == null ? null : new EventDateTime
                        {
                            DateTime = e.Start.DateTime,
                            TimeZone = e.Start.TimeZone
                        },

                        End = e.End == null ? null : new EventDateTime
                        {
                            DateTime = e.End.DateTime,
                            TimeZone = e.End.TimeZone
                        },

                        Location = e.Location?.DisplayName == null ? null : new EventLocation
                        {
                            DisplayName = e.Location.DisplayName
                        },

                        Attendees = e.Attendees?.Select(a => new EventAttendee
                        {
                            EmailAddress = new Dto.Outlook.EmailAddress
                            {
                                Address = a.EmailAddress?.Address,
                                Name = a.EmailAddress?.Name
                            },
                            Type = a.Type?.ToString() ?? "required"
                        }).ToList() ?? new()
                    })
                    .ToList();

                _logger.LogInformation("GRAPH returned {Count} total events", result.Count);

                _cache.Set(key, result, new MemoryCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5),
                    Size = 1
                }.AddExpirationToken(new CancellationChangeToken(invalidationToken)));

                return result;
            }
            catch (Microsoft.Kiota.Abstractions.ApiException apiEx)
            {
                _logger.LogError("GRAPH STATUS: {Status}", apiEx.ResponseStatusCode);
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving calendar events");
                throw;
            }
        }

        public async Task UpdateCalendarEventAsync(string eventId, OutlookEventDto eventDto)
        {
            try
            {
                var organizerEmail = _configuration["AzureAd:OrganizerEmail"];

                var eventUpdate = new Event
                {
                    Subject = eventDto.Subject,
                    Body = new ItemBody
                    {
                        ContentType = eventDto.Body.ContentType == "HTML" ? BodyType.Html : BodyType.Text,
                        Content = eventDto.Body.Content
                    },
                    Start = new DateTimeTimeZone
                    {
                        DateTime = eventDto.Start.DateTime,
                        TimeZone = eventDto.Start.TimeZone
                    },
                    End = new DateTimeTimeZone
                    {
                        DateTime = eventDto.End.DateTime,
                        TimeZone = eventDto.End.TimeZone
                    }
                };

                if (eventDto.Location != null)
                {
                    eventUpdate.Location = new Location
                    {
                        DisplayName = eventDto.Location.DisplayName
                    };
                }

                if (eventDto.Attendees != null && eventDto.Attendees.Any())
                {
                    eventUpdate.Attendees = eventDto.Attendees.Select(a => new Attendee
                    {
                        EmailAddress = new Microsoft.Graph.Models.EmailAddress
                        {
                            Address = a.EmailAddress.Address,
                            Name = a.EmailAddress.Name
                        },
                        Type = a.Type.ToLower() == "required" ? AttendeeType.Required : AttendeeType.Optional
                    }).ToList();
                }

                await _graphClient.Users[organizerEmail]
                    .Events[eventId]
                    .PatchAsync(eventUpdate);

                InvalidateCalendarCache();
                _logger.LogInformation($"Updated calendar event {eventId}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error updating calendar event {eventId}");
                throw;
            }
        }

        public async Task DeleteCalendarEventAsync(string eventId)
        {
            try
            {
                var organizerEmail = _configuration["AzureAd:OrganizerEmail"];

                // Delete from Outlook — tolerate "not found" (already deleted or stale ID)
                try
                {
                    await _graphClient.Users[organizerEmail]
                        .Events[eventId]
                        .DeleteAsync();
                }
                catch (ODataError odataEx) when (odataEx.ResponseStatusCode == 404)
                {
                    _logger.LogWarning("Calendar event {EventId} not found in Graph — skipping Graph delete, updating DB only", eventId);
                }

                // Update database record
                var showroomInvite = await _context.ShowroomInvites
                    .FirstOrDefaultAsync(si => si.OutlookEventId == eventId);

                if (showroomInvite != null)
                {
                    showroomInvite.Status = "Cancelled";
                    showroomInvite.DateUpdated = DateTime.UtcNow;
                    await _context.SaveChangesAsync();
                }

                InvalidateCalendarCache();
                _logger.LogInformation("Deleted calendar event {EventId}", eventId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting calendar event {EventId}", eventId);
                throw;
            }
        }

        public async Task SendShowroomInviteEmailAsync(ShowroomInviteDto dto)
        {
            try
            {
                var organizerEmail = _configuration["AzureAd:OrganizerEmail"];

                var message = new Message
                {
                    Subject = dto.IsSiteVisit
                        ? $"Site Survey Appointment - {dto.CustomerName}"
                        : string.IsNullOrWhiteSpace(dto.Description)
                            ? "Invitation to visit Showroom"
                            : $"Invitation to visit Showroom - {dto.Description}",
                    Body = new ItemBody
                    {
                        ContentType = BodyType.Html,
                        Content = GenerateInviteEmailBody(dto)
                    },
                    ToRecipients = new List<Recipient>
                    {
                        new Recipient
                        {
                            EmailAddress = new Microsoft.Graph.Models.EmailAddress
                            {
                                Address = dto.CustomerEmail,
                                Name = dto.CustomerName
                            }
                        }
                    }
                };

                await _graphClient.Users[organizerEmail]
                    .SendMail
                    .PostAsync(new Microsoft.Graph.Users.Item.SendMail.SendMailPostRequestBody
                    {
                        Message = message,
                        SaveToSentItems = true
                    });

                _logger.LogInformation($"Sent showroom invite email to {dto.CustomerEmail}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending showroom invite email");
                throw;
            }
        }

        private static void InvalidateCalendarCache()
        {
            var old = Interlocked.Exchange(ref _calendarCacheToken, new CancellationTokenSource());
            old.Cancel();
            // Not disposed: a concurrent GetCalendarEventsAsync may have read the old
            // source just before the swap and still be about to access its Token.
        }

        private DateTime ParseTimeSlot(DateTime eventDate, string timeSlot)
        {
            var timeParts = timeSlot.Split(' ');
            var time = timeParts[0].Split(':');
            var hour = int.Parse(time[0]);
            var minute = int.Parse(time[1]);
            var isPM = timeParts[1].ToUpper() == "PM";

            if (isPM && hour != 12)
                hour += 12;
            else if (!isPM && hour == 12)
                hour = 0;

            return new DateTime(
                eventDate.Year,
                eventDate.Month,
                eventDate.Day,
                hour,
                minute,
                0
            );
        }

        private string GenerateInviteEmailBody(ShowroomInviteDto dto)
        {
            var showroomAddress = _configuration["Showroom:Address"] ?? "Awnings Ireland Showroom";
            var showroomPhone = _configuration["Showroom:Phone"] ?? "+353 (0) 1 652 3014";
            var showroomEmail = _configuration["Showroom:Email"] ?? "hello@awningsofireland.com";
            var companyName = _configuration["Showroom:CompanyName"] ?? "Awnings of Ireland";

            // Use Description field which already contains the product name (e.g., "Markilux 900")
            // Also try to fetch from ProductId as fallback if ProductId is provided
            string productName = "Our Premium Awning Products";

            // If ProductId is provided and try database lookup
            if (dto.ProductId.HasValue && dto.ProductId.Value > 0)
            {
                var product = _context.Products
                    .AsNoTracking()
                    .FirstOrDefault(p => p.ProductId == dto.ProductId.Value);

                if (product != null)
                {
                    productName = product.Description;
                }
            }

            // Site visits happen at the customer's address; showroom visits at the showroom.
            var isSiteVisit = dto.IsSiteVisit;
            var visitAddress = isSiteVisit
                ? (string.IsNullOrWhiteSpace(dto.Location) ? SiteAddressToBeConfirmed : dto.Location)
                : showroomAddress;
            var hasMappableAddress = !isSiteVisit || !string.IsNullOrWhiteSpace(dto.Location);

            var heading = isSiteVisit ? "Site Survey Appointment" : "Invitation to Visit Our Showroom";
            var intro = isSiteVisit
                ? "Thank you for your interest in our products. This email confirms your site survey appointment at your property."
                : "Thank you for your interest in our products. We're delighted to invite you to visit our showroom.";
            var visitItems = isSiteVisit
                ? @"<li>Measure and assess the installation area</li>
                                <li>Check the wall type and fixing requirements</li>
                                <li>Discuss your specific requirements</li>
                                <li>Answer any questions you may have</li>"
                : @"<li>Showcase our premium awning products</li>
                                <li>Discuss your specific requirements</li>
                                <li>Provide professional recommendations</li>
                                <li>Answer any questions you may have</li>";

            // Generate Google Maps link
            var mapsLink = GenerateGoogleMapsLink(visitAddress);
            var mapsLinkHtml = hasMappableAddress
                ? $@"<br><a href=""{mapsLink}"" class=""maps-link"" target=""_blank"">View on Google Maps</a>"
                : string.Empty;
            var closing = isSiteVisit
                ? "We look forward to meeting you at your property."
                : "We look forward to seeing you!";

            return $@"
                <html>
                <head>
                    <style>
                        body {{ font-family: Arial, sans-serif; line-height: 1.6; color: #333; }}
                        .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
                        .header {{ background-color: #2c3e50; color: white; padding: 20px; text-align: center; }}
                        .content {{ background-color: #f9f9f9; padding: 30px; border: 1px solid #ddd; }}
                        .details {{ background-color: white; padding: 20px; margin: 20px 0; border-left: 4px solid #3498db; }}
                        .footer {{ text-align: center; padding: 20px; color: #777; font-size: 12px; }}
                        .location-info {{ background-color: #ecf0f1; padding: 15px; margin-top: 10px; border-radius: 5px; }}
                        .maps-link {{ display: inline-block; margin-top: 10px; padding: 8px 16px; background-color: #3498db; color: white; text-decoration: none; border-radius: 4px; }}
                    </style>
                </head>
                <body>
                    <div class='container'>
                        <div class='header'>
                                <h1>{heading}</h1>
                            </div>
                        <div class='content'>
                            <p>Dear {dto.CustomerName},</p>

                            <p>{intro}</p>

                            <div class='details'>
                                <h3>Visit Details:</h3>
                                <p><strong>Date:</strong> {dto.EventDate:dddd, MMMM dd, yyyy}</p>
                                <p><strong>Time:</strong> {dto.TimeSlot}</p>
                                <p><strong>Product:</strong> {productName}</p>

                                <div class='location-info'>
                                    <strong>Location:</strong><br>
                                    {System.Net.WebUtility.HtmlEncode(visitAddress)}{mapsLinkHtml}
                                </div>
                            </div>

                            <p>During your visit, our expert team will:</p>
                            <ul>
                                {visitItems}
                            </ul>

                            <p>If you need to reschedule or have any questions, please don't hesitate to contact us.</p>

                            <p><strong>Contact Information:</strong><br>
                            <strong>{companyName}</strong><br>
                            Phone: {showroomPhone}<br>
                            Email: {showroomEmail}</p>

                            <p>{closing}</p>

                            <p>Best regards,<br>
                            <strong>{companyName} Team</strong></p>
                        </div>
                        <div class='footer'>
                            <p>This is an automated message. Please do not reply directly to this email.</p>
                        </div>
                    </div>
                </body>
                </html>
            ";
        }

        private const string SiteAddressToBeConfirmed = "Your property (address to be confirmed)";

        /// <summary>The customer's site address (address lines + Eircode) from the customer record, or null.</summary>
        private async Task<string?> GetCustomerSiteAddressAsync(int customerId)
        {
            if (customerId <= 0) return null;
            var c = await _context.Customers.AsNoTracking()
                .Where(x => x.CustomerId == customerId)
                .Select(x => new { x.Address1, x.Address2, x.Address3, x.County, x.Eircode })
                .FirstOrDefaultAsync();
            if (c == null) return null;
            var parts = new[] { c.Address1, c.Address2, c.Address3, c.County, c.Eircode }
                .Where(p => !string.IsNullOrWhiteSpace(p))
                .Select(p => p!.Trim());
            var address = string.Join(", ", parts);
            return string.IsNullOrWhiteSpace(address) ? null : address;
        }

        /// <summary>
        /// Generates a Google Maps URL from a full address string.
        /// </summary>
        private string GenerateGoogleMapsLink(string address)
        {
            var encodedAddress = System.Uri.EscapeDataString(address);
            return $"https://www.google.com/maps/search/{encodedAddress}";
        }
    }
}