using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Formats.Asn1.AsnWriter;

namespace DISS_SEM2_Neupauer.Furniture.Events
{
    public class EndPickingUp : BaseOrderEvent
    {
        public EndPickingUp(FurnitureCore core)
        {
            Core = core;
            Time = Core.ActualSimulatedTime + 10;

        }

        public override void Execute()
        {
            FurnitureCore fCore = (FurnitureCore)this.Core;
            if (fCore.PickedOrders.Count == 0)
            {
                fCore.PickingUpOrder = false;
            }
            else
            {
                StartPickingUp me = new StartPickingUp(fCore);
                me.Order = fCore.PickedOrders.Dequeue();
                if (fCore.OneRep)
                    fCore.OnFrontChange?.Invoke(fCore.PickedOrders.Count, "PickingUpFront");
                fCore.AddEvent(me);
            }
            MoveFromWHToTableEvent mfwh = new MoveFromWHToTableEvent(fCore, true);
            mfwh.Order = Order;
            fCore.AddEvent(mfwh);
        }
    }
}
