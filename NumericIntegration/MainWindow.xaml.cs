using ScottPlot.Interactivity.UserActionResponses;
using System.Windows;

namespace NumericIntegration
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            Execute();
        }

        public void Execute()
        {
            double a = 0;
            double b = 2;
            int m = 5; //up  to 100
            double h = (b - a) / m;
            double x = a + h / 2.0;

            double y = 0;
            for(; 0 < m--; y += Function(x), x += (double)h)
                ;

            y *= h;
        }

        public static Func<double, double> Function = (x) => (x * x - 1) * Math.Exp(-2 * x);
        public static Func<double, double> Function2d = (x) => 2 * Math.Exp(-2 * x) * (2 * x * x - 4 * x - 1);

        private void DicrementBtn_Click(object sender, RoutedEventArgs e)
        {

        }

        private void IncrementBtn_Click(object sender, RoutedEventArgs e)
        {

        }
    }

    public static class MiddleSquares
    {
        public static (double y, double epsilon) Calculate(double a, double b, double m, Func<double, double> function)
        {
            double h = (b - a) / m;
            double x = a + h / 2.0;

            double y = 0;
            for(; 0 < m--; y += function(x), x += (double)h)
                ;

            y *= h;

            return (y, 0);
        }
    }

    public sealed class Gaussian
    {
        public static (double y, double epsilon) Calculate(double a, double b, double m, Func<double, double> function)
        {
            double h = (a + b) / m;
            double x = a;
            double xi = x + h;
            double I = 0;
            for(; 0 < m--; I += , x+=h)
        }
    }
}