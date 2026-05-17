using System;
using System.Collections.Generic;

namespace BookHeaven.Models;

public partial class AcquireRequestItem
{
    public Guid Id { get; set; }

    public Guid AcquireRequestId { get; set; }

    public Guid BookId { get; set; }

    public virtual AcquireRequest AcquireRequest { get; set; } = null!;

    public virtual Book Book { get; set; } = null!;
}
