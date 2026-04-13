using System;
using System.Collections.Generic;

namespace PharmacyApp.Models;

public partial class Pharmacy
{
    public int PharmacyId { get; set; }

    public string Number { get; set; } = null!;

    public string Title { get; set; } = null!;

    public string? Phone { get; set; }

    public string? Address { get; set; }

    public string? ManagerLastName { get; set; }

    public virtual ICollection<Stock> Stocks { get; set; } = new List<Stock>();
}
