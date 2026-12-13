namespace IskoFind.Models.ViewModels
{
    public class DashboardViewModel
    {
        public IskoFind.Models.Entities.ApplicationUser? CurrentUser { get; set; }

        public string CurrentUserRole { get; set; } = "STUDENT";

        public List<IskoFind.Models.Entities.Item> Items { get; set; } = new();

        public List<IskoFind.Models.Entities.Claim> Claims { get; set; } = new();

        public List<IskoFind.Models.Entities.Conversation> Conversations { get; set; } = new();

        public List<int> SavedItemIds { get; set; } = new();

        public string ActiveTab { get; set; } = "all";
        public string SearchQuery { get; set; } = string.Empty;
        public string CategoryFilter { get; set; } = "all";
        public string CampusFilter { get; set; } = "all";
        public string LocationFilter { get; set; } = "all";
        public string SortBy { get; set; } = "recent";

        public int TotalMissingCount { get; set; }
        public int TotalFoundCount { get; set; }
        public int TotalReturnedCount { get; set; }
        public int ActiveReportsCount { get; set; }
    }
}
