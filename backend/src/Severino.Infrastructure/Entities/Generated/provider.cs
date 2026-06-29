using System;
using System.Collections.Generic;

namespace Severino.Infrastructure.Entities.Generated;

public partial class provider
{
    public ulong id { get; set; }

    public ulong user_id { get; set; }

    public string? primary_document { get; set; }

    public string? description { get; set; }

    public decimal? latitude { get; set; }

    public decimal? longitude { get; set; }

    public decimal? radius_km { get; set; }

    public decimal default_service_radius_km { get; set; }

    public decimal average_rating { get; set; }

    public int total_reviews { get; set; }

    public string? pagbank_seller_id { get; set; }

    public string? pagbank_connect_status { get; set; }

    public bool? is_active { get; set; }

    public DateTime created_at { get; set; }

    public DateTime updated_at { get; set; }

    public virtual ICollection<address> addresses { get; set; } = new List<address>();

    public virtual ICollection<appointment> appointments { get; set; } = new List<appointment>();

    public virtual ICollection<order> orders { get; set; } = new List<order>();

    public virtual ICollection<payment_split> payment_splits { get; set; } = new List<payment_split>();

    public virtual ICollection<payment> payments { get; set; } = new List<payment>();

    public virtual ICollection<provider_service> provider_services { get; set; } = new List<provider_service>();

    public virtual ICollection<review> reviews { get; set; } = new List<review>();

    public virtual user user { get; set; } = null!;
}
