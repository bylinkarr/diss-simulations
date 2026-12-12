
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DISS_SEM2_Neupauer.Furniture.Events
{
    public class StartMaterialEvent : BaseOrderEvent
    {
        public StartMaterialEvent(FurnitureCore core)
        {
            Core = core;
            Time = Core.ActualSimulatedTime;
        }

        public void Refresh()
        {
            FurnitureCore fCore = (FurnitureCore)this.Core;
            Time = fCore.ActualSimulatedTime;
        }
        public override void Execute()
        {
            FurnitureCore fCore = (FurnitureCore)this.Core;
            fCore.MakingMaterial = true;
            EndMaterialEvent em;
            em = new EndMaterialEvent(fCore);
            Order.Set(Order.Place, StateOfProduction.Material);
            if (fCore.OneRep)
                fCore.OnOrderChange?.Invoke(Order);
            em.Order = Order;
            fCore.AddEvent(em);
        }
    }
}
