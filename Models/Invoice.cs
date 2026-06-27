using System;
using System.Collections.Generic;

namespace BonyanChatbot.Models;

public partial class Invoice
{
    public int InvoiceId { get; set; }

    public int TaskId { get; set; }

    public DateOnly InvoiceDate { get; set; }

    public DateOnly? DueDate { get; set; }

    public decimal TotalAmount { get; set; }

    public string InvoiceStatus { get; set; } = null!;

    public decimal? Tax { get; set; }

    public decimal? Discount { get; set; }

    public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();

    public virtual Task Task { get; set; } = null!;
}
