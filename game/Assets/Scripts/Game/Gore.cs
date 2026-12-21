using System; using System.Collections.Generic; using Spoils.Core; using UnityEngine; using UnityEngine.Rendering; using Random = UnityEngine.Random;
namespace Spoils
{
    /// <summary>
    /// The red department. Droplets, bouncing bits, puddles and geysers, all fake physics and all cosmetic.
    /// With gore switched off every drop becomes confetti and nobody loses an arm.
    /// </summary>
    public sealed class Gore : MonoBehaviour
    {
        public static Gore I; public static bool On = true; Game game;
        public static readonly string[] Bits = { "gib_arm", "gib_leg", "gib_skull", "gib_eye", "gib_guts", "gib_rib", "gib_meat", "gib_boot" };
        struct Drop { public Vector3 p, v; public float size, life; public int tint; }
        struct Bit { public int kind; public Vector3 p, v, axis; public float a, spin, age, scale; public int bounces; public bool rest; public Transform home; public float homing; }
        struct Jet { public Transform on; public Vector3 at, dir; public float rate, left, owed, power; }
        const int MaxDrops = 1100, MaxSplats = 160, Tints = 5; int MaxBits => Settings.Quality == 0 ? 34 : 80;
        readonly List<Drop> drops = new List<Drop>(MaxDrops); readonly List<Bit> bits = new List<Bit>(90); readonly List<Jet> jets = new List<Jet>(); readonly List<Matrix4x4>[] splats = new List<Matrix4x4>[4]; int oldest;
        readonly List<(Mesh m, Matrix4x4 local)>[] bitMesh = new List<(Mesh, Matrix4x4)>[Bits.Length]; Mesh[] drop, puddle; readonly Matrix4x4[][] dm = new Matrix4x4[Tints][]; readonly int[] dn = new int[Tints]; readonly Matrix4x4[] one = new Matrix4x4[90]; Material mat, flat; float squelch;
        static readonly Color[] Party = { new Color(.95f, .75f, .25f), new Color(.92f, .35f, .50f), new Color(.30f, .72f, .70f), new Color(.95f, .92f, .82f), new Color(.45f, .45f, .85f) };

        public void Init(Game g)
        {
            I = this; game = g; mat = World.Paint; flat = new Material(mat) { enableInstancing = true }; flat.SetShaderPassEnabled("SRPDefaultUnlit", false); for (int i = 0; i < 4; i++) splats[i] = new List<Matrix4x4>(); for (int i = 0; i < Tints; i++) dm[i] = new Matrix4x4[MaxDrops];
            for (int i = 0; i < Bits.Length; i++) { bitMesh[i] = new List<(Mesh, Matrix4x4)>(); var src = Resources.Load<GameObject>("Models/" + Bits[i]); if (!src) { Debug.LogError("missing " + Bits[i]); continue; } foreach (var f in src.GetComponentsInChildren<MeshFilter>()) bitMesh[i].Add((f.sharedMesh, f.transform.localToWorldMatrix)); }
            Paint();
        }
        /// <summary>Rebuilds the little meshes in blood or in party colours.</summary>
        public void Paint()
        {
            var blood = new Color(.93f, .04f, .09f); drop = new Mesh[Tints]; for (int i = 0; i < Tints; i++) drop[i] = Tear(On ? Color.Lerp(blood, new Color(.58f, .01f, .05f), i * .22f) : Party[i]); puddle = new Mesh[4]; for (int i = 0; i < 4; i++) puddle[i] = Puddle(i, blood);
        }
        static Mesh Tear(Color c)
        {
            var v = new List<Vector3>(); var n = new List<Vector3>(); var t = new List<int>(); var s = new List<Vector3>(); Vector3 a = new Vector3(0, 0, 1.6f), b = new Vector3(0, 0, -.8f); const int N = 5;
            void Tri(Vector3 p, Vector3 q, Vector3 r) { var k = Vector3.Cross(q - p, r - p).normalized; if (Vector3.Dot(k, p + q + r) < 0) { (q, r) = (r, q); k = -k; } foreach (var x in new[] { p, q, r }) { t.Add(v.Count); v.Add(x); n.Add(k); s.Add(x.normalized); } }
            for (int i = 0; i < N; i++) { Vector3 R(int j) => new Vector3(Mathf.Cos(j * 6.2832f / N) * .7f, Mathf.Sin(j * 6.2832f / N) * .7f, 0); Tri(a, R(i), R(i + 1)); Tri(b, R(i), R(i + 1)); }
            return Finish(v, n, t, s, c);
        }
        static Mesh Puddle(int seed, Color c)
        {
            var r = new System.Random(seed + 40); var v = new List<Vector3> { Vector3.zero }; var n = new List<Vector3> { Vector3.up }; var t = new List<int>(); var s = new List<Vector3> { Vector3.up }; const int N = 22;
            for (int i = 0; i < N; i++) { float a = i * 6.2832f / N, k = i % 2 == 0 ? .5f + (float)r.NextDouble() * .2f : .62f + (float)r.NextDouble() * .5f; v.Add(new Vector3(Mathf.Cos(a) * k, 0, Mathf.Sin(a) * k)); n.Add(Vector3.up); s.Add(Vector3.up); t.AddRange(new[] { 0, 1 + (i + 1) % N, 1 + i }); }
            for (int j = 0; j < 7; j++) { float a = (float)r.NextDouble() * 6.28f, d = 1 + (float)r.NextDouble() * .55f, z = .04f + (float)r.NextDouble() * .09f; var o = new Vector3(Mathf.Cos(a) * d, 0, Mathf.Sin(a) * d); int b = v.Count; for (int i = 0; i < 6; i++) { v.Add(o + new Vector3(Mathf.Cos(i * 1.0472f), 0, Mathf.Sin(i * 1.0472f)) * z); n.Add(Vector3.up); s.Add(Vector3.up); } for (int i = 1; i < 5; i++) t.AddRange(new[] { b, b + i + 1, b + i }); }
            return Finish(v, n, t, s, c * .8f);
        }
        static Mesh Finish(List<Vector3> v, List<Vector3> n, List<int> t, List<Vector3> s, Color c) { var m = new Mesh(); m.SetVertices(v); m.SetNormals(n); m.SetTriangles(t, 0); var k = new Color[v.Count]; c.a = On ? .22f : .2f; for (int i = 0; i < k.Length; i++) k[i] = c; m.SetColors(k); m.SetUVs(3, s); return m; }
        public void Clear() { drops.Clear(); bits.Clear(); jets.Clear(); foreach (var s in splats) s.Clear(); }

        // ------------------------------------------------------------------ making a mess
        public void Spray(Vector3 at, Vector3 dir, int n, float force, float spread = .5f) { if (Settings.Quality == 0) n = (n + 1) / 2; for (int i = 0; i < n && drops.Count < MaxDrops; i++) drops.Add(new Drop { p = at + Random.insideUnitSphere * .08f, v = (dir + Random.insideUnitSphere * spread) * force * Random.Range(.5f, 1.25f), size = Random.Range(.025f, .085f), life = 3, tint = Random.Range(0, Tints) }); }
        public void Fling(Vector3 at, Vector3 v, int kind = -1, float scale = 1) { if (!On) return; if (bits.Count >= MaxBits) { int k = bits.FindIndex(x => x.rest); bits.RemoveAt(Mathf.Max(0, k)); } bits.Add(new Bit { kind = kind < 0 ? Random.Range(0, Bits.Length) : kind, p = at, v = v, axis = Random.onUnitSphere, a = Random.value * 360, spin = Random.Range(200, 900) * (Random.value < .5f ? -1 : 1), scale = scale * Random.Range(1.5f, 2.1f) }); }
        /// <summary>A geyser that sputters out. Follows <paramref name="on"/> if it is given.</summary>
        public void Spurt(Vector3 at, Vector3 dir, float secs, float rate = 70, float power = 5, Transform on = null) => jets.Add(new Jet { at = at, dir = dir, left = secs, rate = rate, power = power, on = on });
        public void Burst(Vector3 at, float power = 1, int pieces = 6, bool fountain = true)
        {
            Spray(at, Vector3.up * .9f, (int)(130 * power), 7.2f * Mathf.Sqrt(power), .95f); for (int i = 0; i < pieces; i++) Fling(at + Random.insideUnitSphere * .3f, (Random.insideUnitSphere + Vector3.up * 1.25f) * Random.Range(3.2f, 6.2f) * Mathf.Sqrt(power), i < Bits.Length ? (i * 3 + Random.Range(0, 2)) % Bits.Length : -1); if (fountain) Spurt(at, Vector3.up, 1.5f, 210, 8.5f);
            Splat(at, 2.1f * power); float d = (at - game.Player.Feet).magnitude; if (d < 5.5f) game.Hud.Splatter(Mathf.RoundToInt((7 - d) * power)); Sound.Play(On ? "splat" : "pop", .95f, Random.Range(.9f, 1.1f)); if (On) Sound.Play("squelch", .6f, Random.Range(.85f, 1.15f));
        }
        public void Splat(Vector3 at, float r)
        {
            if (!On) return; var S = game.S; if (S.Pile.Inside(at.x, at.z) && game.World.OnPile(new Vector3(at.x, 0, at.z))) { S.Pile.Splash(at.x, at.z, r, .16f + r * .14f); return; }
            float y = game.World.GroundAt(at.x, at.z); if (at.y > y + 6 || at.y < y - 2) return; var w = game.World; var n = new Vector3(w.GroundAt(at.x - .4f, at.z) - w.GroundAt(at.x + .4f, at.z), .8f, w.GroundAt(at.x, at.z - .4f) - w.GroundAt(at.x, at.z + .4f)).normalized; if (n.y < .7f) return;
            var l = splats[oldest % 4]; var m = Matrix4x4.TRS(new Vector3(at.x, y + .012f + oldest % 9 * .0011f, at.z), Quaternion.FromToRotation(Vector3.up, n) * Quaternion.Euler(0, Random.value * 360, 0), Vector3.one * r); if (l.Count >= MaxSplats / 4) l[oldest / 4 % l.Count] = m; else l.Add(m); oldest++;
        }
        /// <summary>Everything loose nearby flies back to a point: how a man reassembles himself.</summary>
        public void Gather(Transform to, float r) { for (int i = 0; i < bits.Count; i++) { var b = bits[i]; if ((b.p - to.position).magnitude < r) { b.home = to; b.homing = 0; b.rest = false; bits[i] = b; } } }

        // ------------------------------------------------------------------ frame
        void LateUpdate()
        {
            if (game == null || !game.Ready) return; float dt = Mathf.Min(Time.deltaTime, .05f); var w = game.World; squelch -= dt; Array.Clear(dn, 0, Tints);
            for (int i = jets.Count - 1; i >= 0; i--) { var j = jets[i]; j.left -= dt; if (j.left <= 0) { jets.RemoveAt(i); continue; } float beat = .35f + .65f * Mathf.Abs(Mathf.Sin(Time.time * 9 + i)); j.owed += j.rate * dt * beat; int n = (int)j.owed; j.owed -= n; jets[i] = j; var at = j.on ? j.on.TransformPoint(j.at) : j.at; var d = j.on ? j.on.TransformDirection(j.dir) : j.dir; Spray(at, d, n, j.power * Mathf.Min(1, .35f + j.left) * beat, .16f); }
            for (int i = drops.Count - 1; i >= 0; i--)
            {
                var d = drops[i]; d.life -= dt; d.v += Vector3.down * (On ? 13 : 5) * dt; if (!On) { d.v *= 1 - dt * 1.6f; d.v += new Vector3(Mathf.Sin(Time.time * 5 + i), 0, Mathf.Cos(Time.time * 4 + i)) * dt * 2; } d.p += d.v * dt; float g = w.GroundAt(d.p.x, d.p.z);
                if (d.life <= 0 || d.p.y < g) { if (d.p.y < g && Random.value < .20f) Splat(d.p, d.size * Random.Range(4f, 9f)); drops[i] = drops[drops.Count - 1]; drops.RemoveAt(drops.Count - 1); continue; }
                drops[i] = d; if ((d.p - game.Player.Cam.transform.position).sqrMagnitude < .5f) continue; float sp = d.v.magnitude; dm[d.tint][dn[d.tint]++] = Matrix4x4.TRS(d.p, sp > .01f ? Quaternion.LookRotation(d.v) : Quaternion.identity, new Vector3(d.size, d.size, d.size * (On ? Mathf.Min(1 + sp * .07f, 1.8f) : .4f)));
            }
            var big = new Bounds(game.Player.Feet, Vector3.one * 600); for (int i = 0; i < Tints; i++) for (int o = 0; o < dn[i]; o += 500) Graphics.RenderMeshInstanced(new RenderParams(flat) { worldBounds = big, shadowCastingMode = ShadowCastingMode.Off }, drop[i], 0, dm[i], Mathf.Min(500, dn[i] - o), o);
            for (int i = 0; i < 4; i++) if (splats[i].Count > 0) Graphics.RenderMeshInstanced(new RenderParams(flat) { worldBounds = big, shadowCastingMode = ShadowCastingMode.Off, receiveShadows = true }, puddle[i], 0, splats[i]);
            for (int i = bits.Count - 1; i >= 0; i--)
            {
                var b = bits[i]; b.age += dt; if (b.home) { b.homing += dt * 2.2f; if (b.homing >= 1) { Sound.Play("squelch", .3f, Random.Range(1.1f, 1.5f), .04f); bits.RemoveAt(i); continue; } b.p = Vector3.Lerp(b.p, b.home.position + Vector3.down * .5f, b.homing * b.homing); b.a += b.spin * dt; bits[i] = b; continue; }
                if (b.age > 26 || b.p.y < -60) { bits.RemoveAt(i); continue; } float g = w.GroundAt(b.p.x, b.p.z) + .08f * b.scale;
                if (!b.rest)
                {
                    b.v += Vector3.down * 13 * dt; b.p += b.v * dt; b.a += b.spin * dt; if (Random.value < dt * 16) Spray(b.p, -b.v.normalized * .4f, 1, 2, .3f);
                    g = w.GroundAt(b.p.x, b.p.z) + .08f * b.scale; if (b.p.y < g)
                    {
                        var n = new Vector3(w.GroundAt(b.p.x - .3f, b.p.z) - w.GroundAt(b.p.x + .3f, b.p.z), .6f, w.GroundAt(b.p.x, b.p.z - .3f) - w.GroundAt(b.p.x, b.p.z + .3f)).normalized; float hit = -Vector3.Dot(b.v, n); b.p.y = g; b.bounces++; float bouncy = b.kind == 3 ? .78f : b.kind == 7 ? .55f : .42f;
                        b.v = Vector3.Reflect(b.v, n) * bouncy; b.spin *= .6f; if (hit > 1.6f) { Splat(b.p, Random.Range(.25f, .6f)); Spray(b.p, Vector3.up, 5, 2.4f, .8f); float far = (b.p - game.Player.Feet).magnitude; if (squelch <= 0 && far < 22) { squelch = .07f; Sound.Play(b.kind == 3 ? "boing" : b.kind == 2 || b.kind == 5 ? "bone" : "squelch", .5f * (1 - far / 26), Random.Range(.85f, 1.35f)); } }
                        if (b.v.magnitude < .9f || b.bounces > 9) { b.rest = true; }
                    }
                }
                else { if (b.p.y > g + .12f) { b.rest = false; b.v = Vector3.zero; } b.p.y = Mathf.Min(b.p.y, g); if (b.age > 24) b.scale *= 1 - dt * 2; }
                bits[i] = b;
            }
            for (int k = 0; k < Bits.Length; k++)
            {
                int n = 0; foreach (var b in bits) if (b.kind == k && n < one.Length) one[n++] = Matrix4x4.TRS(b.p, Quaternion.AngleAxis(b.a, b.axis), Vector3.one * b.scale); if (n == 0) continue;
                foreach (var (m, local) in bitMesh[k]) { var ms = new Matrix4x4[n]; for (int i = 0; i < n; i++) ms[i] = one[i] * local; Graphics.RenderMeshInstanced(new RenderParams(mat) { worldBounds = big, shadowCastingMode = ShadowCastingMode.On, receiveShadows = true }, m, 0, ms, n); }
            }
        }
        public int Count => bits.Count;
    }
}
