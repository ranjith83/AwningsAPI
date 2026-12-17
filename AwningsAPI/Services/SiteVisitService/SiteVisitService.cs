using AwningsAPI.Database;
using AwningsAPI.Dto.SiteVisit;
using AwningsAPI.Interfaces;
using AwningsAPI.Model.Showroom;
using AwningsAPI.Model.SiteVisit;
using AwningsAPI.Model.Tasks;
using AwningsAPI.Model.Workflow;
using Microsoft.EntityFrameworkCore;

namespace AwningsAPI.Services.SiteVisitService
{
    public class SiteVisitService : ISiteVisitService
    {
        private readonly AppDbContext _context;

        public SiteVisitService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Model.SiteVisit.SiteVisit>> GetSiteVisitsByWorkflowIdAsync(int workflowId)
        {
            return await _context.SiteVisits
                .AsNoTracking()
                .Include(sv => sv.Images)
                .Where(sv => sv.WorkflowId == workflowId)
                .OrderByDescending(sv => sv.DateCreated)
                .ToListAsync();
        }

        public async Task<IEnumerable<SiteVisitDto>> GetSiteVisitDtosByWorkflowIdAsync(int workflowId)
        {
            var siteVisits = await _context.SiteVisits
                .AsNoTracking()
                .Include(sv => sv.Images)
                .Where(sv => sv.WorkflowId == workflowId)
                .OrderByDescending(sv => sv.DateCreated)
                .ToListAsync();
            return siteVisits.Select(MapToDto).ToList();
        }

        public async Task<Model.SiteVisit.SiteVisit?> GetSiteVisitByIdAsync(int id)
        {
            return await _context.SiteVisits
                .AsNoTracking()
                .Include(sv => sv.Workflow)
                .Include(sv => sv.Images)
                .FirstOrDefaultAsync(sv => sv.SiteVisitId == id);
        }

        public async Task<SiteVisitDto?> GetSiteVisitDtoByIdAsync(int id)
        {
            var sv = await _context.SiteVisits
                .AsNoTracking()
                .Include(sv => sv.Workflow)
                .Include(sv => sv.Images)
                .FirstOrDefaultAsync(sv => sv.SiteVisitId == id);
            return sv == null ? null : MapToDto(sv);
        }

        public static SiteVisitDto MapToDto(Model.SiteVisit.SiteVisit sv) => new SiteVisitDto
        {
            SiteVisitId = sv.SiteVisitId,
            WorkflowId = sv.WorkflowId,
            ProductModelType = sv.ProductModelType,
            Model = sv.Model,
            OtherPleaseSpecify = sv.OtherPleaseSpecify,
            SiteLayout = sv.SiteLayout,
            Structure = sv.Structure,
            PassageHeight = sv.PassageHeight,
            Width = sv.Width,
            Projection = sv.Projection,
            HeightAvailable = sv.HeightAvailable,
            WallType = sv.WallType,
            ExternalInsulation = sv.ExternalInsulation,
            WallFinish = sv.WallFinish,
            WallThickness = sv.WallThickness,
            SpecialBrackets = sv.SpecialBrackets,
            SideInfills = sv.SideInfills,
            FlashingRequired = sv.FlashingRequired,
            FlashingDimensions = sv.FlashingDimensions,
            StandOfBrackets = sv.StandOfBrackets,
            StandOfBracketDimension = sv.StandOfBracketDimension,
            Electrician = sv.Electrician,
            ElectricalConnection = sv.ElectricalConnection,
            Location = sv.Location,
            OtherSiteSurveyNotes = sv.OtherSiteSurveyNotes,
            FixtureType = sv.FixtureType,
            Operation = sv.Operation,
            CrankLength = sv.CrankLength,
            OperationSide = sv.OperationSide,
            Fabric = sv.Fabric,
            RAL = sv.RAL,
            ValanceChoice = sv.ValanceChoice,
            Valance = sv.Valance,
            WindSensor = sv.WindSensor,
            ShadePlusRequired = sv.ShadePlusRequired,
            ShadeType = sv.ShadeType,
            ShadeplusFabric = sv.ShadeplusFabric,
            ShadePlusAnyOtherDetail = sv.ShadePlusAnyOtherDetail,
            Lights = sv.Lights,
            LightsType = sv.LightsType,
            LightsAnyOtherDetails = sv.LightsAnyOtherDetails,
            Heater = sv.Heater,
            HeaterManufacturer = sv.HeaterManufacturer,
            NumberRequired = sv.NumberRequired,
            HeaterOutput = sv.HeaterOutput,
            HeaterColour = sv.HeaterColour,
            RemoteControl = sv.RemoteControl,
            ControllerBox = sv.ControllerBox,
            HeaterAnyOtherDetails = sv.HeaterAnyOtherDetails,
            DateCreated = sv.DateCreated,
            CreatedBy = sv.CreatedBy,
            DateUpdated = sv.DateUpdated,
            UpdatedBy = sv.UpdatedBy,
            ImageUrls = sv.Images.Select(i => i.ImageUrl).ToList()
        };

        public async Task<Model.SiteVisit.SiteVisit> CreateSiteVisitAsync(CreateSiteVisitDto dto, string currentUser)
        {
            var siteVisit = new Model.SiteVisit.SiteVisit
            {
                WorkflowId = dto.WorkflowId,
                ProductModelType = dto.ProductModelType,
                Model = dto.Model,
                OtherPleaseSpecify = dto.OtherPleaseSpecify,

                // Product Model Section
                SiteLayout = dto.SiteLayout,
                Structure = dto.Structure,
                PassageHeight = dto.PassageHeight,
                Width = dto.Width,
                Projection = dto.Projection,
                HeightAvailable = dto.HeightAvailable,
                WallType = dto.WallType,
                ExternalInsulation = dto.ExternalInsulation,
                WallFinish = dto.WallFinish,
                WallThickness = dto.WallThickness,
                SpecialBrackets = dto.SpecialBrackets,
                SideInfills = dto.SideInfills,
                FlashingRequired = dto.FlashingRequired,
                FlashingDimensions = dto.FlashingDimensions,
                StandOfBrackets = dto.StandOfBrackets,
                StandOfBracketDimension = dto.StandOfBracketDimension,
                Electrician = dto.Electrician,
                ElectricalConnection = dto.ElectricalConnection,
                Location = dto.Location,
                OtherSiteSurveyNotes = dto.OtherSiteSurveyNotes,

                // Model Details Section
                FixtureType = dto.FixtureType,
                Operation = dto.Operation,
                CrankLength = dto.CrankLength,
                OperationSide = dto.OperationSide,
                Fabric = dto.Fabric,
                RAL = dto.RAL,
                ValanceChoice = dto.ValanceChoice,
                Valance = dto.Valance,
                WindSensor = dto.WindSensor,

                // ShadePlus Section
                ShadePlusRequired = dto.ShadePlusRequired,
                ShadeType = dto.ShadeType,
                ShadeplusFabric = dto.ShadeplusFabric,
                ShadePlusAnyOtherDetail = dto.ShadePlusAnyOtherDetail,

                // Lights Section
                Lights = dto.Lights,
                LightsType = dto.LightsType,
                LightsAnyOtherDetails = dto.LightsAnyOtherDetails,

                // Heater Section
                Heater = dto.Heater,
                HeaterManufacturer = dto.HeaterManufacturer,
                NumberRequired = dto.NumberRequired,
                HeaterOutput = dto.HeaterOutput,
                HeaterColour = dto.HeaterColour,
                RemoteControl = dto.RemoteControl,
                ControllerBox = dto.ControllerBox,
                HeaterAnyOtherDetails = dto.HeaterAnyOtherDetails,

                // Audit
                DateCreated = DateTime.UtcNow,
                CreatedBy = currentUser
            };

            _context.SiteVisits.Add(siteVisit);
            await _context.SaveChangesAsync();
            await _context.WorkflowStarts
                .Where(w => w.WorkflowId == dto.WorkflowId)
                .ExecuteUpdateAsync(s => s
                    .SetProperty(w => w.SetupSiteVisit, true)
                    .SetProperty(w => w.DateUpdated, DateTime.UtcNow)
                    .SetProperty(w => w.UpdatedBy, currentUser));

            return siteVisit;
        }

        public async Task<Model.SiteVisit.SiteVisit> UpdateSiteVisitAsync(int id, SiteVisitDto dto, string currentUser)
        {
            var existingSiteVisit = await _context.SiteVisits.FindAsync(id);

            if (existingSiteVisit == null)
            {
                throw new Exception($"Site visit with ID {id} not found");
            }

            // Update all fields
            existingSiteVisit.ProductModelType = dto.ProductModelType;
            existingSiteVisit.Model = dto.Model;
            existingSiteVisit.OtherPleaseSpecify = dto.OtherPleaseSpecify;

            // Product Model Section
            existingSiteVisit.SiteLayout = dto.SiteLayout;
            existingSiteVisit.Structure = dto.Structure;
            existingSiteVisit.PassageHeight = dto.PassageHeight;
            existingSiteVisit.Width = dto.Width;
            existingSiteVisit.Projection = dto.Projection;
            existingSiteVisit.HeightAvailable = dto.HeightAvailable;
            existingSiteVisit.WallType = dto.WallType;
            existingSiteVisit.ExternalInsulation = dto.ExternalInsulation;
            existingSiteVisit.WallFinish = dto.WallFinish;
            existingSiteVisit.WallThickness = dto.WallThickness;
            existingSiteVisit.SpecialBrackets = dto.SpecialBrackets;
            existingSiteVisit.SideInfills = dto.SideInfills;
            existingSiteVisit.FlashingRequired = dto.FlashingRequired;
            existingSiteVisit.FlashingDimensions = dto.FlashingDimensions;
            existingSiteVisit.StandOfBrackets = dto.StandOfBrackets;
            existingSiteVisit.StandOfBracketDimension = dto.StandOfBracketDimension;
            existingSiteVisit.Electrician = dto.Electrician;
            existingSiteVisit.ElectricalConnection = dto.ElectricalConnection;
            existingSiteVisit.Location = dto.Location;
            existingSiteVisit.OtherSiteSurveyNotes = dto.OtherSiteSurveyNotes;

            // Model Details Section
            existingSiteVisit.FixtureType = dto.FixtureType;
            existingSiteVisit.Operation = dto.Operation;
            existingSiteVisit.CrankLength = dto.CrankLength;
            existingSiteVisit.OperationSide = dto.OperationSide;
            existingSiteVisit.Fabric = dto.Fabric;
            existingSiteVisit.RAL = dto.RAL;
            existingSiteVisit.ValanceChoice = dto.ValanceChoice;
            existingSiteVisit.Valance = dto.Valance;
            existingSiteVisit.WindSensor = dto.WindSensor;

            // ShadePlus Section
            existingSiteVisit.ShadePlusRequired = dto.ShadePlusRequired;
            existingSiteVisit.ShadeType = dto.ShadeType;
            existingSiteVisit.ShadeplusFabric = dto.ShadeplusFabric;
            existingSiteVisit.ShadePlusAnyOtherDetail = dto.ShadePlusAnyOtherDetail;

            // Lights Section
            existingSiteVisit.Lights = dto.Lights;
            existingSiteVisit.LightsType = dto.LightsType;
            existingSiteVisit.LightsAnyOtherDetails = dto.LightsAnyOtherDetails;

            // Heater Section
            existingSiteVisit.Heater = dto.Heater;
            existingSiteVisit.HeaterManufacturer = dto.HeaterManufacturer;
            existingSiteVisit.NumberRequired = dto.NumberRequired;
            existingSiteVisit.HeaterOutput = dto.HeaterOutput;
            existingSiteVisit.HeaterColour = dto.HeaterColour;
            existingSiteVisit.RemoteControl = dto.RemoteControl;
            existingSiteVisit.ControllerBox = dto.ControllerBox;
            existingSiteVisit.HeaterAnyOtherDetails = dto.HeaterAnyOtherDetails;

            // Update audit fields
            existingSiteVisit.DateUpdated = DateTime.UtcNow;
            existingSiteVisit.UpdatedBy = currentUser;

            _context.SiteVisits.Update(existingSiteVisit);
            await _context.SaveChangesAsync();

            return existingSiteVisit;
        }

        public async Task<bool> DeleteSiteVisitAsync(int id)
        {
            var siteVisit = await _context.SiteVisits.FindAsync(id);

            if (siteVisit == null)
                return false;

            var linkedTask = await _context.Tasks
                .FirstOrDefaultAsync(t => t.SiteVisitId == id);

            if (linkedTask != null)
                _context.Tasks.Remove(linkedTask);

            _context.SiteVisits.Remove(siteVisit);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<IEnumerable<SiteVisitValues>> GetAllValuesAsync()
        {
            return await _context.SiteVisitValues
                .AsNoTracking()
                .Where(v => v.IsActive)
                .OrderBy(v => v.Category)
                .ThenBy(v => v.DisplayOrder)
                .ToListAsync();
        }

        public async Task<IEnumerable<SiteVisitValues>> GetValuesByCategoryAsync(string category)
        {
            return await _context.SiteVisitValues
                .AsNoTracking()
                .Where(v => v.IsActive && v.Category == category)
                .OrderBy(v => v.DisplayOrder)
                .ToListAsync();
        }

        public async Task<Dictionary<string, List<string>>> GetAllValuesDictionaryAsync()
        {
            var values = await GetAllValuesAsync();

            return values
                .GroupBy(v => v.Category)
                .ToDictionary(
                    g => g.Key,
                    g => g.Select(v => v.Value).ToList()
                );
        }

        public async Task SaveImageUrlsAsync(int siteVisitId, List<string> imageUrls, string currentUser)
        {
            var images = imageUrls.Select(url => new Model.SiteVisit.SiteVisitImage
            {
                SiteVisitId = siteVisitId,
                ImageUrl = url,
                FileName = Path.GetFileName(url),
                DateCreated = DateTime.UtcNow,
                CreatedBy = currentUser
            }).ToList();

            _context.SiteVisitImages.AddRange(images);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> DeleteImagesAsync(int siteVisitId, List<string> imageUrls)
        {
            var records = await _context.SiteVisitImages
                .Where(i => i.SiteVisitId == siteVisitId && imageUrls.Contains(i.ImageUrl))
                .ToListAsync();

            if (records.Count == 0)
                return false;

            _context.SiteVisitImages.RemoveRange(records);
            await _context.SaveChangesAsync();

            foreach (var record in records)
            {
                var filePath = Path.Combine(
                    Directory.GetCurrentDirectory(),
                    "wwwroot",
                    record.ImageUrl.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));

                if (File.Exists(filePath))
                    File.Delete(filePath);
            }

            return true;
        }

        // Site survey bookings only: showroom invites (customer comes to us) are excluded.
        // Bookings made before InviteType existed (null) are kept, as their type is unknown.
        private static IQueryable<ShowroomInvite> UpcomingShowroomInvitesQuery(AppDbContext context) =>
            context.ShowroomInvites
                .AsNoTracking()
                .Include(s => s.Customer)
                .Where(s => s.EventDate >= DateTime.Now && s.Status == "Scheduled"
                         && (s.InviteType == null || s.InviteType != ShowroomInviteTypes.Showroom))
                .OrderBy(s => s.EventDate);

        public async Task<(IEnumerable<ScheduledShowroomInviteDto> Items, int TotalCount)> GetUpcomingShowroomInvitesAsync(int page, int pageSize)
        {
            var query = UpcomingShowroomInvitesQuery(_context);

            var totalCount = await query.CountAsync();
            var invites = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            // The "Assigned To" salesperson for a scheduled visit is normally stamped
            // directly on the invite (from the Add Calendar Event popup). Fall back to
            // the linked Site Visit task's assignee for older invites that predate that
            // field, or ones since reassigned via Task Management.
            var workflowIds = invites.Where(s => s.AssignedToUserName == null)
                .Select(s => s.WorkflowId).Distinct().ToList();
            var assignedNames = workflowIds.Count == 0
                ? new Dictionary<int, string?>()
                : await _context.Tasks
                    .Where(t => t.WorkflowId.HasValue
                             && workflowIds.Contains(t.WorkflowId.Value)
                             && t.SourceType == TaskSourceType.SiteVisit.ToString()
                             && t.Status != TaskStatusValue.Completed)
                    .OrderByDescending(t => t.DateAdded)
                    .GroupBy(t => t.WorkflowId!.Value)
                    .Select(g => new { WorkflowId = g.Key, AssignedToUserName = g.First().AssignedToUserName })
                    .ToDictionaryAsync(x => x.WorkflowId, x => x.AssignedToUserName);

            var items = invites.Select(s => new ScheduledShowroomInviteDto
            {
                ShowroomInviteId = s.ShowroomInviteId,
                WorkflowId = s.WorkflowId,
                CustomerId = s.CustomerId,
                CustomerName = s.CustomerName,
                CustomerEmail = s.CustomerEmail,
                CustomerAddress = s.Customer == null ? null : string.Join(", ", new[] { s.Customer.Address1, s.Customer.Address2, s.Customer.Address3 }
                                  .Where(a => !string.IsNullOrWhiteSpace(a))),
                CustomerPhone = s.Customer?.Phone,
                AssignedToName = s.AssignedToUserName
                                  ?? (assignedNames.TryGetValue(s.WorkflowId, out var assignedToName) ? assignedToName : null),
                EventDate = s.EventDate,
                EndDate = s.EndDate,
                Notes = s.Description,
                Status = s.Status,
                CreatedBy = s.CreatedBy
            }).ToList();

            return (items, totalCount);
        }

        /// <summary>
        /// Site survey bookings scheduled for today (whole calendar day, including ones whose
        /// start time has already passed) that are assigned to this user. The assignee is the
        /// invite's AssignedToUserId, falling back to the open Site Visit task's assignee for
        /// older invites without one — the same fallback GetUpcomingShowroomInvitesAsync uses.
        /// Powers the once-a-day "site visits today" popup shown after login.
        /// </summary>
        public async Task<IEnumerable<ScheduledShowroomInviteDto>> GetTodaysShowroomInvitesForUserAsync(int userId)
        {
            var today = DateTime.Today;
            var tomorrow = today.AddDays(1);

            var siteVisitSource = TaskSourceType.SiteVisit.ToString();
            var invites = await _context.ShowroomInvites
                .AsNoTracking()
                .Include(s => s.Customer)
                .Where(s => s.EventDate >= today && s.EventDate < tomorrow
                         && s.Status == "Scheduled"
                         && (s.InviteType == null || s.InviteType != ShowroomInviteTypes.Showroom))
                .Where(s => s.AssignedToUserId == userId
                         || (s.AssignedToUserId == null && _context.Tasks.Any(t =>
                                t.WorkflowId == s.WorkflowId
                                && t.SourceType == siteVisitSource
                                && t.Status != TaskStatusValue.Completed
                                && t.AssignedToUserId == userId)))
                .OrderBy(s => s.EventDate)
                .ToListAsync();

            return invites.Select(s => new ScheduledShowroomInviteDto
            {
                ShowroomInviteId = s.ShowroomInviteId,
                WorkflowId = s.WorkflowId,
                CustomerId = s.CustomerId,
                CustomerName = s.CustomerName,
                CustomerEmail = s.CustomerEmail,
                CustomerAddress = s.Customer == null ? null : string.Join(", ", new[] { s.Customer.Address1, s.Customer.Address2, s.Customer.Address3 }
                                  .Where(a => !string.IsNullOrWhiteSpace(a))),
                CustomerPhone = s.Customer?.Phone,
                AssignedToName = s.AssignedToUserName,
                EventDate = s.EventDate,
                EndDate = s.EndDate,
                Notes = s.Description,
                Status = s.Status,
                CreatedBy = s.CreatedBy
            }).ToList();
        }

        // Statuses shown on the Site Survey page's "Site Surveys" tab (everything but Completed).
        private static readonly string[] ActiveSiteVisitTaskStatuses =
        {
            TaskStatusValue.New, TaskStatusValue.InProgress, TaskStatusValue.MoreInfo, TaskStatusValue.Reopened
        };

        /// <summary>
        /// Count of open Site Visit tasks — the same rows the "Site Surveys" tab lists, so the
        /// menu badge matches it. Pass assignedToUserId for non-admins, who only see their own tasks.
        /// </summary>
        public async Task<int> GetActiveSiteVisitTaskCountAsync(int? assignedToUserId)
        {
            var query = _context.Tasks.AsNoTracking()
                .Where(t => t.SourceType == TaskSourceType.SiteVisit.ToString()
                         && ActiveSiteVisitTaskStatuses.Contains(t.Status));

            if (assignedToUserId.HasValue)
                query = query.Where(t => t.AssignedToUserId == assignedToUserId.Value);

            return await query.CountAsync();
        }

        /// <summary>
        /// Marks the most recent "Scheduled" showroom/site-visit booking for this workflow
        /// as carried out, so it drops out of GetUpcomingShowroomInvitesAsync/CountAsync —
        /// otherwise a booking stays "Scheduled" forever, even after the site visit it
        /// represents has actually been surveyed.
        /// </summary>
        public async Task<bool> CompletePendingShowroomInviteAsync(int workflowId, string currentUser)
        {
            // Only a site survey booking is carried out by surveying; leave showroom invites alone.
            var invite = await _context.ShowroomInvites
                .Where(s => s.WorkflowId == workflowId && s.Status == "Scheduled"
                         && (s.InviteType == null || s.InviteType != ShowroomInviteTypes.Showroom))
                .OrderByDescending(s => s.EventDate)
                .FirstOrDefaultAsync();

            if (invite == null)
                return false;

            invite.Status = "Completed";
            invite.CompletedDate = DateTime.UtcNow;
            invite.DateUpdated = DateTime.UtcNow;
            invite.UpdatedBy = currentUser;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<int?> GetLinkedTaskIdAsync(int siteVisitId)
        {
            var task = await _context.Tasks
                .AsNoTracking()
                .Where(t => t.SiteVisitId == siteVisitId)
                .Select(t => (int?)t.TaskId)
                .FirstOrDefaultAsync();

            return task;
        }
    }
}