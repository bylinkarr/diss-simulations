using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Diss.Randomization
{
    public struct RandomData
    {
        public int Param1 { get; } = 0;
        public int Param2 { get; } = 0;
        public string Nazov { get; }

        public double Probality { get; } = 0.0;

        public RandomData(int param1 = 0, int param2 = 0, string nazov = "", double probality = 0.0)
        {
            Param1 = param1;
            Param2 = param2;
            Nazov = nazov;
            Probality = probality;
        }
    }
}
