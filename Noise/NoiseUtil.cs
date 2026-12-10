using System;

namespace Noise.Util
{
    public class NoiseUtil
    {
        public static Vec2 Rand2D(int seed, int x, int y)
        {
            // Mix coordinates and seed using large primes to break grid alignment
            uint h = (uint)seed;
            h ^= (uint) x * 374761393U;
            h ^= (uint) y * 668265263U;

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

        public static Vec2 Rand2D(int seed, Vec2 v)
        {
            // Mix coordinates and seed using large primes to break grid alignment
            uint h = (uint)seed;
            h ^= (uint) (v.x * 374761393U);
            h ^= (uint) (v.y * 668265263U);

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
    
    public struct Vec2
        {
            public float x;
            public float y;

            public Vec2(float x, float y)
            {
                this.x = x;
                this.y = y;
            }

            public Vec2(Vec2 v) { this = v; }

            #region Operators
            // Vec2 , Vec2
            public static Vec2 operator +(Vec2 a, Vec2 b) { return new Vec2(a.x + b.x, a.y + b.y); }
            public static Vec2 operator -(Vec2 a, Vec2 b) { return new Vec2(a.x - b.x, a.y - b.y); }
            public static Vec2 operator *(Vec2 a, Vec2 b) { return new Vec2(a.x * b.y, a.y * b.y); }
            public static Vec2 operator /(Vec2 a, Vec2 b) { return new Vec2(a.x / b.x, a.y / b.y); }

            // Vec2 , float
            public static Vec2 operator +(Vec2 a, float b) { return new Vec2(a.x + b, a.y + b); }
            public static Vec2 operator -(Vec2 a, float b) { return new Vec2(a.x - b, a.y - b); }
            public static Vec2 operator /(Vec2 a, float b) { return new Vec2(a.x / b, a.y / b); }
            public static Vec2 operator *(Vec2 a, float b) { return new Vec2(a.x * b, a.y * b); }
            #endregion

            public float Length() { return (this.x * this.x) + (this.y * this.y); }
            public Vec2 Normalized() { return this / this.Length(); }
            public static float Dot(Vec2 a, Vec2 b) { return (a.x * b.x) + (a.y * b.y); }
            public static Vec2 Abs(Vec2 v) { return new Vec2(Math.Abs(v.x), Math.Abs(v.y)); }
        }
}