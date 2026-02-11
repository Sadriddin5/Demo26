using System;
using System.Collections.Generic;

namespace Demochka.Models;

public partial class History
{
    public int Id { get; set; }

    public string Login { get; set; } = null!;

    public string Password { get; set; } = null!;

    public int Count { get; set; }
}
