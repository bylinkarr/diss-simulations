using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DISS_SEM2_Neupauer.Furniture.Events
{
    public class StartPickingUp : BaseOrderEvent
    {
        public StartPickingUp(FurnitureCore core)
        {
            Core = core;
            Time = Core.ActualSimulatedTime;
        }

        public override void Execute()
        {
            FurnitureCore fCore = (FurnitureCore)this.Core;
            EndPickingUp ep = new EndPickingUp(fCore);
            fCore.PickingUpOrder = true;
            Order.Place = fCore.WH;
            Order.Set(Order.Place, StateOfProduction.PickingUp);
            if (fCore.OneRep)
                fCore.OnOrderChange?.Invoke(Order);
            ep.Order = Order;
            fCore.AddEvent(ep);
        }
    }
}
