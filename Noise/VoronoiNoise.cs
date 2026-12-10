using System;
using System.Collections.Generic;
using DelaunatorSharp;
using Noise;
using Noise.Util;

public partial class VoronoiNoise
{
    public static float SampleVoronoiPoint(int seed, float x, float y)
    {
        int bcx = (int)Math.Floor(x);
        int bcy = (int)Math.Floor(y);

        float d1 = float.MaxValue; // Nearest feature point
        float d2 = float.MaxValue; // Second nearest feature point

        for (int i = -1; i <= 1; i++)
        for (int j = -1; j <= 1; j++)
        {
            int cx = bcx + i;
            int cy = bcy + j;
            Vec2 cellPos = new Vec2(cx, cy) + NoiseUtil.Rand2D(seed, cx, cy);
            Vec2 diff = cellPos - new Vec2(x, y);

            // Paper's fast squared distance metric (page 4: d = dx^2 + dy^2)
            float distSq = diff.x * diff.x + diff.y * diff.y;

            if (distSq < d1)
            {
                d2 = d1;
                d1 = distSq;
            }
            else if (distSq < d2)
            {
                d2 = distSq;
            }
        }

        // Paper's coefficients: c1 = -1, c2 = 1 (creates ridges & valleys, 0 at borders)
        return Math.Clamp(d2 - d1, 0f, 1f);
    }
}
