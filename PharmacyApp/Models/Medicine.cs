using System;
using System.Collections.Generic;

namespace PharmacyApp.Models;

public partial class Medicine
{
    public int MedicineId { get; set; }

    public string Code { get; set; } = null!;

    public string Title { get; set; } = null!;

    public string? Dosage { get; set; }

    public string? MedGroup { get; set; }

    public virtual ICollection<Stock> Stocks { get; set; } = new List<Stock>();
}
