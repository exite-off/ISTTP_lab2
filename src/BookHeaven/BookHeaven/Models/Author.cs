using System;
using System.Collections.Generic;

namespace BookHeaven.Models;

public partial class Author
{
    public Guid Id { get; set; }

    public string FullName { get; set; } = null!;

    public virtual ICollection<Book> Books { get; set; } = new List<Book>();
}
