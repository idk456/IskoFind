using Microsoft.AspNetCore.Mvc;
using IskoFind.Models;
using IskoFind.Services;

namespace IskoFind.Controllers
{
    public class HomeController : Controller
    {
        private const string SessionKeyUserId = "IskoFind_UserId";

        private StudentUser? GetCurrentUser()
        {
            var uid = HttpContext.Session.GetString(SessionKeyUserId);
            return string.IsNullOrEmpty(uid) ? null : IskoFindStore.Users.FirstOrDefault(u => u.Id == uid);
        }

        public IActionResult Index(string tab = "all", string search = "", string category = "all", string campus = "all")
        {
            var user = GetCurrentUser();
            var items = IskoFindStore.Items.AsEnumerable();

            if (tab == "missing") items = items.Where(i => i.Type == "missing");
            else if (tab == "found") items = items.Where(i => i.Type == "found");
            else if (tab == "recovered") items = items.Where(i => i.Status == "Successfully Returned");

            if (!string.IsNullOrWhiteSpace(search))
                items = items.Where(i => i.Title.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                                         i.Description.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                                         i.Location.Contains(search, StringComparison.OrdinalIgnoreCase));

            if (category != "all") items = items.Where(i => i.Category == category);
            if (campus != "all") items = items.Where(i => i.Campus == campus);

            var vm = new DashboardViewModel
            {
                CurrentUser = user,
                Items = items.OrderByDescending(i => i.CreatedAt).ToList(),
                Claims = IskoFindStore.Claims,
                Conversations = IskoFindStore.Conversations,
                ActiveTab = tab,
                SearchQuery = search,
                CategoryFilter = category,
                CampusFilter = campus
            };

            return View(vm);
        }

        [HttpPost]
        public IActionResult Login(string email, string password)
        {
            var user = IskoFindStore.Users.FirstOrDefault(u =>
                u.Email.Equals(email, StringComparison.OrdinalIgnoreCase) && u.Password == password);

            if (user == null)
            {
                TempData["ToastError"] = "Invalid PUP institutional email or password.";
                return RedirectToAction("Index");
            }

            HttpContext.Session.SetString(SessionKeyUserId, user.Id);
            TempData["ToastSuccess"] = $"Mabuhay, {user.FullName}!";
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Register(StudentUser model)
        {
            if (!model.Email.EndsWith("pup.edu.ph", StringComparison.OrdinalIgnoreCase))
            {
                TempData["ToastError"] = "Please use an official PUP institutional email (@iskolarngbayan.pup.edu.ph).";
                return RedirectToAction("Index");
            }

            model.Id = "u_" + Guid.NewGuid().ToString("N")[..8];
            model.Avatar = $"https://api.dicebear.com/7.x/avataaars/svg?seed={Uri.EscapeDataString(model.FullName)}";
            IskoFindStore.Users.Add(model);
            HttpContext.Session.SetString(SessionKeyUserId, model.Id);
            TempData["ToastSuccess"] = "PUP Webmail verified! Welcome to IskoFind.";
            return RedirectToAction("Index");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Remove(SessionKeyUserId);
            TempData["ToastSuccess"] = "Logged out safely.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult CreateReport(LostFoundItem item, IFormFile? photoFile)
        {
            var user = GetCurrentUser();
            if (user == null) return RedirectToAction("Index");

            item.Id = "item_" + Guid.NewGuid().ToString("N")[..8];
            item.UserId = user.Id;
            item.Status = item.Type == "found" ? "Unclaimed" : "Missing";
            item.CreatedAt = DateTime.UtcNow;

            if (photoFile != null && photoFile.Length > 0)
            {
                using var ms = new MemoryStream();
                photoFile.CopyTo(ms);
                var base64 = Convert.ToBase64String(ms.ToArray());
                item.Image = $"data:{photoFile.ContentType};base64,{base64}";
            }

            IskoFindStore.Items.Insert(0, item);
            TempData["ToastSuccess"] = $"{(item.Type == "found" ? "Found" : "Missing")} item report published!";
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult SubmitClaim(ClaimRequest claim)
        {
            var user = GetCurrentUser();
            var item = IskoFindStore.Items.FirstOrDefault(i => i.Id == claim.ItemId);
            if (user == null || item == null) return RedirectToAction("Index");

            claim.ClaimantId = user.Id;
            claim.FinderId = item.UserId;
            claim.Status = "Pending";
            IskoFindStore.Claims.Insert(0, claim);
            item.Status = "Claim Pending";

            TempData["ToastSuccess"] = "Ownership verification claim submitted!";
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult MarkReturned(string itemId)
        {
            var item = IskoFindStore.Items.FirstOrDefault(i => i.Id == itemId);
            if (item != null)
            {
                item.Status = "Successfully Returned";
                TempData["ToastSuccess"] = "Item marked as Successfully Returned!";
            }
            return RedirectToAction("Index");
        }
    }
}