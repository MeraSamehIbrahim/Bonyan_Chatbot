using System;
using System.Collections.Generic;

namespace BonyanChatbot.Models;

public partial class Document
{
    public int DocId { get; set; }

    public int TaskId { get; set; }

    public int EmployeeId { get; set; }

    public string DocTitle { get; set; } = null!;

    public string? FileType { get; set; }

    public string FilePath { get; set; } = null!;

    public DateTime UploadDate { get; set; }

    public string? Category { get; set; }

    public string? Notes { get; set; }

    public virtual Employee Employee { get; set; } = null!;

    public virtual Task Task { get; set; } = null!;
}
