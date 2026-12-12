using Diss.Simulation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DISS_SEM2_Neupauer.StatisticG;
using DISS_SEM2_Neupauer.Furniture;
using System.Data;

namespace DISS_SEM2_Neupauer.StatisticG
{
    public class StatisticGroup : Statistic
    {
        private double LastSimulatedTime { get; set; }
        private List<Carpenter> Listgroup;
        private EventCore Core;

        private double WSum = 0.0;
        public StatisticGroup(EventCore core, List<Carpenter> list)
        {
            Core = core;
            Listgroup = list;
        }

        public void ClearGroup()
        {
            Clear();
            foreach (Carpenter c in Listgroup) c.StatisticWorkTime.Clear();
        }

        public void UpdateGroup()
        {
            double total = 0.0;
            foreach (Carpenter c in Listgroup)
            {
                double avg = c.SumWorkingTime / Core.MaxSimulatedTime;
                c.StatisticWorkTime.Add(avg);
                total += avg;
            }
            Add(Listgroup.Count == 0 ? 0 : total / Listgroup.Count);
        }

        public double ActualInGroup()
        {
            if (Core.ActualSimulatedTime <= 0 || Listgroup.Count == 0) return 0;
            double total = 0.0;
            foreach (Carpenter c in Listgroup)
            {
                double avg = c.SumWorkingTime / Core.ActualSimulatedTime;
                total += avg;
            }
            return total / Listgroup.Count;
        }

        public string IntoText()
        {
            if (Listgroup.Count == 0) return "Skupina bez pracovníkov";
            string main = "Zaťaženie skupiny " + Listgroup.First().Type + " " + this.AVGISString();
            foreach (Carpenter c in Listgroup)
            {
                main += " " + c.Id + " " + c.StatisticWorkTime.AVGISString();
            }
            return main;
        }
    }
}
