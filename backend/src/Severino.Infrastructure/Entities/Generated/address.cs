using System;
using System.Collections.Generic;

namespace Severino.Infrastructure.Entities.Generated;

public partial class address
{
    public ulong id { get; set; }

    public ulong? user_id { get; set; }

    public ulong? client_id { get; set; }

    public ulong? provider_id { get; set; }

    public string address_type { get; set; } = null!;

    public string? nickname { get; set; }

    public string street { get; set; } = null!;

    public string? number { get; set; }

    public string? complement { get; set; }

    public string? district { get; set; }

    public string city { get; set; } = null!;

    public string state { get; set; } = null!;

    public string zip_code { get; set; } = null!;

    public string? reference { get; set; }

    public decimal? latitude { get; set; }

    public decimal? longitude { get; set; }

    public bool is_primary { get; set; }

    public DateTime created_at { get; set; }

    public DateTime updated_at { get; set; }

    public virtual ICollection<appointment> appointments { get; set; } = new List<appointment>();

    public virtual client? client { get; set; }

    public virtual ICollection<order> orders { get; set; } = new List<order>();

    public virtual provider? provider { get; set; }

    public virtual user? user { get; set; }
}
