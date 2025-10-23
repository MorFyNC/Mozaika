using System;
using System.Collections.Generic;

namespace Mozaika.Model.Database;

public partial class Product
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public int ProductTypeId { get; set; }

    public decimal Width { get; set; }

    public virtual ICollection<MaterialProduct> MaterialProducts { get; set; } = new List<MaterialProduct>();

    public virtual ProductType ProductType { get; set; } = null!;
}
