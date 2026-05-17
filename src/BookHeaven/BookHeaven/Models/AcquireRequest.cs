using System;
using System.Collections.Generic;

namespace BookHeaven.Models;

public partial class AcquireRequest
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }

    public RequestStatus Status { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? ReviewedAt { get; set; }

    public decimal TotalPoints { get; set; }

    public virtual ICollection<AcquireRequestItem> AcquireRequestItems { get; set; } = new List<AcquireRequestItem>();

    public virtual User User { get; set; } = null!;
}
