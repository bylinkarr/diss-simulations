using Diss.Randomization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Diss.Randomization
{
    public class RandomBase
    {
        public RandomData Data { get; }
        public Random random;
        private bool Discrete = false;
        public RandomBase(RandomData randomData, int seed = 0, bool isDiscrete = false)
        {
            if (randomData.Param2 <= randomData.Param1)
            {
                throw new ArgumentException("Horná hranica musí byť väčšia ako dolná.");
            }
            Data = randomData;
            random = seed == 0 ? new Random() : new Random(seed);
            Discrete = isDiscrete;
        }

        public int GetInt()
        {
            if (Discrete)
                return random.Next(Data.Param2 - Data.Param1) + Data.Param1;
            return -1;
        }

        public double GetDouble()
        {
            if (!Discrete)
                return (random.NextDouble() * (Data.Param2 - Data.Param1)) + Data.Param1;
            return -1;
        }
    }
}
