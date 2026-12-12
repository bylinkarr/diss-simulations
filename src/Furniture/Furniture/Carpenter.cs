using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DISS_SEM2_Neupauer.Furniture
{
    public class Carpenter
    {
        public enum TypeOfCarpenter
        {
            A,
            B,
            C
        }

        public enum WorkingState
        {
            NotWorking,
            Working
        }
        public int Id { get; set; }
        public Carpenter(Place place, TypeOfCarpenter type, int id)
        {
            Id = id;
            Place = place;
            Type = type;
        }
        public void AddTime(double workTime, bool start, FurnitureCore core)
        {
            if (start)
            {
                LastTimeWorkTime = workTime;
                StateWork = WorkingState.Working;
            }
            else
            {
                SumWorkingTime += workTime - LastTimeWorkTime;
                StateWork = WorkingState.NotWorking;
            }
            if (core.OneRep)
            {
                Percentage = (SumWorkingTime / core.ActualSimulatedTime) * 100;
                core.OnCarpenterChange(this);
            }
        }
        public double SumWorkingTime { get; set; }
        public double Percentage { get; set; }
        private double LastTimeWorkTime = 0.0;
        public Place Place { get; set; }
        public TypeOfCarpenter Type { get; set; } = TypeOfCarpenter.A;
        public WorkingState StateWork { get; set; } = WorkingState.NotWorking;

        public StatisticG.Statistic StatisticWorkTime { get; set; } = new StatisticG.Statistic();

    }
}
