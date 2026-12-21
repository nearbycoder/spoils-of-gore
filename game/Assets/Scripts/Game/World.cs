using System.Collections.Generic; using Spoils.Core; using UnityEngine; using UnityEngine.Rendering;
namespace Spoils
{
    public sealed class Station { public string Id, Prompt; public Vector3 At; public float Radius; public Transform T; }

    /// <summary>Builds each battlefield out of Angelo models and a little generated masonry.</summary>
    public sealed class World : MonoBehaviour
    {
        public static World I; public int Act; public readonly List<Station> Stations = new List<Station>(); public readonly List<Vector3> Masts = new List<Vector3>(); public Transform Gun, Cup, Gate, Dray, Juno, Colonel, General, Rack, LightBeam; public Vector3 CupHome, HopperScale; public Transform Hopper; public Vector3 Spawn; public float SpawnYaw; public Vector2 Limit;
        PileField pile; static Material paint; Transform root; float gateOpen; public bool GateOpened; public readonly Dictionary<int, Transform> StiffById = new Dictionary<int, Transform>(); readonly List<(Transform t, Vector3 home)> stiffs = new List<(Transform, Vector3)>(); Transform sails; public Who Speaking; public float Talking; readonly Dictionary<Transform, Quaternion> rest = new Dictionary<Transform, Quaternion>();
        public static Material Paint { get { if (!paint) paint = new Material(Shader.Find("Spoils/Paint")) { enableInstancing = true, name = "Paint" }; return paint; } }
        static readonly Dictionary<string, GameObject> cache = new Dictionary<string, GameObject>();

        public static GameObject Make(string model, Transform parent, Vector3 p, float yaw = 0, float scale = 1, bool solid = false, bool shadow = true, Material mat = null)
        {
            if (!cache.TryGetValue(model, out var src)) cache[model] = src = Resources.Load<GameObject>("Models/" + model);
            if (!src) { Debug.LogError("missing model " + model); return new GameObject(model); }
            var g = Instantiate(src, parent); g.name = model; g.transform.localPosition = p; g.transform.localRotation = Quaternion.Euler(0, yaw, 0) * src.transform.localRotation; g.transform.localScale = src.transform.localScale * scale;
            foreach (var r in g.GetComponentsInChildren<MeshRenderer>()) { r.sharedMaterial = mat ? mat : Paint; r.shadowCastingMode = shadow ? ShadowCastingMode.On : ShadowCastingMode.Off; r.lightProbeUsage = LightProbeUsage.Off; r.reflectionProbeUsage = ReflectionProbeUsage.Off; if (solid) { var c = r.gameObject.AddComponent<MeshCollider>(); c.sharedMesh = r.GetComponent<MeshFilter>().sharedMesh; } }
            return g;
        }
        static Color Hex(uint c) => new Color((c >> 16 & 255) / 255f, (c >> 8 & 255) / 255f, (c & 255) / 255f);
        static Material Ground(uint a, uint b, uint line, float size, float gap, float style, float wet = 0)
        { var m = new Material(Shader.Find("Spoils/Ground")); m.SetColor("_A", Hex(a)); m.SetColor("_B", Hex(b)); m.SetColor("_Line", Hex(line)); m.SetFloat("_Size", size); m.SetFloat("_Gap", gap); m.SetFloat("_Style", style); m.SetFloat("_Wet", wet); return m; }

        GameObject Slab(string n, Material m, List<Vector3> v, List<Vector3> nrm, List<int> t)
        { var g = new GameObject(n); g.transform.SetParent(root, false); var mesh = new Mesh { indexFormat = IndexFormat.UInt32 }; mesh.SetVertices(v); mesh.SetNormals(nrm); mesh.SetTriangles(t, 0); g.AddComponent<MeshFilter>().sharedMesh = mesh; var r = g.AddComponent<MeshRenderer>(); r.sharedMaterial = m; r.shadowCastingMode = ShadowCastingMode.Off; return g; }
        static void Quad(List<Vector3> v, List<Vector3> n, List<int> t, Vector3 a, Vector3 b, Vector3 c, Vector3 d) { int i = v.Count; var k = Vector3.Cross(b - a, c - a).normalized; v.Add(a); v.Add(b); v.Add(c); v.Add(d); for (int j = 0; j < 4; j++) n.Add(k); t.AddRange(new[] { i, i + 1, i + 2, i, i + 2, i + 3 }); }
        void Block(Material m, Vector3 c, Vector3 s, bool solid = true)
        {
            List<Vector3> v = new List<Vector3>(), n = new List<Vector3>(); var t = new List<int>(); s *= .5f; Vector3 P(float x, float y, float z) => c + new Vector3(x * s.x, y * s.y, z * s.z);
            Quad(v, n, t, P(-1, 1, -1), P(-1, 1, 1), P(1, 1, 1), P(1, 1, -1)); Quad(v, n, t, P(-1, -1, -1), P(-1, 1, -1), P(1, 1, -1), P(1, -1, -1)); Quad(v, n, t, P(1, -1, 1), P(1, 1, 1), P(-1, 1, 1), P(-1, -1, 1)); Quad(v, n, t, P(-1, -1, 1), P(-1, 1, 1), P(-1, 1, -1), P(-1, -1, -1)); Quad(v, n, t, P(1, -1, -1), P(1, 1, -1), P(1, 1, 1), P(1, -1, 1));
            var g = Slab("Block", m, v, n, t); if (solid) { var b = g.AddComponent<BoxCollider>(); b.center = c; b.size = s * 2; }
        }

        public void Build(GameState g)
        {
            I = this; Act = g.Act; pile = g.Pile; if (root) Destroy(root.gameObject); root = new GameObject("Act " + Act).transform; root.SetParent(transform, false); Stations.Clear(); Masts.Clear(); Lighting.I.Lamps.Clear(); stiffs.Clear(); StiffById.Clear(); onRack.Clear(); rest.Clear(); gateOpen = 0; GateOpened = false; LightBeam = sails = Gate = General = null; Talking = 0;
            if (Act == 0) Mint(); else if (Act == 1) Dock(); else Land(); Stiffs(g); if (g.GateOpen) { OpenGate(); gateOpen = 1; }
        }
        void Add(string id, string prompt, Vector3 at, float r, Transform t = null) => Stations.Add(new Station { Id = id, Prompt = prompt, At = at, Radius = r, T = t });
        /// <summary>Gun, van, operating table and rack always stand together, with the Colonel supervising.</summary>
        void Plaza(Vector3 o)
        {
            float Y(float x, float z) => Act == 2 ? PileField.FloorAt(2, x, z) : 0; Vector3 At(float x, float z, float y = 0) => new Vector3(o.x + x, Y(o.x + x, o.z + z) + y, o.z + z);
            var s = Make("gun", root, At(0, 2.2f), 0, 1.35f, true); Gun = s.transform; Cup = s.transform.Find("Cup"); CupHome = Cup ? Cup.localPosition : default; Hopper = s.transform.Find("Hopper"); HopperScale = Hopper ? Hopper.localScale : Vector3.one; Add("gun", "Load the gun", At(0, 2.2f, 1), 3.4f, Gun);
            Make("loose", root, At(1.5f, -1.5f), 20, 1, false, true); Make("loose", root, At(-1.9f, 2.9f), 140, 1.1f, false, true); Make("standing", root, At(2.0f, 2.6f), 8, 1.1f, false, true); Make("standing", root, At(-3.2f, -.1f), 154, 1, false, true); Make("loose", root, At(-9.3f, -2.4f), 260, .9f, false, true);
            Make("van", root, At(-7.6f, .8f), 164, 1.15f, true); Dray = Make("dray", root, At(-4.5f, -.9f), 150, 1.12f).transform; Add("shop", "Dray's van", At(-5.9f, -1.6f, 1), 3.6f, Dray);
            Make("slab", root, At(7.4f, -.2f), 194, 1.15f, true); Juno = Make("juno", root, At(7.0f, 1.15f), 186, 1.12f).transform; Add("chart", "Let Juno operate", At(7.3f, -1.0f, 1), 3.2f, Juno);
            Rack = Make("rack", root, At(12.8f, -.6f), 205, 1.25f, true).transform; Add("mantel", "The Colonel, so far", At(12.4f, -1.8f, 1), 2.8f, Rack);
            Make("headcrate", root, At(3.6f, .7f), 172, 1.15f, true); Colonel = Make("colonel", root, At(3.6f, .7f, .95f), 0, 1.35f).transform;
            if (Act == 2) { Make("headcrate", root, At(4.9f, 1.2f), 192, 1.0f, true); General = Make("general", root, At(4.9f, 1.2f, .84f), 0, 1.3f).transform; }
            Lighting.I.AddLamp(At(-6.4f, -1.6f, 2.8f), 7, .8f); Lighting.I.AddLamp(At(7.1f, -.8f, 2.5f), 6, .9f, 0xFFE3B0); Lighting.I.AddLamp(At(1.6f, .4f, 3.0f), 6.5f, .55f);
            Spawn = At(1.5f, -3.5f); SpawnYaw = 0;
        }
        void Rim(Material deck, Material wall, Material coping, float outX, float outZ)
        {
            float x = pile.SizeX * .5f, z = pile.SizeZ * .5f; List<Vector3> v = new List<Vector3>(), n = new List<Vector3>(); var t = new List<int>(); Vector3 P(float a, float b, float y = 0) => new Vector3(a, y, b);
            Quad(v, n, t, P(-outX, -outZ), P(-outX, -z), P(outX, -z), P(outX, -outZ)); Quad(v, n, t, P(-outX, z), P(-outX, outZ), P(outX, outZ), P(outX, z)); Quad(v, n, t, P(-outX, -z), P(-outX, z), P(-x, z), P(-x, -z)); Quad(v, n, t, P(x, -z), P(x, z), P(outX, z), P(outX, -z)); Slab("Deck", deck, v, n, t);
            v.Clear(); n.Clear(); t.Clear(); const float D = -18; Quad(v, n, t, P(-x, z, D), P(-x, z), P(x, z), P(x, z, D)); Quad(v, n, t, P(x, -z, D), P(x, -z), P(-x, -z), P(-x, -z, D)); Quad(v, n, t, P(x, z, D), P(x, z), P(x, -z), P(x, -z, D)); Quad(v, n, t, P(-x, -z, D), P(-x, -z), P(-x, z), P(-x, z, D)); Slab("Walls", wall, v, n, t);
            float w = .55f; Block(coping, P(0, z + w * .5f, .03f), new Vector3(x * 2 + w * 2, .12f, w), false); Block(coping, P(0, -z - w * .5f, .03f), new Vector3(x * 2 + w * 2, .12f, w), false); Block(coping, P(x + w * .5f, 0, .03f), new Vector3(w, .12f, z * 2), false); Block(coping, P(-x - w * .5f, 0, .03f), new Vector3(w, .12f, z * 2), false);
        }
        GameObject FloorMesh(Material m, float hx, float hz, float step)
        {
            int w = Mathf.CeilToInt(hx * 2 / step), h = Mathf.CeilToInt(hz * 2 / step); List<Vector3> v = new List<Vector3>(), n = new List<Vector3>(); var t = new List<int>(); float F(float a, float b) => PileField.FloorAt(Act, a, b);
            for (int j = 0; j <= h; j++) for (int i = 0; i <= w; i++) { float x = -hx + i * hx * 2 / w, z = -hz + j * hz * 2 / h; v.Add(new Vector3(x, F(x, z), z)); n.Add(new Vector3(F(x - 1, z) - F(x + 1, z), 2, F(x, z - 1) - F(x, z + 1)).normalized); if (i < w && j < h) { int q = j * (w + 1) + i; t.AddRange(new[] { q, q + w + 1, q + 1, q + 1, q + w + 1, q + w + 2 }); } }
            return Slab("Floor", m, v, n, t);
        }
        void Row(string model, Vector3 a, Vector3 b, int count, float yaw, float scale = 1, bool solid = false) { for (int i = 0; i < count; i++) Make(model, root, Vector3.Lerp(a, b, count == 1 ? .5f : i / (count - 1f)), yaw, scale, solid); }
        void Post(Vector3 p, float yaw, float r = 14) { Make("floodlight", root, p, yaw, 1, true); Lighting.I.AddLamp(p + Quaternion.Euler(0, yaw, 0) * new Vector3(0, 4.6f, 2.2f), r, .9f, 0xFFE2A0); }
        Transform At(string m, float x, float z, float yaw, float s = 1, bool solid = true, float sink = 0, float roll = 0, float nose = 0) { var t = Make(m, root, new Vector3(x, (Act == 2 || pile.Inside(x, z) ? PileField.FloorAt(Act, x, z) : 0) - sink, z), yaw, s, solid).transform; if (roll != 0 || nose != 0) t.rotation = Quaternion.Euler(nose, 0, roll) * t.rotation; return t; }
        void Stain(System.Random r, float x0, float x1, float z0, float z1, int n) { for (int i = 0; i < n; i++) { var p = new Vector3(Mathf.Lerp(x0, x1, (float)r.NextDouble()), 0, Mathf.Lerp(z0, z1, (float)r.NextDouble())); if (pile.Inside(p.x, p.z, -.5f)) continue; p.y = GroundAt(p.x, p.z); Gore.I.Splat(p, .5f + (float)r.NextDouble() * 1.4f); } }

        // ------------------------------------------------------------------ act one
        void Mint()
        {
            var slab = Ground(0xA79C84, 0x7E7565, 0x201C1C, 1.7f, .014f, 0); var wall = Ground(0x6F675C, 0x575049, 0x1B1818, 2.0f, .012f, 4); var cope = Ground(0xD8CBAA, 0xB9AC8D, 0x221E1C, 1.6f, .02f, 0); float X = pile.SizeX * .5f, Z = pile.SizeZ * .5f; var rng = new System.Random(4);
            Rim(slab, wall, cope, 41, 35); FloorMesh(Ground(0x8C8372, 0x6A6358, 0x1D1A1A, 2, .012f, 0), X, Z, .6f); Limit = new Vector2(38.4f, 32.2f); Plaza(new Vector3(0, 0, -21.6f)); Spawn = new Vector3(2.15f, 0, -27.4f);
            string[] w = { "wall", "wall2", "wall3" }; void Side(Vector3 a, Vector3 b, int n, float yaw) { for (int i = 0; i < n; i++) Make(w[rng.Next(3) == 0 ? 1 : rng.Next(2) * 2], root, Vector3.Lerp(a, b, (i + .5f) / n), yaw, 1.18f, true); }
            Side(new Vector3(-40, 0, 34.4f), new Vector3(40, 0, 34.4f), 9, 180); Side(new Vector3(-40, 0, -34), new Vector3(40, 0, -34), 9, 0); Side(new Vector3(-40.4f, 0, 34), new Vector3(-40.4f, 0, -34), 7, 90); Side(new Vector3(40.4f, 0, 34), new Vector3(40.4f, 0, -4.4f), 4, -90); Side(new Vector3(40.4f, 0, -14), new Vector3(40.4f, 0, -34), 2, -90);
            for (int i = 0; i < 6; i++) { float x = -27.5f + i * 11; Make(i == 1 || i == 4 ? "column2" : "column", root, new Vector3(x, 0, Z + 5.2f), rng.Next(360), 1.2f, true); } foreach (var z in new[] { -9f, 2, 13 }) { Make(z > 0 ? "column" : "column2", root, new Vector3(-X - 5.6f, 0, z), rng.Next(360), 1.2f, true); Make(z > 10 ? "column2" : "column", root, new Vector3(X + 5.6f, 0, z + 2), rng.Next(360), 1.2f, true); }
            At("statue", 33.2f, 10, -105, 1.35f); At("press", -33.5f, -3, 90, 1.35f); At("tank", -14, 25.4f, 150, 1.25f, true, .15f, 4, -7); At("plane", 21, 25.6f, 205, 1.25f, true, .3f); At("cafe", -35, -25.5f, 60, 1.05f);
            foreach (var p in new[] { (-19f, -21.5f, 20), (-24f, -20f, 60), (19.6f, -21.5f, -14), (31f, -24f, 80), (31f, 0.5f, 100), (8f, 27.5f, 175), (-32f, 12f, 80) }) At("sandbags", p.Item1, p.Item2, p.Item3); foreach (var p in new[] { (-27f, 24f, 20), (33f, 22f, 70), (-34f, 20f, 80), (2f, 30.6f, 0) }) At("wire", p.Item1, p.Item2, p.Item3);
            for (int i = 0; i < 8; i++) At("grave", 25.5f + i % 4 * 2.1f, -29.5f + i / 4 * 2.2f, rng.Next(-14, 14), 1.1f); for (int i = 0; i < 7; i++) { float a = (float)rng.NextDouble() * 6.28f; At("rubble", Mathf.Cos(a) * 34, Mathf.Sin(a) * 28, rng.Next(360), .9f + (float)rng.NextDouble() * .5f); }
            foreach (var p in new[] { (-13f, -26f), (-12.2f, -25.3f), (15.8f, -25.5f), (28.5f, 5.4f), (-29f, 8f), (-28f, 7.4f) }) At("drum", p.Item1, p.Item2, rng.Next(360), 1, true); At("crates", -17, -27.5f, 24); At("crates", 20.5f, -27.8f, -30); At("deadtree", -30, 29, 40, 1.4f); At("deadtree", 35, 29.5f, 10, 1.2f); At("pole", -36.5f, -14, 0, 1.1f); At("pole", 37, 17, 40, 1.1f);
            Post(new Vector3(-X - 2.6f, 0, -Z - 2.6f), 45); Post(new Vector3(X + 2.6f, 0, -Z - 2.6f), -45); Post(new Vector3(-X - 2.6f, 0, Z + 2.6f), 135); Post(new Vector3(X + 2.6f, 0, Z + 2.6f), -135); Post(new Vector3(31, 0, -14.4f), 40, 10);
            Gate = Make("gate", root, new Vector3(40, 0, -9), -90, 1.5f, true).transform; Add("gate", "Go down to the dry dock", new Vector3(37, 1, -9), 4f, Gate); Stain(rng, -36, 36, -31, 31, 46); Backdrop(40, 34);
        }
        // ------------------------------------------------------------------ act two
        void Dock()
        {
            var deck = Ground(0x8F8878, 0x6E685C, 0x1E1A1A, 2.6f, .012f, 0); var wall = Ground(0x7A6A50, 0x5C4E3E, 0x1F1816, 2.4f, .012f, 4); var cope = Ground(0xD7A43A, 0x2A2522, 0x1A1614, .9f, .01f, 0); float X = pile.SizeX * .5f, Z = pile.SizeZ * .5f; var rng = new System.Random(8);
            Rim(deck, wall, cope, 78, 68); FloorMesh(Ground(0x6B5B48, 0x54463A, 0x2A211E, 3, .03f, 3, 1), X, Z, 1.2f); Limit = new Vector2(66, 58); Plaza(new Vector3(0, 0, -42.2f)); Spawn = new Vector3(2.15f, 0, -48.4f);
            Row("warehouse", new Vector3(-48, 0, -61), new Vector3(48, 0, -61), 8, 0, 1.3f, true); Row("warehouse", new Vector3(-68, 0, -38), new Vector3(-68, 0, 40), 6, 90, 1.3f, true); foreach (var x in new[] { -33f, 35 }) Make("crane", root, new Vector3(x, 0, -45), x < 0 ? 8 : -10, 1.15f, true); Make("crane", root, new Vector3(-34, 0, 45), 172, 1.15f, true); Make("crane", root, new Vector3(38, 0, 46), 190, 1.15f, true);
            // the navy
            At("ship", -21, 5, 158, 1.35f, true, 1.4f, 13, -5); At("sub", 25, 6, 34, 1.5f, true, .8f, -14, 7); At("boat", 6, -14, 140, 1.5f, true, .1f, 12); At("boat", 38, -18, 70, 1.5f, true, .1f, -9); At("boat", -38, -22, 10, 1.4f, true, .1f, 8); At("anchor", 5, 23, 30, 1.6f, true, .6f, 18); foreach (var p in new[] { (-4f, 12f), (14f, -24f), (42f, 14f), (-42f, 24f), (17f, 27f) }) At("seamine", p.Item1, p.Item2, 30, 1.6f);
            Make("ship", root, new Vector3(16, -4, 92), 200, 2.1f, false).transform.Rotate(0, 0, -9, Space.World); Make("ship", root, new Vector3(-70, -6, 118), 150, 2.3f, false).transform.Rotate(0, 0, 14, Space.World);
            for (int i = 0; i < 9; i++) { float x = -40 + i * 10; Make("bollard", root, new Vector3(x, 0, Z + 1.6f), i * 50, 1.3f, true); if (Mathf.Abs(x) > 16) Make("bollard", root, new Vector3(x + 3, 0, -Z - 1.6f), i * 70, 1.3f, true); }
            for (int i = 0; i < 16; i++) { float a = i / 16f * 6.283f; var p = new Vector3(Mathf.Cos(a) * (X + 8), 0, Mathf.Sin(a) * (Z + 9)); if (p.z < -Z + 4 && Mathf.Abs(p.x) < 21) continue; p.x = Mathf.Abs(p.x) < X + 3 && Mathf.Abs(p.z) < Z + 3 ? Mathf.Sign(p.x) * (X + 5) : p.x; Make(i % 4 == 3 ? "drum" : i % 4 == 2 ? "sandbags" : "crates", root, p, rng.Next(360), 1.3f, true); }
            foreach (var p in new[] { new Vector3(-X - 3, 0, -Z - 3), new Vector3(X + 3, 0, -Z - 3), new Vector3(-X - 3, 0, Z + 3), new Vector3(X + 3, 0, Z + 3), new Vector3(-X - 3, 0, 0), new Vector3(22, 0, -Z - 5), new Vector3(-22, 0, -Z - 5), new Vector3(X + 3, 0, 8) }) Post(p, Mathf.Atan2(-p.x, -p.z) * Mathf.Rad2Deg);
            foreach (var p in new[] { new Vector3(-X - 5, 0, -Z - 2), new Vector3(X + 5, 0, -Z - 2), new Vector3(-X - 5, 0, Z + 2), new Vector3(X + 5, 0, Z + 2), new Vector3(-14, 0, Z + 4), new Vector3(14, 0, Z + 4), new Vector3(-26, 0, -Z - 3), new Vector3(28, 0, -Z - 3), new Vector3(-X - 4, 0, 12), new Vector3(X + 4, 0, -12) }) Mast(p, 1.4f);
            At("tank", 58, -34, 210, 1.3f, true, .1f, 0, 0); At("wire", 57, 28, 80, 1.3f); At("wire", 57, 36, 100, 1.3f); At("cafe", -57, -26, 100); for (int i = 0; i < 6; i++) At("grave", -58 + i % 3 * 2.2f, 48 + i / 3 * 2.4f, rng.Next(-14, 14), 1.2f);
            Gate = Make("gate", root, new Vector3(70, 0, 0), -90, 2.2f, true).transform; Add("gate", "Walk out into No Man's Land", new Vector3(65, 1, 0), 5f, Gate); var brick = Ground(0x8A4A2C, 0x6E3A24, 0x20130F, 1.2f, .03f, 1); Block(brick, new Vector3(70, 2.4f, 33), new Vector3(1.5f, 4.8f, 54)); Block(brick, new Vector3(70, 2.4f, -34), new Vector3(1.5f, 4.8f, 56)); Block(brick, new Vector3(0, .8f, 60), new Vector3(140, 1.6f, 1.2f)); Stain(rng, -62, 62, -54, 54, 60); Backdrop(80, 62);
        }
        void Mast(Vector3 p, float s) { Make("standpipe", root, p, p.x * 9, s * 1.35f, true); Masts.Add(p + Vector3.up * 3.9f * s * 1.35f); }
        // ------------------------------------------------------------------ act three
        void Land()
        {
            FloorMesh(Ground(0x7C5A44, 0x5C4035, 0x2B1A1A, 4, .02f, 3, 1), 230, 200, 2.6f); Limit = new Vector2(148, 128); Plaza(new Vector3(0, 0, -103)); Spawn = new Vector3(2.15f, 0, -109.5f); var rng = new System.Random(12); float R(float a, float b) => Mathf.Lerp(a, b, (float)rng.NextDouble());
            // buried under the heap, waiting
            At("tank", -46, 22, 35, 2.2f, true, .4f, 9); At("chapel", 22, 46, 200, 1.5f, true, 2, 7); At("tank", 50, -20, 120, 2.0f, true, .5f, -12); At("plane", 4, -34, 160, 2.6f, true, .6f); At("plane", -22, 62, 60, 2.4f, true, .5f); At("cafe", 60, 34, 200, 1.8f); At("statue", -64, -26, 60, 2.0f, true, .8f, 10); At("searchlight", 30, 10, 80, 1.8f);
            // round the edge, and beyond it
            At("windmill", -120, 48, 130, 1.9f, true, .5f); sails = root.GetChild(root.childCount - 1).Find("Sails"); At("chapel", 118, 66, 215, 1.7f, true, .6f, -4); At("windmill", 134, -70, 250, 1.6f, true, .4f); At("tank", 112, -34, 250, 1.5f); At("tank", -112, -52, 70, 1.5f, true, .3f, 8); At("tank", -96, 88, 150, 1.6f, true, .6f, -10); At("plane", 96, 92, 230, 1.8f); At("plane", -128, 4, 80, 1.7f); LightBeam = At("searchlight", 44, -112, 0, 1.4f).Find("Lamp"); At("searchlight", -44, -112, 0, 1.4f);
            string[] kit = { "deadtree", "wire", "rubble", "rock", "deadtree", "wire", "grave", "sandbags", "drum", "trench", "pole" };
            for (int i = 0; i < 150; i++) { float a = R(0, 6.283f), r = R(1.10f, 1.52f); float x = Mathf.Cos(a) * 110 * r, z = Mathf.Sin(a) * 90 * r; if (z < -84 && Mathf.Abs(x) < 30) continue; var m = kit[rng.Next(kit.Length)]; At(m, x, z, rng.Next(360), m == "rock" ? R(1, 2.6f) : R(1.1f, 1.7f), m != "grave" && m != "wire", m == "rock" ? .4f : .05f, m == "pole" ? R(-14, 14) : 0); }
            for (int i = 0; i < 40; i++) { float a = R(0, 6.283f), r = Mathf.Sqrt(R(0, 1)) * .8f; var m = kit[rng.Next(kit.Length)]; At(m, Mathf.Cos(a) * 110 * r, Mathf.Sin(a) * 90 * r, rng.Next(360), R(1.4f, 2.2f), false, .1f, R(-9, 9)); }
            for (int i = 0; i < 40; i++) { float x = -92 + i % 10 * 3.4f, z = -118 - i / 10 * 3.6f; At("grave", x, z, rng.Next(-10, 10), 1.3f, false); } for (int i = -3; i <= 3; i++) if (Mathf.Abs(i) > 1) { At("trench", i * 11, -96.5f, 180, 1.4f); At("sandbags", i * 11 + 5, -95.6f, 180, 1.4f); }
            foreach (var p in new[] { (-17f, -98f), (20f, -98f), (-34f, -101f), (38f, -101f) }) Post(new Vector3(p.Item1, PileField.FloorAt(2, p.Item1, p.Item2), p.Item2), 0, 16);
            for (int i = 0; i < 12; i++) { float a = (i + .5f) / 12f * 6.283f, x = Mathf.Cos(a) * 118, z = Mathf.Sin(a) * 97; Mast(new Vector3(x, PileField.FloorAt(2, x, z), z), 2f); } foreach (var p in new[] { new Vector2(-62, 0), new Vector2(62, 8), new Vector2(0, 0), new Vector2(-30, 44), new Vector2(34, -46), new Vector2(-34, -40), new Vector2(38, 48) }) Mast(new Vector3(p.x, PileField.FloorAt(2, p.x, p.y), p.y), 6.5f);
            Stain(rng, -60, 60, -125, -92, 50); Backdrop(210, 175);
        }
        // ------------------------------------------------------------------ the Colonel's rack
        readonly List<GameObject> onRack = new List<GameObject>();
        /// <summary>Where each piece hangs on the canvas, and how big, in rack space (x is the Colonel's left).</summary>
        static readonly (float x, float y, float s)[] Slot = { (-1.02f, .84f, .85f), (0, 1.93f, .55f), (.72f, 1.42f, .85f), (0, 1.12f, .62f), (.09f, 2.08f, .7f), (0, 1.42f, .62f), (-.17f, 1.22f, .5f), (.18f, .92f, .6f), (0, .30f, .85f), (0, 1.30f, .62f), (.24f, 2.00f, .6f), (-.10f, 1.52f, .55f) };
        /// <summary>Found pieces are pinned up where they used to go.</summary>
        public void SetParts(GameState g)
        {
            foreach (var o in onRack) Destroy(o); onRack.Clear(); if (!Rack) return; var mo = Colonel ? Colonel.Find("Moustache") : null; if (mo) mo.gameObject.SetActive(g.Found.Contains(1)); if (g.Finished) return;
            foreach (int i in g.Found) { var s = Slot[i]; var o = Make("part_" + i, root, Vector3.zero, 0, s.s * 1.25f, false, true); o.transform.position = Rack.position + Quaternion.Euler(0, 205, 0) * new Vector3(s.x, s.y - .12f, .10f + i * .012f) * 1.25f; o.transform.rotation = Quaternion.Euler(0, 205, 0) * o.transform.rotation; onRack.Add(o); }
        }
        /// <summary>What you can see past the walls: mud on this side, river, and then the city.</summary>
        void Backdrop(float hx, float hz)
        {
            List<Vector3> v = new List<Vector3>(), n = new List<Vector3>(); var t = new List<int>(); float y = Act == 2 ? -2.6f : -1.2f, e = 700; void Q(float x0, float z0, float x1, float z1, float h) => Quad(v, n, t, new Vector3(x0, h, z0), new Vector3(x0, h, z1), new Vector3(x1, h, z1), new Vector3(x1, h, z0));
            var mud = Act == 0 ? Ground(0x3E4652, 0x2C333F, 0x12151D, 4, .02f, 3) : Act == 1 ? Ground(0x7A5C36, 0x5A4329, 0x271B16, 4, .02f, 3) : Ground(0x7C5A44, 0x5C4035, 0x2B1A1A, 4, .02f, 3); if (Act == 2) { Q(-e, -e, -hx, hz, y + 1.5f); Q(hx, -e, e, hz, y + 1.5f); Q(-hx, -e, hx, -hz, y + 1.5f); } else { Q(-e, -e, -hx, hz + 26, y); Q(hx, -e, e, hz + 26, y); Q(-hx, -e, hx, -hz, y); Q(-hx, hz - 3, hx, hz + 26, y); } Slab("Mud", mud, v, n, t);
            v.Clear(); n.Clear(); t.Clear(); Q(-e, hz - 8, e, e, y - .6f); var sea = new Material(Shader.Find("Spoils/Sea")); sea.SetColor("_Deep", Hex(Act == 0 ? 0x0B1422u : Act == 1 ? 0x4A3418u : 0x3A1416u)); Slab("River", sea, v, n, t); if (Act == 2) return;
            var rng = new System.Random(Act + 21); float R(float a, float b) => Mathf.Lerp(a, b, (float)rng.NextDouble()); string[] kit = { "deadtree", "deadtree", "wall", "wall2", "pole", "wire", "rubble", "chapel", "tank", "windmill", "warehouse", "wall3" };
            for (int i = 0; i < 64; i++) { float a = 1.75f + i / 64f * 2.95f + (i % 2) * .02f; if (i % 9 == 0) a = i < 32 ? 1.5f : 4.85f; float d = Mathf.Max(hx, hz) + R(12, 90); var m = kit[rng.Next(kit.Length)]; float x = Mathf.Sin(a) * d, z = Mathf.Cos(a) * d; if (Mathf.Abs(x) < hx + 6 && Mathf.Abs(z) < hz + 6) continue; Make(m, root, new Vector3(x, y - .1f, z), rng.Next(360), R(1.1f, 1.9f), false, false); }
            for (int i = 0; i < 9; i++) Make(i % 3 == 0 ? "boat" : i % 3 == 1 ? "wire" : "deadtree", root, new Vector3(-hx + i * hx / 4 + R(-4, 4), y, hz + R(9, 24)), rng.Next(360), 1.6f, false, false);
        }

        // ------------------------------------------------------------------ the staff
        void Stiffs(GameState g)
        {
            int n = pile.Act.Stiffs; var rng = new System.Random(100 + Act); float hx = pile.SizeX * .5f - 2, hz = pile.SizeZ * .5f - 2;
            for (int i = 0; i < n; i++)
            {
                float x, z; do { x = ((float)rng.NextDouble() * 2 - 1) * hx; z = ((float)rng.NextDouble() * 2 - 1) * hz; } while (pile.Top[pile.Index(x, z)] - pile.Floor[pile.Index(x, z)] < 2f);
                float d = i / (float)n; if (Act == 0 && i == 0) { x = 4.6f; z = -hz + 2.2f; d = 0; } int q = pile.Index(x, z); float y = i < 2 ? pile.Top[q] - .1f - i * .15f : Mathf.Lerp(pile.Top[q] - .15f, pile.Floor[q], Mathf.Pow(d, 1.15f)); if (g.Stiffs.Contains(i)) continue;
                var j = Make("stiff" + (i * 7 + Act) % 2, root, new Vector3(x, y, z), rng.Next(360), Act == 2 ? 2.1f : Act == 1 ? 1.6f : 1.35f, false, true).transform; j.rotation = Quaternion.Euler(rng.Next(-24, 24), 0, rng.Next(-24, 24)) * j.rotation; StiffById[i] = j; stiffs.Add((j, j.position));
            }
        }
        public Vector3 Muzzle => Gun ? Gun.position + Gun.rotation * new Vector3(0, 2.056f, 1.92f) * 1.35f : Vector3.zero;
        /// <summary>After the ending: two heads on the ground by the gun, getting on better.</summary>
        public void HeadsDown() { if (!Colonel || !General) return; int i = 0; foreach (var h in new[] { Colonel, General }) { h.gameObject.SetActive(true); h.localScale = Vector3.one * 1.35f; var p = Gun.position + new Vector3(2.0f + i * 1.0f, 0, 3.4f + i * .3f); p.y = GroundAt(p.x, p.z) + .02f; h.SetPositionAndRotation(p, Quaternion.Euler(0, 0, i == 0 ? 14 : -10)); i++; } }
        public void Forget(Transform t) { stiffs.RemoveAll(j => j.t == t); if (t) Destroy(t.gameObject); }
        public void TakeStiff(int id) { if (StiffById.TryGetValue(id, out var t)) { stiffs.RemoveAll(j => j.t == t); Destroy(t.gameObject); StiffById.Remove(id); } }

        // ------------------------------------------------------------------ ground
        public float GroundAt(float x, float z) => pile.Inside(x, z) ? pile.HeightAt(x, z) : Act == 2 ? PileField.FloorAt(2, x, z) : 0;
        public bool OnPile(Vector3 p) => pile.Inside(p.x, p.z) && pile.HeightAt(p.x, p.z) - pile.Sample(pile.Floor, p.x, p.z) > .06f;
        public bool Raycast(Ray r, float max, out Vector3 hit)
        {
            float step = Mathf.Max(.12f, max / 220f), t = 0; hit = default; float prev = 0;
            while (t < max) { t += step; var p = r.GetPoint(t); if (pile.Inside(p.x, p.z) && p.y < pile.HeightAt(p.x, p.z)) { float a = prev, b = t; for (int i = 0; i < 8; i++) { float m = (a + b) * .5f; p = r.GetPoint(m); if (p.y < pile.HeightAt(p.x, p.z)) b = m; else a = m; } hit = r.GetPoint(b); return true; } prev = t; }
            return false;
        }
        public void OpenGate() { GateOpened = true; }

        void Update()
        {
            float t = Time.time, dt = Time.deltaTime; if (LightBeam) LightBeam.Rotate(0, dt * 14, 0, Space.World); if (sails) sails.Rotate(0, 0, dt * 9, Space.Self); Talking -= dt; if (!Game.I || !Game.I.Player) return; var eye = Game.I.Player.Cam.transform.position;
            // everybody watches you work
            void Watch(Transform m, string part, Who who, float limit, float bob)
            {
                if (!m) return; var h = part == null ? m : m.Find(part); if (!h) return; if (!rest.TryGetValue(h, out var r0)) rest[h] = r0 = h.rotation; var d = eye - h.position; d.y *= .5f; float yaw = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg - Yaw(m, part == null); yaw = Mathf.Clamp(Mathf.DeltaAngle(0, yaw), -limit, limit);
                bool talk = Talking > 0 && Speaking == who; float flap = talk ? Mathf.Abs(Mathf.Sin(t * 17)) : 0; var q = Quaternion.Euler(0, yaw, 0) * Quaternion.Euler(Mathf.Sin(t * 1.1f + bob) * 1.5f - flap * 4, 0, Mathf.Sin(t * .9f + bob) * 3 + (talk ? Mathf.Sin(t * 8) * 4 : 0)) * r0; h.rotation = Quaternion.Slerp(h.rotation, q, 1 - Mathf.Exp(-dt * 6));
                var jaw = m.Find("Jaw"); if (jaw) { if (!rest.TryGetValue(jaw, out var j0)) rest[jaw] = j0 = jaw.localRotation; jaw.localRotation = Quaternion.Euler(flap * 24, 0, 0) * j0; }
            }
            Watch(Colonel, null, Who.Colonel, 180, 0); Watch(General, null, Who.General, 180, 2); Watch(Dray, "Head", Who.Dray, 75, 1); Watch(Juno, "Head", Who.Juno, 75, 3); if (GateOpened && Gate && gateOpen < 1) gateOpen = Mathf.Min(1, gateOpen + dt * .4f);
            if (Gate) { float a = Mathf.SmoothStep(0, 105, gateOpen); var l = Gate.Find("DoorL"); var r = Gate.Find("DoorR"); if (l) { l.localRotation = Quaternion.Euler(0, -a, 0); r.localRotation = Quaternion.Euler(0, a, 0); } }
            // the staff sink with the pile once uncovered, and twitch a little so you notice
            for (int i = 0; i < stiffs.Count; i++) { var (j, home) = stiffs[i]; if (!j) continue; float h = pile.HeightAt(home.x, home.z); float y = Mathf.Min(home.y, h - .02f); bool open = home.y > h - .35f; j.position = Vector3.Lerp(j.position, new Vector3(home.x, y + (open ? .05f * Mathf.Max(0, Mathf.Sin(t * 1.3f + i * 2)) : 0), home.z), dt * 8); if (open) j.Rotate(0, Mathf.Sin(t * 11 + i) * dt * 40 * Mathf.Max(0, Mathf.Sin(t * .8f + i) - .6f), 0, Space.World); }
        }
        static float Yaw(Transform m, bool self) => self ? 0 : Mathf.Atan2(m.forward.x, m.forward.z) * Mathf.Rad2Deg;
        public (int id, Transform t) NearestStiff(Vector3 p, float r) { int best = -1; Transform bt = null; float bd = r * r; foreach (var k in StiffById) { var q = k.Value.position; if (q.y < pile.HeightAt(q.x, q.z) - .45f) continue; float d = (q - p).sqrMagnitude; if (d < bd) { bd = d; best = k.Key; bt = k.Value; } } return (best, bt); }
    }
}
