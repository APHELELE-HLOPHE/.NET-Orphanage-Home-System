using System.ComponentModel.DataAnnotations;

namespace OrphanageHome.Web.Models;

public class Visit
{
    public int VisitId { get; set; }
    public int VisitorUserId { get; set; }
    public DateTime VisitDate { get; set; }
    public string Status { get; set; } = "";
    public string? Purpose { get; set; }
    public string? Notes { get; set; }
    public string? VisitorName { get; set; }
    public string? VisitorEmail { get; set; }
}

public class StatusResponse
{
    public string Message { get; set; } = "";
    public bool EmailSent { get; set; }
}

public class VisitCreateModel
{
    [Required(ErrorMessage = "Please choose a date and time.")]
    public DateTime VisitDate { get; set; } = DateTime.Today.AddDays(1).AddHours(10);

    [StringLength(500, ErrorMessage = "Purpose can be at most 500 characters.")]
    public string? Purpose { get; set; }

    [StringLength(2000, ErrorMessage = "Notes can be at most 2000 characters.")]
    public string? Notes { get; set; }
}