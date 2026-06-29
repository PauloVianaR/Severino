using System;
using System.Collections.Generic;

namespace Severino.Infrastructure.Entities.Generated;

public partial class notification
{
    public ulong id { get; set; }

    public ulong user_id { get; set; }

    public string type { get; set; } = null!;

    public string title { get; set; } = null!;

    public string message { get; set; } = null!;

    public string? reference_type { get; set; }

    public ulong? reference_id { get; set; }

    public string? payload_json { get; set; }

    public string status { get; set; } = null!;

    public DateTime? read_at { get; set; }

    public DateTime? sent_at { get; set; }

    public DateTime created_at { get; set; }

    public DateTime updated_at { get; set; }

    public virtual user user { get; set; } = null!;
}
