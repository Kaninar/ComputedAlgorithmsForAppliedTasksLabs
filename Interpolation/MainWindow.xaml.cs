using ScottPlot;
using System.Windows;

namespace Interpolation;

public partial class MainWindow : Window
{
    int _nFrom = 20;
    int _nTo = 100;
    int n;

    public MainWindow()
    {
        InitializeComponent();

        Interpolation.Init();
        n = _nFrom;
        Loaded += (s, e) =>
        {
            Draw();
        };
    }

    public void Draw()
    {
        WpfPlot1.Plot.Clear();

        double h = 1.0 / n;
        List<(double X, double Y)> table = [];
        List<double> epsilonList = [];
        List<Coordinates> newtoneCords = []; 
        List<Coordinates> yCords = []; 

        for(int i = 0; i <= n; ++i)
        {
            double x = i * h;
            double y = Interpolation.Function(x);

            table.Add((x, y));
        }
        
        WpfPlot1.Plot.Add.Scatter(table.Select(r => new ScottPlot.Coordinates(r.X, r.Y)).ToList());

        for(int i = 0; i <= n - 2; ++i)
        {
            double x = (i + 0.5) * h;
            
            double igr = Interpolation.Function(x);
            yCords.Add(new(x, igr));

            double P = Interpolation.NewtonFunction(table, x, i, h);
            newtoneCords.Add(new(x, P));


            double epsilon = Math.Abs(igr - P);
            epsilonList.Add(epsilon);
        }

        double maxEpsilon = epsilonList.Max();
        double mean = epsilonList.Average();
        double standartDeviation = Math.Sqrt(epsilonList.Average(r => Math.Pow(mean - r, 2)));


        var nw = WpfPlot1.Plot.Add.Scatter(yCords, ScottPlot.Color.FromColor(System.Drawing.Color.Green));
        nw.LegendText = "y";
        nw.LineWidth = 0;

        var ig = WpfPlot1.Plot.Add.Scatter(newtoneCords, ScottPlot.Color.FromColor(System.Drawing.Color.Red));
        ig.LegendText = "Ньютон";
        ig.LineWidth = 0;

        WpfPlot1.Plot.Axes.AutoScale();
        WpfPlot1.Refresh();
    }

    public class Interpolation
    {
        private static Interpolation instance;

        protected static double l, k, j, m;

        private Interpolation()
        {
            var random = new Random();

            l = random.Next(0, 3) + random.NextDouble();
            k = random.Next(0, 3) + random.NextDouble();
            j = random.Next(0, 3) + random.NextDouble();
            m = random.Next(0, 3) + random.NextDouble();
        }

        private Interpolation(double l, double k, double j, double m)
        {
            Interpolation.l = l;
            Interpolation.k = k;
            Interpolation.j = j;
            Interpolation.m = m;
        }

        public static void Init()
        {
            instance = new Interpolation();
        }

        public static void Init(double l, double k, double j, double m)
        {
            instance = new Interpolation(l, k, j, m);
        }

        public static void Execute()
        {
            int nFrom = 20;
            int nTo = 100;

            for(double n = nFrom; n <= nTo; ++n)
            {
                double h = 1.0 / n;
                List<(double X, double Y)> table = [];
                List<double> epsilonList = [];

                for(int i = 0; i <= n; ++i)
                {
                    double x = i * h;
                    double y = Function(x);

                    table.Add((x, y));
                }

                for(int i = 0; i <= n - 2; ++i)
                {
                    double x = (i + 0.5) * h;
                    double igr = Function(x);
                    double P = NewtonFunction(table, x, i, h);
                    double epsilon = Math.Abs(igr - P);

                    epsilonList.Add(epsilon);
                }

                double maxEpsilon = epsilonList.Max();
                double mean = epsilonList.Average();
                double standartDeviation = Math.Sqrt(epsilonList.Average(r => Math.Pow(mean - r, 2)));

                Console.WriteLine($"Максимальная погрешность (n = {n}): {maxEpsilon}");
                Console.WriteLine($"Среднеквадратичная погрешность (n = {n}): {standartDeviation}\n");
            }
        }

        public static double NewtonFunction(List<(double X, double Y)> table, double x, int index, double h)
        {
            double firstDifference = (table[index + 1].Y - table[index].Y) / h;
            double secondDifference = (table[index + 2].Y - 2 * table[index + 1].Y + table[index].Y) / (2 * Math.Pow(h, 2));

            return table[index].Y + (x - table[index].X) * firstDifference + (x - table[index].X) * (x - table[index + 1].X) * secondDifference;
        }

        public static double Function(double x) => Math.Pow(Math.Sin(Math.PI * Math.Pow(x, 1 / m)), k);
    }

    private void DicrementBtn_Click(object sender, RoutedEventArgs e)
    {
        n = n-- < _nFrom ? _nFrom : n;
        Draw();
    }

    private void IncrementBtn_Click(object sender, RoutedEventArgs e)
    {
        n = n++ > _nTo ? _nTo : n;
        Draw();

    }
}