
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using static System.Formats.Asn1.AsnWriter;
using Diss.Simulation;

namespace DISS_SEM2_Neupauer.Furniture.Events
{
    public abstract class BaseOrderEvent : Event
    {
        public Order? Order { get; set; } = null;

        public void SetPath(Order order, FurnitureCore fCore)
        {
            if (order.Carpenter.Place.Id == 0)
            {
                MoveFromWHToTableEvent mfwh = new MoveFromWHToTableEvent(fCore, true);
                mfwh.Order = order;
                fCore.AddEvent(mfwh);
            }
            else
            {
                PlaceToPlaceEvent ptpe = new PlaceToPlaceEvent(fCore);
                ptpe.Order = order;
                fCore.AddEvent(ptpe);
            }
        }
    }
}
