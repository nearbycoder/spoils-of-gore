using System; using System.Collections.Generic; using Spoils.Core; using UnityEngine; using Random = UnityEngine.Random;
namespace Spoils
{
    /// <summary>What is in your hands, and what happens when you hold the button.</summary>
    public sealed class ToolRig : MonoBehaviour
    {
        Game game; Transform hold, model, second, fan; string shown = ""; float cool, charge, spin, tick, kick, sway, idle, equip, full; int swings; bool charging; readonly long[] got = new long[Defs.KindCount]; Vector3 recoil; Material near; int note;
        public float Frenzy; public float Charge01 => charge; public Vector3 Target; public bool HasTarget, Plugged, Digging; public double RateNow; public string Prompt = ""; public float Cool01;
        sealed class Net { public Transform t; public Vector3 a, b, dir; public float k; public int bites; public ToolMath.Bite bite; public float width; public float hold; }
        readonly List<Net> nets = new List<Net>();
        GameState S => game.S; ToolDef Def => Defs.Tools[Array.FindIndex(Defs.Tools, t => t.Id == S.Tool)];
        public void Init(Game g) { game = g; hold = new GameObject("Hold").transform; hold.SetParent(g.Player.Cam.transform, false); near = new Material(World.Paint); near.SetFloat("_Near", 1); near.SetFloat("_Rim", .4f); }
        static readonly Dictionary<string, (Vector3 p, Vector3 r, float s)> Pose = new Dictionary<string, (Vector3, Vector3, float)>
        {
            ["hands"] = (new Vector3(.17f, -.17f, .24f), new Vector3(-8, -14, 0), .52f), ["helmet"] = (new Vector3(.17f, -.15f, .27f), new Vector3(8, -16, -8), .5f), ["sack"] = (new Vector3(.15f, -.17f, .33f), new Vector3(-12, -14, 6), .52f), ["vent"] = (new Vector3(.17f, -.15f, .25f), new Vector3(-3, -8, 0), .52f), ["turbine"] = (new Vector3(.18f, -.16f, .24f), new Vector3(-4, -8, 0), .52f),
            ["net"] = (new Vector3(.17f, -.10f, .30f), new Vector3(0, -10, -6), .55f), ["mortar"] = (new Vector3(.18f, -.16f, .27f), new Vector3(-3, -6, 0), .55f), ["pipe"] = (new Vector3(.17f, -.15f, .22f), new Vector3(-4, -7, 0), .55f), ["flare"] = (new Vector3(.19f, -.15f, .33f), new Vector3(0, -10, 0), .6f)
        };
        Quaternion modelBase = Quaternion.identity; Quaternion Rot(Vector3 e) => Quaternion.Euler(e) * modelBase;
        void Equip()
        {
            if (shown == S.Tool) { bool two = (shown == "hands" || shown == "helmet" && S[Stat.HelmetTwin] > 0); if (two == (bool)second) return; } foreach (Transform c in hold) Destroy(c.gameObject); shown = S.Tool; equip = 1; charge = 0; charging = false; spin = 0; second = null; var p = Pose[shown];
            model = World.Make("tool_" + shown, hold, p.p, 180, p.s, false, false, near).transform; modelBase = model.localRotation; model.localRotation = Rot(p.r); fan = model.Find("Fan"); if (shown == "hands" || shown == "helmet" && S[Stat.HelmetTwin] > 0) { second = World.Make("tool_" + shown, hold, new Vector3(-p.p.x, p.p.y, p.p.z), 180, p.s, false, false, near).transform; second.localRotation = Rot(new Vector3(p.r.x, -p.r.y, -p.r.z)); var sc = second.localScale; if (shown == "hands") { sc.x = -sc.x; second.localScale = sc; } }
        }
        public void Hands(bool on) => hold.gameObject.SetActive(on);
        public void Select(int dir) { var owned = new List<string>(); foreach (var t in Defs.Tools) if (S.Owned.Contains(t.Id)) owned.Add(t.Id); int i = owned.IndexOf(S.Tool); S.Tool = owned[((i + dir) % owned.Count + owned.Count) % owned.Count]; Sound.Play("click", .5f); }
        public Vector3 Muzzle => hold.position + hold.forward * .5f + hold.right * .15f - hold.up * .12f;

        // The view is a little past arm's length: take from the pile in front instead, as far out as the arm goes.
        bool Near(Ray aim, float reach, out Vector3 hit)
        {
            hit = default; var d = aim.direction; if (d.y > .25f) return false; var f = new Vector3(d.x, 0, d.z).normalized;
            for (float o = reach * .9f; o > .8f; o -= .25f) if (game.World.Raycast(new Ray(aim.origin + f * o, Vector3.down), reach, out hit) && (hit - aim.origin).sqrMagnitude <= reach * reach) return true;
            return false;
        }

        public void Tick(float dt)
        {
            Equip(); var def = Def; var aim = game.Player.Aim; float reach = def.Reach + (float)S[Stat.Reach] * (def.Mode == ToolMode.Grab || def.Mode == ToolMode.Stuff ? .6f : 1); HasTarget = game.World.Raycast(aim, reach, out Target) || def.Mode <= ToolMode.Cone && Near(aim, reach, out Target); Digging = false; Prompt = ""; cool -= dt; full -= dt; if (Inputs.ToolStep != 0) Select(Inputs.ToolStep); if (Inputs.ToolPick >= 0 && Inputs.ToolPick < Defs.Tools.Length && S.Owned.Contains(Defs.Tools[Inputs.ToolPick].Id)) { S.Tool = Defs.Tools[Inputs.ToolPick].Id; Sound.Play("click", .5f); }
            bool room = S.BagCount < S.Capacity - .5; bool dig = Inputs.Dig && !game.Player.Lifting; double frenzy = Frenzy;
            Plugged = false; Vector3 mast = default; if (def.Mode == ToolMode.Pipe) { float best = (float)S[Stat.PipeReach]; foreach (var m in game.World.Masts) { float d = Vector3.Distance(new Vector3(m.x, 0, m.z), new Vector3(transform.position.x, 0, transform.position.z)); if (d < best) { best = d; mast = m; Plugged = true; } } }
            var b = ToolMath.Of(S, S.Tool, frenzy, 1, spin, Plugged); RateNow = b.Rate; bool toSky = def.Mode == ToolMode.Pipe && Plugged; Cool01 = def.Mode == ToolMode.Throw ? Mathf.Clamp01(cool / (float)b.Interval) : 0;
            if (dig && !toSky && def.Mode != ToolMode.Point && !room) { if (full <= 0) { full = 1.4f; Sound.Play("nope", .5f); game.Hud.Toast(S.CountOf(ItemKind.Balloon) > 0 ? "Bag full. A balloon is on its way." : "Bag full. " + Inputs.Hint("Q", "Y", "Landmine") + " to step on a landmine and fly back to the gun.", 1.3f); } dig = false; }
            switch (def.Mode)
            {
                case ToolMode.Grab:
                    if (dig && HasTarget && cool <= 0) { swings++; double a = b.Amount; bool gold = S.Tool == "hands" && S[Stat.HandsGolden] > 1.5 && swings % 8 == 0; if (gold) a *= S[Stat.HandsGolden]; if (Bite(Target, b.Radius * (gold ? 1.7f : 1), a, 14)) { cool = (float)b.Interval; kick = 1; Tink(S.Tool == "hands" ? "grab" : "helmet", gold ? 1.2f : .7f); if (Random.value < .035f) Finger(Target); if (gold) { game.Fly.Flash(Target, new Color(1, .8f, .3f), 1.6f); Sound.Play("spark", .6f); game.Player.Shake(.4f); } } } break;
                case ToolMode.Stuff:
                    if (dig && HasTarget && cool <= 0) { charging = true; charge = Mathf.Min(1, charge + dt / (.45f / (float)(S[Stat.SackSpeed] * S[Stat.ToolSpeed] * (1 + frenzy)))); }
                    if (charging && (Inputs.DigUp || charge >= 1)) { var c = ToolMath.Of(S, "sack", frenzy, charge); if (HasTarget && Bite(Target, c.Radius * (.8f + .5f * charge), c.Amount, 26)) { kick = 1.3f; cool = .55f / (float)(S[Stat.SackSpeed] * S[Stat.ToolSpeed] * (1 + frenzy)); Tink("stuff", .8f); game.Player.Shake(.25f * charge); if (Random.value < .12f) Finger(Target); } charging = false; charge = 0; } if (!dig) { charging = false; charge = 0; } break;
                case ToolMode.Cone: case ToolMode.Pipe:
                    spin = Mathf.MoveTowards(spin, dig ? 1 : 0, dt * (dig ? .45f : 1.5f)); if (dig) { Sound.Loop(S.Tool, .55f, .85f + .25f * spin + .2f * Frenzy); Digging = HasTarget; tick += dt; if (HasTarget) { while (tick >= .1f) { tick -= .1f; if (toSky) Sky(Target, b, mast); else { double bag = S.BagCount; if (Bite(Target, b.Radius, b.Amount, 7) && S.Tool == "turbine") { double pol = S.PolishBonus(got); if (pol > 0) { S.Pay(pol); if (Random.value < .3f) game.Fly.Flash(Target + Random.insideUnitSphere * .6f, new Color(1, 1, .9f), .35f, .3f); } } } } } else tick = 0; } if (toSky && dig) { var c = new Color(1, .30f, .16f, .9f); game.Fly.Beam(Muzzle, mast, c, .07f); } if (def.Mode == ToolMode.Pipe) Prompt = Plugged ? "Straight under the river" : "Too far from a standpipe"; break;
                case ToolMode.Throw:
                    if (dig && cool <= 0) { if (!HasTarget) { var f = aim.origin + aim.direction * reach * .7f; HasTarget = game.World.Raycast(new Ray(f, Vector3.down), 60, out Target); } if (HasTarget) { Throw(b); cool = (float)b.Interval; } } break;
                case ToolMode.Point:
                    if (dig && HasTarget) { game.Helpers.SquadTarget = Target; game.Helpers.SquadHeld = true; Digging = true; var g = new Color(1, .85f, .45f, .5f); game.Fly.Beam(Muzzle, Target, g, .03f); if (Random.value < dt * 20) game.Fly.Flash(Target + Vector3.up * .3f, new Color(1, .8f, .4f), 2.2f, .3f); } Prompt = "Hold to point the Gnats at something"; break;
            }
            Cough(dt); Nets(dt); if (S.Tool != "flare" && Digging || kick > .5f || nets.Count > 0) { idle = 0; Frenzy = Mathf.Min((float)S[Stat.FrenzyCap], Frenzy + (float)S[Stat.FrenzyGain] * dt); } else { idle += dt; if (idle > 1.4f) Frenzy = Mathf.MoveTowards(Frenzy, 0, dt * .10f); }
            Sound.Energy = Mathf.Lerp(Sound.Energy, Mathf.Clamp01((idle < 1.5f ? .42f : 0) + Frenzy * 1.1f), dt * .8f); Animate(dt, dig);
        }
        void Tink(string s, float v) { int step = Mathf.FloorToInt((float)(S.BagCount / S.Capacity) * 12) + (note++ % 2); Sound.Play(s, v, Sound.Scale(step) * .75f); }
        bool Bite(Vector3 at, float r, double want, int fx)
        {
            long n = S.DigToBag(at.x, at.z, r, want, got); if (n <= 0) return false; Digging = true; idle = 0; Mark(at); game.Hud.Pop(n); game.Fly.Collect(at, r, got, n, hold, new Vector3(.12f, -.12f, .5f), fx); return true;
        }
        void Sky(Vector3 at, ToolMath.Bite b, Vector3 mast) { long n = S.DigToSky(at.x, at.z, b.Radius, b.Amount, got, out _); if (n <= 0) return; Mark(at); game.Hud.Pop(n); game.Fly.Collect(at, b.Radius, got, n, hold, new Vector3(.12f, -.10f, .6f), 9, .28f); if (Random.value < .5f) game.Fly.Launch(mast, got, n, 1); }
        // ------------------------------------------------------------------ things that turn up while you dig
        /// <summary>You did say it was mostly shells.</summary>
        void Finger(Vector3 at) { Gore.I.Fling(at + Vector3.up * .2f, (game.Player.Feet - at).normalized * 1.5f + Vector3.up * Random.Range(4f, 6f) + Random.insideUnitSphere * 1.5f); Gore.I.Spray(at, Vector3.up, 22, 4.5f, .5f); Gore.I.Splat(at, .5f); Sound.Play("squelch", .6f, Random.Range(.9f, 1.3f)); }
        float jam = 9, choke;
        /// <summary>Every so often the suction tools swallow something that isn't a shell, gag on it, and spit it out.</summary>
        void Cough(float dt)
        {
            bool sucking = Digging && (S.Tool == "vent" || S.Tool == "turbine" || S.Tool == "pipe"); if (choke > 0) { choke -= dt; kick = .35f + .2f * Mathf.Sin(Time.time * 60); if (choke <= 0) { kick = 1.6f; Sound.Play("cough", .9f, Random.Range(.9f, 1.1f)); var f = game.Player.Cam.transform.forward; Gore.I.Fling(Muzzle + f * .3f, f * 9 + Vector3.up * 3.5f + game.Player.Cam.transform.right * Random.Range(-2f, 2f), -1, 1.2f); Gore.I.Spray(Muzzle + f * .2f, f, 40, 9, .35f); if (Random.value < .5f) game.Hud.Splatter(3); game.Player.Shake(.5f); } return; }
            if (sucking && (jam -= dt) < 0) { jam = Random.Range(14f, 30f); choke = .55f; Sound.Play("jam", .7f, Random.Range(.9f, 1.1f)); }
        }
        void Mark(Vector3 at) { var p = game.Player; p.LastDig = p.Feet; p.HasLastDig = true; game.LastBite = at; game.LastBiteTime = Time.time; }

        void Throw(ToolMath.Bite b)
        {
            var n = new Net { a = Muzzle, b = Target, bite = b, width = b.Radius }; var d = game.Player.Feet - Target; d.y = 0; n.dir = d.normalized; n.t = World.Make("net_open", null, n.a, 0, .15f, false, false).transform; nets.Add(n); kick = 1.4f; if (S.Tool == "mortar") { Sound.Play("mortar", .8f); game.Player.Shake(.7f); game.Player.Kick(6); game.Fly.Flash(Muzzle, new Color(1, .7f, .3f), .7f, .2f); } else Sound.Play("throw", .7f);
        }
        void Nets(float dt)
        {
            for (int i = nets.Count - 1; i >= 0; i--)
            {
                var n = nets[i]; float s = n.width; float fly = S.Tool == "mortar" ? 2.6f : 2.2f;
                if (n.k < 1) { n.k += dt * fly; float e = Mathf.Min(1, n.k); n.t.position = Vector3.Lerp(n.a, n.b, e) + Vector3.up * Mathf.Sin(e * Mathf.PI) * (1 + Vector3.Distance(n.a, n.b) * .12f); n.t.localScale = Vector3.one * Mathf.Lerp(.1f, s, Mathf.Sqrt(e)); n.t.rotation = Quaternion.Euler(0, n.k * 200, 0); if (n.k >= 1) { Sound.Play("netland", .8f, s > 3 ? .8f : 1); game.Player.Shake(.45f); if (Random.value < .5f) for (int q = 0; q < 1 + s / 3; q++) Gore.I.Fling(n.b + Vector3.up * .3f, (Random.insideUnitSphere + Vector3.up) * 5, -1, S.Tool == "mortar" ? 1.5f : 1); Gore.I.Spray(n.b, Vector3.up, 20, 5, .8f); game.Fly.Puff(n.b, game.S.Pile.KindAt(n.b.x, n.b.z, n.b.y), 14, 1.6f); } continue; }
                // sink and drag towards the thrower, taking a sixth of the haul at each heave
                n.hold += dt; float drag = Mathf.Clamp01(n.hold / .85f); var c = n.b + n.dir * drag * s * 1.1f; c.y = game.World.GroundAt(c.x, c.z) + .05f; n.t.position = c; n.t.localScale = new Vector3(s, s * (1.1f - drag * .4f), s); int want = Mathf.Min(6, 1 + (int)(drag * 6));
                while (n.bites < want) { n.bites++; Bite(c, s * .8f, n.bite.Amount / 6, 22); Tink("helmet", .55f); } if (drag >= 1) { Destroy(n.t.gameObject); nets.RemoveAt(i); }
            }
        }
        void Animate(float dt, bool dig)
        {
            kick = Mathf.Lerp(kick, 0, dt * 11); equip = Mathf.Lerp(equip, 0, dt * 9); var look = Inputs.Look; sway += dt; recoil = Vector3.Lerp(recoil, new Vector3(-look.x, -look.y, 0) * .0022f, dt * 9); float buzz = (S.Tool == "vent" || S.Tool == "turbine" || S.Tool == "pipe") && dig ? .0022f * spin : 0; var v = game.Player.Velocity; float w = Mathf.Min(1, new Vector2(v.x, v.z).magnitude / 6) * (Player.Calm ? .2f : 1);
            hold.localPosition = recoil + new Vector3(Mathf.Sin(sway * 5.4f) * .008f * w + Random.Range(-buzz, buzz), Mathf.Abs(Mathf.Cos(sway * 5.4f)) * .010f * w - equip * .28f + Mathf.Sin(sway * 1.6f) * .003f + Random.Range(-buzz, buzz), 0); if (!model) return; var p = Pose[shown]; bool left = second && swings % 2 == 0;
            Vector3 Jab(float k) => shown == "mortar" ? new Vector3(0, .01f, -.10f) * k : shown == "net" ? new Vector3(-.05f, .10f, .10f) * k : new Vector3(-.05f, -.05f, .16f) * k; float km = left ? 0 : kick, ks = left ? kick : 0; model.localPosition = p.p + Jab(km) + new Vector3(0, 0, -.06f) * charge; model.localRotation = Rot(p.r + new Vector3((shown == "mortar" ? -14 : 34) * km - 18 * charge, 0, 0)); if (second) { var q = Jab(ks); second.localPosition = new Vector3(-p.p.x - q.x, p.p.y + q.y, p.p.z + q.z); second.localRotation = Rot(new Vector3(p.r.x + 34 * ks, -p.r.y, -p.r.z)); }
            if (fan) fan.Rotate(0, 0, dt * 1600 * spin, Space.Self);
        }
        public void Clear() { foreach (var n in nets) if (n.t) Destroy(n.t.gameObject); nets.Clear(); Frenzy = 0; shown = ""; }
    }
}
