using System.ComponentModel;
using Diss.Randomization;

using LiveCharts.Wpf;
using LiveCharts;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using DISS_SEM2_Neupauer.Furniture;
using System.Collections.ObjectModel;
using System.Globalization;


namespace DISS_SEM2_Neupauer
{

    public partial class MainWindow : Window
    {
        private LineSeries lineSeries;
        private Task? simulationTask;
        private bool closing;
        private FurnitureCore? core;
        private int replications = 0;
        private int perc = 0;
        private int every = 0;
        private Dictionary<string, Label> frontLabels;
        private Action<double> timeAc;

        public ObservableCollection<Carpenter> Carpenters { get; set; } = new ObservableCollection<Carpenter>();
        public ObservableCollection<Order> Orders { get; set; } = new ObservableCollection<Order>();
        public ObservableCollection<Place> Places { get; set; } = new ObservableCollection<Place>();


        public MainWindow()
        {
            InitializeComponent();
            DataContext = this;
            lineSeries = new LineSeries
            {
                Values = new ChartValues<double>(),
                PointGeometrySize = 5,
                StrokeThickness = 2,
                Fill = System.Windows.Media.Brushes.Transparent
            };

            ChartReplications.Series = new SeriesCollection { lineSeries };

            ChartReplications.Visibility = Visibility.Hidden;
            ChartReplications.AxisY[0].LabelFormatter = value => value.ToString("F3");
            frontLabels = new Dictionary<string, Label>
            {
                { "OrderFront", Label_OrderFront },
                { "FreePlaces", Label_FreePlaces },
                { "CarpeterA", Label_CarpeterA },
                { "CarpeterB", Label_CarpeterB },
                { "CarpeterC", Label_CarpeterC },
                { "PackingUpFront", Label_PackingUpFront },
                { "CutFront", Label_CutFront },
                { "PandVFront", Label_PandVFront },
                { "PickingUpFront", Label_PickingUpFront },
                { "MaterialFront", Label_MaterialFront },

            };
            timeAc = (time) =>
            {
                Dispatcher.Invoke(() =>
                {
                    ActualTime.Content = FormatSimulatedTime(time);

                });
            };

        }


        private async void Button_Click(object sender, RoutedEventArgs e)
        {
            if (!ReadSettings()) return;
            replications = Convert.ToInt32(countReplications.Text);
            perc = (int)((Convert.ToInt32(percentage.Text) / 100.0) * replications);
            every = Convert.ToInt32(everyX.Text);
            core = new FurnitureCore(119520, null, null, 0, 0, (int)(Convert.ToInt32(countA.Text)), (int)(Convert.ToInt32(countB.Text)), (int)(Convert.ToInt32(countC.Text)), perc, every, false, ReadSeed());

            core.OnUpdateChart = (average) =>
            {

                Dispatcher.Invoke(() =>
                {
                    lineSeries.Values.Add(average);
                    var values = lineSeries.Values.Cast<double>();
                    double min = values.Min();
                    double max = values.Max();

                    if (min == max)
                    {
                        min -= 2;
                        max += 2;
                    }
                    double padding = (max - min) * 0.1;
                    min -= padding;
                    max += padding;
                    if (ChartReplications.AxisY[0].MinValue != min)
                        ChartReplications.AxisY[0].MinValue = min;
                    if (ChartReplications.AxisY[0].MaxValue != max)
                        ChartReplications.AxisY[0].MaxValue = max;

                    ChartReplications.AxisX[0].Labels.Add(core.CompletedReplications.ToString());
                });
            };



            core.OnReplicationStatistic = (averageOrder, averageOrderNotfinished, averateGroupA, averageGroupB, averageGroupC) =>
            {

                Dispatcher.Invoke(() =>
                {
                    Result.Content = averageOrder;
                    AverageNotFinishedOrders.Content = averageOrderNotfinished;
                    ListCarpentersA.Text = averateGroupA;
                    ListCarpentersB.Text = averageGroupB;
                    ListCarpentersC.Text = averageGroupC;
                });
            };


            ChartReplications.Visibility = Visibility.Visible;
            ClearCharts();
            await RunSimulation(core, replications);


        }

        private void Stop(object sender, RoutedEventArgs e)
        {
            if (core != null) { core.Stop = true; core.Freeze = false; }
        }

        private async void Button_Click_1(object sender, RoutedEventArgs e)
        {
            if (!ReadSettings()) return;
            int cA = (int)(Convert.ToInt32(countA.Text));
            int cb = (int)(Convert.ToInt32(countB.Text));
            int cC = (int)(Convert.ToInt32(countC.Text));
            int sleep = (int)(Convert.ToInt32(SleepSlider.Value));
            double step = StepSlider.Value;


            core = new FurnitureCore(119520, timeAc, null, sleep, step, cA, cb, cC, 1, 1, true, ReadSeed());

            core.OnCarpenterChange = (carperter) =>
            {
                Dispatcher.Invoke(() =>
                {
                    var isThere = Carpenters.FirstOrDefault(c => c.Id == carperter.Id);

                    if (isThere == null)
                    {
                        Carpenters.Add(carperter);
                    }
                    else
                    {
                        int index = Carpenters.IndexOf(isThere);

                        Carpenters[index] = carperter;
                        Carpe.ItemsSource = null;
                        Carpe.ItemsSource = Carpenters;
                    }
                });
            };

            core.OnOrderChange = (order) =>
            {
                Dispatcher.Invoke(() =>
                {
                    var isThere = Orders.FirstOrDefault(c => c.Id == order.Id);

                    if (isThere == null)
                    {
                        Orders.Add(order);
                    }
                    else
                    {
                        int index = Orders.IndexOf(isThere);
                        Orders[index] = order;
                        Orde.ItemsSource = null;
                        Orde.ItemsSource = Orders;
                    }
                });
            };
            core.OnPlaceChange = (place) =>
            {
                Dispatcher.Invoke(() =>
                {
                    var isThere = Places.FirstOrDefault(c => c.Id == place.Id);

                    if (isThere == null)
                    {
                        Places.Add(place);
                    }
                    else
                    {
                        int index = Places.IndexOf(isThere);
                        Places[index] = place;
                        Place.ItemsSource = null;
                        Place.ItemsSource = Places;
                    }
                });
            };

            core.OnFrontChange = (size, name) =>
            {
                Dispatcher.Invoke(() =>
                {
                    if (frontLabels.TryGetValue(name, out Label? label))
                    {
                        label.Content = size.ToString();
                    }
                });
            };

            core.OnStatisticOneUpdate = (stats, pA, pB, pC) =>
            {
                Dispatcher.Invoke(() =>
                {
                    Label_AvgandIS.Content = stats;
                    Label_GroupPercentageA.Content = (pA * 100).ToString("F2") + " %";
                    Label_GroupPercentageB.Content = (pB * 100).ToString("F2") + "%";
                    Label_GroupPercentageC.Content = (pC * 100).ToString("F2") + "%"; ;

                });
            };

            core.OnTimeUpdate = (time) =>
            {
                Dispatcher.Invoke(() =>
                {
                    ActualTime.Content = FormatSimulatedTime(time);

                });
            };
            ClearCharts();
            MainTabs.SelectedIndex = 1;
            await RunSimulation(core, 1);
        }

        private void ClearCharts()
        {
            Result.Content = "—";
            AverageNotFinishedOrders.Content = "—";
            ListCarpentersA.Text = ListCarpentersB.Text = ListCarpentersC.Text = "";
            lineSeries.Values.Clear();
            ChartReplications.AxisX[0].Labels = new List<string>();
            Carpenters.Clear(); Orders.Clear(); Places.Clear();
            foreach (Label label in frontLabels.Values) label.Content = "0";
            Label_GroupPercentageA.Content = Label_GroupPercentageB.Content = Label_GroupPercentageC.Content = "—";
            Label_AvgandIS.Content = "—";
            ActualTime.Content = "—";
        }

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            if (core == null) return;
            core.Freeze = !core.Freeze;
            PauseButton.Content = core.Freeze ? "Pokračovať" : "Pozastaviť";
        }


        private void SleepSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (Label_Sleep != null)
            {
                Label_Sleep.Content = e.NewValue;
                if (core != null)
                {
                    core.SetSysEvent((double)Convert.ToDouble(Label_Step.Content), (int)(Convert.ToInt32(Label_Sleep.Content)));
                }
            }
        }

        private void StepSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (Label_Step != null)
            {
                Label_Step.Content = e.NewValue;
                if (core != null)
                {
                    core.SetSysEvent(StepSlider.Value, (int)(Convert.ToInt32(SleepSlider.Value)));
                }
            }
        }
        private int? ReadSeed()
        {
            return string.IsNullOrWhiteSpace(Seed.Text) ? null : int.Parse(Seed.Text);
        }

        private bool ReadSettings()
        {
            if (simulationTask != null && !simulationTask.IsCompleted) return false;
            if (!int.TryParse(countReplications.Text, out int count) || count <= 0
                || !int.TryParse(percentage.Text, out int percent) || percent < 0 || percent >= 100
                || !int.TryParse(everyX.Text, out int interval) || interval <= 0
                || !int.TryParse(countA.Text, out int a) || a <= 0
                || !int.TryParse(countB.Text, out int b) || b <= 0
                || !int.TryParse(countC.Text, out int c) || c <= 0
                || (!string.IsNullOrWhiteSpace(Seed.Text) && !int.TryParse(Seed.Text, out _)))
            {
                MessageBox.Show(this, "Počty a interval výpisu musia byť kladné čísla, percento od 0 do 99 a seed celé číslo.", "Parametre simulácie");
                return false;
            }
            return true;
        }

        private async Task RunSimulation(FurnitureCore runningCore, int count)
        {
            SettingsPanel.IsEnabled = StartButton.IsEnabled = OneButton.IsEnabled = false;
            StopButton.IsEnabled = PauseButton.IsEnabled = true;
            RunStatus.Text = "Simulácia prebieha…";
            try
            {
                simulationTask = Task.Run(() => runningCore.Simulate(count));
                await simulationTask;
                RunStatus.Text = $"{(runningCore.Stop ? "Zastavené" : "Dokončené")} · {runningCore.CompletedReplications} replikácií";
            }
            catch (Exception error)
            {
                RunStatus.Text = "Simulácia skončila chybou";
                MessageBox.Show(this, error.Message, "Výroba nábytku", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                SettingsPanel.IsEnabled = StartButton.IsEnabled = OneButton.IsEnabled = true;
                StopButton.IsEnabled = PauseButton.IsEnabled = false;
                PauseButton.Content = "Pozastaviť";
            }
        }

        private async void Window_Closing(object? sender, CancelEventArgs e)
        {
            if (closing || simulationTask == null || simulationTask.IsCompleted) return;
            e.Cancel = true;
            core!.Stop = true;
            core.Freeze = false;
            try { await simulationTask; } catch { }
            closing = true;
            Close();
        }

        public string FormatSimulatedTime(double time)
        {
            const int minutesPerDay = 480;
            const int minutesPerWeek = 5 * minutesPerDay;

            int totalWeeks = (int)(time / minutesPerWeek) + 1;

            double remainingAfterWeeks = time % minutesPerWeek;
            int dayOfWeek = (int)(remainingAfterWeeks / minutesPerDay) + 1;

            double minutesInDay = remainingAfterWeeks % minutesPerDay;
            int hour = 6 + (int)(minutesInDay / 60);
            int minute = (int)(minutesInDay % 60);

            double fractionalMinute = minutesInDay % 1;
            int second = (int)(fractionalMinute * 60);

            string[] days = { "Pondelok", "Utorok", "Streda", "Štvrtok", "Piatok" };
            string dayName = dayOfWeek >= 1 && dayOfWeek <= 5 ? days[dayOfWeek - 1] : "Neznámy deň";

            return $"Týždeň {totalWeeks}, {dayName}, {hour:D2}:{minute:D2}:{second:D2}";
        }
    }
}
