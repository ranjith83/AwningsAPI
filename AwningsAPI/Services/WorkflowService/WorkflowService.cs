using AwningsAPI.Database;
using AwningsAPI.Dto.Auth;
using AwningsAPI.Dto.Product;
using AwningsAPI.Dto.Workflow;
using AwningsAPI.Interfaces;
using AwningsAPI.Model.Auth;
using AwningsAPI.Model.Products;
using AwningsAPI.Model.Suppliers;
using AwningsAPI.Model.Tasks;
using AwningsAPI.Model.Showroom;
using AwningsAPI.Model.Workflow;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace AwningsAPI.Services.WorkflowService
{
    public class WorkflowService : IWorkflowService
    {
        private readonly AppDbContext _context;
        private readonly FollowUpService _followUpService;
        private readonly IMemoryCache _cache;

        // One hour, cleared whenever the Configuration screen saves a change (see PricingCache).
        private static MemoryCacheEntryOptions _cacheOptions => PricingCache.EntryOptions();

        public WorkflowService(AppDbContext context, FollowUpService followUpService, IMemoryCache cache)
        {
            _context = context;
            _followUpService = followUpService;
            _cache = cache;
        }

        // ════════════════════════════════════════════════════════════════════
        // WORKFLOW
        // ════════════════════════════════════════════════════════════════════

        public async Task<IEnumerable<WorkflowDto>> GetAllWorfflowsForCustomerAsync(int customerId)
        {
            var workflows = await _context.WorkflowStarts
                .AsNoTracking()
                .Include(w => w.Product)
                .Where(w => w.CustomerId == customerId)
                .ToListAsync();

            if (!workflows.Any())
                return Enumerable.Empty<WorkflowDto>();

            return workflows.Select(w => new WorkflowDto
            {
                WorkflowId = w.WorkflowId,
                WorkflowName = w.WorkflowName,
                ProductName = w.Product.Description,
                Description = w.Description,
                InitialEnquiry = w.InitialEnquiry,
                CreateQuotation = w.CreateQuote,
                InviteShowRoomVisit = w.InviteShowRoom,
                SetupSiteVisit = w.SetupSiteVisit,
                InvoiceSent = w.InvoiceSent,
                FinalQuote = w.FinalQuote,
                // Stage-completed flags read directly from WorkflowStarts
                InitialEnquiryCompleted = w.InitialEnquiry,
                CreateQuotationCompleted = w.CreateQuote,
                InviteShowRoomCompleted = w.InviteShowRoom,
                SetupSiteVisitCompleted = w.SetupSiteVisit,
                InvoiceSentCompleted = w.InvoiceSent,
                FinalQuoteCompleted = w.FinalQuote,
                // Deletion guard flag derived from stored stage flags
                HasDependencies = w.InitialEnquiry || w.CreateQuote || w.InviteShowRoom || w.SetupSiteVisit || w.InvoiceSent,
                DateAdded = w.DateCreated,
                AddedBy = w.CreatedBy,
                CompanyId = w.CompanyId,
                SupplierId = w.SupplierId,
                ProductId = w.ProductId,
                ProductTypeId = w.ProductTypeId,
                CustomerId = w.CustomerId
            }).ToList();
        }

        public async Task<WorkflowStart> CreateWorkflow(WorkflowDto dto, string currentUser)
        {
            var workflow = new WorkflowStart
            {
                WorkflowName = dto.WorkflowName,
                Description = dto.Description,
                InitialEnquiry = dto.InitialEnquiry,
                CreateQuote = dto.CreateQuotation,
                InviteShowRoom = dto.InviteShowRoomVisit,
                SetupSiteVisit = dto.SetupSiteVisit,
                InvoiceSent = dto.InvoiceSent,
                FinalQuote = dto.FinalQuote,
                SupplierId = dto.SupplierId,
                CustomerId = dto.CustomerId,
                ProductId = dto.ProductId,
                ProductTypeId = dto.ProductTypeId,
                DateCreated = DateTime.UtcNow,
                CreatedBy = currentUser
            };

            _context.WorkflowStarts.Add(workflow);
            await _context.SaveChangesAsync();

            if (dto.TaskId.HasValue && dto.TaskId.Value > 0)
                await TryCreateInitialEnquiryFromTaskAsync(workflow.WorkflowId, dto.TaskId.Value, currentUser);

            return workflow;
        }

        private async Task TryCreateInitialEnquiryFromTaskAsync(int workflowId, int taskId, string currentUser)
        {
            try
            {
                var task = await _context.Tasks.AsNoTracking()
                    .FirstOrDefaultAsync(t => t.TaskId == taskId);
                if (task == null) return;

                var cat = (task.TaskType ?? task.Category ?? string.Empty).ToLowerInvariant();
                bool isInitialEnquiry = cat is "initial_enquiry" or "initial enquiry" or "general_inquiry";
                if (!isInitialEnquiry) return;

                bool alreadyExists = await _context.InitialEnquiries
                    .AnyAsync(e => e.WorkflowId == workflowId && e.TaskId == taskId);
                if (alreadyExists) return;

                var bodyPreview = task.EmailBody ?? string.Empty;
                if (bodyPreview.Length > 400) bodyPreview = bodyPreview[..400] + "…";

                var comments = string.IsNullOrWhiteSpace(task.Subject)
                    ? bodyPreview : $"Subject: {task.Subject} {bodyPreview}";

                _context.InitialEnquiries.Add(new InitialEnquiry
                {
                    WorkflowId = workflowId,
                    Comments = comments.Trim(),
                    Email = task.FromEmail ?? string.Empty,
                    Images = null,
                    Signature = null,
                    TaskId = taskId,
                    IncomingEmailId = task.IncomingEmailId,
                    DateCreated = DateTime.UtcNow,
                    CreatedBy = currentUser
                });
                await _context.SaveChangesAsync();
                await _context.WorkflowStarts
                    .Where(w => w.WorkflowId == workflowId)
                    .ExecuteUpdateAsync(s => s
                        .SetProperty(w => w.InitialEnquiry, true)
                        .SetProperty(w => w.DateUpdated, DateTime.UtcNow)
                        .SetProperty(w => w.UpdatedBy, currentUser));
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"[WorkflowService] TryCreateInitialEnquiryFromTaskAsync failed for task {taskId}: {ex.Message}");
            }
        }

        public async Task<WorkflowStart> UpdateWorkflow(WorkflowDto dto, string currentUser)
        {
            var existing = await _context.WorkflowStarts.FindAsync(dto.WorkflowId)
                ?? throw new Exception("Workflow not found");

            existing.WorkflowName = dto.WorkflowName;
            existing.Description = dto.Description;
            existing.InitialEnquiry = dto.InitialEnquiry;
            existing.CreateQuote = dto.CreateQuotation;
            existing.InviteShowRoom = dto.InviteShowRoomVisit;
            existing.SetupSiteVisit = dto.SetupSiteVisit;
            existing.InvoiceSent = dto.InvoiceSent;
            existing.FinalQuote = dto.FinalQuote;
            existing.SupplierId = dto.SupplierId;
            existing.CustomerId = dto.CustomerId;
            existing.ProductId = dto.ProductId;
            existing.ProductTypeId = dto.ProductTypeId;
            existing.DateUpdated = DateTime.UtcNow;
            existing.UpdatedBy = currentUser;

            _context.WorkflowStarts.Update(existing);
            await _context.SaveChangesAsync();
            return existing;
        }

        /// <summary>
        /// Checks all five dependency tables before deleting.
        /// Returns a <see cref="WorkflowDeleteResult"/> with:
        ///   Deleted = true  → workflow was removed.
        ///   Deleted = false → blocked; BlockingDependencies lists what is preventing deletion.
        /// This ensures data integrity: you cannot lose enquiries, quotes, site visits,
        /// showroom visits or invoices by accidentally deleting their parent workflow.
        /// </summary>
        public async Task<WorkflowDeleteResult> DeleteWorkflowAsync(int workflowId)
        {
            var workflow = await _context.WorkflowStarts.FindAsync(workflowId);
            if (workflow == null)
                return new WorkflowDeleteResult { Deleted = false, Message = "Workflow not found." };

            // ── Check every dependency table ──────────────────────────────────
            var deps = new List<WorkflowDependency>();

            int enquiryCount = await _context.InitialEnquiries.CountAsync(e => e.WorkflowId == workflowId);
            if (enquiryCount > 0)
                deps.Add(new WorkflowDependency { Name = "Initial Enquiry", Count = enquiryCount });

            int quoteCount = await _context.Quotes.CountAsync(q => q.WorkflowId == workflowId);
            if (quoteCount > 0)
                deps.Add(new WorkflowDependency { Name = "Quote", Count = quoteCount });

            int surveyBookingCount = await _context.ShowroomInvites.CountAsync(s => s.WorkflowId == workflowId && s.InviteType == ShowroomInviteTypes.SiteVisit);
            int showroomCount = await _context.ShowroomInvites.CountAsync(s => s.WorkflowId == workflowId) - surveyBookingCount;
            if (showroomCount > 0)
                deps.Add(new WorkflowDependency { Name = "Showroom Visit", Count = showroomCount });
            if (surveyBookingCount > 0)
                deps.Add(new WorkflowDependency { Name = "Site Survey Booking", Count = surveyBookingCount });

            int siteVisitCount = await _context.SiteVisits.CountAsync(v => v.WorkflowId == workflowId);
            if (siteVisitCount > 0)
                deps.Add(new WorkflowDependency { Name = "Site Visit", Count = siteVisitCount });

            int invoiceCount = await _context.Invoices.CountAsync(i => i.WorkflowId == workflowId);
            if (invoiceCount > 0)
                deps.Add(new WorkflowDependency { Name = "Invoice", Count = invoiceCount });

            // ── Block if any dependencies exist ───────────────────────────────
            if (deps.Any())
            {
                var names = string.Join(", ", deps.Select(d => $"{d.Name} ({d.Count})"));
                return new WorkflowDeleteResult
                {
                    Deleted = false,
                    Message = $"Cannot delete — this workflow has linked records: {names}.",
                    BlockingDependencies = deps
                };
            }

            // ── Safe to delete ────────────────────────────────────────────────
            // Also clean up follow-ups (these are soft metadata, safe to remove)
            var followUps = await _context.WorkflowFollowUps
                .Where(f => f.WorkflowId == workflowId).ToListAsync();
            if (followUps.Any())
                _context.WorkflowFollowUps.RemoveRange(followUps);

            _context.WorkflowStarts.Remove(workflow);
            await _context.SaveChangesAsync();

            return new WorkflowDeleteResult
            {
                Deleted = true,
                Message = "Workflow deleted successfully.",
                BlockingDependencies = new List<WorkflowDependency>()
            };
        }

        // ════════════════════════════════════════════════════════════════════
        // INITIAL ENQUIRY
        // ════════════════════════════════════════════════════════════════════

        public async Task<IEnumerable<InitialEnquiry>> GetInitialEnquiryForWorkflowAsync(int workflowId) =>
            await _context.InitialEnquiries.AsNoTracking().Where(w => w.WorkflowId == workflowId).ToListAsync();

        public async Task<InitialEnquiry> AddInitialEnquiry(InitialEnquiryDto dto, string currentUser)
        {
            var enquiry = new InitialEnquiry
            {
                WorkflowId = dto.WorkflowId,
                Comments = dto.Comments,
                Email = dto.Email,
                Images = dto.Images,
                Signature = dto.Signature,
                TaskId = dto.TaskId,
                IncomingEmailId = dto.IncomingEmailId,
                DateCreated = DateTime.UtcNow,
                CreatedBy = currentUser
            };
            _context.InitialEnquiries.Add(enquiry);
            await _context.SaveChangesAsync();

            var workflow = await _context.WorkflowStarts
                .FirstOrDefaultAsync(w => w.WorkflowId == dto.WorkflowId);
            if (workflow != null)
            {
                workflow.InitialEnquiry = true;
                workflow.DateUpdated = DateTime.UtcNow;
                workflow.UpdatedBy = currentUser;
                await _context.SaveChangesAsync();
            }

            await _followUpService.DismissActiveForWorkflowAsync(dto.WorkflowId, currentUser);
            return enquiry;
        }

        public async Task<InitialEnquiry> UpdateInitialEnquiry(InitialEnquiryDto dto, string currentUser)
        {
            var existing = await _context.InitialEnquiries.FindAsync(dto.EnquiryId)
                ?? throw new Exception("Enquiry not found");

            existing.Comments = dto.Comments; existing.Email = dto.Email;
            existing.Images = dto.Images; existing.Signature = dto.Signature;
            existing.DateUpdated = DateTime.UtcNow; existing.UpdatedBy = currentUser;

            _context.InitialEnquiries.Update(existing);
            await _context.SaveChangesAsync();
            return existing;
        }

        public async Task<bool> DeleteInitialEnquiryAsync(int enquiryId, string currentUser)
        {
            var enquiry = await _context.InitialEnquiries.FindAsync(enquiryId);
            if (enquiry == null) return false;

            enquiry.IsDeleted = true;
            enquiry.DeletedAt = DateTime.UtcNow;
            enquiry.DeletedBy = currentUser;

            await _context.SaveChangesAsync();
            return true;
        }

        // ════════════════════════════════════════════════════════════════════
        // PRODUCT / PRICING
        // ════════════════════════════════════════════════════════════════════

        public async Task<List<int>> GetStandardWidthsForProductAsync(int productId)
        {
            var key = $"wf:widths:{productId}";
            if (_cache.TryGetValue(key, out List<int> cached)) return cached!;
            var result = await _context.Projections.Where(p => p.ProductId == productId).Select(p => p.Width_cm).Distinct().ToListAsync();
            _cache.Set(key, result, _cacheOptions);
            return result;
        }

        public async Task<List<int>> GetProjectionWidthsForProductAsync(int productId)
        {
            var key = $"wf:projwidths:{productId}";
            if (_cache.TryGetValue(key, out List<int> cached)) return cached!;
            var result = await _context.Projections.Where(p => p.ProductId == productId).Select(p => p.Projection_cm).Distinct().ToListAsync();
            _cache.Set(key, result, _cacheOptions);
            return result;
        }

        public async Task<decimal> GetProjectionPriceForProductAsync(int productId, int widthcm, int projectioncm)
        {
            var key = $"wf:projprice:{productId}:{widthcm}:{projectioncm}";
            if (_cache.TryGetValue(key, out decimal cached)) return cached;
            var result = await _context.Projections.Where(p => p.ProductId == productId && p.Width_cm == widthcm && p.Projection_cm == projectioncm).Select(p => p.Price).FirstOrDefaultAsync();
            _cache.Set(key, result, _cacheOptions);
            return result;
        }

        /// <summary>
        /// Returns the ArmTypeId from the Projections row that matches the given
        /// product / width / projection combination.  The frontend calls this after
        /// the user picks a width so the brackets dropdown can be filtered.
        /// Returns null if no matching projection row is found.
        /// </summary>
        public async Task<int?> GetArmTypeForProjectionAsync(int productId, int widthcm, int projectioncm)
        {
            var key = $"wf:armtype:{productId}:{widthcm}:{projectioncm}";
            if (_cache.TryGetValue(key, out int? cached)) return cached;
            var result = await _context.Projections
                .Where(p => p.ProductId == productId && p.Width_cm == widthcm && p.Projection_cm == projectioncm)
                .Select(p => (int?)p.ArmTypeId)
                .FirstOrDefaultAsync();
            _cache.Set(key, result, _cacheOptions);
            return result;
        }

        /// <summary>
        /// Brackets for the arm type, plus the ones that apply to every arm type (null or 1 = "All").
        /// When a product is priced per arm type, its price-list fixture surcharges already cover the
        /// complete set of brackets, so the individual universal parts (those with a part number) are
        /// left out unless ticked as Default. Products without per-arm-type rows keep all their brackets.
        /// </summary>
        public async Task<List<Brackets>> GeBracketsForProductAsync(int productId, int? armTypeId = null)
        {
            var key = $"wf:brackets:{productId}:{armTypeId}";
            if (_cache.TryGetValue(key, out List<Brackets> cached)) return cached!;
            var query = _context.Brackets.AsNoTracking().Where(b => b.ProductId == productId);
            query = armTypeId.HasValue
                ? query.Where(b => b.ArmTypeId == null || b.ArmTypeId == 1 || b.ArmTypeId == armTypeId.Value)
                : query.Where(b => b.ArmTypeId == null || b.ArmTypeId == 1);

            var pricedPerArmType = await _context.Brackets
                .AnyAsync(b => b.ProductId == productId && b.ArmTypeId != null && b.ArmTypeId != 1);
            if (pricedPerArmType)
                query = query.Where(b => (b.ArmTypeId != null && b.ArmTypeId != 1)
                    || b.PartNumber == null || b.PartNumber == "" || b.IsDefault);

            var result = await query.ToListAsync();
            _cache.Set(key, result, _cacheOptions);
            return result;
        }

        public async Task<List<Arms>> GeArmsForProductAsync(int productId) =>
            await _context.Arms.AsNoTracking().Where(f => f.ProductId == productId).ToListAsync();

        public async Task<List<Motors>> GeMotorsForProductAsync(int productId, int? armTypeId = null)
        {
            var key = $"wf:motors:{productId}:{armTypeId}";
            if (_cache.TryGetValue(key, out List<Motors> cached)) return cached!;
            var query = _context.Motors.AsNoTracking().Where(f => f.ProductId == productId);
            query = armTypeId.HasValue
                ? query.Where(m => m.ArmTypeId == null || m.ArmTypeId == armTypeId.Value)
                : query.Where(m => m.ArmTypeId == null);
            var result = await query.ToListAsync();
            _cache.Set(key, result, _cacheOptions);
            return result;
        }

        public async Task<List<Control>> GetControlsForProductAsync(int productId)
        {
            var key = $"wf:controls:{productId}";
            if (_cache.TryGetValue(key, out List<Control> cached)) return cached!;
            var result = await _context.Controls.AsNoTracking().Where(c => c.ProductId == productId).ToListAsync();
            _cache.Set(key, result, _cacheOptions);
            return result;
        }

        public async Task<bool> HasControlsAsync(int productId)
        {
            var key = $"wf:hascontrols:{productId}";
            if (_cache.TryGetValue(key, out bool cached)) return cached;
            var result = await _context.Controls.AnyAsync(c => c.ProductId == productId);
            _cache.Set(key, result, _cacheOptions);
            return result;
        }

        public async Task<List<LightingCassette>> GetLightingForProductAsync(int productId)
        {
            var key = $"wf:lighting:{productId}";
            if (_cache.TryGetValue(key, out List<LightingCassette> cached)) return cached!;
            var result = await _context.LightingCassettes.AsNoTracking().Where(l => l.ProductId == productId).ToListAsync();
            _cache.Set(key, result, _cacheOptions);
            return result;
        }

        public async Task<bool> HasLightingAsync(int productId)
        {
            var key = $"wf:haslighting:{productId}";
            if (_cache.TryGetValue(key, out bool cached)) return cached;
            var result = await _context.LightingCassettes.AnyAsync(l => l.ProductId == productId);
            _cache.Set(key, result, _cacheOptions);
            return result;
        }

        public async Task<decimal> GeValanceStylePriceForProductAsync(int productId, int widthcm)
        {
            var key = $"wf:valanceprice:{productId}:{widthcm}";
            if (_cache.TryGetValue(key, out decimal cached)) return cached;
            var result = await _context.valanceStyles.Where(p => p.ProductId == productId && p.WidthCm == widthcm).Select(p => p.Price).FirstOrDefaultAsync();
            _cache.Set(key, result, _cacheOptions);
            return result;
        }

        /// <summary>
        /// The price-book surcharge for a non-standard RAL colour (e.g. €352). Not multiplied by
        /// MultiplyBy: that 2.5 is the Corrosion Protection factor, which the screens apply
        /// themselves (CORROSION_PROTECTION_MULTIPLIER), so applying it here charged the RAL
        /// line 2.5× and Corrosion Protection 6.25×.
        /// </summary>
        public async Task<decimal> GeNonStandardRALColourPriceForProductAsync(int productId, int widthcm)
        {
            var key = $"wf:ralprice:{productId}:{widthcm}";
            if (_cache.TryGetValue(key, out decimal cached)) return cached;
            var result = await _context.nonStandardRALColours.Where(p => p.ProductId == productId && p.WidthCm == widthcm).Select(p => p.Price).FirstOrDefaultAsync();
            _cache.Set(key, result, _cacheOptions);
            return result;
        }

        /// <summary>
        /// Returns all ShadePlus rows for the given product and width, together with a
        /// HasMultiple flag.  The frontend uses HasMultiple to decide whether to render
        /// a plain price field (single option) or a dropdown (multiple options).
        /// When multiple options exist the user picks one and its Description is stored
        /// on the quote line instead of the generic "ShadePlus" label.
        /// </summary>
        public async Task<ShadePlusOptionsDto> GetShadePlusOptionsAsync(int productId, int widthcm)
        {
            var key = $"wf:shadeplus:{productId}:{widthcm}";
            if (_cache.TryGetValue(key, out ShadePlusOptionsDto cached)) return cached!;

            var rows = await _context.ShadePlus
                .Where(p => p.ProductId == productId ) // && p.WidthCm == widthcm)
                .OrderBy(p => p.ShadePlusId)
                .Select(p => new ShadePlusDto
                {
                    ShadePlusId = p.ShadePlusId,
                    Description = p.Description,
                    WidthCm = p.WidthCm,
                    Price = p.Price
                })
                .ToListAsync();

            var result = new ShadePlusOptionsDto
            {
                HasMultiple = rows.Count > 1,
                Options = rows
            };
            _cache.Set(key, result, _cacheOptions);
            return result;
        }

        public async Task<decimal> GeWallSealingProfilerPriceForProductAsync(int productId, int widthcm)
        {
            var key = $"wf:wallsealprice:{productId}:{widthcm}";
            if (_cache.TryGetValue(key, out decimal cached)) return cached;
            var result = await _context.wallSealingProfiles.Where(p => p.ProductId == productId && p.WidthCm == widthcm).Select(p => p.Price).FirstOrDefaultAsync();
            _cache.Set(key, result, _cacheOptions);
            return result;
        }

        // ── Addon availability checks ─────────────────────────────────────────
        // Used by the frontend to show/hide optional addon checkboxes.

        public async Task<bool> HasNonStandardRALColoursAsync(int productId)
        {
            var key = $"wf:hasral:{productId}";
            if (_cache.TryGetValue(key, out bool cached)) return cached;
            var result = await _context.nonStandardRALColours.AnyAsync(p => p.ProductId == productId);
            _cache.Set(key, result, _cacheOptions);
            return result;
        }

        public async Task<bool> HasShadePlusAsync(int productId)
        {
            var key = $"wf:hasshadeplus:{productId}";
            if (_cache.TryGetValue(key, out bool cached)) return cached;
            var result = await _context.ShadePlus.AnyAsync(p => p.ProductId == productId);
            _cache.Set(key, result, _cacheOptions);
            return result;
        }

        public async Task<bool> HasValanceStylesAsync(int productId)
        {
            var key = $"wf:hasvalance:{productId}";
            if (_cache.TryGetValue(key, out bool cached)) return cached;
            var result = await _context.valanceStyles.AnyAsync(p => p.ProductId == productId);
            _cache.Set(key, result, _cacheOptions);
            return result;
        }

        public async Task<bool> HasWallSealingProfilesAsync(int productId)
        {
            var key = $"wf:haswallseal:{productId}";
            if (_cache.TryGetValue(key, out bool cached)) return cached;
            var result = await _context.wallSealingProfiles.AnyAsync(p => p.ProductId == productId);
            _cache.Set(key, result, _cacheOptions);
            return result;
        }

        public async Task<bool> HasFrameColourAsync(int productId)
        {
            var key = $"wf:hasframecolour:{productId}";
            if (_cache.TryGetValue(key, out bool cached)) return cached;
            var result = await _context.FrameColours.AnyAsync(f => f.ProductId == productId);
            _cache.Set(key, result, _cacheOptions);
            return result;
        }

        public async Task<List<FrameColourOptionDto>> GetFrameColourOptionsAsync(int productId)
        {
            var key = $"wf:framecolouroptions:{productId}";
            if (_cache.TryGetValue(key, out List<FrameColourOptionDto> cached)) return cached!;
            var result = await _context.FrameColours
                .Where(f => f.ProductId == productId)
                .OrderBy(f => f.FrameColourOption.DisplayOrder)
                .Select(f => new FrameColourOptionDto
                {
                    FrameColourOptionId = f.FrameColourOptionId,
                    Description         = f.FrameColourOption.Description,
                    IsNonStandardRAL    = f.IsNonStandardRAL
                })
                .ToListAsync();
            _cache.Set(key, result, _cacheOptions);
            return result;
        }

        public async Task<decimal> GetFrameColourPriceAsync(int productId, int frameColourOptionId, int widthCm)
        {
            var key = $"wf:framecolourprice:{productId}:{frameColourOptionId}:{widthCm}";
            if (_cache.TryGetValue(key, out decimal cached)) return cached;
            var isNonStandard = await _context.FrameColours
                .Where(f => f.ProductId == productId && f.FrameColourOptionId == frameColourOptionId)
                .Select(f => f.IsNonStandardRAL)
                .FirstOrDefaultAsync();
            if (!isNonStandard)
            {
                _cache.Set(key, 0m, _cacheOptions);
                return 0m;
            }
            var result = await _context.nonStandardRALColours
                .Where(p => p.ProductId == productId && p.WidthCm == widthCm)
                .Select(p => p.Price)   // price-book surcharge, same as GeNonStandardRALColourPriceForProductAsync
                .FirstOrDefaultAsync();
            _cache.Set(key, result, _cacheOptions);
            return result;
        }

        public async Task<List<Heaters>> GeHeatersForProductAsync(int productId)
        {
            var key = $"wf:heaters:{productId}";
            if (_cache.TryGetValue(key, out List<Heaters> cached)) return cached!;
            // The product's own heaters first, then those for every product of its supplier.
            var supplierId = await _context.Products.AsNoTracking()
                .Where(p => p.ProductId == productId).Select(p => (int?)p.SupplierId).FirstOrDefaultAsync();
            var result = await _context.Heaters.AsNoTracking()
                .Where(f => f.ProductId == productId
                         || (f.ProductId == null && supplierId != null && f.SupplierId == supplierId))
                .OrderBy(f => f.ProductId == null).ThenBy(f => f.HeaterId)
                .ToListAsync();
            _cache.Set(key, result, _cacheOptions);
            return result;
        }

        // ════════════════════════════════════════════════════════════════════
        // USER SIGNATURES
        // ════════════════════════════════════════════════════════════════════

        public async Task<IEnumerable<UserSignatureDto>> GetSignaturesAsync(string username) =>
            await _context.UserSignatures
                .Where(s => s.Username == username)
                .OrderByDescending(s => s.IsDefault).ThenBy(s => s.Label)
                .Select(s => MapSigToDto(s)).ToListAsync();

        public async Task<UserSignatureDto> CreateSignatureAsync(UserSignatureDto dto, string username)
        {
            if (dto.IsDefault) await ClearSignatureDefaultAsync(username);
            var entity = MapDtoToSig(new UserSignature(), dto);
            entity.Username = username; entity.DateCreated = DateTime.UtcNow;
            _context.UserSignatures.Add(entity);
            await _context.SaveChangesAsync();
            return MapSigToDto(entity);
        }

        public async Task<UserSignatureDto> UpdateSignatureAsync(int signatureId, UserSignatureDto dto, string username)
        {
            var entity = await _context.UserSignatures
                .FirstOrDefaultAsync(s => s.SignatureId == signatureId && s.Username == username)
                ?? throw new Exception("Signature not found.");
            if (dto.IsDefault && !entity.IsDefault) await ClearSignatureDefaultAsync(username);
            MapDtoToSig(entity, dto);
            entity.DateUpdated = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return MapSigToDto(entity);
        }

        public async Task<UserSignatureDto> SetDefaultSignatureAsync(int signatureId, string username)
        {
            var entity = await _context.UserSignatures
                .FirstOrDefaultAsync(s => s.SignatureId == signatureId && s.Username == username)
                ?? throw new Exception("Signature not found.");
            await ClearSignatureDefaultAsync(username);
            entity.IsDefault = true; entity.DateUpdated = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return MapSigToDto(entity);
        }

        public async Task<bool> DeleteSignatureAsync(int signatureId, string username)
        {
            var entity = await _context.UserSignatures
                .FirstOrDefaultAsync(s => s.SignatureId == signatureId && s.Username == username);
            if (entity == null) return false;
            _context.UserSignatures.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }

        private async Task ClearSignatureDefaultAsync(string username)
        {
            var defaults = await _context.UserSignatures
                .Where(s => s.Username == username && s.IsDefault).ToListAsync();
            foreach (var s in defaults) { s.IsDefault = false; s.DateUpdated = DateTime.UtcNow; }
        }

        private static UserSignature MapDtoToSig(UserSignature e, UserSignatureDto d)
        {
            e.Label = d.Label.Trim(); e.FullName = d.FullName?.Trim();
            e.JobTitle = d.JobTitle?.Trim(); e.Company = d.Company?.Trim();
            e.Phone = d.Phone?.Trim(); e.Mobile = d.Mobile?.Trim();
            e.Email = d.Email?.Trim(); e.Website = d.Website?.Trim();
            e.GreetingText = (d.GreetingText ?? "Kindest regards,").Trim();
            e.SeparatorStyle = (d.SeparatorStyle ?? "blank_line").Trim();
            e.LayoutOrder = (d.LayoutOrder ?? "name_first").Trim();
            e.FontFamily = (d.FontFamily ?? "georgia").Trim();
            e.SignatureText = d.SignatureText.Trim();
            e.IsDefault = d.IsDefault;
            return e;
        }

        private static UserSignatureDto MapSigToDto(UserSignature s) => new()
        {
            SignatureId = s.SignatureId,
            Label = s.Label,
            FullName = s.FullName,
            JobTitle = s.JobTitle,
            Company = s.Company,
            Phone = s.Phone,
            Mobile = s.Mobile,
            Email = s.Email,
            Website = s.Website,
            GreetingText = s.GreetingText,
            SeparatorStyle = s.SeparatorStyle,
            LayoutOrder = s.LayoutOrder,
            FontFamily = s.FontFamily,
            SignatureText = s.SignatureText,
            IsDefault = s.IsDefault,
            DateCreated = s.DateCreated,
            DateUpdated = s.DateUpdated
        };
    }
}