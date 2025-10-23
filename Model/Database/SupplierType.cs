using System;
using System.Collections.Generic;

namespace Mozaika.Model.Database;

public partial class SupplierType
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<Supplier> Suppliers { get; set; } = new List<Supplier>();
}
