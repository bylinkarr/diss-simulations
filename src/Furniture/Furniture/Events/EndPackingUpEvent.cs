using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace DISS_SEM2_Neupauer.Furniture.Events
{
    public class EndPackingUpEvent : BaseOrderEvent
    {
        public EndPackingUpEvent(FurnitureCore core, Order order)
        {
            Core = core;
            Refresh(order);
        }

        public void Refresh(Order order)
        {
            FurnitureCore fCore = (FurnitureCore)this.Core;
            Order = order;
            double time = 0.0;
            if (Order.Type == TypeFurniture.Table)
                time = fCore.PackingUpTableRandom.GetDouble();
            else if (Order.Type == TypeFurniture.Chair)
                time = fCore.PackingUpChairRandom.GetDouble();
            else
                time = fCore.PackingUpCupBoardRandom.GetDouble();
            Time = fCore.ActualSimulatedTime + time;
        }
        public override void Execute()
        {
            FurnitureCore fCore = (FurnitureCore)this.Core;
            Order.Carpenter.AddTime(fCore.ActualSimulatedTime, false, fCore);
            fCore.CarpeterBFront.Enqueue(Order.Carpenter);
            if (fCore.OneRep)
            {
                fCore.OnTimeUpdate(fCore.ActualSimulatedTime);
                fCore.OnFrontChange?.Invoke(fCore.CarpeterBFront.Count, "CarpeterB");
            }

            if (fCore.PandVDoneOrderFront.Count > 0)
            {
                Order o1 = fCore.PandVDoneOrderFront.Dequeue();
                o1.Carpenter = fCore.CarpeterBFront.Dequeue();
                o1.Carpenter.AddTime(fCore.ActualSimulatedTime, true, fCore);

                if (fCore.OneRep)
                {
                    fCore.OnFrontChange?.Invoke(fCore.PandVDoneOrderFront.Count, "PandVFront");
                    fCore.OnFrontChange?.Invoke(fCore.CarpeterBFront.Count, "CarpeterB");
                }
                SetPath(o1, fCore);

            }
            if (Order.Type == TypeFurniture.CupBoard)
            {
                if (fCore.CarpeterCFront.Count > 0)
                {
                    Order.Carpenter = fCore.CarpeterCFront.Dequeue();
                    Order.Carpenter.AddTime(fCore.ActualSimulatedTime, true, fCore);

                    if (fCore.OneRep)
                        fCore.OnFrontChange?.Invoke(fCore.CarpeterCFront.Count, "CarpeterC");
                    SetPath(Order, fCore);
                }
                else
                {
                    Order.State = StateOfProduction.PackingUp;
                    Order.Place.State = StateOfProduction.PackingUp;
                    fCore.PackingUpDoneOrderFront.Enqueue(Order);
                    if (fCore.OneRep)
                        fCore.OnFrontChange?.Invoke(fCore.PackingUpDoneOrderFront.Count, "PackingUpFront");
                }
            }
            else
            {
                fCore.StatisticOrder.Add(fCore.ActualSimulatedTime - Order.RegisterTime);
                fCore.PriorityPlaceQueue.Enqueue(Order.Place, Order.Place.Id);
                Order.State = StateOfProduction.Done;
                Order.Place.State = StateOfProduction.None;
                if (fCore.OneRep)
                {
                    fCore.OnFrontChange?.Invoke(fCore.PriorityPlaceQueue.Count, "FreePlaces");
                    fCore.OnOrderChange?.Invoke(Order);
                    fCore.OnPlaceChange?.Invoke(Order.Place);
                    fCore.OnStatisticOneUpdate?.Invoke(fCore.StatisticOrder.AVGISString(), fCore.StatisticCarpartersA.ActualInGroup(), fCore.StatisticCarpartersB.ActualInGroup(), fCore.StatisticCarpartersC.ActualInGroup());
                }
            }
        }
    }
}
