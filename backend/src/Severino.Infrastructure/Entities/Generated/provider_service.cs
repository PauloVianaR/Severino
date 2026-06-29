using System;
using System.Collections.Generic;

namespace Severino.Infrastructure.Entities.Generated;

public partial class provider_service
{
    public ulong id { get; set; }

    public ulong provider_id { get; set; }

    public ulong service_id { get; set; }

    public decimal? custom_price { get; set; }

    public decimal? custom_radius_km { get; set; }

    public bool? is_active { get; set; }

    public DateTime created_at { get; set; }

    public DateTime updated_at { get; set; }

    public virtual ICollection<order> orders { get; set; } = new List<order>();

    public virtual provider provider { get; set; } = null!;

    public virtual service service { get; set; } = null!;
}
