using System;

public class HydroErosion
{
    /// <summary>
    /// Rain Constant
    /// </summary>
    const double Kr = 0.01;
    /// <summary>
    /// Solubility Constant
    /// </summary>
    const double Ks = 0.1;
    /// <summary>
    /// Evaporation Coefficent
    /// </summary>
    const double Ke = 0.05;
    /// <summary>
    /// Sediment Capacity
    /// </summary>
    const double Kc = 1.0;

    static int Mod(int x, int m) { return ErosionUtil.Mod(x, m); }
    
    public static double[] Erode(double[] H, int iteration, bool trace = false)
    {
        long L = H.Length;

        if (trace) Console.WriteLine($"L: {L}, iter: {iteration}");

        double[] W = new double[L];
        double[] M = new double[L];
        double[] deltaW = new double[L];
        double[] deltaM = new double[L];

        int N = (int)Math.Sqrt(L);

        for (int i = 0; i < iteration; i++)
        {
            // Step 1: Rain

            for (int r = 0; r < L; r++) {
                W[r] += Kr;
            }

            // Step 2: Erode

            for (int s = 0; s < L; s++) {
                double sediment = (Ks * W[s]);
                H[s] -= sediment;
                M[s] += sediment;
            }

            for (int y = 0; y < N; y++)
            {
                for (int x = 0; x < N; x++)
                {
                    // Position index
                    int p = y * N + x;
                    int pos_n = Mod(y - 1, N) * N + Mod(x, N);
                    int pos_w = Mod(y, N) * N + Mod(x - 1, N);
                    int pos_s = Mod(y + 1, N) * N + Mod(x, N);
                    int pos_e = Mod(y, N) * N + Mod(x + 1, N);

                    // Height values
                    double h  = H[p];
                    double hn = H[pos_n];
                    double hw = H[pos_w];
                    double hs = H[pos_s];
                    double he = H[pos_e];

                    // Water values
                    double w  = W[p];
                    double wn = W[pos_n];
                    double ww = W[pos_w];
                    double ws = W[pos_s];
                    double we = W[pos_e];

                    // Total Altitude
                    double a  = w  + h;
                    double an = wn + hn;
                    double aw = ww + hw;
                    double aa = ws + hs;
                    double ae = we + he;

                    // Delta Altitude comapred to A
                    double dtot = 0;

                    double dn = a - an;
                    double dw = a - aw;
                    double ds = a - aa;
                    double de = a - ae;

                    int count = 0;
                    if (dn > 0) { dtot += dn; count++; }
                    if (dw > 0) { dtot += dw; count++; }
                    if (ds > 0) { dtot += ds; count++; }
                    if (de > 0) { dtot += de; count++; }
                    if (count == 0 || w <= 0) continue;

                    double deltaA = dtot / count;

                    double totalWaterOut = Math.Min(w, deltaA);
                    double waterFactor = totalWaterOut / dtot;
                    double sedimentRatio = M[p] / w;

                    double capacity = Kc * w;
                    if (M[p] < capacity)
                    {
                        double eroded =Math.Min(capacity - M[p], Ks * totalWaterOut);
                        H[p] -= eroded;
                        M[p] += eroded;
                    }

                    if (dn > 0)
                    {
                        double dw_n = waterFactor * dn;
                        double dm_n = dw_n * sedimentRatio;
                        deltaW[pos_n] += dw_n; deltaW[p] -= dw_n;
                        deltaM[pos_n] += dm_n; deltaM[p] -= dm_n;
                    }
                    if (dw > 0)
                    {
                        double dw_w = waterFactor * dw;
                        double dm_w = dw_w * sedimentRatio;
                        deltaW[pos_w] += dw_w; deltaW[p] -= dw_w;
                        deltaM[pos_w] += dm_w; deltaM[p] -= dm_w;
                    }
                    if (ds > 0)
                    {
                        double dw_s = waterFactor * ds;
                        double dm_s = dw_s * sedimentRatio;
                        deltaW[pos_s] += dw_s; deltaW[p] -= dw_s;
                        deltaM[pos_s] += dm_s; deltaM[p] -= dm_s;
                    }
                    if (de > 0)
                    {
                        double dw_e = waterFactor * de;
                        double dm_e = dw_e * sedimentRatio;
                        deltaW[pos_e] += dw_e; deltaW[p] -= dw_e;
                        deltaM[pos_e] += dm_e; deltaM[p] -= dm_e;
                    }
                }
            }
            
            for (int k = 0; k < L; k++)
            {
                W[k] += deltaW[k];
                M[k] += deltaM[k];
            }

            Array.Clear(deltaW);
            Array.Clear(deltaM);
            Array.Clear(W);
            Array.Clear(M);

            // Step 4: Evaporate

            for (int e = 0; e < L; e++) {
                W[e] *= (1.0 - Ke);
                double m_Max = Kc * W[e];
                double depot = Math.Max(0.0, M[e] - m_Max);
                M[e] -= depot;
                H[e] += depot;
            }
        }

        return H;
    }
}