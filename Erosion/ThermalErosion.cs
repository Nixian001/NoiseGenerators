using System;
using System.Numerics;

public class ThermalErosion
{
    const double c = 0.25;

    public static double[] Erode(double[] sourceValues, int iterations)
    {
        int N = (int)Math.Floor(Math.Sqrt(sourceValues.Length));
        double T = 4.0 / N; // Stop trying to be smart airhead!

        double[] deltas = new double[sourceValues.Length];

        for (int i = 0; i < iterations; i++)
        {
            for (int y = 0; y < N; y++)
            {
                for (int x = 0; x < N; x++)
                {
                    int pos_n = Mod(y - 1, N) * N + Mod(x, N);
                    int pos_w = Mod(y, N) * N + Mod(x - 1, N);
                    int pos_s = Mod(y + 1, N) * N + Mod(x, N);
                    int pos_e = Mod(y, N) * N + Mod(x + 1, N);

                    double h  = sourceValues[y * N + x];
                    double hn = sourceValues[pos_n];
                    double hw = sourceValues[pos_w];
                    double hs = sourceValues[pos_s];
                    double he = sourceValues[pos_e];

                    double dn = h - hn;
                    double dw = h - hw;
                    double ds = h - hs;
                    double de = h - he;

                    double dmax = 0;
                    
                    if (dn > dmax) dmax = dn;
                    if (dw > dmax) dmax = dw;
                    if (ds > dmax) dmax = ds;
                    if (de > dmax) dmax = de;

                    if (dmax < T) continue;

                    double dtot = 0;

                    if (dn > T) dtot += dn;
                    if (dw > T) dtot += dw;
                    if (ds > T) dtot += ds;
                    if (de > T) dtot += de;

                    if (dn > T) { deltas[pos_n] += c * (dmax - T) * (dn / dtot); }
                    if (dw > T) { deltas[pos_w] += c * (dmax - T) * (dw / dtot); }
                    if (ds > T) { deltas[pos_s] += c * (dmax - T) * (ds / dtot); }
                    if (de > T) { deltas[pos_e] += c * (dmax - T) * (de / dtot); }

                    deltas[y * N + x] -= c * (dmax - T);
                }
            }

            for (int d = 0; d < sourceValues.Length; d++)
            {
                sourceValues[d] += deltas[d];
            }

            Array.Clear(deltas);
        }

        return sourceValues;
    }

    private static int Mod(int x, int m)
    {
        if (x < m && x >= 0) return x;

        if (x == -1) return m - 1;
        else return 0;
    }
}