using System;
using System.Collections.Generic;

namespace BookHeaven.Models;

public partial class SubmitRequest
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }

    public RequestStatus Status { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? ReviewedAt { get; set; }

    public string? AdminComment { get; set; }

    public virtual ICollection<SubmitRequestBook> SubmitRequestBooks { get; set; } = new List<SubmitRequestBook>();

    public virtual User User { get; set; } = null!;
}
