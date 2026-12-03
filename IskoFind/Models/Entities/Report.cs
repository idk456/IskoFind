namespace IskoFind.Models.Entities;

public class Report
{
    public int ReportId { get; set; }

    public int ItemId { get; set; }

    public string ReporterId { get; set; } = string.Empty;

    public string Reason { get; set; } = string.Empty;

    public string? Description { get; set; }

    public string Status { get; set; } = "Pending";

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Item Item { get; set; } = null!;

    public ApplicationUser Reporter { get; set; } = null!;
}