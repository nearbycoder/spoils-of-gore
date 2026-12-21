using System;

namespace Spoils.Core
{
    /// <summary>
    /// A pile of up to 100 million shells, stored as a height field.
    ///
    /// Two properties make this cheap and exact:
    ///  * What kind of shell you get depends only on *where* it was (strata), so nothing is ever moved, only removed.
    ///  * Digging lowers the surface to min(h, cone). A cone at the angle of repose is Lipschitz with the same slope as
    ///    the pile, and the min of two such functions is too, so the pile always looks slumped without simulating sand.
    /// </summary>
    public sealed class PileField
    {
        public readonly ActDef Act; public readonly int W, H; public readonly float Cell, Slope;
        public readonly float[] Height, Floor, Top;
        /// <summary>Shells standing above this height have blood on them. Cosmetic; digging past it cleans the pile up.</summary>
        public readonly float[] Wet;
        /// <summary>Offset of all strata boundaries per column, as a fraction of column depth.</summary>
        public readonly float[] Wobble;
        public readonly double Density;               // shells per cubic metre
        public long Total => Act.Total;
        public long Taken { get; private set; }
        public long Remaining => Total - Taken;
        public readonly long[] TotalByKind = new long[Defs.KindCount];
        public readonly long[] TakenByKind = new long[Defs.KindCount];
        readonly double[] carry = new double[Defs.KindCount];
        readonly double[] boundary;                   // cumulative layer fractions, length Kinds+1
        double volume; public readonly double FullVolume;
        public double Volume => volume;
        // dirty rectangle for the renderer
        public int DirtyX0, DirtyZ0, DirtyX1 = -1, DirtyZ1 = -1;
        public int Version;

        public const double MixSame = .90, MixNext = .075, MixDeep = .025;

        public float SizeX => (W - 1) * Cell; public float SizeZ => (H - 1) * Cell;

        readonly float[] key; readonly int[] idx;      // scratch for Dig

        public PileField(int act)
        {
            Act = Defs.Acts[act]; W = Act.W; H = Act.H; Cell = Act.Cell; Slope = Act.Slope;
            int n = W * H; Height = new float[n]; Floor = new float[n]; Top = new float[n]; Wet = new float[n]; for (int i = 0; i < n; i++) Wet[i] = 999; Wobble = new float[n]; key = new float[n]; idx = new int[n];
            boundary = new double[Act.Kinds + 1];
            for (int i = 0; i < Act.Kinds; i++) boundary[i + 1] = boundary[i] + Act.Layers[i];
            boundary[Act.Kinds] = 1;
            for (int z = 0; z < H; z++) for (int x = 0; x < W; x++)
            {
                int i = z * W + x; float px = x * Cell - SizeX * .5f, pz = z * Cell - SizeZ * .5f;
                Floor[i] = FloorAt(act, px, pz);
                Top[i] = Math.Max(Floor[i], TopAt(act, px, pz));
                Wobble[i] = (Noise.Fbm(px * .09f / Scale(act) + 31, pz * .09f / Scale(act) + 7, 3) - .5f) * .16f;
            }
            LimitSlope(Top);
            for (int i = 0; i < n; i++) if (Top[i] < Floor[i]) Top[i] = Floor[i];
            Array.Copy(Top, Height, n);
            double v = 0; var vk = new double[Defs.KindCount];
            for (int i = 0; i < n; i++) { double d = Top[i] - Floor[i]; if (d > 0) { v += d; Split(i, Top[i], Floor[i], vk, 1); } }
            FullVolume = volume = v * Cell * Cell; Density = Total / FullVolume;
            long sum = 0; int last = Act.FirstKind;
            for (int k = Act.FirstKind; k < Act.FirstKind + Act.Kinds; k++) { TotalByKind[k] = (long)Math.Floor(vk[k] * Cell * Cell * Density); sum += TotalByKind[k]; last = k; }
            TotalByKind[last] += Total - sum;
            MarkAllDirty();
        }

        static float Scale(int act) => act == 0 ? 1f : act == 1 ? 2f : 4.5f;

        /// <summary>Floor of each basin. y = 0 is the rim the player walks on.</summary>
        public static float FloorAt(int act, float x, float z)
        {
            if (act == 0) { float t = Smooth((x + 14f) / 26f); return -(4.2f + 5.3f * t); }              // shallow end to deep end
            if (act == 1) { float c = Smooth(1 - Math.Abs(z) / 26f); return -(12.5f + 4f * c); }        // dredged channel
            float rx = x / 110f, rz = z / 90f; float r = (float)Math.Sqrt(rx * rx + rz * rz);
            float bowl = Smooth((1.06f - r) / .62f);
            return -31f * bowl + (Noise.Fbm(x * .03f + 5, z * .03f + 9, 3) - .5f) * 3f * bowl;
        }
        static float TopAt(int act, float x, float z)
        {
            float n = Noise.Fbm(x * .07f / Scale(act) + 3, z * .07f / Scale(act) + 11, 3) - .5f;
            if (act == 0) { float m = Dome(x / 22f, z / 15f); return -.4f + (4.6f + n * 5f) * m; }
            if (act == 1) { float m = Dome(x / 48f, z / 36f); return -.8f + (9f + n * 12f) * m; }
            { float m = Dome(x / 112f, z / 92f); return -4f + (24f + n * 26f) * m; }
        }
        /// <summary>Heaped in the middle, level with the rim at the edges.</summary>
        static float Dome(float u, float v) { float m = Math.Max(0, 1 - u * u) * Math.Max(0, 1 - v * v); return (float)Math.Pow(m, .75); }
        static float Smooth(float t) { t = t < 0 ? 0 : t > 1 ? 1 : t; return t * t * (3 - 2 * t); }

        void LimitSlope(float[] h)
        {
            float d = Slope * Cell, dd = d * 1.41421f;
            for (int pass = 0; pass < 2; pass++)
            {
                for (int z = 0; z < H; z++) for (int x = 0; x < W; x++)
                { int i = z * W + x; float m = h[i]; if (x > 0) m = Math.Min(m, h[i - 1] + d); if (z > 0) { m = Math.Min(m, h[i - W] + d); if (x > 0) m = Math.Min(m, h[i - W - 1] + dd); if (x < W - 1) m = Math.Min(m, h[i - W + 1] + dd); } h[i] = m; }
                for (int z = H - 1; z >= 0; z--) for (int x = W - 1; x >= 0; x--)
                { int i = z * W + x; float m = h[i]; if (x < W - 1) m = Math.Min(m, h[i + 1] + d); if (z < H - 1) { m = Math.Min(m, h[i + W] + d); if (x > 0) m = Math.Min(m, h[i + W - 1] + dd); if (x < W - 1) m = Math.Min(m, h[i + W + 1] + dd); } h[i] = m; }
            }
        }

        /// <summary>Adds the thickness between y1 (high) and y0 (low) in column i to each kind's bucket.</summary>
        void Split(int i, float y1, float y0, double[] into, double scale)
        {
            double top = Top[i], depth = top - Floor[i]; if (depth <= 0) return;
            double a = (top - y1) / depth + Wobble[i], b = (top - y0) / depth + Wobble[i];
            int first = Act.FirstKind, L = Act.Kinds;
            for (int l = 0; l < L; l++)
            {
                double lo = l == 0 ? double.NegativeInfinity : boundary[l], hi = l == L - 1 ? double.PositiveInfinity : boundary[l + 1];
                double t = Math.Min(b, hi) - Math.Max(a, lo); if (t <= 0) continue;
                t *= depth * scale;
                into[first + l] += t * MixSame;
                into[first + Math.Min(l + 1, L - 1)] += t * MixNext;
                into[first + Math.Min(l + 2, L - 1)] += t * MixDeep;
            }
        }

        /// <summary>Splashes blood over the surface around a point: deepest in the middle, ragged at the edge.</summary>
        public void Splash(float px, float pz, float r, float depth)
        {
            if (!Inside(px, pz)) return; int cx = (int)Math.Round((px + SizeX * .5f) / Cell), cz = (int)Math.Round((pz + SizeZ * .5f) / Cell), rc = Math.Max(1, (int)Math.Ceiling(r * 1.4f / Cell));
            for (int z = Math.Max(0, cz - rc); z <= Math.Min(H - 1, cz + rc); z++) for (int x = Math.Max(0, cx - rc); x <= Math.Min(W - 1, cx + rc); x++)
            {
                float dx = x * Cell - SizeX * .5f - px, dz = z * Cell - SizeZ * .5f - pz, d = (float)Math.Sqrt(dx * dx + dz * dz), a = (float)Math.Atan2(dz, dx), edge = r * (.72f + .5f * Noise.Fbm(a * 1.6f + px * 3, pz * 3 + a, 2)); if (d > Math.Max(edge, Cell * .6f)) continue;
                int i = z * W + x; Wet[i] = Math.Min(Wet[i] > Height[i] ? 999 : Wet[i], Height[i] - depth * (1.1f - d / Math.Max(edge, .01f)));
            }
            Mark(Math.Max(0, cx - rc), Math.Max(0, cz - rc), Math.Min(W - 1, cx + rc), Math.Min(H - 1, cz + rc));
        }

        /// <summary>The main stratum showing at a point. Matches the pile shader.</summary>
        public int KindAt(float px, float pz, float y)
        {
            int i = Index(px, pz); double depth = Top[i] - Floor[i]; if (depth <= 0) return Act.FirstKind;
            double f = (Top[i] - y) / depth + Wobble[i]; int l = 0; while (l < Act.Kinds - 1 && f > boundary[l + 1]) l++;
            return Act.FirstKind + l;
        }

        public int Index(float px, float pz)
        {
            int x = (int)Math.Round((px + SizeX * .5f) / Cell), z = (int)Math.Round((pz + SizeZ * .5f) / Cell);
            x = x < 0 ? 0 : x >= W ? W - 1 : x; z = z < 0 ? 0 : z >= H ? H - 1 : z; return z * W + x;
        }
        public bool Inside(float px, float pz, float pad = 0) => Math.Abs(px) <= SizeX * .5f - pad && Math.Abs(pz) <= SizeZ * .5f - pad;

        public float Sample(float[] f, float px, float pz)
        {
            float gx = (px + SizeX * .5f) / Cell, gz = (pz + SizeZ * .5f) / Cell;
            gx = gx < 0 ? 0 : gx > W - 1.001f ? W - 1.001f : gx; gz = gz < 0 ? 0 : gz > H - 1.001f ? H - 1.001f : gz;
            int x = (int)gx, z = (int)gz; float u = gx - x, v = gz - z; int i = z * W + x;
            return (f[i] * (1 - u) + f[i + 1] * u) * (1 - v) + (f[i + W] * (1 - u) + f[i + W + 1] * u) * v;
        }
        public float HeightAt(float px, float pz) => Sample(Height, px, pz);

        /// <summary>
        /// Takes up to <paramref name="want"/> shells around a point. Fills <paramref name="got"/> (length KindCount) and returns the count.
        /// </summary>
        public long Dig(float px, float pz, float radius, double want, long[] got)
        {
            Array.Clear(got, 0, got.Length);
            if (want < 1 || Remaining <= 0) return 0;
            double cellVol = Cell * Cell, target = want / Density / cellVol;   // summed thickness
            int cx = (int)Math.Round((px + SizeX * .5f) / Cell), cz = (int)Math.Round((pz + SizeZ * .5f) / Cell);
            int rc = Math.Max(1, (int)Math.Ceiling(radius / Cell));
            // the lowest the cone tip may go: the floor under the tool
            float lowest = float.MaxValue, highest = float.MinValue;
            for (int z = Math.Max(0, cz - rc); z <= Math.Min(H - 1, cz + rc); z++)
                for (int x = Math.Max(0, cx - rc); x <= Math.Min(W - 1, cx + rc); x++)
                {
                    float dx = (x - cx) * Cell, dz = (z - cz) * Cell; if (dx * dx + dz * dz > radius * radius) continue;
                    int i = z * W + x; if (Floor[i] < lowest) lowest = Floor[i]; if (Height[i] > highest) highest = Height[i];
                }
            if (lowest == float.MaxValue) return 0;

            // Grow the working square until the cone cannot reach past it.
            int n = 0; float kmax = float.MinValue;
            int span = Math.Min(Math.Max(W, H), rc + (int)Math.Ceiling((MaxNear(cx, cz, rc) - lowest) / (Slope * Cell)) + 1);
            int x0 = Math.Max(0, cx - span), x1 = Math.Min(W - 1, cx + span), z0 = Math.Max(0, cz - span), z1 = Math.Min(H - 1, cz + span);
            for (int z = z0; z <= z1; z++)
            {
                float dz = (z - cz) * Cell; int row = z * W;
                for (int x = x0; x <= x1; x++)
                {
                    int i = row + x; float h = Height[i]; if (h <= Floor[i]) continue;
                    float dx = (x - cx) * Cell, d = (float)Math.Sqrt(dx * dx + dz * dz) - radius;
                    float k = d > 0 ? h - Slope * d : h; if (k <= lowest) continue;
                    key[n] = k; idx[n++] = i; if (k > kmax) kmax = k;
                }
            }
            if (n == 0) return 0;
            double Removed(double L) { double s = 0; for (int j = 0; j < n; j++) { double t = key[j] - L; if (t <= 0) continue; int i = idx[j]; double room = Height[i] - Floor[i]; s += t < room ? t : room; } return s; }
            double hi = kmax, lo = lowest;
            if (Removed(lo) > target)
            {
                // Bracket tightly from the top first: one bite is usually a thin skin.
                double step = Math.Max(.01, target / Math.Max(1, n)); double probe = hi - step;
                while (probe > lo && Removed(probe) < target) { hi = probe; step *= 2; probe = hi - step; }
                lo = Math.Max(lo, probe);
                for (int it = 0; it < 14 && hi - lo > 1e-5; it++) { double mid = (hi + lo) * .5; if (Removed(mid) > target) lo = mid; else hi = mid; }
                lo = (hi + lo) * .5;
            }
            double cut = 0; int ax = W, az = H, bx = -1, bz = -1;
            Array.Clear(bucket, 0, bucket.Length);
            for (int j = 0; j < n; j++)
            {
                double t = key[j] - lo; if (t <= 0) continue; int i = idx[j]; float h = Height[i], to = (float)Math.Max(Floor[i], h - t);
                if (to - Floor[i] < .012f) to = Floor[i];
                Split(i, h, to, bucket, cellVol * Density); cut += h - to; Height[i] = to;
                int x = i % W, z = i / W; if (x < ax) ax = x; if (x > bx) bx = x; if (z < az) az = z; if (z > bz) bz = z;
            }
            volume = Math.Max(0, volume - cut * cellVol);
            Mark(ax, az, bx, bz);
            long total = 0;
            for (int k = Act.FirstKind; k < Act.FirstKind + Act.Kinds; k++)
            {
                double c = carry[k] + bucket[k]; long whole = (long)Math.Floor(c); long left = TotalByKind[k] - TakenByKind[k];
                if (whole > left) whole = left; carry[k] = Math.Min(c - whole, 1e6); got[k] = whole; TakenByKind[k] += whole; total += whole;
            }
            if (volume * Density < 40) total += Sweep(got);
            Taken += total; return total;
        }
        readonly double[] bucket = new double[Defs.KindCount];

        float MaxNear(int cx, int cz, int rc)
        {
            // Top never rises, so the act-wide starting maximum is a safe bound; refine with the current height on a coarse grid.
            float m = float.MinValue; for (int z = 0; z < H; z += 4) for (int x = 0; x < W; x += 4) { float h = Height[z * W + x]; if (h > m) m = h; }
            return m + Slope * Cell * 4;
        }

        /// <summary>Rounding dust: hands over whatever is left so the count lands on exactly the promised total.</summary>
        long Sweep(long[] got)
        {
            long t = 0; for (int k = 0; k < Defs.KindCount; k++) { long left = TotalByKind[k] - TakenByKind[k]; if (left > 0) { got[k] += left; TakenByKind[k] += left; t += left; } }
            Array.Copy(Floor, Height, Height.Length); volume = 0; MarkAllDirty(); return t;
        }

        void Mark(int ax, int az, int bx, int bz)
        {
            if (bx < 0) return; Version++;
            if (DirtyX1 < 0) { DirtyX0 = ax; DirtyZ0 = az; DirtyX1 = bx; DirtyZ1 = bz; }
            else { DirtyX0 = Math.Min(DirtyX0, ax); DirtyZ0 = Math.Min(DirtyZ0, az); DirtyX1 = Math.Max(DirtyX1, bx); DirtyZ1 = Math.Max(DirtyZ1, bz); }
        }
        public void MarkAllDirty() { DirtyX0 = 0; DirtyZ0 = 0; DirtyX1 = W - 1; DirtyZ1 = H - 1; Version++; }
        public void ClearDirty() { DirtyX1 = -1; }

        /// <summary>A random spot that still has shells on it; used by crows and the last-few highlighter.</summary>
        public bool FindShells(Random rng, out float px, out float pz)
        {
            int start = rng.Next(W * H);
            for (int j = 0; j < W * H; j += 7) { int i = (start + j) % (W * H); if (Height[i] - Floor[i] > .02f) { px = i % W * Cell - SizeX * .5f; pz = i / W * Cell - SizeZ * .5f; return true; } }
            for (int i = 0; i < W * H; i++) if (Height[i] > Floor[i]) { px = i % W * Cell - SizeX * .5f; pz = i / W * Cell - SizeZ * .5f; return true; }
            px = pz = 0; return false;
        }

        // ------------------------------------------------------------------ saving
        public byte[] Pack()
        {
            var b = new byte[W * H * 2];
            for (int i = 0; i < W * H; i++) { float d = Top[i] - Floor[i]; int q = d <= 0 ? 0 : (int)Math.Ceiling((Height[i] - Floor[i]) / d * 65535f); q = q < 0 ? 0 : q > 65535 ? 65535 : q; b[i * 2] = (byte)q; b[i * 2 + 1] = (byte)(q >> 8); }
            return b;
        }
        public void Unpack(byte[] b, long[] takenByKind)
        {
            if (b == null || b.Length != W * H * 2) return; double v = 0;
            for (int i = 0; i < W * H; i++) { float d = Top[i] - Floor[i]; int q = b[i * 2] | b[i * 2 + 1] << 8; Height[i] = Floor[i] + d * q / 65535f; v += Math.Max(0, Height[i] - Floor[i]); }
            volume = v * Cell * Cell; Taken = 0;
            for (int k = 0; k < Defs.KindCount; k++) { TakenByKind[k] = Math.Min(TotalByKind[k], k < takenByKind.Length ? takenByKind[k] : 0); Taken += TakenByKind[k]; carry[k] = 0; }
            // Heights are the truth. Let the counters owe the difference so the act still ends on the exact total.
            for (int k = Act.FirstKind; k < Act.FirstKind + Act.Kinds; k++) carry[k] = 0;
            MarkAllDirty();
        }
    }

    public static class Noise
    {
        public static float Hash(int x, int y) { unchecked { uint h = (uint)(x * 374761393 + y * 668265263); h = (h ^ (h >> 13)) * 1274126177u; return ((h ^ (h >> 16)) & 0xffffff) / 16777215f; } }
        public static float Value(float x, float y)
        {
            int ix = (int)Math.Floor(x), iy = (int)Math.Floor(y); float u = x - ix, v = y - iy; u = u * u * (3 - 2 * u); v = v * v * (3 - 2 * v);
            float a = Hash(ix, iy), b = Hash(ix + 1, iy), c = Hash(ix, iy + 1), d = Hash(ix + 1, iy + 1);
            return (a * (1 - u) + b * u) * (1 - v) + (c * (1 - u) + d * u) * v;
        }
        public static float Fbm(float x, float y, int oct) { float s = 0, a = .5f, n = 0; for (int i = 0; i < oct; i++) { s += a * Value(x, y); n += a; a *= .5f; x = x * 2.03f + 17; y = y * 2.03f + 5; } return s / n; }
    }
}
