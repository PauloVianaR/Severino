using System;
using System.Collections.Generic;

namespace Severino.Infrastructure.Entities.Generated;

public partial class payment
{
    public ulong id { get; set; }

    public ulong order_id { get; set; }

    public ulong? appointment_id { get; set; }

    public ulong client_id { get; set; }

    public ulong provider_id { get; set; }

    public decimal? applied_fee_percent { get; set; }

    public decimal? applied_fixed_fee_amount { get; set; }

    public string gateway { get; set; } = null!;

    public string? gateway_order_id { get; set; }

    public string? gateway_charge_id { get; set; }

    public string? gateway_release_id { get; set; }

    public string? checkout_url { get; set; }

    public string idempotency_key { get; set; } = null!;

    public decimal gross_amount { get; set; }

    public decimal app_fee_amount { get; set; }

    public decimal provider_net_amount { get; set; }

    public string currency { get; set; } = null!;

    public string? payment_method { get; set; }

    public string status { get; set; } = null!;

    public DateTime? paid_at { get; set; }

    public DateTime? held_at { get; set; }

    public DateTime? released_at { get; set; }

    public DateTime? failed_at { get; set; }

    public DateTime? refunded_at { get; set; }

    public string? creation_payload_json { get; set; }

    public string? webhook_payload_json { get; set; }

    public DateTime created_at { get; set; }

    public DateTime updated_at { get; set; }

    public virtual appointment? appointment { get; set; }

    public virtual client client { get; set; } = null!;

    public virtual order order { get; set; } = null!;

    public virtual ICollection<payment_split> payment_splits { get; set; } = new List<payment_split>();

    public virtual provider provider { get; set; } = null!;
}
