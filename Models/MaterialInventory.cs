using System;
using System.Collections.Generic;

namespace BonyanChatbot.Models;

public partial class MaterialInventory
{
    public int MaterialInventoryId { get; set; }

    public int InventoryId { get; set; }

    public int MaterialId { get; set; }

    public decimal Quantity { get; set; }

    public decimal? UnitPrice { get; set; }

    public decimal? MinimumStockLevel { get; set; }

    public decimal? MaximumStockLevel { get; set; }

    public DateTime LastUpdated { get; set; }

    public virtual Inventory Inventory { get; set; } = null!;

    public virtual Material Material { get; set; } = null!;
}
