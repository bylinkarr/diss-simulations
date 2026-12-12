using Diss.Simulation;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DISS_SEM2_Neupauer.Furniture.Events
{
    public class NewOrderEvent : BaseOrderEvent
    {
        public NewOrderEvent(FurnitureCore core)
        {
            Core = core;
            Time = Core.ActualSimulatedTime + core.OrderArrivalRandom.GetValue();

        }
        public void Refresh()
        {
            Time = Core.ActualSimulatedTime + ((FurnitureCore)Core).OrderArrivalRandom.GetValue();

        }
        public override void Execute()
        {
            FurnitureCore fCore = (FurnitureCore)this.Core;
            Order = new Order(fCore.ActualSimulatedTime, fCore.GetTypeFurniture(), fCore.LastIdOrder);
            fCore.LastIdOrder++;
            if (fCore.OneRep)
            {
                fCore.OnTimeUpdate(fCore.ActualSimulatedTime);
                fCore.OnOrderChange?.Invoke(Order);
            }

            if (fCore.CarpeterAFront.Count > 0)
            {
                Order.Carpenter = fCore.CarpeterAFront.Dequeue();
                if (fCore.OneRep)
                {
                    fCore.OnFrontChange?.Invoke(fCore.CarpeterAFront.Count, "CarpeterA");
                }
                Order.Carpenter.AddTime(fCore.ActualSimulatedTime, true, fCore);
                MoveFromWHToTableEvent mfwh;
                if (Order.Carpenter.Place.Id == 0)
                    mfwh = new MoveFromWHToTableEvent(fCore, true);
                else
                    mfwh = new MoveFromWHToTableEvent(fCore, false);

                mfwh.Order = Order;
                fCore.AddEvent(mfwh);
            }
            else
            {
                fCore.OrderFront.Enqueue(Order);
                if (fCore.OneRep)
                {
                    fCore.OnFrontChange?.Invoke(fCore.OrderFront.Count, "OrderFront");
                }
            }
            Refresh();
            Core.AddEvent(this);

        }
    }
}
