using System.ComponentModel.DataAnnotations;

namespace CampusPilot.Models;

public class CampusResource
{
    public int Id { get; set; }
    [Required, MaxLength(70)]
    public string Name { get; set; } = string.Empty;
    [Required, MaxLength(50)]
    public string Location { get; set; } = string.Empty;
    [Required, MaxLength(30)]
    public string Kind { get; set; } = string.Empty;
    public int Capacity { get; set; } = 1;
    public bool IsActive { get; set; } = true;
}
