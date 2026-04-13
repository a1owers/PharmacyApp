using System;
using System.Collections.Generic;

namespace PharmacyApp.Models;

public partial class Stock
{
    public int StockId { get; set; }

    public int PharmacyId { get; set; }

    public int MedicineId { get; set; }

    public int? PackageCount { get; set; }

    public decimal Price { get; set; }

    public virtual Medicine Medicine { get; set; } = null!;

    public virtual Pharmacy Pharmacy { get; set; } = null!;
}
