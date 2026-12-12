using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Diss.Randomization;
using DISS_SEM1_Neupauer.WareHouse;
using DISS_SEM1_Neupauer.Statistic;
using System.Collections.Concurrent;
using System.Diagnostics.Metrics;
using System.Reflection;

namespace DISS_SEM1_Neupauer.SimulatedCore
{
    public class WareHouseCore : Diss.Simulation.SimulatedCore
    {
        public enum Strategy
        {
            StrategyA,
            StrategyB,
            StrategyC,
            StrategyD,
            StrategyCustom
        }

        private WareHouse.WareHouse wareHouse { get; }
        private int Weeks = 0;
        private RandomBase RandomB;
        private Statistic.Statistic statistic;
        private Strategy strategy;


        public Action<double, int>? OnUpdateChart;
        public Action<double, int, double>? UpdateOneChart;

        private int count = 0;
        public double AverageCost { get { return count == 0 ? 0 : statistic.Whole / count; } }
        private int AfterPerc = 0;
        private int EveryX = 0;
        private bool OneTime = false;
        private List<int> customCon;

        public WareHouseCore(int weeks, Strategy typeStrategy, int afterPerc, int every, bool oneTime = false, int? seed = null, string? customPath = null)
        {
            if (weeks <= 0 || afterPerc < 0 || (!oneTime && every <= 0))
            {
                throw new ArgumentException("Skontroluj počet týždňov a interval výpisu.");
            }
            AfterPerc = afterPerc;
            EveryX = every;
            Random random = seed.HasValue ? new Random(seed.Value) : new Random();
            strategy = typeStrategy;
            OneTime = oneTime;
            wareHouse = new WareHouse.WareHouse(0, 0, 0,
                new List<Supplier>
                {
                    new Supplier(new List<SuppOrder>
                    {
                        new SuppOrder(
                            new RandomBase(new RandomData(10, 70, "FirstOrder1"), random.Next(), false),
                            null,
                            SuppOrder.TypeOrder.First10Weeks,
                            100, 200, 150, random.Next()),
                        new SuppOrder(
                            new RandomBase(new RandomData(30, 95, "FirstOrder2"), random.Next(), false),
                            null,
                            SuppOrder.TypeOrder.From11Week,
                            100, 200, 150, random.Next())
                    }),
                    new Supplier(new List<SuppOrder>
                    {
                        new SuppOrder(
                            null,
                            new RandomEmpiric(false, new List<RandomData>
                            {
                                new RandomData(5, 10, "SecondOrder11",0.4),
                                new RandomData(10, 50, "SecondOrder12",0.3),
                                new RandomData(50, 70, "SecondOrder13",0.2),
                                new RandomData(70, 80, "SecondOrder14",0.06),
                                new RandomData(80, 95, "SecondOrder15",0.04)
                            },
                            new List<int> { random.Next(), random.Next(), random.Next(), random.Next(), random.Next(), random.Next() }),
                            SuppOrder.TypeOrder.First15Weeks,
                            100, 200, 150, random.Next()),
                        new SuppOrder(
                            null,
                            new RandomEmpiric(false, new List<RandomData>
                            {
                                new RandomData(5, 10, "SecondOrder21",0.2),
                                new RandomData(10, 50, "SecondOrder22",0.4),
                                new RandomData(50, 70, "SecondOrder23",0.3),
                                new RandomData(70, 80, "SecondOrder24",0.06),
                                new RandomData(80, 95, "SecondOrder25",0.04)
                            },
                            new List<int> { random.Next(), random.Next(), random.Next(), random.Next(), random.Next(), random.Next() }),
                            SuppOrder.TypeOrder.From16Week,
                            100, 200, 150, random.Next())
                    })
                },
                new Customer(
                    new RandomBase(new RandomData(50, 101, "TlmiceCus"), random.Next(), true),
                    new RandomBase(new RandomData(60, 251, "BrzCus"), random.Next(), true),
                    new RandomEmpiric(true, new List<RandomData>
                    {
                        new RandomData(30, 60, "Svet1Cus",0.2),
                        new RandomData(60, 100,"Svet2Cus",0.4),
                        new RandomData(100, 140,"Svet3Cus",0.3),
                        new RandomData(140, 160,"Svet4Cus",0.1)
                    },
                    new List<int> { random.Next(), random.Next(), random.Next(), random.Next(), random.Next() }),
                    0.3),
                0.0, 0.2, 0.3, 0.25);
            Weeks = weeks;
            RandomB = new RandomBase(new RandomData(0, 100, "PercentageRandom"), random.Next(), false);
            statistic = new Statistic.Statistic();
            customCon = new List<int>();
            if (strategy == Strategy.StrategyCustom) LoadFromFile(customPath);
        }




        public override void AfterReplication()
        {
            double valueToDisplay = statistic.Day;
            statistic.Whole += statistic.Day;
            double value2ToDisplay = statistic.Whole;
            count++;
            int valueCount = count;
            if (Stop)
            {
                OnUpdateChart?.Invoke(value2ToDisplay, valueCount);
                return;
            }
            if (!OneTime)
            {
                if (count > AfterPerc)
                {
                    if (count % EveryX == 0)
                    {
                        OnUpdateChart?.Invoke(value2ToDisplay, valueCount);
                    }
                }
            }
        }

        public override void AfterSimulation()
        {

        }

        public override void BeforeReplication()
        {
            statistic.Day = 0;
            wareHouse.DayPay = 0;
            wareHouse.BrakePads = 0;
            wareHouse.Headlights = 0;
            wareHouse.ShockAbsorbers = 0;
        }

        public override void BeforeSimulation()
        {
            statistic.Whole = 0;
            count = 0;

        }

        public override void Replication()
        {
            switch (strategy)
            {
                case Strategy.StrategyA:
                    ReplicationStrategyA();
                    break;
                case Strategy.StrategyB:
                    ReplicationStrategyB();
                    break;
                case Strategy.StrategyC:
                    ReplicationStrategyC();
                    break;
                case Strategy.StrategyD:
                    ReplicationStrategyD();
                    break;
                case Strategy.StrategyCustom:
                    ReplicationStrategyCustom();
                    break;
                default:
                    ReplicationStrategyA();
                    break;
            }
        }
        private void Add(SuppOrder suppOrder)
        {
            if (suppOrder.DeliverOrder(RandomB))
            {
                wareHouse.BrakePads += suppOrder.BrakePads;
                wareHouse.ShockAbsorbers += suppOrder.ShockAbsorbers;
                wareHouse.Headlights += suppOrder.Headlights;
            }
        }
        private void ReplicationStrategyA()
        {
            for (int i = 0; i < Weeks && !Stop; i++)
            {
                for (int j = 0; j < 7 && !Stop; j++)
                {
                    wareHouse.DayPay = 0;
                    if (j == 0)
                    {
                        if (i < 10)
                        {
                            SuppOrder suppOrder = wareHouse.Suppliers[0].GetOrder(SuppOrder.TypeOrder.First10Weeks);
                            Add(suppOrder);
                        }
                        else
                        {
                            SuppOrder suppOrder = wareHouse.Suppliers[0].GetOrder(SuppOrder.TypeOrder.From11Week);
                            Add(suppOrder);
                        }

                    }
                    else if (j == 4)
                    {
                        TakeAway();
                    }


                    wareHouse.AddToDayPay();
                    statistic.Day += wareHouse.DayPay;
                    if (OneTime)
                    {
                        OneTimeReplicationUpdate(wareHouse.DayPay, j, statistic.Day);
                    }
                }
            }
        }

        private void OneTimeReplicationUpdate(double wdp, int dayW, double sum)
        {

            UpdateOneChart?.Invoke(wdp, dayW, sum);
        }
        private void ReplicationStrategyB()
        {
            for (int i = 0; i < Weeks && !Stop; i++)
            {
                for (int j = 0; j < 7 && !Stop; j++)
                {
                    wareHouse.DayPay = 0;
                    if (j == 0)
                    {
                        if (i < 15)
                        {
                            SuppOrder suppOrder = wareHouse.Suppliers[1].GetOrder(SuppOrder.TypeOrder.First15Weeks);
                            Add(suppOrder);
                        }
                        else
                        {
                            SuppOrder suppOrder = wareHouse.Suppliers[1].GetOrder(SuppOrder.TypeOrder.From16Week);
                            Add(suppOrder);
                        }

                    }
                    else if (j == 4)
                    {
                        TakeAway();
                    }

                    wareHouse.AddToDayPay();
                    statistic.Day += wareHouse.DayPay;
                    if (OneTime)
                    {
                        OneTimeReplicationUpdate(wareHouse.DayPay, j, statistic.Day);
                    }
                }
            }
        }

        private void ReplicationStrategyD()
        {
            for (int i = 0; i < Weeks && !Stop; i++)
            {
                for (int j = 0; j < 7 && !Stop; j++)
                {
                    wareHouse.DayPay = 0;
                    if (j == 0)
                    {
                        if (i % 2 == 1)
                        {
                            if (i < 10)
                            {
                                SuppOrder suppOrder = wareHouse.Suppliers[0].GetOrder(SuppOrder.TypeOrder.First10Weeks);
                                Add(suppOrder);
                            }
                            else
                            {
                                SuppOrder suppOrder = wareHouse.Suppliers[0].GetOrder(SuppOrder.TypeOrder.From11Week);
                                Add(suppOrder);
                            }
                        }
                        else
                        {
                            if (i < 15)
                            {
                                SuppOrder suppOrder = wareHouse.Suppliers[1].GetOrder(SuppOrder.TypeOrder.First15Weeks);
                                Add(suppOrder);
                            }
                            else
                            {
                                SuppOrder suppOrder = wareHouse.Suppliers[1].GetOrder(SuppOrder.TypeOrder.From16Week);
                                Add(suppOrder);
                            }
                        }

                    }
                    else if (j == 4)
                    {
                        TakeAway();
                    }

                    wareHouse.AddToDayPay();
                    statistic.Day += wareHouse.DayPay;
                    if (OneTime)
                    {
                        OneTimeReplicationUpdate(wareHouse.DayPay, j, statistic.Day);
                    }
                }
            }
        }

        private void ReplicationStrategyC()
        {
            for (int i = 0; i < Weeks && !Stop; i++)
            {
                for (int j = 0; j < 7 && !Stop; j++)
                {
                    wareHouse.DayPay = 0;
                    if (j == 0)
                    {
                        if (i % 2 == 0)
                        {
                            if (i < 10)
                            {
                                SuppOrder suppOrder = wareHouse.Suppliers[0].GetOrder(SuppOrder.TypeOrder.First10Weeks);
                                Add(suppOrder);
                            }
                            else
                            {
                                SuppOrder suppOrder = wareHouse.Suppliers[0].GetOrder(SuppOrder.TypeOrder.From11Week);
                                Add(suppOrder);
                            }
                        }
                        else
                        {
                            if (i < 15)
                            {
                                SuppOrder suppOrder = wareHouse.Suppliers[1].GetOrder(SuppOrder.TypeOrder.First15Weeks);
                                Add(suppOrder);
                            }
                            else
                            {
                                SuppOrder suppOrder = wareHouse.Suppliers[1].GetOrder(SuppOrder.TypeOrder.From16Week);
                                Add(suppOrder);
                            }
                        }

                    }
                    else if (j == 4)
                    {
                        TakeAway();
                    }

                    wareHouse.AddToDayPay();
                    statistic.Day += wareHouse.DayPay;
                    if (OneTime)
                    {
                        OneTimeReplicationUpdate(wareHouse.DayPay, j, statistic.Day);
                    }
                }
            }
        }

        private void ReplicationStrategyCustom()
        {

            int index = 0;
            int customSupp = 0;
            int customSh = 0;
            int customBr = 0;
            int customHe = 0;
            for (int i = 0; i < Weeks && !Stop; i++)
            {
                customSupp = customCon[index];
                customSh = customCon[index + 1];
                customBr = customCon[index + 2];
                customHe = customCon[index + 3];
                index += 4;

                for (int j = 0; j < 7 && !Stop; j++)
                {
                    wareHouse.DayPay = 0;

                    if (j == 0)
                    {
                        if (customSupp == 0)
                        {
                            if (i < 10)
                            {
                                SuppOrder suppOrder = wareHouse.Suppliers[0].GetOrder(SuppOrder.TypeOrder.First10Weeks);
                                AddCustom(customSh, customBr, customHe, suppOrder);
                            }
                            else
                            {
                                SuppOrder suppOrder = wareHouse.Suppliers[0].GetOrder(SuppOrder.TypeOrder.From11Week);
                                AddCustom(customSh, customBr, customHe, suppOrder);
                            }
                        }
                        else
                        {
                            if (i < 15)
                            {
                                SuppOrder suppOrder = wareHouse.Suppliers[1].GetOrder(SuppOrder.TypeOrder.First15Weeks);
                                AddCustom(customSh, customBr, customHe, suppOrder);
                            }
                            else
                            {
                                SuppOrder suppOrder = wareHouse.Suppliers[1].GetOrder(SuppOrder.TypeOrder.From16Week);
                                AddCustom(customSh, customBr, customHe, suppOrder);
                            }
                        }
                    }

                    if (j == 4)
                    {
                        TakeAway();
                    }

                    wareHouse.AddToDayPay();
                    statistic.Day += wareHouse.DayPay;
                    if (OneTime)
                    {
                        OneTimeReplicationUpdate(wareHouse.DayPay, j, statistic.Day);
                    }
                }
            }
        }
        private void LoadFromFile(string? customPath)
        {
            string filePath = customPath ?? System.IO.Path.Combine(AppContext.BaseDirectory, "custom.txt");
            if (!System.IO.File.Exists(filePath))
            {
                throw new Exception("Súbor sa nenašiel.");
            }
            var lines = System.IO.File.ReadAllLines(filePath);
            if (lines.Length < Weeks) throw new FormatException("Plán musí obsahovať riadok pre každý týždeň.");
            customCon = new List<int>(120);
            for (int i = 0; i < Weeks && !Stop; i++)
            {
                var parts = lines[i]
                            .Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length != 4) throw new FormatException("Riadok plánu musí obsahovať dodávateľa a tri množstvá.");
                if (parts.Length == 4)
                {
                    if (!int.TryParse(parts[0], out int supplier) || supplier < 0 || supplier > 1
                        || parts.Skip(1).Any(value => !int.TryParse(value, out int amount) || amount < 0))
                    {
                        throw new FormatException("Dodávateľ musí byť 0 alebo 1 a množstvá nezáporné celé čísla.");
                    }
                    customCon.Add(supplier);
                    customCon.Add(int.Parse(parts[1]));
                    customCon.Add(int.Parse(parts[2]));
                    customCon.Add(int.Parse(parts[3]));
                }
            }
        }

        private void AddCustom(int shocks, int brakes, int lights, SuppOrder suppOrder)
        {
            suppOrder.ShockAbsorbers = shocks;
            suppOrder.BrakePads = brakes;
            suppOrder.Headlights = lights;
            Add(suppOrder);
        }


        private void TakeAway()
        {
            int brakepads = wareHouse.Customer.BrakePads();
            int shockabsorbers = wareHouse.Customer.ShockAbsorbers();
            int headLights = wareHouse.Customer.Headlights();
            int count = 0;
            if (wareHouse.BrakePads - brakepads < 0)
            {
                count += Math.Abs(wareHouse.BrakePads - brakepads);
                wareHouse.BrakePads = 0;
            }
            else
            {
                wareHouse.BrakePads -= brakepads;
            }


            if (wareHouse.ShockAbsorbers - shockabsorbers < 0)
            {
                count += Math.Abs(wareHouse.ShockAbsorbers - shockabsorbers);
                wareHouse.ShockAbsorbers = 0;
            }
            else
            {
                wareHouse.ShockAbsorbers -= shockabsorbers;
            }

            if (wareHouse.Headlights - headLights < 0)
            {
                count += Math.Abs(wareHouse.Headlights - headLights);
                wareHouse.Headlights = 0;
            }
            else
            {
                wareHouse.Headlights -= headLights;
            }

            wareHouse.DayPay += (count * wareHouse.Customer.Fine);
        }
    }
}
