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

namespace NumericDiffirence
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        int n = 20;

        public MainWindow()
        {
            InitializeComponent();

            Loaded += (s, e) =>
            {
                Execute();
            };
        }

        public void Execute()
        {
            double h = 1.0 / n;

            List<double> x = new List<double>(n);
            List<double> y = new List<double>(n);
            List<double> dyn = Enumerable.Repeat(0.0, n).ToList();
            List<double> d2yn = Enumerable.Repeat(0.0, n).ToList();
            List<double> dye = new List<double>(n);
            List<double> d2ye = new List<double>(n);

            for(int i = 0; i < n; i++)
            {
                x.Add(i * h);
                y.Add(Function(x[i]));
                dye.Add(FunctionDiv(x[i]));
                d2ye.Add(FunctionDiv2(x[i]));
            }

            dyn[0] = (-3 * y[0] + 4 * y[1] - y[2]) / (2 * h);
            dyn[n - 1] = (y[n - 3] - 4 * y[n - 2] + 3 * y[n - 1]) / (2 * h);

            d2yn[0] = (12 * y[0] - 30 * y[1] + 24 * y[2] - 6 * y[3]) / (6 * h * h);
            d2yn[n - 1] = (-6 * y[n - 4] + 24 * y[n - 3] - 30 * y[n - 2] + 12 * y[n - 1]) / (6 * h * h);

            for(int i = 1; i < n - 1; ++i)
            {
                dyn[i] = (y[i + 1] - y[i - 1]) / (2 * h);
            }

            for(int i = 1; i < n - 1; ++i)
            {
                d2yn[i] = (y[i + 1] - 2 * y[i] + y[i - 1]) / (h * h);
            }

            WpfPlot1.Plot.Clear();
            var yx = WpfPlot1.Plot.Add.Scatter(GetCoordinates(x, y), ScottPlot.Color.FromColor(System.Drawing.Color.Blue));
            yx.LegendText = "y";
            var dynx = WpfPlot1.Plot.Add.Scatter(GetCoordinates(x, dyn), ScottPlot.Color.FromColor(System.Drawing.Color.Red));
            dynx.LegendText = "y\' (numeric)";
            var d2ynx = WpfPlot1.Plot.Add.Scatter(GetCoordinates(x, d2yn), ScottPlot.Color.FromColor(System.Drawing.Color.IndianRed));
            d2ynx.LegendText = "y\'' (numeric)";
            var dyex = WpfPlot1.Plot.Add.Scatter(GetCoordinates(x, dye), ScottPlot.Color.FromColor(System.Drawing.Color.Green));
            dyex.LegendText = "y\' (exact)";
            var d2yex = WpfPlot1.Plot.Add.Scatter(GetCoordinates(x, d2ye), ScottPlot.Color.FromColor(System.Drawing.Color.GreenYellow));
            d2yex.LegendText = "y\'\' (exact)";
            WpfPlot1.Plot.Axes.AutoScale();
            WpfPlot1.Plot.ShowLegend();
            WpfPlot1.Refresh();

        }

        public double Newton(double x, List<double> X, int n) // n - степень полинома
        {
            double sum = Function(X[0]);

            for(int i = 0; i < n; ++i)
            {
                double prod = 1;
                for(int j = 0; j < n; ++j)
                {
                    prod *= (x - X[j]);
                }
                sum += prod * Newton(x, X, n - 1);
            }

            return sum;
        }

        public static Func<double, double> Function = (x) => x * Math.Sinh(x);

        public static Func<double, double> FunctionDiv = (x) => Math.Sinh(x) + x * Math.Cosh(x);

        public static Func<double, double> FunctionDiv2 = (x) => 2 * Math.Cosh(x) + x * Math.Sinh(x);

        public static List<ScottPlot.Coordinates> GetCoordinates(IList<double> x, IList<double> y)
        {
            List<ScottPlot.Coordinates> cords = [];
            for(int i = 0; i < x.Count; ++i)
            {
                cords.Add(new ScottPlot.Coordinates(x[i], y[i]));
            }
            return cords;
        }

        private void DicrementBtn_Click(object sender, RoutedEventArgs e)
        {
            n = Math.Max(20, n - 1);
            Execute();
        }

        private void IncrementBtn_Click(object sender, RoutedEventArgs e)
        {
            n = Math.Min(50, n + 1);

            Execute();
        }
    }
}