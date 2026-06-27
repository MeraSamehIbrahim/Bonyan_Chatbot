using System;
using System.Collections.Generic;

namespace BonyanChatbot.Models;

public partial class Inventory
{
    public int InventoryId { get; set; }

    public string InventoryName { get; set; } = null!;

    public string? Location { get; set; }

    public decimal? Capacity { get; set; }

    public DateTime LastUpdatedDate { get; set; }

    public virtual ICollection<MaterialInventory> MaterialInventories { get; set; } = new List<MaterialInventory>();
}
