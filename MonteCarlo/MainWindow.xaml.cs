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

namespace MonteCarlo
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            Calculate();
        }

        void Calculate()
        {
            List<List<double>> t = [
                // m=5
                [ 0.046910077, 0.230765345, 0.500000000, 0.769234655, 0.953089923 ],
                // m=7
                [ 0.025446044, 0.129234407, 0.297077424, 0.500000000, 0.702922576, 0.870765593, 0.974553956 ],
                // m=9
                [ 0.015919880, 0.081934446, 0.193314284, 0.337873288, 0.500000000, 0.662126712, 0.806685716, 0.918065554, 0.984080120 ],
                // m=11
                [ 0.010885671, 0.056468700, 0.134923997, 0.240451935, 0.365228422, 0.500000000, 0.634771578, 0.759548065, 0.865076003, 0.943531300, 0.989114329 ]
            ];

            List<List<double>> A = [
                // m=5
                [ 0.118463443, 0.239314335, 0.284444444, 0.239314335, 0.118463443 ],
                // m=7
                [ 0.064742483, 0.139852696, 0.190915025, 0.208979592, 0.190915025, 0.139852696, 0.064742483 ],
                // m=9
                [ 0.040637194, 0.090324080, 0.130305348, 0.156173539, 0.165119678, 0.156173539, 0.130305348, 0.090324080, 0.040637194 ],
                // m=11
                [ 0.027834284, 0.062790185, 0.093145105, 0.116596882, 0.131402272, 0.136462543, 0.131402272, 0.116596882, 0.093145105, 0.062790185, 0.027834284 ]
            ];

            int layers = 3;
            double a =;
            double b = 0;
            Random rnd = new();
            int L = 3;
            int[] N = [10, 100, 1000];
            for(int l = 0; l < L; ++l)
            {
                List<double> x = new(N[l]);
                int M = 0;
                double S = 0;
                for(int i = 0; i < N[l]; ++i)
                {
                    double value = rnd.NextDouble();
                    x.Add(value);
                    M += IsWithinRange(value) ? 1 : 0;
                    S += 
                }
            }
        }

        bool IsWithinRange(double x)
        {
            double[] c = [0.1, 1.05, 2.0];
            return c.Select(number => Math.Pow(x / number, 2)).Sum() <= 1;
        }

        Func<double, double> Function = (x) =>
        {
            (double aStart, double aEnd) = (-5, 5);
            double ah = (aEnd - aStart) / 2.0;
            (double bStart, double bEnd) = (0.5, 4);
            double bh = (bEnd - bStart) / 2.0;
            double sum = 0;
            for(int i = 0; i < 3; ++i)
            {
                sum += Math.Pow();
            }
            return 0;
        };
    }
}