using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BarberShop_namespace
{
    public class Visitor
    {
        public int Id { get; }
        public Visitor(int id)
        {
            Id = id;
        }

        public void Enter(IBarberShop shop)
        {
            shop.VisitorArrives(this);
        }
    }
}
