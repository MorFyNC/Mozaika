using System;
using System.Collections.Generic;

namespace Mozaika.Model.Database;

public partial class MaterialProduct
{
    public int Id { get; set; }

    public int ProductId { get; set; }

    public int MaterialId { get; set; }

    public decimal Quantity { get; set; }

    public virtual Material Material { get; set; } = null!;

    public virtual Product Product { get; set; } = null!;

}
