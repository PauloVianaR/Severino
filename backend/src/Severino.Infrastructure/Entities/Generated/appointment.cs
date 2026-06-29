using System;
using System.Collections.Generic;

namespace Severino.Infrastructure.Entities.Generated;

public partial class appointment
{
    public ulong id { get; set; }

    public ulong order_id { get; set; }

    public ulong client_id { get; set; }

    public ulong provider_id { get; set; }

    public ulong address_id { get; set; }

    public DateTime start_at { get; set; }

    public DateTime? end_at { get; set; }

    public decimal final_amount { get; set; }

    public string status { get; set; } = null!;

    public DateTime? started_at { get; set; }

    public DateTime? awaiting_confirmation_at { get; set; }

    public DateTime? client_confirmed_at { get; set; }

    public DateTime? completed_at { get; set; }

    public DateTime? disputed_at { get; set; }

    public DateTime? cancelled_at { get; set; }

    public DateTime created_at { get; set; }

    public DateTime updated_at { get; set; }

    public virtual address address { get; set; } = null!;

    public virtual client client { get; set; } = null!;

    public virtual ICollection<dispute> disputes { get; set; } = new List<dispute>();

    public virtual order order { get; set; } = null!;

    public virtual ICollection<payment> payments { get; set; } = new List<payment>();

    public virtual provider provider { get; set; } = null!;

    public virtual ICollection<review> reviews { get; set; } = new List<review>();
}
