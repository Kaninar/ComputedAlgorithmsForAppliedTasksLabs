using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Approximation;

class GaussianSolve
{
    public static List<double> Solve(List<List<double>> A, List<double> B)
    {
        int size = A.Count;
        List<List<double>> a = A;
        List<double> b = B;
        List<double> X = Enumerable.Repeat<double>(0, size).ToList();

        for(int i = 0; i < size; ++i)
        {
            var divider = a[i][i];

            for(int j = i; j < size; ++j)
            {
                a[i][j] /= divider;
            }
            b[i] /= divider;

            for(int j = i + 1; j < size; ++j)
            {
                var multiplier = a[j][i];

                for(int k = i; k < size; ++k)
                {
                    a[j][k] -= a[i][k] * multiplier;
                }

                b[j] -= b[i] * multiplier;
            }
        }

        for(int i = size - 1; i >= 0; --i)
        {
            X[i] = b[i];
            for(int j = size - 1; j > i; --j)
            {
                X[i] -= X[j] * a[i][j];
            }
        }

        return X;
    }
}
