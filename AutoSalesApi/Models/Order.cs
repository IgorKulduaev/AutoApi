using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AutoSalesApi.Models;

public partial class Order
{
    public int OrderId { get; set; }

    [Required]
    public string OrderNumber { get; set; } = string.Empty;

    public int ClientId { get; set; }

    public int ModelId { get; set; }

    public DateTime OrderDate { get; set; }

    public decimal TotalCost { get; set; }

    public virtual Client Client { get; set; } = null!;

    public virtual Model Model { get; set; } = null!;
}
