using System;
using System.Collections.Generic;

namespace BonyanChatbot.Models;

public partial class Employee
{
    public int EmployeeId { get; set; }

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string? PhoneNum { get; set; }

    public string Ssn { get; set; } = null!;

    public string? Specialization { get; set; }

    public decimal? Salary { get; set; }

    public string? Gender { get; set; }

    public DateOnly HireDate { get; set; }

    public virtual ICollection<Document> Documents { get; set; } = new List<Document>();

    public virtual ICollection<Drawing> Drawings { get; set; } = new List<Drawing>();

    public virtual ICollection<EmployeeProject> EmployeeProjects { get; set; } = new List<EmployeeProject>();

    public virtual ICollection<SiteVisit> SiteVisits { get; set; } = new List<SiteVisit>();

    public virtual User? User { get; set; }
}
