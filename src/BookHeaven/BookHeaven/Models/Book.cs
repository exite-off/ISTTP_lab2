using System;
using System.Collections.Generic;

namespace BookHeaven.Models;

public partial class Book
{
    public Guid Id { get; set; }

    public string Title { get; set; } = null!;

    public short Year { get; set; }

    public int PageCount { get; set; }

    public CoverType Cover { get; set; }

    public BookCondition Condition { get; set; }

    public decimal PointsPrice { get; set; }

    public bool IsAvailable { get; set; }

    public virtual ICollection<AcquireRequestItem> AcquireRequestItems { get; set; } = new List<AcquireRequestItem>();

    public virtual ICollection<ExchangeLog> ExchangeLogs { get; set; } = new List<ExchangeLog>();

    public virtual ICollection<SubmitRequestBook> SubmitRequestBooks { get; set; } = new List<SubmitRequestBook>();

    public virtual ICollection<Author> Authors { get; set; } = new List<Author>();

    public virtual ICollection<Genre> Genres { get; set; } = new List<Genre>();
}
