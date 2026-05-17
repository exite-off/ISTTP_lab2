using System;
using System.Collections.Generic;

namespace BookHeaven.Models;

public partial class User
{
    public Guid Id { get; set; }

    public string Name { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;

    public UserRole Role { get; set; }

    public decimal PointsBalance { get; set; }

    public virtual ICollection<AcquireRequest> AcquireRequests { get; set; } = new List<AcquireRequest>();

    public virtual ICollection<ExchangeLog> ExchangeLogAdmins { get; set; } = new List<ExchangeLog>();

    public virtual ICollection<ExchangeLog> ExchangeLogUsers { get; set; } = new List<ExchangeLog>();

    public virtual ICollection<SubmitRequest> SubmitRequests { get; set; } = new List<SubmitRequest>();
}
