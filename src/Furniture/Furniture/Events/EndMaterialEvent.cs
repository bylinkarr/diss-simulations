using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ExceptionServices;
using System.Text;
using System.Threading.Tasks;

namespace DISS_SEM2_Neupauer.Furniture.Events
{
    public class EndMaterialEvent : BaseOrderEvent
    {
        public EndMaterialEvent(FurnitureCore core)
        {
            Core = core;
            Time = Core.ActualSimulatedTime + core.OrderMaterialReadyRandom.GetValue();

        }

        public void Refresh(Order order)
        {
            Order = order;
            FurnitureCore fCore = (FurnitureCore)this.Core;
            Time = fCore.ActualSimulatedTime + fCore.OrderMaterialReadyRandom.GetValue();
        }
        public override void Execute()
        {
            FurnitureCore fCore = (FurnitureCore)this.Core;
            if (fCore.OneRep)
                fCore.OnTimeUpdate(fCore.ActualSimulatedTime);

            if (fCore.MaterialOrders.Count == 0)
            {
                fCore.MakingMaterial = false;
            }
            else
            {
                StartMaterialEvent me = new StartMaterialEvent(fCore);
                me.Order = fCore.MaterialOrders.Dequeue();
                if (fCore.OneRep)
                    fCore.OnFrontChange?.Invoke(fCore.PickedOrders.Count, "MaterialFront");
                fCore.AddEvent(me);
            }
            MoveFromWHToTableEvent mfwh = new MoveFromWHToTableEvent(fCore, true);
            mfwh.Order = Order;
            fCore.AddEvent(mfwh);

        }
    }
}
