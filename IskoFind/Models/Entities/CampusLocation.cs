namespace IskoFind.Models.Entities;

public class CampusLocation
{
    public int CampusLocationId { get; set; }

    public string Campus { get; set; } = string.Empty;

    public string LocationName { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;
}