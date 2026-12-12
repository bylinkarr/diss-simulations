using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Intrinsics.X86;
using System.Text;
using System.Threading.Tasks;
using static System.Formats.Asn1.AsnWriter;

namespace DISS_SEM2_Neupauer.Furniture.Events
{
    public class MoveFromWHToTableEvent : BaseOrderEvent
    {
        private bool FromWH = false;
        public MoveFromWHToTableEvent(FurnitureCore core, bool fromWH)
        {
            Core = core;
            if (fromWH)
            {
                Time = Core.ActualSimulatedTime;
            }
            else
            {
                Time = Core.ActualSimulatedTime + core.CarpenterMovementWHRandom.GetValue();
            }
            FromWH = fromWH;

        }

        public void Refresh(bool fromWH)
        {
            FurnitureCore fCore = (FurnitureCore)this.Core;
            if (fromWH)
            {
                Time = fCore.ActualSimulatedTime;
            }
            else
            {
                Time = fCore.ActualSimulatedTime + fCore.CarpenterMovementWHRandom.GetValue();
            }
            FromWH = fromWH;
        }

        public override void Execute()
        {
            FurnitureCore fCore = (FurnitureCore)this.Core;
            Place p;
            if (fCore.OneRep)
                fCore.OnTimeUpdate(fCore.ActualSimulatedTime);
            if (Order.Carpenter.Type == Carpenter.TypeOfCarpenter.A)
            {
                if (Order.State == StateOfProduction.Material)
                {
                    if (fCore.PriorityPlaceQueue.Count == 0)
                    {
                        p = new Place(fCore.LastIdPlace);
                        fCore.LastIdPlace++;
                    }
                    else
                    {
                        p = fCore.PriorityPlaceQueue.Dequeue();
                        if (fCore.OneRep)
                            fCore.OnFrontChange?.Invoke(fCore.PriorityPlaceQueue.Count, "FreePlaces");
                    }
                    p.IdOrder = Order.Id;
                    Order.Set(p, StateOfProduction.WaitingForCarparter);
                    StartCutEvent sce;
                    sce = new StartCutEvent(fCore);
                    sce.Order = Order;
                    fCore.AddEvent(sce);
                }
                else if (Order.State == StateOfProduction.None)
                {
                    p = fCore.WH;
                    if (fCore.PickingUpOrder)
                    {
                        //Order.State = StateOfProduction.Waiting;
                        // Order.Place.State = StateOfProduction.Waiting;
                        fCore.PickedOrders.Enqueue(Order);
                        if (fCore.OneRep)
                        {
                            fCore.OnFrontChange?.Invoke(fCore.PickedOrders.Count, "PickingUpFront");
                        }
                    }
                    else
                    {
                        p = fCore.WH;
                        StartPickingUp spu = new StartPickingUp(fCore);
                        spu.Order = Order;
                        spu.Order.Place = p;
                        fCore.AddEvent(spu);
                    }

                }
                else
                {
                    p = fCore.WH;
                    if (fCore.MakingMaterial)
                    {
                        //Order.State = StateOfProduction.Waiting;
                        // Order.Place.State = StateOfProduction.Waiting;
                        fCore.MaterialOrders.Enqueue(Order);
                        if (fCore.OneRep)
                        {
                            fCore.OnFrontChange?.Invoke(fCore.MaterialOrders.Count, "MaterialFront");
                        }
                    }
                    else
                    {
                        StartMaterialEvent me;
                        me = new StartMaterialEvent(fCore);
                        me.Order = Order;
                        me.Order.Place = p;
                        fCore.AddEvent(me);
                    }
                }
            }
            else if (Order.Carpenter.Type == Carpenter.TypeOfCarpenter.B)
            {
                StartPackingUpEvent spue;
                spue = new StartPackingUpEvent(fCore, fCore.CarpenterMovementWHRandom.GetValue());
                spue.Order = Order;
                p = spue.Order.Place;
                Order.Set(p, StateOfProduction.WaitingForCarparter);
                fCore.AddEvent(spue);
            }
            else
            {
                if (Order.Type == TypeFurniture.CupBoard && Order.State == StateOfProduction.PackingUp)
                {
                    StartAssembleEvent sae;
                    sae = new StartAssembleEvent(fCore, fCore.CarpenterMovementWHRandom.GetValue());
                    Order.Set(Order.Place, StateOfProduction.WaitingForCarparter);
                    sae.Order = Order;
                    p = sae.Order.Place;
                    fCore.AddEvent(sae);
                }
                else
                {
                    StartPandVEvent spve;
                    spve = new StartPandVEvent(fCore, fCore.CarpenterMovementWHRandom.GetValue());
                    Order.Set(Order.Place, StateOfProduction.WaitingForCarparter);
                    spve.Order = Order;
                    p = spve.Order.Place;
                    fCore.AddEvent(spve);
                }
            }
            if (fCore.OneRep)
            {
                fCore.OnOrderChange?.Invoke(Order);
                fCore.OnPlaceChange?.Invoke(p);
            }

        }
    }
}
