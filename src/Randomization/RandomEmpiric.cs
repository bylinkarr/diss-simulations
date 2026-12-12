using Diss.Randomization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics.Eventing.Reader;
namespace Diss.Randomization
{
    public class RandomEmpiric
    {
        public Random? RandomProbability { get; } = null;
        public List<RandomBase> ListOfRandoms = new List<RandomBase>();
        public RandomEmpiric(bool isDiscrete, List<RandomData> listWithData, List<int> seeds)
        {
            if (listWithData.Count == 0 || listWithData.Any(data => !double.IsFinite(data.Probality) || data.Probality < 0)
                || Math.Abs(listWithData.Sum(data => data.Probality) - 1) > 0.0000000001)
            {
                throw new ArgumentException("Súčet pravdepodobností musí byť 1.");
            }
            if (seeds.Count != 0 && seeds.Count != listWithData.Count && seeds.Count != listWithData.Count + 1)
            {
                throw new ArgumentException("Zadaj seed pre každý interval a voliteľne jeden pre jeho výber.");
            }
            int step = 0;
            if (seeds.Count == listWithData.Count + 1)
            {
                RandomProbability = seeds.Count == 0 ? new Random() : new Random(seeds[step]);
                step++;
            }
            else
            {
                RandomProbability = new Random();
            }
            double p = 1.0;
            double epsilon = 0.0000000001;
            foreach (RandomData data in listWithData)
            {
                if (p + epsilon >= data.Probality)
                {
                    ListOfRandoms.Add(new RandomBase(data, seeds.Count == 0 ? 0 : seeds[step], isDiscrete));
                    step++;
                    p -= data.Probality;
                }
                else
                {
                    ListOfRandoms.Clear();
                    return;
                }
            }
        }

        public RandomBase GetRandomBase()
        {
            if (RandomProbability != null)
            {
                double prob = RandomProbability.NextDouble();
                double actual = 0.0;
                double epsilon = 0.0000000000000000000001;
                foreach (var item in ListOfRandoms)
                {
                    actual += item.Data.Probality;
                    if (prob - actual < epsilon)
                    {
                        return item;
                    }
                }
            }
            return ListOfRandoms[ListOfRandoms.Count - 1];
        }
    }
}
