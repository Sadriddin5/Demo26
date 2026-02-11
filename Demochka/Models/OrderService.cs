using System;
using System.Collections.Generic;

namespace Demochka.Models;

public partial class OrderService
{
    public int Id { get; set; }

    public int IdOrder { get; set; }

    public string IdService { get; set; } = null!;

    public virtual Order IdOrderNavigation { get; set; } = null!;

    public virtual Service IdServiceNavigation { get; set; } = null!;
}
