using System.ComponentModel.DataAnnotations;

namespace IskoFind.Models.Entities;

public class Item
{
    public int ItemId { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;

    [Required]
    [MaxLength(150)]
    public string Title { get; set; } = string.Empty;

    [Required]
    public string Description { get; set; } = string.Empty;

    [Required]
    public string Category { get; set; } = "other";

    [Required]
    public string ItemType { get; set; } = "found";

    public DateTime DateOccurred { get; set; }

    public string Campus { get; set; } = string.Empty;

    public string Location { get; set; } = string.Empty;

    public string? SpecificSpot { get; set; }

    public string? CurrentCustody { get; set; }

    // Private ownership verification information
    public string? SecretDetail { get; set; }

    public string? DistinguishingFeatures { get; set; }

    public bool BlurSensitive { get; set; }

    public string Status { get; set; } = "Unclaimed";

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ApplicationUser User { get; set; } = null!;

    public ICollection<ItemImage> Images { get; set; }
        = new List<ItemImage>();

    public ICollection<Favorite> Favorites { get; set; }
        = new List<Favorite>();

    public ICollection<Claim> Claims { get; set; }
        = new List<Claim>();

    public ICollection<Conversation> Conversations { get; set; }
        = new List<Conversation>();
}