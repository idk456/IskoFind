using System.ComponentModel.DataAnnotations;

namespace IskoFind.Models
{
    public class StudentUser
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        [Required] public string FullName { get; set; } = string.Empty;
        [Required] public string StudentNumber { get; set; } = string.Empty; // Kept private
        [Required, EmailAddress] public string Email { get; set; } = string.Empty;
        [Required] public string Password { get; set; } = string.Empty;
        public string Campus { get; set; } = "PUP Sta. Mesa (Main Campus)";
        public string College { get; set; } = string.Empty;
        public string ProgramYear { get; set; } = string.Empty;
        public string Role { get; set; } = "student"; // "student" or "admin"
        public bool Verified { get; set; } = true;
        public bool Suspended { get; set; } = false;
        public string Avatar { get; set; } = "https://api.dicebear.com/7.x/avataaars/svg?seed=PUP";
        public List<string> SavedPosts { get; set; } = new();
    }

    public class LostFoundItem
    {
        public string Id { get; set; } = "item_" + Guid.NewGuid().ToString("N")[..8];
        public string Type { get; set; } = "found"; // "missing" or "found"
        [Required] public string Title { get; set; } = string.Empty;
        [Required] public string Category { get; set; } = "other";
        [Required] public string Description { get; set; } = string.Empty;
        public string Date { get; set; } = DateTime.Now.ToString("yyyy-MM-dd");
        public string Time { get; set; } = "12:00";
        public string Campus { get; set; } = "PUP Sta. Mesa (Main Campus)";
        public string Location { get; set; } = "Main Building - Dome";
        public string SpecificSpot { get; set; } = string.Empty;
        public string CurrentCustody { get; set; } = "With Finder";
        public string SecretDetail { get; set; } = string.Empty;
        public string DistinguishingFeatures { get; set; } = string.Empty;
        public bool BlurSensitive { get; set; } = false;
        public string Status { get; set; } = "Unclaimed"; // Missing, Unclaimed, Claim Pending, Successfully Returned
        public string Image { get; set; } = string.Empty;
        public string UserId { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }

    public class ClaimRequest
    {
        public string Id { get; set; } = "claim_" + Guid.NewGuid().ToString("N")[..8];
        public string ItemId { get; set; } = string.Empty;
        public string ClaimantId { get; set; } = string.Empty;
        public string FinderId { get; set; } = string.Empty;
        [Required] public string Explanation { get; set; } = string.Empty;
        [Required] public string UniqueDetails { get; set; } = string.Empty;
        [Required] public string LostDateLocation { get; set; } = string.Empty;
        public string Status { get; set; } = "Pending"; // Pending, Approved, Rejected
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }

    public class ChatMessage
    {
        public string Id { get; set; } = Guid.NewGuid().ToString("N")[..8];
        public string SenderId { get; set; } = string.Empty;
        public string Text { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    }

    public class Conversation
    {
        public string Id { get; set; } = "conv_" + Guid.NewGuid().ToString("N")[..8];
        public List<string> Participants { get; set; } = new();
        public string ItemId { get; set; } = string.Empty;
        public List<ChatMessage> Messages { get; set; } = new();
    }

    public class DashboardViewModel
    {
        public IskoFind.Models.Entities.ApplicationUser? CurrentUser { get; set; }

        public string CurrentUserRole { get; set; } = "STUDENT";

        public List<IskoFind.Models.Entities.Item> Items { get; set; } = new();

        public List<IskoFind.Models.Entities.Claim> Claims { get; set; } = new();

        public List<IskoFind.Models.Entities.Conversation> Conversations { get; set; } = new();

        public string ActiveTab { get; set; } = "all";
        public string SearchQuery { get; set; } = string.Empty;
        public string CategoryFilter { get; set; } = "all";
        public string CampusFilter { get; set; } = "all";
    }
}