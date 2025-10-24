using ScottPlot;
using ScottPlot.DataSources;
using ScottPlot.Plottables;
using ScottPlot.Rendering.RenderActions;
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

namespace Approximation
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
            Calsulate();

            Loaded += (s,e) => {
                Calsulate();
            };
        }

        public void Calsulate()
        {
            int a = 0,
                b = 1;

            double h = 1.0 / n;

            List<double> x = Enumerable.Range(0, n).Select(num => num * h).ToList();

            List<List<double>> A = new(n);

            for(int i = 0; i < n; i++)
            {
                A.Add(new List<double>(n));

                for(int j = 0; j < n; j++)
                {
                    A[i].Add(x.Sum(num => Math.Pow(num, i + j)));
                }
            }
                
            List<double> B = new(n);

            for(int i = 0; i < n; i++)
            {
                B.Add(x.Sum(num => Math.Pow(num , i) * Function(num)));
            }

            var ass = GaussianSolve.Solve(A, B);
            var result = new List<double>();
        
            for(int i = 0; i < n; i++)
            {
                double sum = 0;

                for(int j = 0; j < n; j++) 
                {
                    sum += ass[j] * Math.Pow(x.ElementAt(i),j);
                }

                result.Add(sum);
            }

            WpfPlot1.Plot.Clear();
            var org = WpfPlot1.Plot.Add.ScatterLine(GetCoordinates(x, x.Select(num => Function(num)).ToList()), ScottPlot.Color.FromColor(System.Drawing.Color.Blue));
            org.LineWidth = 5;
            var aprox = WpfPlot1.Plot.Add.Scatter(GetCoordinates(x, result), ScottPlot.Color.FromColor(System.Drawing.Color.Red));
            aprox.LineWidth = 2;
            WpfPlot1.Refresh();
        }

        public Func<double, double> Function = Math.Exp;

        public double b(int k, int l, IEnumerable<double> x)
        {
            double sum = 0;
            for(int i = 0; i <= l; i++)
                sum += Math.Pow(x.ElementAt(i), k + l);

            return sum;
        }

        private void DicrementBtn_Click(object sender, RoutedEventArgs e)
        {
            n = Math.Max(20, n - 1);
            Calsulate();
        }

        private void IncrementBtn_Click(object sender, RoutedEventArgs e)
        {
            n = Math.Min(50, n + 1);

            Calsulate();
        }

        public static List<ScottPlot.Coordinates> GetCoordinates(IList<double> x, IList<double> y)
        {
            List<ScottPlot.Coordinates> cords = [];
            for(int i = 0; i < x.Count; ++i)
            {
                cords.Add(new ScottPlot.Coordinates(x[i], y[i]));
            }
            return cords;
        }
    }
}