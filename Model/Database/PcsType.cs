using System;
using System.Collections.Generic;

namespace Mozaika.Model.Database;

public partial class PcsType
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<Material> Materials { get; set; } = new List<Material>();
}
