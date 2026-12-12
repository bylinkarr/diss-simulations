using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DISS_SEM2_Neupauer.Furniture
{
    public class Place
    {
        public Place(int id)
        {
            Id = id;
        }
        public int Id { get; set; } = -1;
        public StateOfProduction State { get; set; } = StateOfProduction.None;
        public int IdOrder { get; set; }
    }
}
