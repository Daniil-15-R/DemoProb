using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp1
{
    public partial class Products
    {
        public string Material =>
            string.Join(", ", Manufacture.Select(m => m.Material.Name_materials));
        public bool MaxPrice => Min_cost > 10000;
    }
}
