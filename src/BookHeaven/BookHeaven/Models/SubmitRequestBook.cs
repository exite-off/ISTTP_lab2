using System;
using System.Collections.Generic;

namespace BookHeaven.Models;

public partial class SubmitRequestBook
{
    public Guid Id { get; set; }

    public Guid SubmitRequestId { get; set; }

    public string Title { get; set; } = null!;

    public string Authors { get; set; } = null!;

    public string Genres { get; set; } = null!;

    public short Year { get; set; }

    public int PageCount { get; set; }

    public CoverType Cover { get; set; }

    public BookCondition Condition { get; set; }

    public decimal EstimatedPoints { get; set; }

    public Guid? CatalogBookId { get; set; }

    public virtual Book? CatalogBook { get; set; }

    public virtual SubmitRequest SubmitRequest { get; set; } = null!;
}
