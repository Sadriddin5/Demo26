using System;
using System.Collections.Generic;

namespace Demochka.Models;

public partial class Order
{
    public int Id { get; set; }

    public DateOnly DateCreate { get; set; }

    public string TimeOrder { get; set; } = null!;

    public string CodeClient { get; set; } = null!;

    public string Status { get; set; } = null!;

    public DateOnly? DateClose { get; set; }

    public string TimeRental { get; set; } = null!;

    public virtual Client CodeClientNavigation { get; set; } = null!;

    public virtual ICollection<OrderService> OrderServices { get; set; } = new List<OrderService>();
}
