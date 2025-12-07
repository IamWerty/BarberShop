using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BarberShop_namespace
{
    public interface IBarberShop
    {
        void BarberWork();
        void VisitorArrives(Visitor visitor);
    }
}
