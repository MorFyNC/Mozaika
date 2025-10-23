using System;
using System.Collections.Generic;

namespace Mozaika.Model.Database;

public partial class ProductType
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public decimal Ratio { get; set; }

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
    public override string ToString()
    {
        return Name;
    }
}
