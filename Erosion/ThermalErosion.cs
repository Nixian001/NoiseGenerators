using System;

public class ThermalErosion
{
    const double c = 0.25;

    public static double[] Erode(double[] sourceValues, int iterations)
    {
        int N = (int)Math.Floor(Math.Sqrt(sourceValues.Length));
        double T = 4.0 / N; // Stop trying to be smart airhead!

        double[] deltas = new double[sourceValues.Length];

        Func<double[], int, int, double[]> getDis = delegate(double[] values, int x, int y)
        {
            double[] returns = new double[4];
            double h = values[y * N + x];

            double h1 = values[Mod(y - 1, N) * N + Mod(x    , N)]; // North
            double h2 = values[Mod(y    , N) * N + Mod(x - 1, N)]; // West
            double h3 = values[Mod(y + 1, N) * N + Mod(x    , N)]; // South
            double h4 = values[Mod(y    , N) * N + Mod(x + 1, N)]; // East

            returns = [h - h1, h - h2, h - h3, h - h4];

            return returns;
        };

        for (int i = 0; i < iterations; i++)
        {
            for (int x = 0; x < N; x++)
            {
                for (int y = 0; y < N; y++)
                {
                    double[] dis = getDis(sourceValues, x, y);
                    double h = sourceValues[y * N + x];

                    double dmax = 0;
                    foreach (double di in dis)
                    {
                        if (di > dmax) dmax = di;
                    }
                    if (dmax < T) continue;

                    double dtot = 0;
                    foreach (double di in dis)
                    {
                        if (di > T) dtot += di;
                    }

                    int[] dirs = [
                        Mod(y - 1, N) * N + Mod(x, N),
                        Mod(y, N) * N + Mod(x - 1, N),
                        Mod(y + 1, N) * N + Mod(x, N),
                        Mod(y, N) * N + Mod(x + 1, N),
                    ];

                    double[] his = [
                        sourceValues[dirs[0]], // North
                        sourceValues[dirs[1]], // West
                        sourceValues[dirs[2]], // South
                        sourceValues[dirs[3]], // East
                    ];

                    for (int j = 0; j < 4; j++)
                    {

                        double hi = his[j];
                        double di = dis[j];
                        if (di <= T) continue;
                        int loc = dirs[j];

                        deltas[loc] += c * (dmax - T) * (di / dtot);
                    }

                    deltas[y * N + x] -= c * (dmax - T);
                }
            }

            for (int d = 0; d < N*N; d++)
            {
                sourceValues[d] += deltas[d];
            }
            Array.Clear(deltas);
        }

        return sourceValues;
    }

    private static int Mod(int x, int m)
    {
        return ((x % m) + m) % m;
    }
}