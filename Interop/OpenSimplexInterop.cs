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
        float pertubationScale)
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

        double[] height = new double[comb.Length];
        for (int u = 0; u < w; u++)
        {
            double s = (double)u / w;
            for (int v = 0; v < h; v++)
            {
                double t = (double)v / h;
                double ss = s + 0.2 * OpenSimplex.Noise2(seed, s * pertubationScale, t * pertubationScale);
                double tt = t + 0.2 * OpenSimplex.Noise2(seed, s * pertubationScale, t * pertubationScale);

                int xx = Mod((int)(ss * w), w);
                int yy = Mod((int)(tt * h), h);

                height[v * w + u] = comb[yy * w + xx];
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
