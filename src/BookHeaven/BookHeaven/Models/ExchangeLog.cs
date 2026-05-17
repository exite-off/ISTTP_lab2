using System;
using System.Collections.Generic;

namespace BookHeaven.Models;

public partial class ExchangeLog
{
    public Guid Id { get; set; }

    public LogType Type { get; set; }

    public Guid BookId { get; set; }

    public Guid UserId { get; set; }

    public Guid AdminId { get; set; }

    public Guid RequestId { get; set; }

    public DateTime LoggedAt { get; set; }

    public string? Notes { get; set; }

    public virtual User Admin { get; set; } = null!;

    public virtual Book Book { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
