using System;
using System.Collections.Generic;
using DelaunatorSharp;

struct Vec2
{
    public float x;
    public float y;

    public Vec2(float x, float y)
    {
        this.x = x;
        this.y = y;
    }

    // Vec2 , Vec2
    public static Vec2 operator +(Vec2 a, Vec2 b)
    {
        return new Vec2(a.x + b.x, a.y + b.y);
    }

    public static Vec2 operator -(Vec2 a, Vec2 b)
    {
        return new Vec2(a.x - b.x, a.y - b.y);
    }

    public static Vec2 operator /(Vec2 a, Vec2 b)
    {
        return new Vec2(a.x / b.x, a.y / b.y);
    }

    public static Vec2 operator *(Vec2 a, Vec2 b)
    {
        return new Vec2(a.x * b.y, a.y * b.y);
    }

    // Vec2 , Int
    public static Vec2 operator +(Vec2 a, float b)
    {
        return new Vec2(a.x + b, a.y + b);
    }

    public static Vec2 operator -(Vec2 a, float b)
    {
        return new Vec2(a.x - b, a.y - b);
    }

    public static Vec2 operator /(Vec2 a, float b)
    {
        return new Vec2(a.x / b, a.y / b);
    }

    public static Vec2 operator *(Vec2 a, float b)
    {
        return new Vec2(a.x * b, a.y * b);
    }

    public float Length()
    {
        return (this.x * this.x) + (this.y * this.y);
    }

    public Vec2 Normalized()
    {
        return this / this.Length();
    }

    public static float Dot(Vec2 a, Vec2 b)
    {
        return (a.x * b.x) + (a.y * b.y);
    }

    public static Vec2 Abs(Vec2 v)
    {
        return new Vec2(Math.Abs(v.x), Math.Abs(v.y));
    }
}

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
            Vec2 cellPos = new Vec2(cx, cy) + Rand2D(seed, cx, cy);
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

    private static Vec2 Rand2D(int seed, int x, int y)
    {
        // Mix coordinates and seed using large primes to break grid alignment
        uint h = (uint)seed;
        h ^= (uint)x * 374761393U;
        h ^= (uint)y * 668265263U;

        // Scramble bits for X (MurmurHash3 finaliser)
        h ^= h >> 16;
        h *= 2246822519U;
        h ^= h >> 13;
        h *= 3266489917U;
        h ^= h >> 16;

        // Convert upper 24 bits to a uniform float in [0.0, 1.0)
        float rx = (h >> 8) * (1.0f / 16777216.0f);

        // Scramble again for Y
        h ^= h >> 16;
        h *= 2246822519U;
        h ^= h >> 13;
        h *= 3266489917U;
        h ^= h >> 16;

        float ry = (h >> 8) * (1.0f / 16777216.0f);

        return new Vec2(rx, ry);
    }
}
