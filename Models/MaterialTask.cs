using System;
using System.Collections.Generic;

namespace BonyanChatbot.Models;

public partial class MaterialTask
{
    public int MaterialTaskId { get; set; }

    public int TaskId { get; set; }

    public int MaterialId { get; set; }

    public decimal QuantityRequired { get; set; }

    public decimal? QuantityUsed { get; set; }

    public DateOnly RequestDate { get; set; }

    public string Status { get; set; } = null!;

    public virtual Material Material { get; set; } = null!;

    public virtual Task Task { get; set; } = null!;
}
