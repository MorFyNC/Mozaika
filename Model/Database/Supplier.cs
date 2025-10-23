using System;
using System.Collections.Generic;

namespace Mozaika.Model.Database;

public partial class Supplier
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public int SupplierTypeId { get; set; }

    public string Inn { get; set; } = null!;

    public int Rating { get; set; }

    public DateOnly StartedAt { get; set; }

    public virtual ICollection<MaterialSupplier> MaterialSuppliers { get; set; } = new List<MaterialSupplier>();

    public virtual SupplierType SupplierType { get; set; } = null!;
}
