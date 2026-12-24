using System;
using System.Collections.Generic;

namespace AutoSalesApi.Models;

public partial class Offer
{
    public int OfferId { get; set; }

    public int ProducerId { get; set; }

    public int ModelId { get; set; }

    public virtual Model Model { get; set; } = null!;

    public virtual Producer Producer { get; set; } = null!;
}
