using System; using System.Collections.Generic; using Spoils.Core; using UnityEngine; using UnityEngine.Rendering; using Random = UnityEngine.Random;
namespace Spoils
{
    /// <summary>Shells in the air. Cosmetic only: the counting already happened.</summary>
    public sealed class Fly : MonoBehaviour
    {
        struct S { public int kind; public Vector3 a, b, c; public Transform to; public Vector3 off; public float t, dur, size, spin; public byte mode; public Vector3 vel; }
        readonly List<S> live = new List<S>(900); readonly Matrix4x4[][] mats = new Matrix4x4[14][]; readonly int[] count = new int[14]; Material[] mat; Material glow, spark; Mesh ribbon; readonly List<Vector3> rv = new List<Vector3>(); readonly List<Color> rc = new List<Color>(); readonly List<Vector2> ru = new List<Vector2>(); readonly List<int> rt = new List<int>(); Transform cam; readonly List<(Vector3 a, Vector3 b, Color c, float w)> beams = new List<(Vector3, Vector3, Color, float)>(); readonly List<(Vector3 p, Color c, float s, float t, float d)> flashes = new List<(Vector3, Color, float, float, float)>(); int pings;
        const int Max = 900;
        public void Init(Transform c) { cam = c; mat = new Material[14]; var sh = Shader.Find("Spoils/ShellFly"); for (int k = 0; k < 14; k++) { mats[k] = new Matrix4x4[Max]; mat[k] = new Material(sh) { enableInstancing = true }; mat[k].SetFloat("_Kind", k); mat[k].SetFloat("_Bright", 1.05f); } glow = new Material(Shader.Find("Spoils/Glow")); spark = new Material(Shader.Find("Spoils/Glow")); spark.SetFloat("_Soft", 2); ribbon = new Mesh { name = "Ribbon" }; ribbon.MarkDynamic(); }
        static int Pick(long[] got, long n) { double r = Random.value * n; for (int k = 0; k < got.Length; k++) { r -= got[k]; if (r <= 0 && got[k] > 0) return k; } for (int k = got.Length - 1; k >= 0; k--) if (got[k] > 0) return k; return 0; }
        public void Collect(Vector3 at, float radius, long[] got, long n, Transform to, Vector3 off, int max, float dur = .34f)
        {
            int c = (int)Math.Min(n, max); for (int i = 0; i < c && live.Count < Max; i++) { var r = Random.insideUnitCircle * radius; var a = at + new Vector3(r.x, .1f, r.y); live.Add(new S { kind = Pick(got, n), a = a, b = a + Vector3.up * Random.Range(.5f, 1.3f) + Random.insideUnitSphere * .5f, to = to, off = off, dur = dur * Random.Range(.75f, 1.35f), t = -Random.value * .25f, size = .115f, spin = Random.Range(-500, 500), mode = 0 }); }
        }
        public void Puff(Vector3 at, int kind, int n, float force) { for (int i = 0; i < n && live.Count < Max; i++) live.Add(new S { kind = kind, a = at + Random.insideUnitSphere * .15f, vel = (Random.insideUnitSphere + Vector3.up * 1.3f) * force * 2.4f, dur = .7f, size = .06f, spin = Random.Range(-700, 700), mode = 1 }); }
        /// <summary>Over the river, to a window that is waiting for them.</summary>
        public void Launch(Vector3 from, double[] mix, int n, float spread = .1f)
        {
            double tot = 0; foreach (var m in mix) tot += m; if (tot <= 0) return; for (int i = 0; i < n && live.Count < Max; i++) { double r = Random.value * tot; int k = 0; for (int q = 0; q < mix.Length; q++) { r -= mix[q]; if (r <= 0 && mix[q] > 0) { k = q; break; } } Up(from + Random.insideUnitSphere * spread, k, Random.Range(1.3f, 2.2f), -Random.value * .12f); }
        }
        public void Launch(Vector3 from, long[] got, long n, int c) { for (int i = 0; i < c && live.Count < Max; i++) Up(from + Random.insideUnitSphere * .3f, Pick(got, n), Random.Range(1.2f, 2f), -Random.value * .2f); }
        void Up(Vector3 a, int k, float dur, float delay) { var c = Lighting.City(Random.Range(-.75f, .95f), Random.Range(4f, 34f)); var b = Vector3.Lerp(a, c, .42f) + Vector3.up * Random.Range(90, 190); live.Add(new S { kind = k, a = a, b = b, c = c, dur = dur * 1.25f, t = delay, size = .46f, spin = 300, mode = 2 }); }
        public void Beam(Vector3 a, Vector3 b, Color c, float w) => beams.Add((a, b, c, w));
        public void Flash(Vector3 p, Color c, float size, float dur = .45f) { if (flashes.Count < 60) flashes.Add((p, c, size, 0, dur)); }
        void LateUpdate()
        {
            float dt = Time.deltaTime; Array.Clear(count, 0, 14); rv.Clear(); rc.Clear(); ru.Clear(); rt.Clear(); var eye = cam.position;
            for (int i = live.Count - 1; i >= 0; i--)
            {
                var s = live[i]; s.t += dt / (s.mode == 0 && s.t < 0 ? .3f : s.dur); if (s.t >= 1) { if (s.mode == 2) { Flash(s.c, new Color(1, .75f, .35f), 7, .3f); } if (s.mode == 2 && pings++ % 5 == 0) Sound.Play("ping", .22f, Sound.Scale(Random.Range(0, 10)) * .8f, .06f); live[i] = live[live.Count - 1]; live.RemoveAt(live.Count - 1); continue; } live[i] = s; float t = Mathf.Max(0, s.t); Vector3 p; float sz = s.size; var nose = Quaternion.Euler(s.spin * t, s.spin * .7f * t + i * 37, s.spin * .4f * t);
                if (s.mode == 0) { var e = s.to ? s.to.TransformPoint(s.off) : s.b; float q = t * t * (3 - 2 * t) * .4f + t * t * .6f; p = Vector3.Lerp(Vector3.Lerp(s.a, s.b, q), Vector3.Lerp(s.b, e, q), q); sz *= 1 - .75f * q; }
                else if (s.mode == 1) { p = s.a + s.vel * (t * s.dur) + Vector3.down * 4.9f * (t * s.dur) * (t * s.dur) * 1.6f; sz *= 1 - t; }
                else { Vector3 B(float u) { u = u * u * (1.6f - .6f * u); return Vector3.Lerp(Vector3.Lerp(s.a, s.b, u), Vector3.Lerp(s.b, s.c, u), u); } p = B(t); float d = Vector3.Distance(p, eye); nose = Quaternion.FromToRotation(Vector3.right, B(Mathf.Min(1, t + .01f)) - B(Mathf.Max(0, t - .01f))) * Quaternion.Euler(s.spin * t * 4, 0, 0); sz *= (1 + d * .014f) * Mathf.Lerp(.42f, 1, t * 7); var col = Color.Lerp(PileView.KindColor(s.kind), Color.white, .15f).linear; Quad(B(Mathf.Max(0, t - .07f)), p, Mathf.Max(.035f, d * .0024f), new Color(col.r, col.g, col.b, 0), new Color(col.r, col.g, col.b, 1.3f * Mathf.Min(1, (1 - t) * 6)), eye); }
                if (count[s.kind] < Max) mats[s.kind][count[s.kind]++] = Matrix4x4.TRS(p, nose, Vector3.one * sz);
            }
            for (int k = 0; k < 14; k++) for (int o = 0; o < count[k]; o += 500) { var rp = new RenderParams(mat[k]) { worldBounds = new Bounds(Vector3.zero, Vector3.one * 5000), shadowCastingMode = ShadowCastingMode.Off }; Graphics.RenderMeshInstanced(rp, PileView.KindMesh(k), 0, mats[k], Math.Min(500, count[k] - o), o); }
            foreach (var b in beams) Quad(b.a, b.b, b.w, b.c, b.c, eye); beams.Clear(); int split = rt.Count;
            for (int i = flashes.Count - 1; i >= 0; i--) { var f = flashes[i]; f.t += dt / f.d; if (f.t >= 1) { flashes.RemoveAt(i); continue; } flashes[i] = f; float z = f.s * (.4f + f.t), a = (1 - f.t) * (1 - f.t); var r = cam.right * z; var u = cam.up * z; int v = rv.Count; rv.Add(f.p - r - u); rv.Add(f.p + r - u); rv.Add(f.p + r + u); rv.Add(f.p - r + u); var c = f.c; c.a = a; for (int q = 0; q < 4; q++) rc.Add(c); ru.Add(Vector2.zero); ru.Add(Vector2.right); ru.Add(Vector2.one); ru.Add(Vector2.up); rt.AddRange(new[] { v, v + 1, v + 2, v, v + 2, v + 3 }); }
            if (rt.Count == 0) return; ribbon.Clear(); ribbon.SetVertices(rv); ribbon.SetColors(rc); ribbon.SetUVs(0, ru); ribbon.subMeshCount = 2; ribbon.SetTriangles(rt.GetRange(0, split), 0); ribbon.SetTriangles(rt.GetRange(split, rt.Count - split), 1); ribbon.bounds = new Bounds(Vector3.zero, Vector3.one * 5000);
            if (split > 0) Graphics.RenderMesh(new RenderParams(glow), ribbon, 0, Matrix4x4.identity); if (rt.Count > split) Graphics.RenderMesh(new RenderParams(spark), ribbon, 1, Matrix4x4.identity);
        }
        void Quad(Vector3 a, Vector3 b, float w, Color ca, Color cb, Vector3 eye) { var s = Vector3.Cross(b - a, eye - b).normalized * w; int v = rv.Count; rv.Add(a - s); rv.Add(a + s); rv.Add(b + s); rv.Add(b - s); rc.Add(ca); rc.Add(ca); rc.Add(cb); rc.Add(cb); float l = Vector3.Distance(a, b); ru.Add(new Vector2(0, 0)); ru.Add(new Vector2(1, 0)); ru.Add(new Vector2(1, l)); ru.Add(new Vector2(0, l)); rt.AddRange(new[] { v, v + 1, v + 2, v, v + 2, v + 3 }); }
    }
}
