using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo2027
{
    public class ClassSales
    {
        public int IdProd { get; set; }
        public double Sizes { get; set; }
        public int Quant { get; set; }
        public ClassSales(int idprod, double sizes, int quant)
        {
            this.IdProd = idprod;
            this.Sizes = sizes;
            this.Quant = quant;
        }
    }
}
