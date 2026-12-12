using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace DISS_SEM2_Neupauer.Furniture.Events
{
    public class EndCutEvent : BaseOrderEvent
    {
        public EndCutEvent(FurnitureCore core, Order order)
        {
            Core = core;
            Refresh(order);
        }
        public void Refresh(Order order)
        {
            FurnitureCore fCore = (FurnitureCore)this.Core;
            Order = order;
            switch (Order.Type)
            {
                case TypeFurniture.Table:
                    Time = fCore.ActualSimulatedTime + fCore.CuttingTableRandom.GetRandomBase().GetDouble();
                    break;
                case TypeFurniture.Chair:
                    Time = fCore.ActualSimulatedTime + fCore.CuttingChairRandom.GetDouble();
                    break;
                case TypeFurniture.CupBoard:
                    Time = fCore.ActualSimulatedTime + fCore.CuttingCupBoardRandom.GetDouble();
                    break;
                default:
                    Time = fCore.ActualSimulatedTime;
                    break;
            }
        }
        public override void Execute()
        {
            FurnitureCore fCore = (FurnitureCore)this.Core;
            Order.Carpenter.AddTime(fCore.ActualSimulatedTime, false, fCore);
            fCore.CarpeterAFront.Enqueue(Order.Carpenter);
            if (fCore.OneRep)
            {
                fCore.OnTimeUpdate(fCore.ActualSimulatedTime);
                fCore.OnFrontChange?.Invoke(fCore.CarpeterAFront.Count, "CarpeterA");
            }
            if (fCore.OrderFront.Count > 0)
            {
                Order o = fCore.OrderFront.Dequeue();
                if (fCore.OneRep)
                    fCore.OnFrontChange?.Invoke(fCore.OrderFront.Count, "OrderFront");
                o.Carpenter = fCore.CarpeterAFront.Dequeue();
                o.Carpenter.AddTime(fCore.ActualSimulatedTime, true, fCore);

                if (fCore.OneRep)
                    fCore.OnFrontChange?.Invoke(fCore.CarpeterAFront.Count, "CarpeterA");

                MoveFromWHToTableEvent mfwh;
                if (o.Carpenter.Place.Id == 0)
                    mfwh = new MoveFromWHToTableEvent(fCore, true);
                else
                    mfwh = new MoveFromWHToTableEvent(fCore, false);

                mfwh.Order = o;
                fCore.AddEvent(mfwh);

            }
            while (fCore.PackingUpDoneOrderFront.Count > 0)
            {
                if (fCore.CarpeterCFront.Count > 0)
                {
                    Order order1 = fCore.PackingUpDoneOrderFront.Dequeue();
                    if (fCore.OneRep)
                        fCore.OnFrontChange?.Invoke(fCore.PackingUpDoneOrderFront.Count, "PackingUpFront");

                    order1.Carpenter = fCore.CarpeterCFront.Dequeue();
                    order1.Carpenter.AddTime(fCore.ActualSimulatedTime, true, fCore);

                    if (fCore.OneRep)
                        fCore.OnFrontChange?.Invoke(fCore.CarpeterCFront.Count, "CarpeterC");

                    SetPath(order1, fCore);
                }
                else
                {
                    break;
                }
            }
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
                // Order.State = StateOfProduction.Waiting;
                // Order.Place.State = StateOfProduction.Waiting;
                fCore.CutDoneOrderFront.Enqueue(Order);
                if (fCore.OneRep)
                    fCore.OnFrontChange?.Invoke(fCore.CutDoneOrderFront.Count, "CutFront");
            }
        }
    }
}
