using IskoFind.Data;
using IskoFind.Models;
using IskoFind.Models.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

using AppClaim = IskoFind.Models.Entities.Claim;
using AppConversation = IskoFind.Models.Entities.Conversation;

namespace IskoFind.Controllers
{

    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IWebHostEnvironment _environment;

        private const long MaxImageSize = 5 * 1024 * 1024; // 5 MB

        public HomeController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            IWebHostEnvironment environment,
            ILogger<HomeController> logger)
        {
            _context = context;
            _userManager = userManager;
            _signInManager = signInManager;
            _environment = environment;
            _logger = logger;
        }

        // ----------------------------------------------------
        // DASHBOARD
        // ----------------------------------------------------

        public async Task<IActionResult> Index(
            string tab = "all",
            string search = "",
            string category = "all",
            string campus = "all")
        {
            var user = await _userManager.GetUserAsync(User);

            var query = _context.Items
                .AsNoTracking()
                .Include(i => i.User)
                .Include(i => i.Images)
                .AsQueryable();

            // Filter by item type or status.
            if (tab == "missing")
            {
                query = query.Where(i => i.ItemType == "missing");
            }
            else if (tab == "found")
            {
                query = query.Where(i => i.ItemType == "found");
            }
            else if (tab == "recovered")
            {
                query = query.Where(i => i.Status == "Successfully Returned");
            }

            // Search.
            if (!string.IsNullOrWhiteSpace(search))
            {
                var searchTerm = search.Trim();

                query = query.Where(i =>
                    i.Title.Contains(searchTerm) ||
                    i.Description.Contains(searchTerm) ||
                    i.Location.Contains(searchTerm));
            }

            // Category filter.
            if (category != "all")
            {
                query = query.Where(i => i.Category == category);
            }

            // Campus filter.
            if (campus != "all")
            {
                query = query.Where(i => i.Campus == campus);
            }

            var items = await query
                .OrderByDescending(i => i.CreatedAt)
                .ToListAsync();

            var claims = new List<AppClaim>();
            var conversations = new List<AppConversation>();
            var userRole = "STUDENT";

            if (user != null)
            {
                claims = await _context.Claims
                    .AsNoTracking()
                    .Where(c =>
                        c.ClaimantId == user.Id ||
                        c.FinderId == user.Id)
                    .Include(c => c.Item)
                    .ToListAsync();

                conversations = await _context.Conversations
                    .AsNoTracking()
                    .Where(c => c.Participants.Any(p => p.UserId == user.Id))
                    .Include(c => c.Item)
                    .Include(c => c.Participants)
                        .ThenInclude(p => p.User)
                    .Include(c => c.Messages)
                    .ToListAsync();

                if (await _userManager.IsInRoleAsync(user, "Admin"))
                {
                    userRole = "ADMIN";
                }
            }

            var vm = new DashboardViewModel
            {
                CurrentUser = user,
                CurrentUserRole = userRole,
                Items = items,
                Claims = claims,
                Conversations = conversations,
                ActiveTab = tab,
                SearchQuery = search,
                CategoryFilter = category,
                CampusFilter = campus
            };

            return View(vm);
        }

        // ----------------------------------------------------
        // LOGIN
        // ----------------------------------------------------

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string email, string password)
        {
            if (string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password))
            {
                TempData["ToastError"] = "Please enter your email and password.";
                return RedirectToAction(nameof(Index));
            }

            var user = await _userManager.FindByEmailAsync(email.Trim());

            if (user == null || user.IsSuspended)
            {
                TempData["ToastError"] = "Invalid account or password.";
                return RedirectToAction(nameof(Index));
            }

            var result = await _signInManager.PasswordSignInAsync(
                user,
                password,
                isPersistent: false,
                lockoutOnFailure: false);

            if (!result.Succeeded)
            {
                TempData["ToastError"] = "Invalid account or password.";
                return RedirectToAction(nameof(Index));
            }

            TempData["ToastSuccess"] = $"Mabuhay, {user.FullName}!";
            return RedirectToAction(nameof(Index));
        }

        // ----------------------------------------------------
        // REGISTRATION
        // ----------------------------------------------------

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(
            string fullName,
            string studentNumber,
            string email,
            string campus,
            string college,
            string programYear,
            string password)
        {
            if (string.IsNullOrWhiteSpace(fullName) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password))
            {
                TempData["ToastError"] = "Please complete all required registration fields.";
                return RedirectToAction(nameof(Index));
            }

            email = email.Trim().ToLowerInvariant();

            // Accept PUP institutional email domains.
            var emailDomain = email.Split('@').LastOrDefault();

            if (emailDomain == null ||
                !(emailDomain == "pup.edu.ph" ||
                  emailDomain.EndsWith(".pup.edu.ph", StringComparison.OrdinalIgnoreCase)))
            {
                TempData["ToastError"] = "Please use an official PUP institutional email.";
                return RedirectToAction(nameof(Index));
            }

            var existingUser = await _userManager.FindByEmailAsync(email);

            if (existingUser != null)
            {
                TempData["ToastError"] = "An account with this email already exists.";
                return RedirectToAction(nameof(Index));
            }

            var user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                FullName = fullName.Trim(),
                StudentNumber = string.IsNullOrWhiteSpace(studentNumber)
                    ? null
                    : studentNumber.Trim(),
                Campus = string.IsNullOrWhiteSpace(campus)
                    ? "PUP Sta. Mesa (Main Campus)"
                    : campus.Trim(),
                College = college?.Trim(),
                ProgramYear = programYear?.Trim(),
                AvatarUrl = $"https://api.dicebear.com/7.x/initials/svg?seed={Uri.EscapeDataString(fullName)}"
            };

            var result = await _userManager.CreateAsync(user, password);

            if (!result.Succeeded)
            {
                TempData["ToastError"] = string.Join(
                    " ",
                    result.Errors.Select(e => e.Description));

                return RedirectToAction(nameof(Index));
            }

            // Sign in the newly registered user.
            await _signInManager.SignInAsync(user, isPersistent: false);

            TempData["ToastSuccess"] = "Your IskoFind account has been created!";
            return RedirectToAction(nameof(Index));
        }

        // ----------------------------------------------------
        // LOGOUT
        // ----------------------------------------------------

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();

            TempData["ToastSuccess"] = "Logged out safely.";
            return RedirectToAction(nameof(Index));
        }

        // ----------------------------------------------------
        // CREATE LOST / FOUND ITEM REPORT
        // ----------------------------------------------------

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateReport(
            string type,
            string title,
            string category,
            string description,
            string location,
            string? specificSpot,
            bool blurSensitive,
            IFormFile? photoFile,
            string? currentCustody,
            string? secretDetail,
            string? distinguishingFeatures,
            DateTime? dateOccurred)
        {
            // Log at action entry so early validation returns are observable.
            // The ContentType is diagnostic only; actual validation uses file signatures.
            _logger.LogInformation(
                "CreateReport received. Type={Type}, ModelStateValid={ModelStateValid}, " +
                "HasPhoto={HasPhoto}, FileLength={FileLength}, ContentType={ContentType}, Extension={Extension}",
                type,
                ModelState.IsValid,
                photoFile != null && photoFile.Length > 0,
                photoFile?.Length,
                photoFile?.ContentType,
                photoFile == null ? null : Path.GetExtension(photoFile.FileName));

            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                _logger.LogWarning("CreateReport rejected because no authenticated user was found.");
                TempData["ToastError"] = "Please log in before submitting a report.";
                return RedirectToAction(nameof(Index));
            }

            if (string.IsNullOrWhiteSpace(title) ||
                string.IsNullOrWhiteSpace(description) ||
                string.IsNullOrWhiteSpace(location))
            {
                _logger.LogWarning("CreateReport rejected because required report fields were missing.");
                TempData["ToastError"] = "Please complete the required item details.";
                return RedirectToAction(nameof(Index));
            }

            var itemType = type?.Trim().ToLowerInvariant();

            if (itemType != "found" && itemType != "missing")
            {
                _logger.LogWarning("CreateReport rejected because report type was invalid. Type={Type}", type);
                TempData["ToastError"] = "Invalid report type.";
                return RedirectToAction(nameof(Index));
            }

            string? imagePath = null;
            string? physicalImagePath = null;

            try
            {
                imagePath = await SaveItemImageAsync(photoFile);

                if (!string.IsNullOrWhiteSpace(imagePath))
                {
                    var webRoot = _environment.WebRootPath
                        ?? Path.Combine(_environment.ContentRootPath, "wwwroot");

                    // SaveItemImageAsync only returns a server-generated path under this folder.
                    physicalImagePath = Path.Combine(
                        webRoot,
                        imagePath.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
                }

                var item = new Item
                {
                    UserId = user.Id,
                    Title = title.Trim(),
                    Category = string.IsNullOrWhiteSpace(category) ? "other" : category.Trim(),
                    Description = description.Trim(),
                    ItemType = itemType,
                    DateOccurred = dateOccurred ?? DateTime.UtcNow,
                    Campus = user.Campus ?? "PUP Sta. Mesa (Main Campus)",
                    Location = location.Trim(),
                    SpecificSpot = specificSpot?.Trim(),
                    CurrentCustody = currentCustody?.Trim(),
                    SecretDetail = secretDetail?.Trim(),
                    DistinguishingFeatures = distinguishingFeatures?.Trim(),
                    BlurSensitive = blurSensitive,
                    Status = itemType == "found" ? "Unclaimed" : "Missing",
                    CreatedAt = DateTime.UtcNow
                };

                if (!string.IsNullOrWhiteSpace(imagePath))
                {
                    // The configured Item.Images relationship lets EF Core insert
                    // the Item and its ItemImage in the same SaveChanges transaction.
                    item.Images.Add(new ItemImage
                    {
                        ImagePath = imagePath,
                        UploadedAt = DateTime.UtcNow
                    });
                }

                _context.Items.Add(item);
                await _context.SaveChangesAsync();

            }
            catch (InvalidDataException ex)
            {
                _logger.LogWarning(
                    ex,
                    "CreateReport rejected an invalid image. FileSize={FileSize}, ContentType={ContentType}",
                    photoFile?.Length,
                    photoFile?.ContentType);

                TryDeleteUploadedImage(physicalImagePath);
                TempData["ToastError"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "CreateReport failed while saving the report or its image.");

                // SaveChangesAsync is atomic for this relational EF Core operation.
                // If it fails, remove the file that was written for this request.
                TryDeleteUploadedImage(physicalImagePath);
                TempData["ToastError"] = "The report could not be published. Please try again.";
                return RedirectToAction(nameof(Index));
            }

            TempData["ToastSuccess"] =
                $"{(itemType == "found" ? "Found" : "Missing")} item report published!";

            return RedirectToAction(nameof(Index));
        }

        // ----------------------------------------------------
        // SUBMIT OWNERSHIP CLAIM
        // ----------------------------------------------------

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SubmitClaim(
            int itemId,
            string explanation,
            string uniqueDetails,
            string lostDateLocation)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                TempData["ToastError"] = "Please log in before submitting a claim.";
                return RedirectToAction(nameof(Index));
            }

            var item = await _context.Items
                .FirstOrDefaultAsync(i => i.ItemId == itemId);

            if (item == null)
            {
                TempData["ToastError"] = "The item could not be found.";
                return RedirectToAction(nameof(Index));
            }

            if (item.UserId == user.Id)
            {
                TempData["ToastError"] = "You cannot claim an item that you reported.";
                return RedirectToAction(nameof(Index));
            }

            if (item.ItemType != "found" ||
                item.Status == "Successfully Returned")
            {
                TempData["ToastError"] = "This item is not available for claiming.";
                return RedirectToAction(nameof(Index));
            }

            if (string.IsNullOrWhiteSpace(explanation) ||
                string.IsNullOrWhiteSpace(uniqueDetails) ||
                string.IsNullOrWhiteSpace(lostDateLocation))
            {
                TempData["ToastError"] = "Please complete all ownership verification fields.";
                return RedirectToAction(nameof(Index));
            }

            var existingClaim = await _context.Claims.AnyAsync(c =>
                c.ItemId == itemId &&
                c.ClaimantId == user.Id &&
                c.Status == "Pending");

            if (existingClaim)
            {
                TempData["ToastError"] = "You already have a pending claim for this item.";
                return RedirectToAction(nameof(Index));
            }

            var claim = new AppClaim
            {
                ItemId = item.ItemId,
                ClaimantId = user.Id,
                FinderId = item.UserId,
                Explanation = explanation.Trim(),
                UniqueDetails = uniqueDetails.Trim(),
                LostDateLocation = lostDateLocation.Trim(),
                Status = "Pending",
                CreatedAt = DateTime.UtcNow
            };

            _context.Claims.Add(claim);

            item.Status = "Claim Pending";

            await _context.SaveChangesAsync();

            TempData["ToastSuccess"] = "Ownership verification claim submitted!";
            return RedirectToAction(nameof(Index));
        }

        // ----------------------------------------------------
        // MARK ITEM AS RETURNED
        // ----------------------------------------------------

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkReturned(int itemId)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                TempData["ToastError"] = "Please log in first.";
                return RedirectToAction(nameof(Index));
            }

            var item = await _context.Items
                .FirstOrDefaultAsync(i => i.ItemId == itemId);

            if (item == null)
            {
                TempData["ToastError"] = "The item could not be found.";
                return RedirectToAction(nameof(Index));
            }

            var isOwner = item.UserId == user.Id;
            var isAdmin = await _userManager.IsInRoleAsync(user, "Admin");

            if (!isOwner && !isAdmin)
            {
                return Forbid();
            }

            if (item.ItemType != "found")
            {
                TempData["ToastError"] = "Only found-item reports can be marked as returned.";
                return RedirectToAction(nameof(Index));
            }

            item.Status = "Successfully Returned";

            await _context.SaveChangesAsync();

            TempData["ToastSuccess"] = "Item marked as Successfully Returned!";
            return RedirectToAction(nameof(Index));
        }

        // ----------------------------------------------------
        // IMAGE STORAGE
        // ----------------------------------------------------

        private async Task<string?> SaveItemImageAsync(IFormFile? photoFile)
        {
            if (photoFile == null || photoFile.Length == 0)
            {
                return null;
            }

            if (photoFile.Length > MaxImageSize)
            {
                throw new InvalidDataException("The image must be 5 MB or smaller.");
            }

            var extension = Path.GetExtension(photoFile.FileName).ToLowerInvariant();
            if (extension is not ".jpg" and not ".jpeg" and not ".png" and not ".webp")
            {
                throw new InvalidDataException("Only JPG, JPEG, PNG, and WEBP images are allowed.");
            }

            // Validate the actual file signature. ContentType is supplied by the client
            // and is intentionally not treated as authoritative.
            var header = new byte[12];
            var bytesRead = 0;

            await using (var input = photoFile.OpenReadStream())
            {
                while (bytesRead < header.Length)
                {
                    var count = await input.ReadAsync(header.AsMemory(bytesRead, header.Length - bytesRead));
                    if (count == 0)
                    {
                        break;
                    }

                    bytesRead += count;
                }
            }

            if (bytesRead < header.Length)
            {
                throw new InvalidDataException("The uploaded file is not a valid supported image.");
            }

            var isJpeg = header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF;
            var isPng = header.AsSpan(0, 8).SequenceEqual(
                new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A });
            var isWebp = header[0] == (byte)'R' &&
                         header[1] == (byte)'I' &&
                         header[2] == (byte)'F' &&
                         header[3] == (byte)'F' &&
                         header[8] == (byte)'W' &&
                         header[9] == (byte)'E' &&
                         header[10] == (byte)'B' &&
                         header[11] == (byte)'P';

            var signatureMatchesExtension =
                ((extension is ".jpg" or ".jpeg") && isJpeg) ||
                (extension == ".png" && isPng) ||
                (extension == ".webp" && isWebp);

            if (!signatureMatchesExtension)
            {
                throw new InvalidDataException(
                    "The file contents do not match the selected image format. Please upload a valid JPG, PNG, or WEBP image.");
            }

            var webRoot = _environment.WebRootPath
                ?? Path.Combine(_environment.ContentRootPath, "wwwroot");
            var uploadFolder = Path.Combine(webRoot, "uploads", "items");

            Directory.CreateDirectory(uploadFolder);

            // Use a generated filename instead of trusting the uploaded filename.
            var fileName = $"{Guid.NewGuid():N}{extension}";
            var fullPath = Path.Combine(uploadFolder, fileName);

            var fileCreatedByThisRequest = false;
            try
            {
                await using (var output = new FileStream(
                    fullPath,
                    FileMode.CreateNew,
                    FileAccess.Write,
                    FileShare.None))
                {
                    fileCreatedByThisRequest = true;

                    // Open a fresh stream because the signature-checking stream was consumed.
                    await using var source = photoFile.OpenReadStream();
                    await source.CopyToAsync(output);
                }
            }
            catch
            {
                // Never remove a path that this request did not successfully create.
                if (fileCreatedByThisRequest)
                {
                    TryDeleteUploadedImage(fullPath);
                }

                throw;
            }

            return $"/uploads/items/{fileName}";
        }

        private void TryDeleteUploadedImage(string? fullPath)
        {
            if (string.IsNullOrWhiteSpace(fullPath) || !System.IO.File.Exists(fullPath))
            {
                return;
            }

            try
            {
                System.IO.File.Delete(fullPath);
            }
            catch (Exception cleanupException)
            {
                // Cleanup errors must not replace the original upload/database error.
                _logger.LogWarning(
                    cleanupException,
                    "Failed to clean up uploaded image {ImagePath}.",
                    fullPath);
            }
        }

    }
}