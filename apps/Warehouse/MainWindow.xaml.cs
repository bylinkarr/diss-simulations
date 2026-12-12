using DISS_SEM1_Neupauer.SimulatedCore;
using LiveCharts;
using LiveCharts.Wpf;
using Microsoft.Win32;
using System.ComponentModel;
using System.IO;
using System.Windows;

namespace DISS_SEM1_Neupauer
{
    public partial class MainWindow : Window
    {
        private LineSeries lineSeries;
        private LineSeries lineSeries2;
        private WareHouseCore? core;
        private Task? simulationTask;
        private bool closing;

        public MainWindow()
        {
            InitializeComponent();
            lineSeries = new LineSeries { Values = new ChartValues<double>(), Fill = System.Windows.Media.Brushes.Transparent, PointGeometrySize = 3 };
            lineSeries2 = new LineSeries { Values = new ChartValues<double>(), Fill = System.Windows.Media.Brushes.Transparent, PointGeometrySize = 3 };
            ChartReplications.Series = new SeriesCollection { lineSeries };
            OneChart.Series = new SeriesCollection { lineSeries2 };
            OneChart.Visibility = Visibility.Hidden;
            ChartReplications.AxisY[0].LabelFormatter = value => value.ToString("F2");
            OneChart.AxisY[0].LabelFormatter = value => value.ToString("F2");
        }

        private async void Button_Click(object sender, RoutedEventArgs e)
        {
            await StartSimulation(false);
        }

        private async void Button_Click_1(object sender, RoutedEventArgs e)
        {
            await StartSimulation(true);
        }

        private async Task StartSimulation(bool oneTime)
        {
            if (simulationTask != null && !simulationTask.IsCompleted) return;
            try
            {
                if (!int.TryParse(countReplications.Text, out int replications) || replications <= 0
                    || !int.TryParse(percentage.Text, out int percentageValue) || percentageValue < 0 || percentageValue >= 100
                    || !int.TryParse(everyX.Text, out int every) || every <= 0
                    || !int.TryParse(Weeks.Text, out int weeks) || weeks <= 0)
                {
                    throw new ArgumentException("Zadaj kladné počty, interval výpisu a percento od 0 do 99.");
                }
                int? seed = null;
                if (!string.IsNullOrWhiteSpace(Seed.Text))
                {
                    if (!int.TryParse(Seed.Text, out int value)) throw new ArgumentException("Seed musí byť celé číslo.");
                    seed = value;
                }
                int count = oneTime ? 1 : replications;
                core = new WareHouseCore(weeks, GetStrategy(), (int)(percentageValue / 100.0 * count), every, oneTime, seed,
                    Path.GetFullPath(CustomPath.Text, AppContext.BaseDirectory));
                lineSeries.Values.Clear();
                lineSeries2.Values.Clear();
                ChartReplications.AxisX[0].Labels = new List<string>();
                OneChart.AxisX[0].Labels = new List<string>();
                ChartReplications.Visibility = oneTime ? Visibility.Hidden : Visibility.Visible;
                OneChart.Visibility = oneTime ? Visibility.Visible : Visibility.Hidden;
                Result.Content = "—";
                core.OnUpdateChart = (sum, completed) => Dispatcher.Invoke(() =>
                {
                    lineSeries.Values.Add(sum / completed);
                    ChartReplications.AxisX[0].Labels.Add(completed.ToString());
                    Result.Content = (sum / completed).ToString("F3");
                });
                core.UpdateOneChart = (cost, day, total) => Dispatcher.Invoke(() =>
                {
                    lineSeries2.Values.Add(cost);
                    OneChart.AxisX[0].Labels.Add(lineSeries2.Values.Count.ToString());
                    Result.Content = total.ToString("F3");
                });
                SetRunning(true);
                WareHouseCore runningCore = core;
                simulationTask = Task.Run(() => runningCore.Simulate(count));
                await simulationTask;
                if (!oneTime && runningCore.CompletedReplications > 0)
                {
                    Result.Content = runningCore.AverageCost.ToString("F3");
                }
                RunStatus.Text = $"{(runningCore.Stop ? "Zastavené" : "Dokončené")} · {runningCore.CompletedReplications} replikácií";
            }
            catch (Exception error)
            {
                RunStatus.Text = "Simulácia sa nespustila alebo skončila chybou";
                MessageBox.Show(this, error.Message, "Simulácia skladu", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            finally { SetRunning(false); }
        }

        private void SetRunning(bool running)
        {
            SettingsPanel.IsEnabled = !running;
            StartButton.IsEnabled = !running;
            OneButton.IsEnabled = !running;
            StopButton.IsEnabled = running;
            if (running) RunStatus.Text = "Simulácia prebieha…";
        }

        private WareHouseCore.Strategy GetStrategy()
        {
            if (StrategyB.IsChecked == true) return WareHouseCore.Strategy.StrategyB;
            if (StrategyC.IsChecked == true) return WareHouseCore.Strategy.StrategyC;
            if (StrategyD.IsChecked == true) return WareHouseCore.Strategy.StrategyD;
            if (StrategyCustom.IsChecked == true) return WareHouseCore.Strategy.StrategyCustom;
            return WareHouseCore.Strategy.StrategyA;
        }

        private void Stop(object sender, RoutedEventArgs e)
        {
            if (core != null) core.Stop = true;
        }

        private void ChoosePlan_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog { Filter = "Textový plán (*.txt)|*.txt|Všetky súbory (*.*)|*.*" };
            if (dialog.ShowDialog(this) == true) CustomPath.Text = dialog.FileName;
        }

        private async void Window_Closing(object? sender, CancelEventArgs e)
        {
            if (closing || simulationTask == null || simulationTask.IsCompleted) return;
            e.Cancel = true;
            core!.Stop = true;
            try { await simulationTask; } catch { }
            closing = true;
            Close();
        }
    }
}
