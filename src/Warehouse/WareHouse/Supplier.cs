using Diss.Randomization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DISS_SEM1_Neupauer.WareHouse
{
    public class Supplier
    {
        private List<SuppOrder> suppOrders;
        public Supplier(List<SuppOrder> psuppOrders)
        {
            suppOrders = psuppOrders;
        }

        public SuppOrder GetOrder(SuppOrder.TypeOrder order)
        {
            return suppOrders.Find(x => x.Order == order);
        }
    }
}
