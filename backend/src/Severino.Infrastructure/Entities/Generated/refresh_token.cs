using System;
using System.Collections.Generic;

namespace Severino.Infrastructure.Entities.Generated;

public partial class refresh_token
{
    public long id { get; set; }

    public ulong user_id { get; set; }

    public string token_hash { get; set; } = null!;

    public DateTime created_at { get; set; }

    public DateTime expires_at { get; set; }

    public DateTime? revoked_at { get; set; }

    public long? replaced_by_id { get; set; }

    public string? origin_ip { get; set; }

    public string? user_agent { get; set; }

    public virtual ICollection<refresh_token> Inversereplaced_by { get; set; } = new List<refresh_token>();

    public virtual refresh_token? replaced_by { get; set; }

    public virtual user user { get; set; } = null!;
}
