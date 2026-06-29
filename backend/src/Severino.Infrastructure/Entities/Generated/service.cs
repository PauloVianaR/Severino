using System;
using System.Collections.Generic;

namespace Severino.Infrastructure.Entities.Generated;

public partial class service
{
    public ulong id { get; set; }

    public ulong category_id { get; set; }

    public string name { get; set; } = null!;

    public string? description { get; set; }

    public decimal? base_price { get; set; }

    public bool? is_active { get; set; }

    public DateTime created_at { get; set; }

    public DateTime updated_at { get; set; }

    public virtual category category { get; set; } = null!;

    public virtual ICollection<provider_service> provider_services { get; set; } = new List<provider_service>();
}
