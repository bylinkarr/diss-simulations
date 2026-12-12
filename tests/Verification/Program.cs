using Diss.Randomization;
using Diss.Simulation;
using DISS_SEM1_Neupauer.SimulatedCore;
using DISS_SEM2_Neupauer.Furniture;
using Statistic = DISS_SEM2_Neupauer.StatisticG.Statistic;

internal class Program
{
    private static int assertions;
    private static void Check(bool success, string message)
    {
        assertions++;
        if (!success) throw new InvalidOperationException(message);
    }

    private static void Throws<T>(Action action) where T : Exception
    {
        try { action(); }
        catch (T) { assertions++; return; }
        throw new InvalidOperationException($"Expected {typeof(T).Name}");
    }

    private static void Main()
    {
        Randomization();
        Calendar();
        Warehouse();
        Furniture();
        Statistics();
        Console.WriteLine($"PASS: {assertions} assertions.");
    }

    private static void Randomization()
    {
        RandomBase uniform = new(new RandomData(10, 20), 7);
        RandomBase sameUniform = new(new RandomData(10, 20), 7);
        RandomBase discrete = new(new RandomData(3, 8), 11, true);
        RandomExpo exponential = new(0.5, 7);
        RandomTriangular triangular = new(1, 9, 3, 7);
        RandomEmpiric empiric = new(false, [new RandomData(0, 10, "A", 0.3), new RandomData(20, 30, "B", 0.7)], [7, 11, 13]);
        double sumExpo = 0, sumTriangle = 0;
        int firstInterval = 0;
        for (int i = 0; i < 20000; i++)
        {
            double value = uniform.GetDouble();
            Check(value >= 10 && value < 20 && value == sameUniform.GetDouble(), "Uniform bounds and seed");
            int integer = discrete.GetInt();
            Check(integer >= 3 && integer < 8, "Discrete bounds");
            double exp = exponential.GetValue();
            Check(double.IsFinite(exp) && exp >= 0, "Exponential support");
            sumExpo += exp;
            double tri = triangular.GetValue();
            Check(tri >= 1 && tri <= 9, "Triangular support");
            sumTriangle += tri;
            double empirical = empiric.GetRandomBase().GetDouble();
            Check((empirical >= 0 && empirical < 10) || (empirical >= 20 && empirical < 30), "Empirical intervals");
            if (empirical < 10) firstInterval++;
        }
        Check(Math.Abs(sumExpo / 20000 - 2) < 0.08, "Exponential mean");
        Check(Math.Abs(sumTriangle / 20000 - 13.0 / 3) < 0.08, "Triangular mean");
        Check(Math.Abs(firstInterval / 20000.0 - 0.3) < 0.02, "Empirical weights");
        Throws<ArgumentException>(() => new RandomBase(new RandomData(5, 5)));
        Throws<ArgumentOutOfRangeException>(() => new RandomExpo(0, 7));
        Throws<ArgumentException>(() => new RandomTriangular(1, 3, 4, 7));
        Throws<ArgumentException>(() => new RandomEmpiric(false, [new RandomData(0, 1, "", 0.5)], [7]));
    }

    private static void Calendar()
    {
        ProbeCore core = new();
        core.Simulate(2);
        Check(core.Trace.SequenceEqual([1, 2, 1, 2]), "Stable event order and clear calendar");
        Check(core.CompletedReplications == 2 && core.ActualSimulatedTime == 10, "Event horizon");
        Throws<ArgumentException>(() => core.AddEvent(new ProbeEvent { Time = double.NaN }));
        Throws<ArgumentException>(() => core.AddEvent(new ProbeEvent { Time = 0 }));
        core = new ProbeCore { Fail = true };
        Throws<InvalidOperationException>(() => core.Simulate(1));
        core = new ProbeCore { Freeze = true };
        Task simulation = Task.Run(() => core.Simulate(100));
        Check(core.Ready.Wait(2000), "Paused simulation starts");
        core.Stop = true;
        Check(simulation.Wait(2000) && core.CompletedReplications == 0, "Stop while paused");
    }

    private static void Warehouse()
    {
        string directory = Path.Combine(Path.GetTempPath(), "diss-tests-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(directory);
        string path = Path.Combine(directory, "plan.txt");
        try
        {
            File.WriteAllLines(path, Enumerable.Repeat("1,50,60,30", 3));
            foreach (WareHouseCore.Strategy strategy in Enum.GetValues<WareHouseCore.Strategy>())
            {
                WareHouseCore first = new(3, strategy, 0, 1, false, 7, path);
                WareHouseCore second = new(3, strategy, 0, 1, false, 7, path);
                first.Simulate(10); second.Simulate(10);
                Check(first.CompletedReplications == 10 && double.IsFinite(first.AverageCost) && first.AverageCost >= 0, "Warehouse completed costs");
                Check(first.AverageCost == second.AverageCost, "Warehouse seed reproducibility");
            }
            WareHouseCore one = new(3, WareHouseCore.Strategy.StrategyA, 0, 0, true, 7, "missing.txt");
            int days = 0;
            double sum = 0;
            one.UpdateOneChart = (value, _, total) => { days++; sum += value; Check(Math.Abs(sum - total) < 0.000001, "Warehouse daily sum"); };
            one.Simulate(1);
            Check(days == 21 && Math.Abs(one.AverageCost - sum) < 0.000001, "Warehouse one replication");
            File.WriteAllText(path, "3,-1,2,3");
            Throws<FormatException>(() => new WareHouseCore(1, WareHouseCore.Strategy.StrategyCustom, 0, 1, false, 7, path));
        }
        finally { Directory.Delete(directory, true); }
    }

    private static void Furniture()
    {
        FurnitureCore first = new(2400, countofA: 2, countofB: 2, countofC: 18, seed: 7);
        FurnitureCore second = new(2400, countofA: 2, countofB: 2, countofC: 18, seed: 7);
        first.Simulate(3); second.Simulate(3);
        Check(first.CompletedReplications == 3 && first.StatisticOrderReplications.Count == 3, "Furniture replication count");
        Check(first.StatisticOrderReplications.Average() == second.StatisticOrderReplications.Average(), "Furniture seed reproducibility");
        Check(first.StatisticOrder.Count > 0 && double.IsFinite(first.StatisticOrder.Average()), "Furniture completed orders");
        Check(first.ActualSimulatedTime <= first.MaxSimulatedTime, "Furniture time horizon");
        first.Simulate(2);
        Check(first.StatisticOrderReplications.Count == 2 && first.StatisticAverageNotStartedOrders.Count == 2, "Furniture aggregate reset");
        Check(first.StatisticCarpartersA.Count == 2, "Furniture worker statistics reset");
        FurnitureCore empty = new(200, seed: 7);
        empty.Simulate(1);
        Check(double.IsFinite(empty.StatisticCarpartersA.Average()), "Empty worker group");
        Check(empty.StatisticCarpartersA.ActualInGroup() == 0, "Empty worker utilization");
    }

    private static void Statistics()
    {
        Statistic statistic = new();
        Check(statistic.Average() == 0 && statistic.SampleStandardDeviation() == 0, "Empty statistics");
        statistic.Add(1); statistic.Add(2); statistic.Add(3);
        Check(statistic.Average() == 2 && statistic.SampleStandardDeviation() == 1, "Sample mean and deviation");
        Check(Math.Abs(statistic.ConfidenceInterval(false) - (2 + 4.303 / Math.Sqrt(3))) < 0.000001, "Student interval");
        statistic.Clear();
        Check(statistic.Count == 0 && statistic.Sum == 0 && statistic.Sum2 == 0, "Statistics reset");
    }

    private sealed class ProbeEvent : Event
    {
        public int Id { get; set; }
        public override void Execute()
        {
            ProbeCore core = (ProbeCore)Core;
            if (core.Fail) throw new InvalidOperationException("Test event failure");
            core.Trace.Add(Id);
        }
    }

    private sealed class ProbeCore : EventCore
    {
        public List<int> Trace { get; } = new();
        public bool Fail { get; set; }
        public ManualResetEventSlim Ready { get; } = new(false);
        public ProbeCore() : base(10) { }
        public override void BeforeSimulation() { Trace.Clear(); }
        public override void AfterSimulation() { }
        public override void AfterReplication() { }
        public override void BeforeReplication()
        {
            ClearCalendar(); ActualSimulatedTime = 0;
            AddEvent(new ProbeEvent { Core = this, Time = 1, Id = 1 });
            AddEvent(new ProbeEvent { Core = this, Time = 1, Id = 2 });
            AddEvent(new ProbeEvent { Core = this, Time = 11, Id = 3 });
            Ready.Set();
        }
    }
}
