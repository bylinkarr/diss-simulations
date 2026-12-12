using Diss.Randomization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DISS_SEM1_Neupauer.WareHouse
{
    public class SuppOrder
    {
        public enum TypeOrder
        {
            First10Weeks,
            From11Week,
            First15Weeks,
            From16Week
        }
        public int ShockAbsorbers { get; set; }
        public int BrakePads { get; set; }
        public int Headlights { get; set; }
        public TypeOrder Order { get; }
        private RandomBase? ERandom;
        private RandomEmpiric? EmpRandom;



        public SuppOrder(RandomBase eRandom, RandomEmpiric empRandom, TypeOrder order, int shockAbsorbers, int brakePads, int headLights, int seed)
        {
            if (eRandom == null)
            {
                EmpRandom = empRandom;
            }
            else
            {
                ERandom = eRandom;
            }
            ShockAbsorbers = shockAbsorbers;
            BrakePads = brakePads;
            Headlights = headLights;
            Order = order;
        }

        public bool DeliverOrder(RandomBase randomProb)
        {
            if (ERandom == null)
            {
                return GetResult(EmpRandom.GetRandomBase().GetDouble(), randomProb.GetDouble());
            }
            else
            {
                return GetResult(ERandom.GetDouble(), randomProb.GetDouble());
            }
        }

        private bool GetResult(double number, double prob)
        {
            double epsilon = 0.0000000000000000000001;
            return (number - prob) >= epsilon;
        }

    }
}
