using System;
using System.Collections.Generic;

namespace Severino.Infrastructure.Entities.Generated;

public partial class dispute
{
    public ulong id { get; set; }

    public ulong appointment_id { get; set; }

    public ulong opened_by_user_id { get; set; }

    public string reason { get; set; } = null!;

    public string? description { get; set; }

    public string status { get; set; } = null!;

    public string? evidence_json { get; set; }

    public ulong? resolved_by_admin_id { get; set; }

    public string? resolution_notes { get; set; }

    public decimal? resolution_amount { get; set; }

    public DateTime created_at { get; set; }

    public DateTime? resolved_at { get; set; }

    public virtual appointment appointment { get; set; } = null!;

    public virtual user opened_by_user { get; set; } = null!;

    public virtual user? resolved_by_admin { get; set; }
}
