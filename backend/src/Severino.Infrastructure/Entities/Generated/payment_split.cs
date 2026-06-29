using System;
using System.Collections.Generic;

namespace Severino.Infrastructure.Entities.Generated;

public partial class payment_split
{
    public ulong id { get; set; }

    public ulong payment_id { get; set; }

    public string receiver_type { get; set; } = null!;

    public ulong? user_id { get; set; }

    public ulong? provider_id { get; set; }

    public decimal applied_amount { get; set; }

    public decimal? applied_percent { get; set; }

    public string? gateway_split_id { get; set; }

    public string status { get; set; } = null!;

    public DateTime? released_at { get; set; }

    public DateTime created_at { get; set; }

    public DateTime updated_at { get; set; }

    public virtual payment payment { get; set; } = null!;

    public virtual provider? provider { get; set; }

    public virtual user? user { get; set; }
}
