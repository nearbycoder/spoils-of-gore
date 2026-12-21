using System; using System.Collections.Generic; using Spoils.Core; using UnityEngine; using UnityEngine.Rendering; using Random = UnityEngine.Random;
namespace Spoils
{
    /// <summary>Crows, balloons, dredgers, shafts and wind-up aeroplanes: everything that works while you do.</summary>
    public sealed class Helpers : MonoBehaviour
    {
        Game game; GameState S => game.S; readonly long[] got = new long[Defs.KindCount]; readonly System.Random rng = new System.Random();
        sealed class Crow { public Transform t, l, r; public float wait, k = -1; public Vector3 from, at; public float phase; }
        sealed class Balloon { public Transform t; public int state; public float k, rest; public Vector3 from; public int trips; }
        sealed class Dredge { public Transform t, jl, jr; public Vector3 at; public float y, tick; public LineRenderer rope; }
        sealed class Shaft { public Transform t; public Vector3 at; public float tick; }
        readonly List<Crow> crows = new List<Crow>(); readonly List<Balloon> balloons = new List<Balloon>(); readonly List<Dredge> dredges = new List<Dredge>(); readonly List<Shaft> shafts = new List<Shaft>(); int rows;
        public Vector3 SquadTarget; public bool SquadHeld; Vector3 squad; float squadTick, bare, pocket; Mesh bug; Material bugMat; readonly Matrix4x4[] bugs = new Matrix4x4[256]; public float BalloonEta; public bool BalloonComing; public double AutoRate;
        public void Init(Game g) { game = g; }
        public void Clear() { foreach (var o in crows) Destroy(o.t.gameObject); foreach (var o in balloons) Destroy(o.t.gameObject); foreach (var o in dredges) Destroy(o.t.gameObject); foreach (var o in shafts) Destroy(o.t.gameObject); crows.Clear(); balloons.Clear(); dredges.Clear(); shafts.Clear(); rows = 0; squad = SquadTarget = Vector3.zero; SquadHeld = false; }

        public void Tick(float dt)
        {
            AutoRate = 0; Crows(dt); Balloons(dt); if (S.Act == 1) Dredges(dt); if (S.Act == 2) { Shafts(dt); if (S.Owned.Contains("flare")) Squad(dt); }
            if (S.Owned.Contains("hole")) { pocket -= dt; if (S.BagCount >= S.Capacity * .98 && pocket <= 0) { pocket = 2.5f; game.Fly.Launch(game.Player.Feet + Vector3.up * 1.2f, S.Bag, 26, .4f); S.SendUp(1, out _); Sound.Play("launch", .5f, 1.2f); } }
        }
        // ------------------------------------------------------------------ crows
        void Crows(float dt)
        {
            while (crows.Count < S.CountOf(ItemKind.Crow)) { var t = World.Make("crow", null, game.Player.Feet + Vector3.up * 6, 0, 1.15f).transform; crows.Add(new Crow { t = t, l = t.Find("WingL"), r = t.Find("WingR"), phase = crows.Count * 1.7f, wait = 1 + crows.Count * .7f }); Sound.Play("crow", .8f); }
            bool busy = Time.time - game.LastBiteTime < 1.6f; var c = game.Player.Feet;
            for (int i = 0; i < crows.Count; i++)
            {
                var o = crows[i]; o.wait -= dt; float a = Time.time * .55f + i * 6.283f / crows.Count; var hover = c + new Vector3(Mathf.Cos(a) * (4.2f + i % 3), 4.2f + Mathf.Sin(Time.time * 1.1f + o.phase) * .5f + i % 3 * .6f, Mathf.Sin(a) * (4.2f + i % 3)); float flap = 7;
                if (o.k < 0) { if (busy && o.wait <= 0) { o.k = 0; o.from = o.t.position; o.at = game.LastBite + new Vector3(Random.Range(-1.3f, 1.3f), 0, Random.Range(-1.3f, 1.3f)); o.at.y = game.World.GroundAt(o.at.x, o.at.z) + .3f; Sound.Play("swoop", .28f, Random.Range(.85f, 1.15f), .12f); } Face(o.t, Vector3.Lerp(o.t.position, hover, 1 - Mathf.Exp(-dt * 2.4f)), dt); }
                else
                {
                    float p = o.k; o.k += dt * 1.9f; if (o.k < 1) { float e = o.k * o.k; Face(o.t, Vector3.Lerp(o.from, o.at, e) + Vector3.up * Mathf.Sin(e * Mathf.PI) * 1.2f, dt); flap = 1; } else { if (p < 1) Strike(o); float e = Mathf.Min(1, o.k - 1); Face(o.t, Vector3.Lerp(o.at, hover, e * e * (3 - 2 * e)), dt); flap = 16; if (o.k >= 2) { o.k = -1; o.wait = (float)ToolMath.CrowInterval(S) * Random.Range(.8f, 1.1f) - 1.05f; } }
                }
                float w = Mathf.Sin(Time.time * flap + o.phase) * (flap < 2 ? 8 : 34); if (o.l) { o.l.localRotation = Quaternion.Euler(0, 0, w + (flap < 2 ? -30 : 0)); o.r.localRotation = Quaternion.Euler(0, 0, -w - (flap < 2 ? -30 : 0)); }
            }
        }
        void Strike(Crow o)
        {
            bool triple = Random.value < S[Stat.CrowCrit]; double h = ToolMath.CrowHaul(S, Math.Min(game.Tools.RateNow, 60000), triple); bool sky = game.Tools.Plugged || S.Tool == "flare"; long n; if (sky) n = S.DigToSky(o.at.x, o.at.z, 1.1f, h, got, out _); else n = S.DigToBag(o.at.x, o.at.z, 1.0f, h, got); if (n <= 0) return;
            game.Fly.Collect(o.at, 1, got, n, sky ? o.t : game.Player.Cam.transform, sky ? Vector3.zero : new Vector3(0, -.4f, .2f), triple ? 16 : 7, .5f); if (triple) { Sound.Play("crow", .4f, 1.2f, .3f); if (Random.value < .35f) { Gore.I.Fling(o.at, Vector3.up * 5 + Random.insideUnitSphere * 2.5f, 3); Gore.I.Spray(o.at, Vector3.up, 14, 4); } } game.Hud.Pop(n, triple);
        }
        static void Face(Transform t, Vector3 p, float dt) { var d = p - t.position; if (d.sqrMagnitude > 1e-5f) { var f = d; f.y *= .5f; if (f.sqrMagnitude > 1e-6f) t.rotation = Quaternion.Slerp(t.rotation, Quaternion.LookRotation(f), 1 - Mathf.Exp(-dt * 7)); } t.position = p; }
        // ------------------------------------------------------------------ balloons
        Vector3 Dock(int i) { var s = game.World.Gun.position; return s + new Vector3(3.6f + i % 3 * 1.5f, 2.7f + i / 3 * 1.7f + Mathf.Sin(Time.time * .9f + i) * .2f, -.5f + i % 2); }
        void Balloons(float dt)
        {
            while (balloons.Count < S.CountOf(ItemKind.Balloon)) { var t = World.Make("balloon", null, Dock(balloons.Count), 0, 1.1f).transform; balloons.Add(new Balloon { t = t }); Sound.Play("flare", .7f); }
            bool wants = S.BagCount >= S.Capacity * .97 && S.BagCount > 0; BalloonComing = false; foreach (var l in balloons) if (l.state == 1) BalloonComing = true; float eta = 999, sp = (float)S[Stat.BalloonSpeed] * 1.6f * (S.Act == 2 ? 2 : S.Act == 1 ? 1.4f : 1);
            for (int i = 0; i < balloons.Count; i++)
            {
                var l = balloons[i]; var target = game.Player.Feet + Vector3.up * 2.9f + game.Player.transform.right * .4f; l.rest -= dt;
                switch (l.state)
                {
                    case 0: l.t.position = Vector3.Lerp(l.t.position, Dock(i), dt * 2); if (wants && !BalloonComing && l.rest <= 0 && !game.Player.Lifting) { l.state = 1; BalloonComing = true; } if (l.rest > 0) eta = Mathf.Min(eta, l.rest); else eta = 0; break;
                    case 1: { var d = target - l.t.position; float m = sp * dt; l.t.position += Vector3.ClampMagnitude(d, m) + Vector3.up * Mathf.Sin(Time.time * 3) * .003f; if (d.magnitude < 1.4f) { if (S.BagCount >= S.Capacity * .5) { var mix = (double[])S.Bag.Clone(); S.SendUp(S[Stat.BalloonCarry], out _); for (int q = 0; q < 14; q++) { var one = new long[Defs.KindCount]; int k = 0; double r = Random.value, tot = 0; foreach (var z in mix) tot += z; r *= tot; for (int z = 0; z < mix.Length; z++) { r -= mix[z]; if (r <= 0 && mix[z] > 0) { k = z; break; } } one[k] = 1; game.Fly.Collect(game.Player.Feet + Vector3.up, .3f, one, 1, l.t, Vector3.down * .4f, 1, .5f); } Sound.Play("flare", .6f, Random.Range(.95f, 1.1f)); game.Hud.Pulse(); l.state = 2; l.k = 0; l.from = l.t.position; } else l.state = 0; } eta = 0; break; }
                    case 2: l.k += dt / 2.4f; l.t.position = l.from + new Vector3(Mathf.Sin(l.k * 5) * .6f, l.k * (1 - l.k * .55f) * 60, 0) + Lighting.City(.1f, 0, 230) * l.k * l.k; if (l.k >= 1) {  l.trips++; l.state = 0; l.t.position = Dock(i) + Vector3.up * 14; l.rest = l.trips % Math.Max(1, (int)S[Stat.BalloonLoads]) == 0 ? (float)ToolMath.BalloonRest(S) : .3f; } break;
                }
                l.t.rotation = Quaternion.Euler(Mathf.Sin(Time.time * 1.3f + i) * 4, Time.time * 14 + i * 60, Mathf.Cos(Time.time * 1.1f + i) * 4);
            }
            BalloonEta = eta;
        }
        // ------------------------------------------------------------------ dredgers
        void Dredges(float dt)
        {
            while (dredges.Count < S.CountOf(ItemKind.Dredge))
            {
                int i = dredges.Count; var at = new Vector3((i % 5 - 2) * 18, 0, (i / 5 * 2 - 1) * 17); var t = World.Make("dredge", null, at + Vector3.up * 16, i * 50, 1.9f).transform; var g = new Dredge { t = t, at = at, y = 16, jl = t.Find("JawL"), jr = t.Find("JawR"), tick = i * .05f }; g.rope = t.gameObject.AddComponent<LineRenderer>(); g.rope.sharedMaterial = World.Paint; g.rope.widthMultiplier = .1f; g.rope.startColor = g.rope.endColor = new Color(.05f, .04f, .05f, 1); g.rope.positionCount = 2; dredges.Add(g); if (Time.timeSinceLevelLoad > 3) Sound.Play("dredge", .8f);
            }
            foreach (var g in dredges)
            {
                float h = S.Pile.HeightAt(g.at.x, g.at.z), f = S.Pile.Sample(S.Pile.Floor, g.at.x, g.at.z); g.y = Mathf.MoveTowards(g.y, h + .35f, dt * (g.y > h + 3 ? 6 : 1.2f)); g.t.position = new Vector3(g.at.x, g.y + Mathf.Sin(Time.time * 3 + g.at.x) * .05f, g.at.z); float bite = Mathf.Abs(Mathf.Sin(g.tick * 6.283f)) * 34; if (g.jl) { g.jl.localRotation = Quaternion.Euler(0, 0, bite); g.jr.localRotation = Quaternion.Euler(0, 0, -bite); } g.rope.SetPosition(0, g.t.position + Vector3.up * 2.5f); g.rope.SetPosition(1, new Vector3(g.at.x, 60, g.at.z));
                if (g.y > h + 1) continue; g.tick += dt; if (g.tick < .5f) continue; g.tick -= .5f; if (h - f < .05f) { if (S.Pile.FindShells(rng, out var x, out var z)) { g.at = new Vector3(x, 0, z); g.y += 4; } continue; }
                long n = S.DigToSky(g.at.x, g.at.z, (float)S[Stat.DredgeWidth], S[Stat.DredgeRate] * .5, got, out _); AutoRate += n * 2; if (n > 0) { game.Fly.Collect(new Vector3(g.at.x, h, g.at.z), 1.4f, got, n, g.t, Vector3.up * .8f, 3, .6f); if (Random.value < .5f) game.Fly.Launch(g.t.position + Vector3.up * 3, got, n, 1); if (Random.value < .04f) { Gore.I.Fling(g.t.position + Vector3.up, Random.insideUnitSphere * 4 + Vector3.up * 6, -1, 1.3f); Gore.I.Spray(g.t.position, Vector3.up, 26, 5); if ((g.at - game.Player.Feet).magnitude < 20) Sound.Play("squelch", .4f); } }
            }
        }
        // ------------------------------------------------------------------ shafts
        void Shafts(float dt)
        {
            while (rows < S.CountOf(ItemKind.Shaft)) { for (int q = 0; q < 4; q++) { float x = (rows - 3.5f) * 20, z = (q - 1.5f) * 32; var at = new Vector3(x, PileField.FloorAt(2, x, z), z); shafts.Add(new Shaft { t = World.Make("shaft", null, at, 0, 2.2f, false, false).transform, at = at, tick = q * .12f }); Lighting.I.AddLamp(at + Vector3.up * 3, 11, .7f, 0xFF6A4A); } rows++; if (Time.timeSinceLevelLoad > 3) Sound.Play("shaft", .8f); }
            foreach (var w in shafts) { w.tick += dt; if (w.tick < .5f) continue; w.tick -= .5f; long n = S.DigToSky(w.at.x, w.at.z, (float)S[Stat.ShaftWidth], S[Stat.ShaftRate] / 4 * .5, got, out _); AutoRate += n * 2; if (n <= 0) continue; float h = game.World.GroundAt(w.at.x, w.at.z); if (Random.value < .4f) game.Fly.Launch(new Vector3(w.at.x, h + .5f, w.at.z), got, n, 1); if (Random.value < .03f) Gore.I.Fling(new Vector3(w.at.x, h + .5f, w.at.z), Vector3.up * 11 + Random.insideUnitSphere * 3, -1, 2); }
        }
        // ------------------------------------------------------------------ gnats
        void Squad(float dt)
        {
            if (!bug) { var g = Resources.Load<GameObject>("Models/gnat"); bug = g.GetComponentInChildren<MeshFilter>().sharedMesh; bugMat = new Material(World.Paint); bugMat.SetFloat("_Glow", 3.2f); }
            if (squad == Vector3.zero) { squad = game.Player.Feet + Vector3.up * 3; SquadTarget = new Vector3(0, 0, -60); }
            float h = S.Pile.HeightAt(SquadTarget.x, SquadTarget.z); SquadTarget.y = h; float rad = (float)S[Stat.GnatRadius]; int num = S.SquadronSize; bool stars = S.Pile.Inside(SquadTarget.x, SquadTarget.z) && h - S.Pile.Sample(S.Pile.Floor, SquadTarget.x, SquadTarget.z) > .06f; bare = stars ? 0 : bare + dt;
            if (bare > .5f && !(Inputs.Dig && S.Tool == "flare")) { bare = 0; if (S.Pile.FindShells(rng, out var x, out var z)) SquadTarget = new Vector3(x, 0, z); }
            squad = Vector3.MoveTowards(squad, SquadTarget + Vector3.up * .8f, dt * (float)S[Stat.GnatSpeed] * 1.8f); bool there = (squad - SquadTarget).magnitude < 4; float now = Time.time;
            if (there) { squadTick += dt; while (squadTick >= .1f) { squadTick -= .1f; var b = ToolMath.Of(S, "flare"); var j = Random.insideUnitCircle * rad; long n = S.DigToSky(SquadTarget.x + j.x, SquadTarget.z + j.y, b.Radius, b.Amount, got, out _); AutoRate += n; if (n <= 0) { bare += .1f; continue; } if (Random.value < .75f) { game.Fly.Collect(SquadTarget + new Vector3(j.x, 0, j.y), rad * .7f, got, n, null, Vector3.zero, 3, .8f); game.Fly.Launch(SquadTarget + new Vector3(j.x, 1.5f, j.y), got, n, 1 + num / 100); } } }
            float dist = Vector3.Distance(squad, game.Player.Feet); Sound.Loop("swarm", Mathf.Clamp01(1 - dist / 70) * .5f, 1 + num / 900f);
            for (int i = 0; i < num; i++) { float a = i * 2.399f, k = now * (1.4f + i % 7 * .22f) + a; float r = rad * (.35f + .9f * Mathf.Abs(Mathf.Sin(k * .37f + i))); var p = squad + new Vector3(Mathf.Cos(k) * r, .2f + 1.6f * Mathf.Abs(Mathf.Sin(k * 1.31f + i * .7f)) + (i % 9) * .1f, Mathf.Sin(k * .93f + i) * r); if (there) p.y = Mathf.Max(p.y, game.World.GroundAt(p.x, p.z) + .15f); bugs[i] = Matrix4x4.TRS(p, Quaternion.Euler(0, -k * 57.3f, 0), Vector3.one * (1.1f + dist * .012f)); }
            Graphics.RenderMeshInstanced(new RenderParams(bugMat) { worldBounds = new Bounds(squad, Vector3.one * 200), shadowCastingMode = ShadowCastingMode.Off }, bug, 0, bugs, num); 
        }
    }
}
