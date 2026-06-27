using System;
using System.Collections.Generic;

namespace BonyanChatbot.Models;

public partial class Drawing
{
    public int DrwgId { get; set; }

    public int TaskId { get; set; }

    public int EmployeeId { get; set; }

    public string DrwgTitle { get; set; } = null!;

    public string Version { get; set; } = null!;

    public string FilePath { get; set; } = null!;

    public DateTime UploadDate { get; set; }

    public string? Category { get; set; }

    public string? Notes { get; set; }

    public string ApprovalStatus { get; set; } = null!;

    public virtual Employee Employee { get; set; } = null!;

    public virtual Task Task { get; set; } = null!;
}
