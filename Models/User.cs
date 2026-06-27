using System;
using System.Collections.Generic;

namespace BonyanChatbot.Models;

public partial class User
{
    public int UserId { get; set; }

    public int EmployeeId { get; set; }

    public string Role { get; set; } = null!;

    public string Username { get; set; } = null!;

    public string Password { get; set; } = null!;

    public virtual Employee Employee { get; set; } = null!;

    public virtual ICollection<Task> Tasks { get; set; } = new List<Task>();
}
