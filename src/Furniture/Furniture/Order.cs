using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DISS_SEM2_Neupauer.Furniture
{
    public enum TypeFurniture
    {
        Table,
        Chair,
        CupBoard
    }

    public enum StateOfProduction
    {
        None,
        PickingUp,
        WaitingForCarparter,
        Material,
        Cut,
        Pandv,
        PackingUp,
        Assemble,
        Done

    }
    public class Order
    {
        public double RegisterTime { get; set; }
        public int Id { get; set; }
        public Order(double registerTime, TypeFurniture type, int id = 0)
        {
            RegisterTime = registerTime;
            Type = type;
            Id = id;
        }

        public void Set(Place place, StateOfProduction state)
        {
            Place = place;
            Carpenter.Place = place;
            State = state;
            Place.State = state;
        }
        public TypeFurniture Type { get; }
        public StateOfProduction State { get; set; } = StateOfProduction.None;
        public Carpenter? Carpenter { get; set; } = null;

        public Place? Place { get; set; } = null;
    }
}
