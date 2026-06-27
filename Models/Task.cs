using System;
using System.Collections.Generic;

namespace BonyanChatbot.Models;

public partial class Task
{
    public int TaskId { get; set; }

    public string TaskName { get; set; } = null!;

    public int ProjectId { get; set; }

    public int CreatedByUserId { get; set; }

    public DateTime CreatedAt { get; set; }

    public string Status { get; set; } = null!;

    public DateOnly? DueDate { get; set; }

    public string? Notes { get; set; }

    public virtual User CreatedByUser { get; set; } = null!;

    public virtual ICollection<Document> Documents { get; set; } = new List<Document>();

    public virtual ICollection<Drawing> Drawings { get; set; } = new List<Drawing>();

    public virtual ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();

    public virtual ICollection<MaterialTask> MaterialTasks { get; set; } = new List<MaterialTask>();

    public virtual Project Project { get; set; } = null!;
}
