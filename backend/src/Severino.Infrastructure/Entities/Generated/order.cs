using System;
using System.Collections.Generic;

namespace Severino.Infrastructure.Entities.Generated;

public partial class order
{
    public ulong id { get; set; }

    public ulong client_id { get; set; }

    public ulong provider_id { get; set; }

    public ulong category_id { get; set; }

    public ulong provider_service_id { get; set; }

    public ulong service_address_id { get; set; }

    public string title { get; set; } = null!;

    public string? description { get; set; }

    public decimal base_amount { get; set; }

    public decimal? final_amount { get; set; }

    public DateTime desired_at { get; set; }

    public string status { get; set; } = null!;

    public string? notes { get; set; }

    public DateTime created_at { get; set; }

    public DateTime updated_at { get; set; }

    public virtual appointment? appointment { get; set; }

    public virtual category category { get; set; } = null!;

    public virtual client client { get; set; } = null!;

    public virtual ICollection<payment> payments { get; set; } = new List<payment>();

    public virtual provider provider { get; set; } = null!;

    public virtual provider_service provider_service { get; set; } = null!;

    public virtual ICollection<review> reviews { get; set; } = new List<review>();

    public virtual address service_address { get; set; } = null!;
}
