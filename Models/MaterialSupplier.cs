using System;
using System.Collections.Generic;

namespace BonyanChatbot.Models;

public partial class MaterialSupplier
{
    public int MaterialId { get; set; }

    public int SupplierId { get; set; }

    public decimal? SupplyPrice { get; set; }

    public DateOnly? LastSupplyDate { get; set; }

    public virtual Material Material { get; set; } = null!;

    public virtual Supplier Supplier { get; set; } = null!;
}
