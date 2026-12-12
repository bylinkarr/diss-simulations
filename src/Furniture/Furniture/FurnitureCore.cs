using DISS_SEM2_Neupauer.Furniture.Events;
using Diss.Randomization;
using Diss.Simulation;
using DISS_SEM2_Neupauer.StatisticG;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using static System.Formats.Asn1.AsnWriter;

namespace DISS_SEM2_Neupauer.Furniture
{
    public class FurnitureCore : EventCore
    {
        public Queue<Order> OrderFront = new Queue<Order>();
        public Queue<Order> MateriaDonelOrderFront = new Queue<Order>();
        public Queue<Order> CutDoneOrderFront = new Queue<Order>();
        public Queue<Order> PandVDoneOrderFront = new Queue<Order>();
        public Queue<Order> PackingUpDoneOrderFront = new Queue<Order>();

        public Queue<Carpenter> CarpeterAFront = new Queue<Carpenter>();
        public Queue<Carpenter> CarpeterBFront = new Queue<Carpenter>();
        public Queue<Carpenter> CarpeterCFront = new Queue<Carpenter>();
        public Queue<Order> ProcessOrderFront = new Queue<Order>();
        public Queue<Order> PickedOrders = new Queue<Order>();
        public Queue<Order> MaterialOrders = new Queue<Order>();



        public PriorityQueue<Place, int> PriorityPlaceQueue = new PriorityQueue<Place, int>();
        public bool MakingMaterial { get; set; } = false;
        public int OnWH { get; set; } = 0;
        private Random random;
        private Random randomForType;
        public RandomExpo OrderArrivalRandom { get; }
        public RandomTriangular OrderMaterialReadyRandom { get; }

        public RandomTriangular CarpenterMovementWHRandom { get; }
        public RandomTriangular CarpenterPlaceToPlaceRandom { get; }

        public RandomEmpiric CuttingTableRandom { get; }
        public RandomBase CuttingChairRandom { get; }
        public RandomBase CuttingCupBoardRandom { get; }
        public RandomBase PandVTableRandom { get; }
        public RandomBase PandVChairRandom { get; }
        public RandomBase PandVCupBoardRandom { get; }
        public RandomBase PackingUpTableRandom { get; }
        public RandomBase PackingUpChairRandom { get; }
        public RandomBase PackingUpCupBoardRandom { get; }
        public RandomBase AssembleCupBoardRandom { get; }
        public Action<double>? OnUpdateChart;
        public Action<string, string, string, string, string>? OnReplicationStatistic;
        public Action<int, string>? OnFrontChange;
        public Action<Carpenter>? OnCarpenterChange;
        public Action<Order>? OnOrderChange;
        public Action<Place>? OnPlaceChange;
        public Action<string, double, double, double> OnStatisticOneUpdate;
        public Action<double> OnTimeUpdate;
        public bool PickingUpOrder = false;
        public int LastIdPlace { get; set; } = 1;
        public int LastIdOrder { get; set; } = 1;
        public Place WH { get; }
        List<Carpenter> carpentersA = new List<Carpenter>();
        List<Carpenter> carpentersB = new List<Carpenter>();
        List<Carpenter> carpentersC = new List<Carpenter>();
        public Statistic StatisticOrder { get; set; }

        public Statistic StatisticAverageNotStartedOrders { get; set; }

        public StatisticGroup StatisticCarpartersA { get; set; }
        public StatisticGroup StatisticCarpartersB { get; set; }
        public StatisticGroup StatisticCarpartersC { get; set; }


        public Statistic StatisticOrderReplications { get; set; }


        private int AfterPerc = 0;
        private int Every = 0;
        private int Count = 0;
        public bool OneRep { get; set; }

        public FurnitureCore(double maxSimulatedTime = 0.0, Action<double>? a = null, Event? firstEvent = null, int delaySlow = 0, double stepSlow = 0.0,
            int countofA = 0, int countofB = 0, int countofC = 0, int afterPerc = 1, int every = 1, bool oneRep = false, int? seed = null)
            : base(maxSimulatedTime, a, firstEvent, delaySlow, stepSlow)
        {
            if (countofA < 0 || countofB < 0 || countofC < 0 || afterPerc < 0 || every <= 0)
            {
                throw new ArgumentException("Počty pracovníkov nesmú byť záporné a interval výpisu musí byť kladný.");
            }
            random = seed.HasValue ? new Random(seed.Value) : new Random();
            AfterPerc = afterPerc;
            Every = every;
            OrderArrivalRandom = new RandomExpo(2.0 / 60.0, random.Next());
            OrderMaterialReadyRandom = new RandomTriangular(5.0, 15.0, 500.0 / 60.0, random.Next());
            CarpenterMovementWHRandom = new RandomTriangular(1.0, 8.0, 2.0, random.Next());
            CarpenterPlaceToPlaceRandom = new RandomTriangular(2.0, 500.0 / 60.0, 150.0 / 60.0, random.Next());

            CuttingTableRandom = new RandomEmpiric(false, [new RandomData(10, 25, "", 0.6), new RandomData(25, 50, "", 0.4)], [random.Next(), random.Next(), random.Next()]);
            CuttingChairRandom = new RandomBase(new RandomData(12, 16), random.Next());
            CuttingCupBoardRandom = new RandomBase(new RandomData(15, 80), random.Next());

            PandVTableRandom = new RandomBase(new RandomData(200, 610), random.Next());
            PandVChairRandom = new RandomBase(new RandomData(210, 540), random.Next());
            PandVCupBoardRandom = new RandomBase(new RandomData(600, 700), random.Next());

            PackingUpTableRandom = new RandomBase(new RandomData(30, 60), random.Next());
            PackingUpChairRandom = new RandomBase(new RandomData(14, 24), random.Next());
            PackingUpCupBoardRandom = new RandomBase(new RandomData(35, 75), random.Next());

            AssembleCupBoardRandom = new RandomBase(new RandomData(15, 25), random.Next());
            randomForType = new Random(random.Next());
            PriorityPlaceQueue.EnsureCapacity(countofA * 20);
            OneRep = oneRep;
            if (OneRep)
                SlowIt(true, this);


            WH = new Place(0);
            int id = 0;

            carpentersA = new List<Carpenter>(countofA);
            carpentersB = new List<Carpenter>(countofB);
            carpentersC = new List<Carpenter>(countofC);


            for (int i = 0; i < countofA + countofB + countofC; i++)
            {
                id++;
                if (i < countofA)
                {
                    carpentersA.Add(new Carpenter(WH, Carpenter.TypeOfCarpenter.A, id));
                }
                else if (i < countofA + countofB)
                {
                    carpentersB.Add(new Carpenter(WH, Carpenter.TypeOfCarpenter.B, id));
                }
                else
                {
                    carpentersC.Add(new Carpenter(WH, Carpenter.TypeOfCarpenter.C, id));
                }
            }
            StatisticOrder = new Statistic();
            StatisticAverageNotStartedOrders = new Statistic();
            StatisticOrderReplications = new Statistic();
            StatisticCarpartersA = new StatisticGroup(this, carpentersA);
            StatisticCarpartersB = new StatisticGroup(this, carpentersB);
            StatisticCarpartersC = new StatisticGroup(this, carpentersC);

        }
        public override void AfterReplication()
        {
            if (!OneRep && !Stop)
            {
                StatisticOrderReplications.Add(StatisticOrder.Average());
                StatisticAverageNotStartedOrders.Add(MateriaDonelOrderFront.Count + OrderFront.Count);
                StatisticCarpartersA.UpdateGroup();
                StatisticCarpartersB.UpdateGroup();
                StatisticCarpartersC.UpdateGroup();
                Count++;

                if (Count > AfterPerc)
                {
                    if (Count % Every == 0)
                    {
                        OnUpdateChart?.Invoke(StatisticOrderReplications.Average());
                    }
                }
                OnReplicationStatistic?.Invoke(StatisticOrderReplications.AVGGI60String(), StatisticAverageNotStartedOrders.AVGISString(), StatisticCarpartersA.IntoText(), StatisticCarpartersB.IntoText(), StatisticCarpartersC.IntoText());
            }
            if (Stop && !OneRep)
            {
                OnReplicationStatistic?.Invoke(StatisticOrderReplications.AVGGI60String(), StatisticAverageNotStartedOrders.AVGISString(), StatisticCarpartersA.IntoText(), StatisticCarpartersB.IntoText(), StatisticCarpartersC.IntoText());

            }
        }

        public override void AfterSimulation()
        {
        }

        public override void BeforeReplication()
        {
            ClearCalendar();
            ActualSimulatedTime = 0.0;
            PickingUpOrder = false;
            if (Slow)
            {
                SystemEvent.Time = 0;
                SystemEvent.Core = this;
                AddEvent(SystemEvent);
            }
            CarpeterAFront.Clear();
            CarpeterBFront.Clear();
            CarpeterCFront.Clear();
            MateriaDonelOrderFront.Clear();
            CutDoneOrderFront.Clear();
            PackingUpDoneOrderFront.Clear();
            PandVDoneOrderFront.Clear();
            ProcessOrderFront.Clear();
            OrderFront.Clear();
            PriorityPlaceQueue.Clear();
            StatisticOrder.Clear();
            PickedOrders.Clear();
            MaterialOrders.Clear();
            FirstEvent = new NewOrderEvent(this);
            LastIdPlace = 1;
            LastIdOrder = 1;
            MakingMaterial = false;
            foreach (Carpenter c in carpentersA)
            {
                c.Place = WH;
                c.SumWorkingTime = 0.0;
                CarpeterAFront.Enqueue(c);
            }
            OnWH = carpentersA.Count;
            foreach (Carpenter c in carpentersB)
            {
                c.Place = WH;
                c.SumWorkingTime = 0.0;
                CarpeterBFront.Enqueue(c);
            }

            foreach (Carpenter c in carpentersC)
            {
                c.Place = WH;
                c.SumWorkingTime = 0.0;
                CarpeterCFront.Enqueue(c);
            }

            AddEvent(FirstEvent);

        }



        public TypeFurniture GetTypeFurniture()
        {
            double prob = randomForType.NextDouble();
            double actual = 0.0;
            double epsilon = 0.0000000000000000000001;
            actual += 0.5;
            if (prob - actual < epsilon)
            {
                return TypeFurniture.Table;
            }
            else
            {
                actual += 0.15;
            }
            if (prob - actual < epsilon)
            {
                return TypeFurniture.Chair;
            }
            else
                return TypeFurniture.CupBoard;
        }

        public override void BeforeSimulation()
        {
            StatisticOrderReplications.Clear();
            StatisticAverageNotStartedOrders.Clear();
            StatisticCarpartersA.ClearGroup();
            StatisticCarpartersB.ClearGroup();
            StatisticCarpartersC.ClearGroup();
        }
        public void SetSysEvent(double step, int delay)
        {
            SystemEvent.SetValues(step, delay);
        }
    }
}
