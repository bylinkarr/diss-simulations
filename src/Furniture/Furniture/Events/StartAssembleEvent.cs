using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DISS_SEM2_Neupauer.Furniture.Events
{
    public class StartAssembleEvent : BaseOrderEvent
    {
        public StartAssembleEvent(FurnitureCore core, double time)
        {
            Core = core;
            Time = Core.ActualSimulatedTime + time;
        }
        public void Refresh(double time)
        {
            FurnitureCore fCore = (FurnitureCore)this.Core;
            Time = fCore.ActualSimulatedTime + time;
        }
        public override void Execute()
        {
            FurnitureCore fCore = (FurnitureCore)this.Core;
            Order.Set(Order.Place, StateOfProduction.Assemble);
            if (fCore.OneRep)
            {
                fCore.OnOrderChange?.Invoke(Order);
                fCore.OnPlaceChange?.Invoke(Order.Place);
            }
            EndAssembleEvent eae = new EndAssembleEvent(fCore);
            eae.Order = Order;
            fCore.AddEvent(eae);
        }
    }
}
