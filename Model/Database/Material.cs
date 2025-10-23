using System;
using System.Collections.Generic;

namespace Mozaika.Model.Database;

public partial class Material
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public int MaterialTypeId { get; set; }

    public decimal CostPerUnit { get; set; }

    public decimal StockQuantity { get; set; }

    public decimal MinQuantity { get; set; }

    public int QuantityInPack { get; set; }

    public int PcsTypeId { get; set; }

    public virtual ICollection<MaterialProduct> MaterialProducts { get; set; } = new List<MaterialProduct>();

    public virtual ICollection<MaterialSupplier> MaterialSuppliers { get; set; } = new List<MaterialSupplier>();

    public virtual MaterialType MaterialType { get; set; } = null!;

    public virtual PcsType PcsType { get; set; } = null!;

    public override string ToString()
    {
        return Name;
    }
}
