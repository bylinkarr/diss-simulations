using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Intrinsics.X86;
using System.Text;
using System.Threading.Tasks;
using static System.Formats.Asn1.AsnWriter;

namespace DISS_SEM2_Neupauer.Furniture.Events
{
    public class EndPandVEvent : BaseOrderEvent
    {
        public EndPandVEvent(FurnitureCore core, Order order)
        {
            Core = core;
            Refresh(order);
        }
        public void Refresh(Order order)
        {
            FurnitureCore fCore = (FurnitureCore)this.Core;
            double time = 0.0;
            Order = order;
            if (Order.Type == TypeFurniture.Table)
                time = fCore.PandVTableRandom.GetDouble();
            else if (Order.Type == TypeFurniture.Chair)
                time = fCore.PandVChairRandom.GetDouble();
            else
                time = fCore.PandVCupBoardRandom.GetDouble();
            Time = fCore.ActualSimulatedTime + time;
        }
        public override void Execute()
        {
            FurnitureCore fCore = (FurnitureCore)this.Core;
            Order.Carpenter.AddTime(fCore.ActualSimulatedTime, false, fCore);
            fCore.CarpeterCFront.Enqueue(Order.Carpenter);

            if (fCore.OneRep)
            {
                fCore.OnTimeUpdate(fCore.ActualSimulatedTime);
                fCore.OnFrontChange?.Invoke(fCore.CarpeterCFront.Count, "CarpeterC");
            }
            if (fCore.PackingUpDoneOrderFront.Count > 0)
            {
                Order order1 = fCore.PackingUpDoneOrderFront.Dequeue();
                order1.Carpenter = fCore.CarpeterCFront.Dequeue();
                order1.Carpenter.AddTime(fCore.ActualSimulatedTime, true, fCore);

                if (fCore.OneRep)
                {
                    fCore.OnFrontChange?.Invoke(fCore.PackingUpDoneOrderFront.Count, "PackingUpFront");
                    fCore.OnFrontChange?.Invoke(fCore.CarpeterCFront.Count, "CarpeterC");
                }
                SetPath(order1, fCore);

            }
            if (fCore.CutDoneOrderFront.Count > 0 && fCore.CarpeterCFront.Count > 0)
            {
                Order o1 = fCore.CutDoneOrderFront.Dequeue();
                o1.Carpenter = fCore.CarpeterCFront.Dequeue();
                o1.Carpenter.AddTime(fCore.ActualSimulatedTime, true, fCore);

                if (fCore.OneRep)
                {
                    fCore.OnFrontChange?.Invoke(fCore.CutDoneOrderFront.Count, "CutFront");
                    fCore.OnFrontChange?.Invoke(fCore.CarpeterCFront.Count, "CarpeterC");
                }
                SetPath(o1, fCore);
            }

            if (fCore.CarpeterBFront.Count > 0)
            {
                Order.Carpenter = fCore.CarpeterBFront.Dequeue();
                Order.Carpenter.AddTime(fCore.ActualSimulatedTime, true, fCore);

                if (fCore.OneRep)
                    fCore.OnFrontChange?.Invoke(fCore.CarpeterBFront.Count, "CarpeterB");
                SetPath(Order, fCore);

            }
            else
            {
                // Order.State = StateOfProduction.Waiting;
                // Order.Place.State = StateOfProduction.Waiting;
                fCore.PandVDoneOrderFront.Enqueue(Order);
                if (fCore.OneRep)
                    fCore.OnFrontChange?.Invoke(fCore.PandVDoneOrderFront.Count, "PandVFront");
            }
        }
    }
}
