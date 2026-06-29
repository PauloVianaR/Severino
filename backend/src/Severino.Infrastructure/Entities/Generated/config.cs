using System;
using System.Collections.Generic;

namespace Severino.Infrastructure.Entities.Generated;

public partial class config
{
    public int id { get; set; }

    public string key { get; set; } = null!;

    public string value { get; set; } = null!;

    public string type { get; set; } = null!;

    public string? description { get; set; }

    public bool? is_editable { get; set; }

    public ulong? updated_by_admin_id { get; set; }

    public DateTime updated_at { get; set; }

    public DateTime created_at { get; set; }

    public virtual user? updated_by_admin { get; set; }
}
