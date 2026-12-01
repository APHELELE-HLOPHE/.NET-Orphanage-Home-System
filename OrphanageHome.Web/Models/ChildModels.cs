using System.ComponentModel.DataAnnotations;

namespace OrphanageHome.Web.Models;
public class Child
{
    public int ChildId { get; set; }
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public DateOnly? DateOfBirth { get; set; }
    public DateOnly? AdmissionDate { get; set; }
    public string Status { get; set; } = "";
}

public class ChildCreateModel
{
    [Required] public string FirstName { get; set; } = "";
    [Required] public string LastName { get; set; } = "";
    public DateOnly DateOfBirth { get; set; } = DateOnly.FromDateTime(DateTime.Today.AddYears(-5));
}