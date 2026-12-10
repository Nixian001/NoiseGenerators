using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices.JavaScript;
using Noise;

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
}
