using System;
using System.Collections.Generic;

namespace Severino.Infrastructure.Entities.Generated;

public partial class admin_log
{
    public ulong id { get; set; }

    public ulong admin_user_id { get; set; }

    public string action { get; set; } = null!;

    public string entity_type { get; set; } = null!;

    public ulong? entity_id { get; set; }

    public string? payload_before_json { get; set; }

    public string? payload_after_json { get; set; }

    public string? origin_ip { get; set; }

    public string? user_agent { get; set; }

    public DateTime created_at { get; set; }

    public virtual user admin_user { get; set; } = null!;
}
