using Mozaika.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mozaika.Model.Database
{
    public partial class Product
    {
        public decimal Sum { get => DbService.GetSum(Id); }
    }
}
