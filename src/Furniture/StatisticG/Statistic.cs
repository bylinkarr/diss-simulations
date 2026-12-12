using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Formats.Asn1.AsnWriter;

namespace DISS_SEM2_Neupauer.StatisticG
{
    public class Statistic
    {
        public double Sum { get; set; } = 0;
        public double Sum2 { get; set; } = 0;
        public int Count { get; set; } = 0;

        public double Whole { get; set; } = 0;

        private List<double> tAvalues = [0, 12.706,4.303, 3.182, 2.776, 2.571, 2.447, 2.365, 2.306, 2.262, 2.228,
                                        2.201, 2.179, 2.160, 2.145, 2.131, 2.120, 2.110, 2.101, 2.093, 2.086,
                                        2.080, 2.074,2.069, 2.064, 2.060, 2.056, 2.052, 2.048, 2.045, 2.042];

        public void Add(double num)
        {
            Sum += num;
            Sum2 += (num * num);
            Count++;


        }
        public double Average()
        {
            if (Count != 0)
                return Sum / Count;
            else
            {
                return 0;
            }
        }

        public double SampleStandardDeviation()
        {
            if (Count < 2) return 0;
            double num = (Sum * Sum) / Count;
            return Math.Sqrt(Math.Max(0, (Sum2 - num) / (Count - 1)));
        }

        public double ConfidenceInterval(bool left)
        {
            if (Count < 2) return double.NaN;
            double ta = Count > 30 ? 1.96 : tAvalues[Count - 1];
            if (left)
            {
                return Average() - ((SampleStandardDeviation() * ta) / (Math.Sqrt(Count)));
            }
            else
            {
                return Average() + ((SampleStandardDeviation() * ta) / (Math.Sqrt(Count)));
            }
        }
        public string AVGISString()
        {
            if (Count < 2) return "priemer: " + Average().ToString("F2") + " (IS vyžaduje aspoň 2 pozorovania)";
            return "priemer: " + Average().ToString("F2") + " IS: <" + ConfidenceInterval(true).ToString("F2")
                        + ";" + ConfidenceInterval(false).ToString("F2") + ">";
        }

        public string AVGGI60String()
        {
            double avg = Average() / 60;
            if (Count < 2) return "priemer: " + avg.ToString("F2") + " h (IS vyžaduje aspoň 2 replikácie)";
            return "priemer: " + (avg).ToString("F2") + " IS: <" + (ConfidenceInterval(true) / 60).ToString("F2")
                        + ";" + (ConfidenceInterval(false) / 60).ToString("F2") + ">";
        }
        public void Clear()
        {
            Sum = 0; Count = 0; Sum2 = 0; Whole = 0;
        }
    }
}
