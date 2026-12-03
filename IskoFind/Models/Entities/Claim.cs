using System.ComponentModel.DataAnnotations;

namespace IskoFind.Models.Entities;

public class Claim
{
    public int ClaimId { get; set; }

    public int ItemId { get; set; }

    public string ClaimantId { get; set; } = string.Empty;

    public string FinderId { get; set; } = string.Empty;

    [Required]
    public string Explanation { get; set; } = string.Empty;

    [Required]
    public string UniqueDetails { get; set; } = string.Empty;

    [Required]
    public string LostDateLocation { get; set; } = string.Empty;

    public string? ProofImagePath { get; set; }

    public string Status { get; set; } = "Pending";

    public bool FinderConfirmed { get; set; }

    public bool ClaimantConfirmed { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Item Item { get; set; } = null!;

    public ApplicationUser Claimant { get; set; } = null!;

    public ApplicationUser Finder { get; set; } = null!;
}