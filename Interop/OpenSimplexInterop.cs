using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices.JavaScript;
using Noise;
using Noise.Util;

public partial class NoiseInterface
{
    [JSExport]
    public static double[] GetOpenSimplexArea(int seed, float x, float y, int w, int h, float scale)
    {
        List<float> values = new List<float>();
        for (int i = 0; i < w; i++)
        for (int j = 0; j < h; j++)
        {
            values.Add(OpenSimplex.Noise2((long)seed, x + i * scale, y + j * scale));
        }
        float[] tmp = values.ToArray();
        return Array.ConvertAll(tmp, x => (double)x);
    }

    [JSExport]
    public static double[] GetVoronoiArea(int seed, float x, float y, int w, int h, float scale)
    {
        List<float> values = new List<float>();
        for (int i = 0; i < w; i++)
        for (int j = 0; j < h; j++)
        {
            values.Add(VoronoiNoise.SampleVoronoiPoint(seed, x + i * scale, y + j * scale));
        }
        float[] tmp = values.ToArray();
        return Array.ConvertAll(tmp, x => (double)x);
    }

    [JSExport]
    public static double[] GenerateCombinedNoise(
        int seed, 
        float x, float y, 
        int w, int h, float scale, 
        int simplexIterations, float proportion,
        float pertubationScale, float pertubationRange)
    {
        #region Simplex Generation
        double[] simplexValues = new double[w * h];
        double ctrl = 0;

        for (int i = 0; i < simplexIterations; i++)
        {
            double pow = Math.Pow(2, i);
            double freq = scale * pow;
            double amp = 1 / pow;

            double[] temp_v = GetOpenSimplexArea(seed, x, y, w, h, (float)freq);

            ctrl += amp;

            for (int j = 0; j < temp_v.Length;j++)
            {
                double norm = (temp_v[j] + 1) / 2.0;
                simplexValues[j] += norm * amp;
            }

            NextSeed(ref seed);
        }

        for (int i = 0; i < simplexValues.Length; i++)
        {
            simplexValues[i] /= ctrl;
        }
        #endregion

        #region Voronoi Generation

        double[] voronoiValues = GetVoronoiArea(seed, x, y, w, h, scale);

        #endregion

        #region Combine

        double[] comb = new double[voronoiValues.Length];

        for (int i = 0; i < voronoiValues.Length; i++)
        {
            double sprop = proportion;
            double vprop = 1 - proportion;
            comb[i] = (sprop * simplexValues[i]) + (vprop * voronoiValues[i]);
        }

        #endregion

        NextSeed(ref seed);

        Func<double, double, double, double> lerp = delegate (double a, double b, double t)
        {
            return a + t * (b - a);
        };

        double[] height = new double[comb.Length];
        for (int u = 0; u < w; u++)
        {
            for (int v = 0; v < h; v++)
            {
                double ss = u + (pertubationRange * w) * OpenSimplex.Noise2(seed, u * pertubationScale, v * pertubationScale);
                double tt = v + (pertubationRange * h) * OpenSimplex.Noise2(seed, u * pertubationScale + 1.5, v * pertubationScale + 6.7);

                // Bilinear interpolation
                int floored_tt = (int)Math.Floor(tt);
                int floored_ss = (int)Math.Floor(ss);

                int x0 = Mod(floored_ss, w);
                int x1 = Mod(floored_ss + 1, w);
                int y0 = Mod(floored_tt, h);
                int y1 = Mod(floored_tt + 1, h);

                double tl = comb[y0 * w + x0];
                double tr = comb[y0 * w + x1];
                double bl = comb[y1 * w + x0];
                double br = comb[y1 * w + x1];

                double tt_ratio = tt - Math.Truncate(tt);
                double ss_ratio = ss - Math.Truncate(ss);
                
                double top = lerp(tl, tr, ss_ratio);
                double bot = lerp(bl, br, ss_ratio);

                height[v * w + u] = lerp(top, bot, tt_ratio);
            }
        }

        return height;
    }

    private static int Mod(int x, int m)
    {
        return ((x % m) + m) % m;
    }

    private static void NextSeed(ref int seed)
    {
        seed ^= seed << 7;
        seed ^= seed >> 9;
        seed ^= seed << 8;
    }
}
