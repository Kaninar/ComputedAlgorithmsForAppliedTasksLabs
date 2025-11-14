using System.Collections.ObjectModel;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace CalculatorSLAE;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }
    int N;
    int M;
    private void btnInitMatrix_Click(object sender, RoutedEventArgs e)
    {
        if(!int.TryParse(rows.Text, out N))
        {
            MessageBox.Show("Значение рядов введено неправильно.");
            return;
        }

        if(!int.TryParse(cols.Text, out M))
        {
            MessageBox.Show("Значение колонок введено неправильно.");
            return;
        }

        ++N;

        Matrix.Columns.Clear();

        for(int i = 0; i < N; i++)
        {
            var col = new DataGridTextColumn
            {
                Binding = new Binding($"[{i}].Value"),
                Width = new DataGridLength(1, DataGridLengthUnitType.Star),
            };
            Matrix.Columns.Add(col);
        }

        var matrixData = new ObservableCollection<ObservableCollection<MatrixCell>>();
        for(int i = 0; i < M; i++)
        {
            var row = new ObservableCollection<MatrixCell>();
            for(int j = 0; j < N; j++)
            {
                row.Add(new MatrixCell { Value = 0 });
            }
            matrixData.Add(row);
        }

        Matrix.ItemsSource = matrixData;
    }

    private void btnRandomFill_Click(object sender, RoutedEventArgs e)
    {

    }

    private void btnClear_Click(object sender, RoutedEventArgs e)
    {
        Matrix.Items.Clear();
        Matrix.Items.Refresh();
    }

    private static readonly Regex _regex = new Regex("[0-9]+");
    private static bool IsTextAllowed(string text)
    {
        return !_regex.IsMatch(text);
    }

    private void rows_PreviewTextInput(object sender, TextCompositionEventArgs e)
    {
        e.Handled = IsTextAllowed(e.Text);
    }

    private void cols_PreviewTextInput(object sender, TextCompositionEventArgs e)
    {
        e.Handled = IsTextAllowed(e.Text);
    }

    private void btnCaltulate_Click(object sender, RoutedEventArgs e)
    {
        var values = GetMatrixFromDataGrid();

        double[] a = new double[M-1];
        double[] b = new double[M];
        double[] c = new double[M-1];
        double[] A = new double[N];
        double[] B = new double[N];
        double[] d = new double[M];
        double[] x = new double[M];
        for(int i = 0; i < M; i++)
        {
            d[i] = values[M - 1, i];
        }

        for(int i = 0; i < N-1; i++)
        {
            b[i] = values[i, i];
        }

        for(int i = 0; i < M-1; i++)
        {
            a[i] = values[i, i+1];
        }

        for(int i = 1; i < M; i++)
        {
            c[i-1] = values[i, i-1];
        }

        A[0] = c[0] / b[0];
        B[0] = d[0] / b[0];

        for(int i = 1; i < M - 1; i++)
        {
            A[i] = c[i] / (b[i] - a[i - 1] * A[i - 1]);
            B[i] = (d[i] - a[i - 1] * B[i - 1]) / (b[i] - a[i - 1] * A[i - 1]);
        }

        x[M - 1] = B[M - 1];

        for(int i = M - 1 - 1; i >= 0; --i)
        {
            x[i] = B[i] - A[i] * x[i + 1];
        }

        MessageBox.Show(String.Join("\t", x));
    }

    public int[,] GetMatrixFromDataGrid()
    {
        if(Matrix.ItemsSource is ObservableCollection<ObservableCollection<MatrixCell>> matrixData)
        {
            int rows = matrixData.Count;
            int cols = matrixData[0].Count;
            int[,] result = new int[rows, cols];

            for(int i = 0; i < rows; i++)
            {
                for(int j = 0; j < cols; j++)
                {
                    result[i, j] = matrixData[i][j].Value;
                }
            }
            return result;
        }
        return null;
    }
}