using System;
using System.Collections.Generic;

namespace Severino.Infrastructure.Entities.Generated;

public partial class client
{
    public ulong id { get; set; }

    public ulong user_id { get; set; }

    public string? tax_id { get; set; }

    public DateOnly? birth_date { get; set; }

    public decimal? latitude { get; set; }

    public decimal? longitude { get; set; }

    public decimal? radius_km { get; set; }

    public DateTime created_at { get; set; }

    public DateTime updated_at { get; set; }

    public virtual ICollection<address> addresses { get; set; } = new List<address>();

    public virtual ICollection<appointment> appointments { get; set; } = new List<appointment>();

    public virtual ICollection<order> orders { get; set; } = new List<order>();

    public virtual ICollection<payment> payments { get; set; } = new List<payment>();

    public virtual ICollection<review> reviews { get; set; } = new List<review>();

    public virtual user user { get; set; } = null!;
}
