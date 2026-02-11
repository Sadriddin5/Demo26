using System;
using System.Collections.Generic;

namespace Demochka.Models;

public partial class Employee
{
    public string Code { get; set; } = null!;

    public string Job { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public string FirstName { get; set; } = null!;

    public string Patrynomics { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string Password { get; set; } = null!;

    public string? LastEnter { get; set; }

    public string TypeEnter { get; set; } = null!;

    public string? Photo { get; set; }
}
