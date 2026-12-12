using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DISS_SEM2_Neupauer.Furniture.Events
{
    public class StartCutEvent : BaseOrderEvent
    {
        public StartCutEvent(FurnitureCore core)
        {
            Core = core;
            Refresh();
        }

        public void Refresh()
        {
            FurnitureCore fCore = (FurnitureCore)this.Core;
            Time = fCore.ActualSimulatedTime + fCore.CarpenterMovementWHRandom.GetValue();
        }
        public override void Execute()
        {
            FurnitureCore fCore = (FurnitureCore)this.Core;
            Order.Set(Order.Place, StateOfProduction.Cut);
            if (fCore.OneRep)
            {
                fCore.OnOrderChange?.Invoke(Order);
                fCore.OnPlaceChange?.Invoke(Order.Place);
            }
            EndCutEvent ece = new EndCutEvent(fCore, Order);
            fCore.AddEvent(ece);

        }
    }

}
