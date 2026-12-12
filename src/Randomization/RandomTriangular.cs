using Diss.Randomization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Globalization;

namespace Diss.Randomization
{
    public class RandomTriangular
    {
        private double Min;
        private double Max;
        private double Modus;
        private double F;
        private Random random;

        public RandomTriangular(double min, double max, double modus, int seed)
        {
            if (!double.IsFinite(min) || !double.IsFinite(max) || !double.IsFinite(modus) || min >= max || modus < min || modus > max)
            {
                throw new ArgumentException("Trojuholníkové rozdelenie vyžaduje min < max a modus v tomto rozsahu.");
            }
            Min = min;
            Max = max;
            Modus = modus;
            F = (Modus - Min) / (Max - Min);
            random = new Random(seed);
        }

        public double GetValue()
        {
            double randomNumber = random.NextDouble();
            double epsilon = 0.0000000001;
            if (F > randomNumber + epsilon)
            {
                return Min + Math.Sqrt(randomNumber * (Max - Min) * (Modus - Min));
            }
            else
            {
                return Max - Math.Sqrt((1 - randomNumber) * (Max - Min) * (Max - Modus));

            }
        }

        public void Test(string filePath)
        {
            using StreamWriter file = new StreamWriter(filePath);
            for (int i = 0; i < 50000; i++)
            {
                double number = GetValue();
                file.WriteLine(number.ToString("F2", CultureInfo.InvariantCulture));
            }
            file.Close();

        }
    }
}
