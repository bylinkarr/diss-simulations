using Diss.Simulation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DISS_SEM2_Neupauer.StatisticG;

namespace DISS_SEM2_Neupauer.StatisticG
{
    public class StatisticFront<T> : Statistic
    {
        private double LastSimulatedTime { get; set; }
        private Queue<T> QueueFront;
        private EventCore Core;

        private double WSum = 0.0;
        public StatisticFront(EventCore core, Queue<T> queueFront)
        {
            Core = core;
            QueueFront = queueFront;
        }

        public void Add()

        {
            Count++;
            WSum += (Core.ActualSimulatedTime - LastSimulatedTime) * QueueFront.Count();
            LastSimulatedTime = Core.ActualSimulatedTime;
        }

        public double GetWMean()
        {
            return WSum / Core.ActualSimulatedTime;
        }

    }
}
