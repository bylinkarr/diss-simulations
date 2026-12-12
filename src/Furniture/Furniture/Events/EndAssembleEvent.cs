using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Formats.Asn1.AsnWriter;

namespace DISS_SEM2_Neupauer.Furniture.Events
{
    public class EndAssembleEvent : BaseOrderEvent
    {
        public EndAssembleEvent(FurnitureCore core)
        {
            Core = core;
            Refresh();
        }

        public void Refresh()
        {
            FurnitureCore fCore = (FurnitureCore)this.Core;
            Time = fCore.ActualSimulatedTime + fCore.AssembleCupBoardRandom.GetDouble();
        }
        public override void Execute()
        {
            FurnitureCore fCore = (FurnitureCore)this.Core;
            fCore.StatisticOrder.Add(fCore.ActualSimulatedTime - Order.RegisterTime);
            fCore.PriorityPlaceQueue.Enqueue(Order.Place, Order.Place.Id);
            Order.State = StateOfProduction.Done;
            Order.Place.State = StateOfProduction.None;
            Order.Carpenter.AddTime(fCore.ActualSimulatedTime, false, fCore);
            fCore.CarpeterCFront.Enqueue(Order.Carpenter);
            if (fCore.OneRep)
            {
                fCore.OnTimeUpdate(fCore.ActualSimulatedTime);
                fCore.OnFrontChange?.Invoke(fCore.PriorityPlaceQueue.Count, "FreePlaces");
                fCore.OnOrderChange?.Invoke(Order);
                fCore.OnPlaceChange?.Invoke(Order.Place);
                fCore.OnStatisticOneUpdate?.Invoke(fCore.StatisticOrder.AVGISString(), fCore.StatisticCarpartersA.ActualInGroup(), fCore.StatisticCarpartersB.ActualInGroup(), fCore.StatisticCarpartersC.ActualInGroup());
                fCore.OnFrontChange?.Invoke(fCore.CarpeterCFront.Count, "CarpeterC");
            }

            while (fCore.PackingUpDoneOrderFront.Count > 0)
            {
                if (fCore.CarpeterCFront.Count > 0)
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
                else
                {
                    break;
                }
            }
            if (fCore.CutDoneOrderFront.Count > 0 && fCore.CarpeterCFront.Count > 0)
            {
                Order order2 = fCore.CutDoneOrderFront.Dequeue();
                order2.Carpenter = fCore.CarpeterCFront.Dequeue();
                order2.Carpenter.AddTime(fCore.ActualSimulatedTime, true, fCore);

                if (fCore.OneRep)
                {
                    fCore.OnFrontChange?.Invoke(fCore.CutDoneOrderFront.Count, "CutFront");
                    fCore.OnFrontChange?.Invoke(fCore.CarpeterCFront.Count, "CarpeterC");
                }

                SetPath(order2, fCore);
            }
        }
    }
}
