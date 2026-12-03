using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace IskoFind.Models.Entities;

public class ApplicationUser : IdentityUser
{
    [Required]
    [MaxLength(150)]
    public string FullName { get; set; } = string.Empty;

    [MaxLength(30)]
    public string? StudentNumber { get; set; }

    [MaxLength(150)]
    public string? Campus { get; set; }

    [MaxLength(150)]
    public string? College { get; set; }

    [MaxLength(150)]
    public string? ProgramYear { get; set; }

    public string? AvatarUrl { get; set; }

    public bool IsSuspended { get; set; } = false;
}