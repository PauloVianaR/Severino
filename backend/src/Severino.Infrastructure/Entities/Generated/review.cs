using System;
using System.Collections.Generic;

namespace Severino.Infrastructure.Entities.Generated;

public partial class review
{
    public ulong id { get; set; }

    public ulong appointment_id { get; set; }

    public ulong order_id { get; set; }

    public ulong client_id { get; set; }

    public ulong provider_id { get; set; }

    public byte rating { get; set; }

    public string? comment { get; set; }

    public DateTime created_at { get; set; }

    public DateTime updated_at { get; set; }

    public virtual appointment appointment { get; set; } = null!;

    public virtual client client { get; set; } = null!;

    public virtual order order { get; set; } = null!;

    public virtual provider provider { get; set; } = null!;
}
