using System;
using System.Collections.Generic;

namespace BonyanChatbot.Models;

public partial class SiteVisit
{
    public int VisitId { get; set; }

    public int ProjId { get; set; }

    public int EmployeeId { get; set; }

    public DateOnly VisitDate { get; set; }

    public string? VisitPhotos { get; set; }

    public string? Report { get; set; }

    public string SafetyStatus { get; set; } = null!;

    public virtual Employee Employee { get; set; } = null!;

    public virtual Project Proj { get; set; } = null!;
}
