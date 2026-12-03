using IskoFind.Models;

namespace IskoFind.Services
{
    public static class IskoFindStore
    {
        public static List<StudentUser> Users { get; } = new()
        {
            new StudentUser
            {
                Id = "u_student1",
                FullName = "Juan Dela Cruz",
                StudentNumber = "2023-04812-MN-0",
                Email = "juandelacruz@iskolarngbayan.pup.edu.ph",
                Password = "password123",
                Campus = "PUP Sta. Mesa (Main Campus)",
                College = "College of Computer and Information Sciences (CCIS)",
                ProgramYear = "BS Information Technology - 3rd Year",
                Role = "student",
                Avatar = "https://api.dicebear.com/7.x/avataaars/svg?seed=JuanPUP"
            },
            new StudentUser
            {
                Id = "u_student2",
                FullName = "Maria Clara Santos",
                StudentNumber = "2022-09123-MN-0",
                Email = "mariaclara.santos@iskolarngbayan.pup.edu.ph",
                Password = "password123",
                Campus = "PUP Sta. Mesa (Main Campus)",
                College = "College of Accountancy and Finance (CAF)",
                ProgramYear = "BS Accountancy - 4th Year",
                Role = "student",
                Avatar = "https://api.dicebear.com/7.x/avataaars/svg?seed=MariaPUP"
            },
            new StudentUser
            {
                Id = "u_admin",
                FullName = "OSAS Lost & Found Desk",
                StudentNumber = "ADMIN-OSAS-01",
                Email = "osas.lostandfound@pup.edu.ph",
                Password = "admin123",
                Campus = "PUP Sta. Mesa (Main Campus)",
                College = "Office of the Student Affairs and Services",
                ProgramYear = "University Administrator",
                Role = "admin",
                Avatar = "https://api.dicebear.com/7.x/initials/svg?seed=PUP&backgroundColor=800000"
            }
        };

        public static List<LostFoundItem> Items { get; } = new()
        {
            new LostFoundItem
            {
                Id = "item_1",
                Type = "found",
                Title = "Aquaflask 32oz Maroon Tumbler",
                Category = "tumblers",
                Description = "Matte maroon Aquaflask 32oz with a rubber boot and engineering stickers on the lower half.",
                Date = "2026-12-02",
                Time = "10:30",
                Campus = "PUP Sta. Mesa (Main Campus)",
                Location = "Ninoy Aquino Library and Learning Resources Center",
                SpecificSpot = "3rd Floor Filipiniana Section, Table 4",
                CurrentCustody = "With Finder (Can meet at Lagoon or Library Lobby)",
                SecretDetail = "Has owner initials written under the rubber boot.",
                Status = "Unclaimed",
                UserId = "u_student2",
                CreatedAt = DateTime.UtcNow.AddHours(-3)
            },
            new LostFoundItem
            {
                Id = "item_2",
                Type = "missing",
                Title = "Black Leather Bifold Wallet with Beep Card",
                Category = "wallets",
                Description = "Slim black leather wallet containing a student Beep card and 2x2 ID photos.",
                Date = "2026-12-01",
                Time = "14:15",
                Campus = "PUP Sta. Mesa (Main Campus)",
                Location = "South Wing",
                SpecificSpot = "4th Floor Corridor near Room S405",
                DistinguishingFeatures = "Slightly worn stitching on top right corner.",
                Status = "Missing",
                UserId = "u_student1",
                CreatedAt = DateTime.UtcNow.AddHours(-18)
            },
            new LostFoundItem
            {
                Id = "item_3",
                Type = "found",
                Title = "PUP Student ID Card (CCIS Student)",
                Category = "ids",
                Description = "Found a PUP Student ID with a maroon lanyard near the Lagoon food stalls.",
                Date = "2026-12-02",
                Time = "12:20",
                Campus = "PUP Sta. Mesa (Main Campus)",
                Location = "University Canteen / Lagoon Stalls",
                SpecificSpot = "Bench near Stall #7",
                CurrentCustody = "Surrendered to Main Gate Security Office",
                BlurSensitive = true,
                Status = "Unclaimed",
                UserId = "u_student2",
                CreatedAt = DateTime.UtcNow.AddHours(-1)
            }
        };

        public static List<ClaimRequest> Claims { get; } = new();
        public static List<Conversation> Conversations { get; } = new();
    }
}