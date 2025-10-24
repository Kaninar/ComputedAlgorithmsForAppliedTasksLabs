using ScottPlot;
using ScottPlot.DataSources;
using ScottPlot.Plottables;
using System;
using System.Net.Http;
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

namespace DihotomyWPF
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            Loaded += (s, e) =>
            {
                Random random = new();
                double l, j, k, m;
                l = random.Next(0, 4);
                k = random.Next(0, 4);
                j = random.Next(0, 4);
                m = random.Next(0, 4);

                Dihotomy.Init(l, k, j, m);
                Newtone.Init(l, k, j, m);
                WpfPlot1.Plot.ShowAxesAndGrid();
                WpfPlot1.Plot.PlottableList.Add(new FunctionPlot(new FunctionSource(Dihotomy.Function)) { MinX = 0, MaxX = 1 });
                WpfPlot1.Plot.Add.Scatter(Dihotomy.Execute(0, 1), ScottPlot.Color.FromColor(System.Drawing.Color.Red));
                WpfPlot1.Plot.Add.Scatter(Newtone.Execute(1, 0.1), ScottPlot.Color.FromColor(System.Drawing.Color.Green));
                WpfPlot1.Plot.Axes.AutoScale();
                WpfPlot1.Refresh();
            };
        }
    }

    public class Dihotomy
    {
        private static Dihotomy instance;

        protected static double l, k, j, m;

        private Dihotomy()
        {
            var random = new Random();

            l = random.Next(0, 3) + random.NextDouble();
            k = random.Next(0, 3) + random.NextDouble();
            j = random.Next(0, 3) + random.NextDouble();
            m = random.Next(0, 3) + random.NextDouble();
        }

        private Dihotomy(double l, double k, double j, double m)
        {
            Dihotomy.l = l;
            Dihotomy.k = k;
            Dihotomy.j = j;
            Dihotomy.m = m;
        }

        public static void Init()
        {
            instance = new Dihotomy();
        }

        public static void Init(double l, double k, double j, double m)
        {
            instance = new Dihotomy(l, k, j, m);
        }

        public static Coordinates Execute(double a, double b)
        {
            double epsilon = 0.001;
            int max_iteration_number = 1000;
            int iteration = 0;
            double halfway;
            while(((b - a) / 2) > epsilon && iteration <= max_iteration_number)
            {
                halfway = (a + b) / 2.0;
                if(Function(halfway) == 0)
                {
                    return new Coordinates(halfway, Function(halfway));
                }

                if(Function(a) * Function(halfway) < 0)
                {
                    b = halfway;
                }
                else
                {
                    a = halfway;
                }

                iteration++;
            }

            halfway = (b + a) / 2;
            return new Coordinates(halfway, Function(halfway));
        }

        public static IEnumerable<Coordinates> GetChartCoordinates(IEnumerable<double> x)
        {
            foreach(double number in x)
            {
                yield return new Coordinates(number, Function(number));
            }
        }

        public static double Function(double x) => Math.Pow(Math.Exp(x) - Math.Exp(-x) / 2, j) - Math.Pow(Math.Cos(Math.PI * Math.Pow(x, m)), k);
    }

    public class Newtone
    {
        private static Newtone instance;

        protected static double l, k, j, m;

        private Newtone()
        {
            var random = new Random();

            l = random.Next(0, 3) + random.NextDouble();
            k = random.Next(0, 3) + random.NextDouble();
            j = random.Next(0, 3) + random.NextDouble();
            m = random.Next(0, 3) + random.NextDouble();
        }

        private Newtone(double l, double k, double j, double m)
        {
            Newtone.l = l;
            Newtone.k = k;
            Newtone.j = j;
            Newtone.m = m;
        }

        public static void Init()
        {
            instance = new Newtone();
        }

        public static void Init(double l, double k, double j, double m)
        {
            instance = new Newtone(l, k, j, m);
        }

        public static Coordinates Execute(double a, double b)
        {
            double point = 0; 
            double epsilon = 0.001;
            int max_iteration_number = 1000;
            int iteration = 0;
            while((Math.Abs(b - a)) > epsilon && iteration <= max_iteration_number)
            {
                point = b - (b - a) * Function(b) / (Function(b) - Function(a));
                iteration++;
            }
            return new Coordinates(point, Function(point));
        }

        public static double Function(double x) => Math.Pow(Math.Exp(x) - Math.Exp(-x) / 2, j) - Math.Pow(Math.Cos(Math.PI * Math.Pow(x, m)), k);
    }
}