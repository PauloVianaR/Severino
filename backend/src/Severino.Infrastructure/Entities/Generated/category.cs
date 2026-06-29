using System;
using System.Collections.Generic;

namespace Severino.Infrastructure.Entities.Generated;

public partial class category
{
    public ulong id { get; set; }

    public string name { get; set; } = null!;

    public string slug { get; set; } = null!;

    public string? description { get; set; }

    public string? icon { get; set; }

    public bool? is_active { get; set; }

    public int sort_order { get; set; }

    public DateTime created_at { get; set; }

    public DateTime updated_at { get; set; }

    public virtual ICollection<order> orders { get; set; } = new List<order>();

    public virtual ICollection<service> services { get; set; } = new List<service>();
}
