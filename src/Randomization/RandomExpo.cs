using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Diss.Randomization
{
    public class RandomExpo
    {
        private double Lambda;
        private Random random;

        public RandomExpo(double lambda, int seed)
        {
            if (!double.IsFinite(lambda) || lambda <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(lambda));
            }
            Lambda = lambda;
            random = new Random(seed);
        }

        public double GetValue()
        {
            double u = random.NextDouble();
            return (-Math.Log(1 - u) / Lambda);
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
