using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DISS_SEM2_Neupauer.Furniture.Events
{
    public class StartPandVEvent : BaseOrderEvent
    {
        public StartPandVEvent(FurnitureCore core, double time)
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
            Order.Set(Order.Place, StateOfProduction.Pandv);
            if (fCore.OneRep)
            {
                fCore.OnOrderChange?.Invoke(Order);
                fCore.OnPlaceChange?.Invoke(Order.Place);
            }
            EndPandVEvent epave;
            epave = new EndPandVEvent(fCore, Order);
            fCore.AddEvent(epave);
        }
    }
}
