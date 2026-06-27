using System;
using System.Collections.Generic;

namespace BonyanChatbot.Models;

public partial class Material
{
    public int MaterialId { get; set; }

    public string MaterialName { get; set; } = null!;

    public string? Category { get; set; }

    public string Unit { get; set; } = null!;

    public string? Description { get; set; }

    public decimal? StandardCost { get; set; }

    public decimal? Weight { get; set; }

    public DateOnly CreatedDate { get; set; }

    public string Status { get; set; } = null!;

    public virtual ICollection<MaterialInventory> MaterialInventories { get; set; } = new List<MaterialInventory>();

    public virtual ICollection<MaterialSupplier> MaterialSuppliers { get; set; } = new List<MaterialSupplier>();

    public virtual ICollection<MaterialTask> MaterialTasks { get; set; } = new List<MaterialTask>();
}
