using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Runtime.Intrinsics.X86;
using System.Text;
using System.Threading.Tasks;
namespace DISS_SEM2_Neupauer.Furniture.Events
{
    public class PlaceToPlaceEvent : BaseOrderEvent
    {
        public PlaceToPlaceEvent(FurnitureCore core)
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
            Place? p = null;
            if (fCore.OneRep)
                fCore.OnTimeUpdate(fCore.ActualSimulatedTime);

            if (Order.Carpenter.Type == Carpenter.TypeOfCarpenter.C)
            {
                StartPandVEvent spve;
                if (Order.Carpenter.Place.Id == Order.Place.Id)
                {
                    if (Order.State == StateOfProduction.PackingUp && Order.Type == TypeFurniture.CupBoard)
                    {
                        StartAssembleEvent sae = new StartAssembleEvent(fCore, 0);
                        sae.Order = Order;
                        p = sae.Order.Place;
                        if (fCore.OneRep)
                            fCore.OnOrderChange?.Invoke(Order);
                        fCore.AddEvent(sae);
                        if (fCore.OneRep)
                        {
                            if (p != null)
                                fCore.OnPlaceChange?.Invoke(p);
                        }
                        return;
                    }
                    else
                    {
                        spve = new StartPandVEvent(fCore, 0.0);
                    }
                }
                else
                {
                    if (Order.State == StateOfProduction.PackingUp && Order.Type == TypeFurniture.CupBoard)
                    {
                        StartAssembleEvent sae = new StartAssembleEvent(fCore, fCore.CarpenterPlaceToPlaceRandom.GetValue());
                        Order.Set(Order.Place, StateOfProduction.WaitingForCarparter);
                        sae.Order = Order;
                        p = sae.Order.Place;
                        if (fCore.OneRep)
                            fCore.OnOrderChange?.Invoke(Order);
                        fCore.AddEvent(sae);
                        if (fCore.OneRep)
                        {
                            fCore.OnPlaceChange?.Invoke(p);
                        }
                        return;
                    }
                    else
                    {

                        spve = new StartPandVEvent(fCore, fCore.CarpenterPlaceToPlaceRandom.GetValue());
                    }
                }
                Order.Set(Order.Place, StateOfProduction.WaitingForCarparter);
                spve.Order = Order;
                if (fCore.OneRep)
                    fCore.OnOrderChange?.Invoke(Order);
                p = spve.Order.Place;
                fCore.AddEvent(spve);
            }
            else if (Order.Carpenter.Type == Carpenter.TypeOfCarpenter.B)
            {
                StartPackingUpEvent spue;
                if (Order.Carpenter.Place.Id == Order.Place.Id)
                {
                    spue = new StartPackingUpEvent(fCore, 0.0);
                }
                else
                {
                    spue = new StartPackingUpEvent(fCore, fCore.CarpenterPlaceToPlaceRandom.GetValue());
                }
                Order.Set(Order.Place, StateOfProduction.WaitingForCarparter);
                spue.Order = Order;
                if (fCore.OneRep)
                    fCore.OnOrderChange?.Invoke(Order);
                p = spue.Order.Place;
                fCore.AddEvent(spue);
            }
            if (fCore.OneRep)
            {
                if (p != null)
                    fCore.OnPlaceChange?.Invoke(p);
            }
        }

    }
}
