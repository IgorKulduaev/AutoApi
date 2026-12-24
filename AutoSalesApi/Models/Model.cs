using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AutoSalesApi.Models;

public partial class Model
{
    public int ModelId { get; set; }

    [Required]
    public string ModelCode { get; set; } = string.Empty;

    [Required]
    public string ModelName { get; set; } = string.Empty;

    public string Color { get; set; } = string.Empty;

    public string Upholstery { get; set; } = string.Empty;

    public string MotorPower { get; set; } = string.Empty;

    public int DoorCount { get; set; }

    public string Transmission { get; set; } = string.Empty;

    public virtual ICollection<Offer> Offers { get; set; } = new List<Offer>();

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();

    public virtual PriceList? PriceList { get; set; }
}
