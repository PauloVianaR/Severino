using System;
using System.Collections.Generic;

namespace Severino.Infrastructure.Entities.Generated;

public partial class user
{
    public ulong id { get; set; }

    public string full_name { get; set; } = null!;

    public string email { get; set; } = null!;

    public string? phone { get; set; }

    public string password_hash { get; set; } = null!;

    public string role { get; set; } = null!;

    public string status { get; set; } = null!;

    public DateTime? last_login_at { get; set; }

    public DateTime created_at { get; set; }

    public DateTime updated_at { get; set; }

    public virtual ICollection<address> addresses { get; set; } = new List<address>();

    public virtual ICollection<admin_log> admin_logs { get; set; } = new List<admin_log>();

    public virtual client? client { get; set; }

    public virtual ICollection<config> configs { get; set; } = new List<config>();

    public virtual ICollection<dispute> disputeopened_by_users { get; set; } = new List<dispute>();

    public virtual ICollection<dispute> disputeresolved_by_admins { get; set; } = new List<dispute>();

    public virtual ICollection<notification> notifications { get; set; } = new List<notification>();

    public virtual ICollection<payment_split> payment_splits { get; set; } = new List<payment_split>();

    public virtual provider? provider { get; set; }

    public virtual ICollection<refresh_token> refresh_tokens { get; set; } = new List<refresh_token>();
}
