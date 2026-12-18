using System;
using System.Numerics;
using System.Runtime.ExceptionServices;
using System.Threading.Tasks;


public class ThermalErosion
{
    static int Mod(int x, int m) { return ErosionUtil.Mod(x, m); }

    public static double[] Erode(double[] sourceValues, int iterations, double c, double Tdom, bool trace = false)
    {
        int N = (int)Math.Floor(Math.Sqrt(sourceValues.Length));
        double T = Tdom / N; // Stop trying to be smart airhead!

        double[] deltas = new double[sourceValues.Length];
        double[] S = new double[sourceValues.Length];
        double[] epsilon = new double[iterations];

        Console.WriteLine($"Started Thermal Erosion");
        int t = 0;
        for (int i = 0; i < iterations; i++)
        {
            Parallel.For(0, N, y =>
            {
                for (int x = 0; x < N; x++)
                {
                    int p = y * N + x;
                    int pos_n = Mod(y - 1, N) * N + Mod(x, N);
                    int pos_w = Mod(y, N) * N + Mod(x - 1, N);
                    int pos_s = Mod(y + 1, N) * N + Mod(x, N);
                    int pos_e = Mod(y, N) * N + Mod(x + 1, N);

                    double h  = sourceValues[p];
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

                    if (trace) S[p] = dmax;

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

                    deltas[p] -= c * (dmax - T);
                }
            });

            for (int d = 0; d < sourceValues.Length; d++)
            {
                sourceValues[d] += deltas[d];
            }


            if (trace)
            {
                double mean_s = 0.0000001;

                for (int ij = 0; ij < sourceValues.Length; ij++)
                {
                    mean_s += S[ij];
                }
                mean_s *= (double)1/(double)(N*N);

                double sigmaS = 0;
                for (int xy = 0; xy < sourceValues.Length; xy++)
                {
                    double diff = S[xy] - mean_s;
                    sigmaS += (diff * diff);
                }

                sigmaS = Math.Sqrt(sigmaS / (double)(N * N));
                epsilon[i] = sigmaS / mean_s;

                t++;
                if (t == 50)
                {
                    t = 0;
                    Console.WriteLine($"Iteration: {i+1}/{iterations} ({((float) i+1.0f / (float) iterations) * 100}%)");
                }
            }

            Array.Clear(deltas);
        }

        if (trace) Console.WriteLine(string.Join(",", epsilon));

        return sourceValues;
    }
}