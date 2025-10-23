using System;
using System.Collections.Generic;

namespace Mozaika.Model.Database;

public partial class MaterialType
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public decimal LosePercentage { get; set; }

    public virtual ICollection<Material> Materials { get; set; } = new List<Material>();
}
