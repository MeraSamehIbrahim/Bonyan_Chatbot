using System;
using System.Collections.Generic;

namespace BonyanChatbot.Models;

public partial class Project
{
    public int ProjectId { get; set; }

    public string ProjectName { get; set; } = null!;

    public string? Location { get; set; }

    public DateOnly? StartDate { get; set; }

    public DateOnly? EndDate { get; set; }

    public decimal? Budget { get; set; }

    public string Status { get; set; } = null!;

    public string? ClientName { get; set; }

    public virtual ICollection<EmployeeProject> EmployeeProjects { get; set; } = new List<EmployeeProject>();

    public virtual ICollection<SiteVisit> SiteVisits { get; set; } = new List<SiteVisit>();

    public virtual ICollection<Task> Tasks { get; set; } = new List<Task>();
}
