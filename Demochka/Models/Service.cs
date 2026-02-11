using System;
using System.Collections.Generic;

namespace Demochka.Models;

public partial class Service
{
    public string Id { get; set; } = null!;

    public string NameService { get; set; } = null!;

    public string CodeService { get; set; } = null!;

    public decimal PriceService { get; set; }

    public virtual ICollection<OrderService> OrderServices { get; set; } = new List<OrderService>();
}
