using Diss.Randomization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace DISS_SEM1_Neupauer.WareHouse
{
    public class Customer
    {
        private RandomBase randomShock;
        private RandomBase randomBrake;
        private RandomEmpiric randomHeadlights;
        public double Fine { get; set; }

        public Customer(RandomBase prandomShock, RandomBase prandomBrake, RandomEmpiric prandomHeadlights, double fine)
        {
            randomShock = prandomShock;
            randomBrake = prandomBrake;
            randomHeadlights = prandomHeadlights;
            Fine = fine;
        }

        public int ShockAbsorbers()
        {
            return randomShock.GetInt();

        }

        public int BrakePads()
        {
            return randomBrake.GetInt();
        }

        public int Headlights()
        {
            return randomHeadlights.GetRandomBase().GetInt();
        }

    }
}
