using System; using System.Collections; using System.Collections.Generic; using System.IO; using Spoils.Core; using UnityEngine; using Random = UnityEngine.Random;
namespace Spoils
{
    public enum Mode { Title, Play, Screen, Ending }

    /// <summary>The whole war effort: state, saving, story beats, travel between battlefields and the ending.</summary>
    public sealed class Game : MonoBehaviour
    {
        public static Game I; public GameState S; public World World; public Player Player; public ToolRig Tools; public Helpers Helpers; public Fly Fly; public Hud Hud; public PileView Pile; public Gore Gore; public Lighting Light; public Teller Teller; public Mode Mode = Mode.Title;
        public Vector3 LastBite; public float LastBiteTime = -99; float saveIn = 20, checkIn, fireIn, senseIn, cup, cupV; public Station Near; public int NearStiff = -1; Transform nearStiffT; bool busy; public bool HasSave, Ready; double lastFired; int fired_;
        static readonly int[] LetterOffset = { 0, 14, 50 }; public const string Version = "1.1.0";
        public static string SavePath => Path.Combine(Application.persistentDataPath, "spoils.json");

        void Awake()
        {
            I = this; Application.targetFrameRate = Application.isMobilePlatform ? 60 : -1; QualitySettings.vSyncCount = 1; Screen.sleepTimeout = SleepTimeout.NeverSleep; Time.maximumDeltaTime = .1f; Settings.Load(); S = new GameState();
            var p = new GameObject("Player"); Player = p.AddComponent<Player>(); Player.Init(this); Light = gameObject.AddComponent<Lighting>(); Light.Init(Player.Cam.transform); Pile = gameObject.AddComponent<PileView>(); World = new GameObject("World").AddComponent<World>(); Gore = gameObject.AddComponent<Gore>(); Gore.Init(this); Fly = gameObject.AddComponent<Fly>(); Fly.Init(Player.Cam.transform); Helpers = gameObject.AddComponent<Helpers>(); Helpers.Init(this); Tools = gameObject.AddComponent<ToolRig>(); Tools.Init(this); Sound.Init(gameObject); Teller = gameObject.AddComponent<Teller>(); Teller.Init(this);
            HasSave = TryLoad(); Hook(); Hud = gameObject.AddComponent<Hud>(); Hud.Init(this); Settings.Apply(this); EnterWorld(); Mode = Mode.Title; Hud.ShowTitle(); Ready = true;
        }
        void Hook()
        {
            S.Bought += i => { Hud.Bought(i); Sound.Play(i.Kind == ItemKind.Tool || i.Price > 1e6 && i.Kind != ItemKind.Effect ? "bigbuy" : "buy", .8f); saveIn = Mathf.Min(saveIn, 1.5f); };
            S.NodeCut += (c, n) => { bool whole = S.CutIn(Array.IndexOf(Defs.Organs, c)) == c.Nodes.Length; Sound.Play("node", .8f, Sound.Scale(S.CutIn(Array.IndexOf(Defs.Organs, c)))); if (whole) { Sound.Play("organ", .9f); Hud.Toast(c.Name + ": fully fitted.", 4); } saveIn = Mathf.Min(saveIn, 1.5f); };
            S.StitchesGained += n => { Hud.StitchUp(n); Sound.Play("stitch", .55f, Random.Range(.96f, 1.05f)); };
            S.PartFound += i => { StartCoroutine(FoundPart(i)); }; S.LayerReached += k => { Hud.Layer(k); Sound.Play("layer", .8f); Player.Shake(.35f); };
        }
        IEnumerator FoundPart(int i)
        {
            yield return new WaitForSeconds(.2f); if (i >= Defs.Parts.Length) yield break; var n = Defs.Parts[i]; Sound.Play("part", .9f); Hud.Parts(i); var c = new Color((n.Rgb >> 16 & 255) / 255f, (n.Rgb >> 8 & 255) / 255f, (n.Rgb & 255) / 255f); Gore.Burst(LastBite, .7f, 3); for (int q = 0; q < 6; q++) { Fly.Flash(LastBite + Vector3.up * (q * .5f), c, 3 + q, .7f); yield return new WaitForSeconds(.07f); } World.SetParts(S); saveIn = 1;
        }

        // ------------------------------------------------------------------ travel
        void EnterWorld()
        { Tools.Hands(true);
            Tools.Clear(); Helpers.Clear(); Gore.Clear(); World.Build(S); World.SetParts(S); Pile.Bind(S.Pile, Player.Cam); Player.Place(World.Spawn, World.SpawnYaw); Player.HasLastDig = false; Light.Snap(S); Light.Tick(S, 0); Light.Dawn = S.Finished ? 1 : 0; Light.Party = 0; if (S.Finished) World.HeadsDown();
            Sound.Score(S.Act == 0 ? "mint" : S.Act == 1 ? "dock" : "land"); lastFired = 0;
        }
        public void Begin(bool fresh)
        {
            if (busy) return; StartCoroutine(Go()); IEnumerator Go()
            {
                busy = true; yield return Hud.Fade(1, .7f); if (fresh) { S.StartFresh(0); HasSave = false; } EnterWorld(); Hud.HideTitle(); Mode = Mode.Play; Lock(true); Teller.Clear(); yield return null; yield return Hud.Fade(0, 1.2f); Hud.Card(Defs.Acts[S.Act].Name, S.Act == 0 && S.Pile.Taken == 0 ? Defs.Acts[0].Place : Words.Full(S.Pile.Remaining) + " shells to go"); busy = false;
            }
        }
        void Travel(int act)
        {
            if (busy) return; StartCoroutine(Go()); IEnumerator Go()
            {
                busy = true; Sound.Play("gate", .9f); yield return Hud.Fade(1, .9f); Teller.Clear(); S.EnterAct(act); EnterWorld(); Save(); yield return new WaitForSeconds(.4f); yield return Hud.Fade(0, 1.4f); Hud.Card(Defs.Acts[act].Name, Defs.Acts[act].Place); busy = false;
            }
        }
        public void ToTitle() { Save(); HasSave = true; Teller.Clear(); Mode = Mode.Title; Hud.CloseScreen(false); Lock(false); Hud.ShowTitle(); }
        public void Tour() { if (busy) return; StartCoroutine(Go()); IEnumerator Go() { busy = true; yield return Hud.Fade(1, 1); Hud.CloseScreen(false); S.StartFresh(S.Tour + 1); EnterWorld(); Mode = Mode.Play; Lock(true); Save(); yield return Hud.Fade(0, 1.2f); Hud.Card("Another Tour", "Every shell earns ×" + (S.Tour + 1) + ". It's about the next war."); busy = false; } }

        // ------------------------------------------------------------------ frame
        public static void Lock(bool on) { if (Inputs.Fake || Inputs.Mobile) return; Cursor.lockState = on ? CursorLockMode.Locked : CursorLockMode.None; Cursor.visible = !on; }
        void Update()
        {
            if (!Ready) return; float dt = Time.deltaTime; bool play = Mode == Mode.Play && !busy; Inputs.Read(play);
            if (Mode == Mode.Title) { float t = Time.time * .05f; Player.Yaw = Mathf.Sin(t) * 16 + 6; Player.Pitch = -13 + Mathf.Sin(t * 1.7f) * 3; Player.TitleView(World); }
            else if (play)
            {
                S.PlayTime += dt; S.ActTime[S.Act] += dt; Player.Tick(dt); Tools.Tick(dt); Interact();
                if (Inputs.Pause) Hud.Open("pause"); else if (Inputs.Chart) Hud.Open("chart"); else if (Inputs.Shop) { if (S.CountOf(ItemKind.Balloon) > 0 || Near != null && Near.Id == "shop") Hud.Open("shop"); else Hud.Toast("Dray's van is the one with the striped awning. The catalogue comes with your first Balloon.", 3); }
            }
            else if (Mode == Mode.Ending) Player.EndTick(dt);
            if (Mode != Mode.Title) { if (Mode != Mode.Ending) Helpers.Tick(dt); GunTick(dt); checkIn -= dt; if (checkIn < 0) { checkIn = .25f; Check(); } if ((saveIn -= dt) < 0) { saveIn = 20; Save(); } Senses(dt); }
            Light.Tick(S, dt); Hud.Tick(dt); Sound.Loop("wind", S.Act == 2 ? .30f : S.Act == 1 ? .2f : .12f);
        }
        void Interact()
        {
            Near = null; NearStiff = -1; var p = Player.Feet; var look = Player.Cam.transform.forward; float best = 1e9f; foreach (var s in World.Stations) { var d = s.At - (p + Vector3.up); float m = d.magnitude; if (m > s.Radius) continue; float score = m - Vector3.Dot(look, d.normalized) * 2.5f; if (score < best) { best = score; Near = s; } }
            var (id, t) = World.NearestStiff(p + Vector3.up * .6f, 3.0f); if (id >= 0) { NearStiff = id; nearStiffT = t; }
            if (Inputs.Use) { if (NearStiff >= 0) OpenStiff(NearStiff); else if (Near != null) Use(Near); }
        }
        public string UsePrompt()
        {
            if (NearStiff >= 0) return "Open him up"; if (Near == null) return ""; switch (Near.Id) { case "gun": return CanFinish ? "Fire the Colonel" : S.BagCount >= 1 ? "Load the gun" : ""; case "gate": return S.Act == 2 ? "" : S.GateOpen ? Near.Prompt : "Shut until every last shell is out"; default: return Near.Prompt; }
        }
        public bool CanFinish => S.Act == 2 && !S.Finished && S.ActDone && S.Beats.Contains("landdone") && !Teller.Busy;
        void Use(Station s)
        {
            switch (s.Id)
            {
                case "gun": if (CanFinish) StartCoroutine(TheEnd()); else LoadGun(); break; case "shop": Hud.Open("shop"); break; case "chart": Hud.Open("chart"); break; case "mantel": Hud.Open("mantel"); break;
                case "gate": if (S.GateOpen && S.Act < 2) Travel(S.Act + 1); else if (S.Act < 2) Sound.Play("nope", .5f); break;
            }
        }
        public void LoadGun()
        {
            if (S.BagCount < 1) return; var mix = (double[])S.Bag.Clone(); double n = S.Load(1); if (n <= 0) return; Sound.Play("load", .8f); var g = new long[Defs.KindCount]; long tot = 0; for (int k = 0; k < g.Length; k++) { g[k] = (long)Math.Ceiling(mix[k]); tot += g[k]; } var h = World.Gun.Find("Hopper"); Fly.Collect(Player.Feet + Vector3.up * 1.1f, .3f, g, tot, h ? h : World.Gun, Vector3.up * .2f, 60, .5f); Hud.Pulse();
        }
        /// <summary>He swells, he squeaks, he goes everywhere. Then you read his post.</summary>
        void OpenStiff(int id) { if (opening) return; StartCoroutine(Go()); IEnumerator Go()
            {
                opening = true; var t = nearStiffT; var at = t ? t.position : Player.Feet; int text = Mathf.Clamp(LetterOffset[S.Act] + S.Stiffs.Count, 0, Story.Letters.Length - 1); S.Read.Add(text); S.Stiffs.Add(id); S.Letters++; int sp = (int)S[Stat.StiffStitches]; saveIn = 1;
                World.StiffById.Remove(id); Sound.Play("inflate", .8f, Random.Range(.92f, 1.1f)); var s0 = t ? t.localScale : Vector3.one; float k = 0; while (k < 1 && t) { k += Time.deltaTime / .75f; float puff = 1 + k * k * .85f, jig = Mathf.Sin(k * 60) * .06f * k; t.localScale = Vector3.Scale(s0, new Vector3(puff * (1 + jig), 1 + k * .25f - jig, puff * (1 + jig))); yield return null; }
                World.Forget(t); at += Vector3.up * .4f; Gore.Burst(at, S.Act == 2 ? 1.8f : 1.25f, S.Act == 2 ? 14 : 10); Fly.Puff(at, S.Pile.Act.FirstKind + Random.Range(0, S.Pile.Act.Kinds), 26, 2.2f); Fly.Flash(at, new Color(1, .35f, .2f), 3, .25f); Player.Shake(.9f); Player.Kick(5); S.Stitches += sp; yield return new WaitForSeconds(.45f); Hud.Letter(Story.Letters[text], sp); opening = false;
            }
        }
        bool opening;
        void GunTick(float dt)
        {
            double paid = S.TickGun(dt, out double fired); if (S.QueueCount > 0 || fired > 0)
            {
                fireIn -= dt; Hud.Earned(paid); if (fireIn <= 0) { fireIn = .085f; cupV = 9; var c = World.Muzzle; if (fired_++ % 23 == 22) Gore.Fling(c, Lighting.City(Random.Range(-.3f, .5f), 60, 30).normalized * 22 + Vector3.up * 9, -1, 1.2f); var mix = S.QueueCount > 0 ? S.Queue : null; if (mix != null) { Fly.Launch(c, mix, 5, .25f); Fly.Flash(c, new Color(1, .75f, .35f), 2.0f, .16f); } Sound.Play("launch", .55f, .85f + .5f * (1 - Mathf.Exp(-(float)lastFired * .1f)), .06f); lastFired++; Player.Shake((Player.Feet - World.Gun.position).magnitude < 7 ? .22f : 0); }
            }
            else lastFired = 0;
            cupV += (-cup * 420 - cupV * 14) * dt; cup += cupV * dt; if (World.Cup) World.Cup.localPosition = World.CupHome + World.Cup.parent.InverseTransformDirection(new Vector3(0, .37f, .93f)) * Mathf.Clamp(-cup, -.55f, .3f) / Mathf.Max(.01f, World.Cup.parent.lossyScale.x);
            var hop = World.Hopper; if (hop) { float f = Mathf.Clamp01((float)(S.QueueCount / Math.Max(1, S.Capacity))); hop.localScale = Vector3.Lerp(hop.localScale, World.HopperScale * (.92f + .16f * f + (S.QueueCount > 0 ? .03f * Mathf.Sin(Time.time * 40) : 0)), dt * 12); }
        }
        /// <summary>Stiffs show up as a faint red shaft once you have learned to smell them.</summary>
        void Senses(float dt)
        {
            float r = (float)S[Stat.StiffSense]; senseIn += dt; foreach (var j in World.StiffById) { var q = j.Value.position; float h = World.GroundAt(q.x, q.z), d = (q - Player.Feet).magnitude; bool open = q.y > h - .45f; if (open && d < 40) { float a = .16f + .08f * Mathf.Sin(Time.time * 3 + j.Key); Fly.Beam(new Vector3(q.x, h, q.z), new Vector3(q.x, h + 2.2f, q.z), new Color(1, .25f, .15f, a), .12f); } else if (r > 0 && d < r && !open) { float a = (.10f + .06f * Mathf.Sin(Time.time * 2.4f + j.Key)) * (1 - d / r + .25f); Fly.Beam(new Vector3(q.x, h, q.z), new Vector3(q.x, h + 1.5f, q.z), new Color(1, .2f, .15f, a), .35f); } }
            if (S.GateOpen && S.Act < 2) foreach (var s in World.Stations) if (s.Id == "gate") Fly.Beam(s.At - Vector3.up, s.At + Vector3.up * 60, new Color(1, .8f, .45f, .22f), .9f);
            if (CanFinish || S.Launches == 0 && S.BagCount >= S.Capacity - 1) Fly.Beam(World.Gun.position, World.Gun.position + Vector3.up * 40, new Color(1, .8f, .45f, .2f), .7f);
        }
        void Check()
        {
            if (!S.GateOpen && S.Act < 2 && S.ActDone) { S.GateOpen = true; World.OpenGate(); Sound.Play("gate", 1); Hud.Card("Not a shell left", S.Act == 0 ? "The gate to the dry dock is open" : "The harbour gate is open"); saveIn = 1; }
            foreach (var b in Story.Beats) if (b.Act == S.Act && !S.Beats.Contains(b.Id) && b.When(S)) { S.Beats.Add(b.Id); Teller.Say(b.Lines); break; }
            while (S.Quest < Story.Quests.Length) { var q = Story.Quests[S.Quest]; if (q.Act > S.Act || !(q.Act < S.Act || q.Done(S))) break; S.Quest++; if (q.Act == S.Act) { S.Stitches++; Hud.QuestDone(q); Sound.Play("medal", .45f, 1.2f); break; } }
            foreach (var m in Story.Medals) if (!S.Medals.Contains(m.Id) && m.Got(S)) { S.Medals.Add(m.Id); Hud.Medal(m); Sound.Play("medal", .7f); break; }
        }

        // ------------------------------------------------------------------ the end
        IEnumerator TheEnd()
        {
            Mode = Mode.Ending; Hud.Cinema(true); Tools.Clear(); Tools.Hands(false); Helpers.Clear(); Sound.Score("end"); Save(); var w = World; var muzzle = w.Muzzle; Transform a = w.Colonel, b = w.General; IEnumerator Until() { yield return new WaitForSeconds(.2f); while (Teller.Busy) yield return null; }
            void Line(int i) => Teller.Say(new[] { Story.Ending[i] });
            // in they go
            Player.Glide(w.Gun.position + new Vector3(4.2f, 0, -5.2f), muzzle + Vector3.down * .5f, 2.2f); foreach (var h in new[] { a, b }) { var p0 = h.position; float k = 0; while (k < 1) { k += Time.deltaTime / 1.1f; float e = Mathf.SmoothStep(0, 1, k); h.position = Vector3.Lerp(p0, muzzle + (h == a ? Vector3.up * .25f : Vector3.down * .1f), e) + Vector3.up * Mathf.Sin(e * Mathf.PI) * 1.6f; h.Rotate(0, Time.deltaTime * 500, 0, Space.World); yield return null; } Sound.Play("squelch", .8f, h == a ? 1 : .8f); cupV = 3; Gore.Spray(muzzle, Vector3.up, 24, 4); }
            for (int i = 0; i < 3; i++) { Line(i); yield return Until(); yield return new WaitForSeconds(.35f); }
            // and out they go
            Sound.Play("mortar", 1, .7f); Sound.Play("mine", .8f, .8f); cupV = 18; Player.Shake(1.4f); Fly.Flash(muzzle, new Color(1, .75f, .35f), 9, .5f); Gore.Burst(muzzle, 1, 0, false); S.Launches++; var end = Lighting.City(.12f, 70, 360); var from = muzzle; float t = 0; while (t < 1) { t += Time.deltaTime / 5.2f; float e = t * (1.35f - .35f * t); var p = Vector3.Lerp(from, end, e) + Vector3.up * Mathf.Sin(e * Mathf.PI) * 70; float d = Vector3.Distance(p, Player.Cam.transform.position), z = 1 + d * .022f; a.position = p + Vector3.up * z * .3f; b.position = p + Vector3.right * z * .55f; a.localScale = b.localScale = Vector3.one * 1.35f * z; a.Rotate(300 * Time.deltaTime, 0, 90 * Time.deltaTime); b.Rotate(-240 * Time.deltaTime, 60 * Time.deltaTime, 0); Fly.Puff(p, Random.Range(10, 14), 1, .6f); Player.LookAt(p, .1f); yield return null; }
            a.gameObject.SetActive(false); b.gameObject.SetActive(false); Sound.Play("mine", .7f, .6f); Sound.Play("organ", 1); Light.Party = 1; for (int q = 0; q < 3; q++) { Fly.Flash(end, q == 0 ? Color.white : new Color(1, .3f, .2f), 60 + q * 40, 1.2f); for (int i = 0; i < 26; i++) Gore.Fling(end, Random.insideUnitSphere * 34 + Vector3.up * 14, -1, 14); Gore.Spray(end, Vector3.up * .2f, 90, 30, 1.2f); yield return new WaitForSeconds(.22f); }
            S.Finished = true; Save(); yield return new WaitForSeconds(2.0f); Line(3); yield return Until(); Line(4); yield return Until(); float dawn = 0; Line(5); while (dawn < 1) { dawn += Time.deltaTime / 7; Light.Dawn = Mathf.SmoothStep(0, 1, dawn); Player.LookAt(Lighting.City(.12f, 40), 3); yield return null; } yield return Until();
            Player.LookAt(w.Dray.position + Vector3.up * 1.6f, 2); Line(6); yield return Until(); Line(7); yield return Until(); yield return new WaitForSeconds(.8f);
            // what goes up
            w.HeadsDown(); Player.LookAt(a.position, .8f); var ga = a.position; var gb = b.position; float f = 0; Sound.Play("whistle", .8f); while (f < 1) { f += Time.deltaTime / 1.3f; a.position = ga + Vector3.up * 40 * (1 - f * f); b.position = gb + Vector3.up * 52 * (1 - f * f); a.Rotate(400 * Time.deltaTime, 0, 0); Player.LookAt(a.position, .1f); yield return null; }
            w.HeadsDown(); Sound.Play("boing", .9f, .8f); Sound.Play("splat", .7f); Gore.Burst(ga, .7f, 2, false); Gore.Splat(gb, 1); Player.Shake(.5f); Player.LookAt((ga + gb) * .5f + Vector3.up * .2f, .8f); for (int i = 8; i < Story.Ending.Length; i++) { Line(i); yield return Until(); yield return new WaitForSeconds(.5f); }
            yield return new WaitForSeconds(1.2f); Hud.Cinema(false); Mode = Mode.Screen; Hud.Open("credits"); Lock(false); Save();
        }
        public void AfterCredits() { Mode = Mode.Play; Tools.Hands(true); Hud.CloseScreen(true); }

        // ------------------------------------------------------------------ saving
        public void Save()
        {
            if (Mode == Mode.Title && !HasSave || QA.NoSave) return; try { var j = JsonUtility.ToJson(S.ToSave()); var tmp = SavePath + ".new"; File.WriteAllText(tmp, j); if (File.Exists(SavePath)) File.Copy(SavePath, SavePath + ".bak", true); File.Copy(tmp, SavePath, true); File.Delete(tmp); HasSave = true; } catch (Exception e) { Debug.LogWarning("save failed: " + e.Message); }
        }
        bool TryLoad()
        {
            if (QA.NoSave) return false; foreach (var p in new[] { SavePath, SavePath + ".bak" }) try { if (!File.Exists(p)) continue; var d = JsonUtility.FromJson<SaveData>(File.ReadAllText(p)); if (d == null || d.version != 1) continue; S.FromSave(d); return true; } catch (Exception e) { Debug.LogWarning("save unreadable, trying the backup: " + e.Message); S = new GameState(); }
            return false;
        }
        void OnApplicationPause(bool p) { if (p && Ready && Mode != Mode.Title) Save(); }
        void OnApplicationFocus(bool f) { if (!f && Ready && Mode == Mode.Play) { Save(); if (!Inputs.Fake && !Inputs.Mobile) Hud.Open("pause"); } }
        void OnApplicationQuit() { if (Ready && Mode != Mode.Title) Save(); }
    }

    /// <summary>Speaks the story in captions without ever stopping the digging.</summary>
    public sealed class Teller : MonoBehaviour
    {
        readonly Queue<(Who who, string text)> lines = new Queue<(Who, string)>(); Game game; float hold, type, blip; string now; Who who; int shown; public bool Busy => now != null || lines.Count > 0;
        public static readonly string[] Names = { "Colonel Pike", "Dray", "Juno", "General Vant" }; static readonly string[] Voice = { "colonel", "dray", "juno", "general" };
        public void Init(Game g) => game = g; public void Clear() { lines.Clear(); now = null; hold = 0; if (game.Hud) game.Hud.Caption(null, null, Who.Colonel); }
        public void Say((Who who, string text)[] l) { if (lines.Count == 0 && now == null) hold = .35f; foreach (var x in l) lines.Enqueue(x); }
        public void Skip() { if (now == null) return; if (shown < now.Length) shown = now.Length; else hold = 0; }
        void Update()
        {
            if (game == null || game.Mode == Mode.Title) return; float dt = Time.deltaTime; if (now == null) { if (lines.Count == 0) return; hold -= dt; if (hold > 0) return; (who, now) = lines.Dequeue(); shown = 0; type = 0; }
            if (shown < now.Length)
            {
                type += dt * 38; while (type >= 1 && shown < now.Length) { char c = now[shown++]; type -= c == '.' || c == '?' || c == '!' ? 7 : c == ',' ? 3.5f : 1; if (char.IsLetter(c) && (blip -= 1) <= 0) { blip = 3; Sound.Say(Voice[(int)who], UnityEngine.Random.Range(.92f, 1.08f)); } } game.World.Speaking = who; game.World.Talking = .15f;
                game.Hud.Caption(Names[(int)who], now.Substring(0, shown), who, now); if (shown >= now.Length) hold = 1.5f + now.Length * .030f; return;
            }
            hold -= dt; if (hold <= 0) { now = null; hold = lines.Count > 0 ? .25f : .9f; if (lines.Count == 0) game.Hud.Caption(null, null, who); }
        }
    }

    public static class Settings
    {
        public static int Quality = 2; public static bool ShowTimer, Shake = true; public static float Text = 1;
        public static void Load() { bool web = Application.platform == RuntimePlatform.WebGLPlayer; Quality = PlayerPrefs.GetInt("quality", Application.isMobilePlatform ? 0 : web ? 1 : 2); Sound.Master = PlayerPrefs.GetFloat("master", .9f); Sound.Music = PlayerPrefs.GetFloat("music", .7f); Sound.Fx = PlayerPrefs.GetFloat("fx", .85f); Inputs.Sens = PlayerPrefs.GetFloat("sens", 1); Inputs.InvertY = PlayerPrefs.GetInt("inverty", 0) == 1; Player.Fov = PlayerPrefs.GetFloat("fov", 72); Player.Calm = PlayerPrefs.GetInt("calm", 0) == 1; Gore.On = PlayerPrefs.GetInt("gore", 1) == 1; ShowTimer = PlayerPrefs.GetInt("timer", 0) == 1; Text = PlayerPrefs.GetFloat("text", 1); }
        public static void Save() { PlayerPrefs.SetInt("quality", Quality); PlayerPrefs.SetFloat("master", Sound.Master); PlayerPrefs.SetFloat("music", Sound.Music); PlayerPrefs.SetFloat("fx", Sound.Fx); PlayerPrefs.SetFloat("sens", Inputs.Sens); PlayerPrefs.SetInt("inverty", Inputs.InvertY ? 1 : 0); PlayerPrefs.SetFloat("fov", Player.Fov); PlayerPrefs.SetInt("calm", Player.Calm ? 1 : 0); PlayerPrefs.SetInt("gore", Gore.On ? 1 : 0); PlayerPrefs.SetInt("timer", ShowTimer ? 1 : 0); PlayerPrefs.SetFloat("text", Text); PlayerPrefs.Save(); }
        public static void Apply(Game g)
        {
            var rp = UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline as UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset; if (rp) { rp.msaaSampleCount = Quality == 0 ? 1 : Quality == 1 ? 2 : 4; rp.renderScale = Quality == 0 ? Application.isMobilePlatform ? .72f : .85f : 1; rp.shadowDistance = Quality == 0 ? 40 : Quality == 1 ? 70 : 110; } World.Paint.SetShaderPassEnabled("SRPDefaultUnlit", Quality > 0); PileView.Detail = Quality == 0 ? .62f : Quality == 1 ? .85f : 1.15f;
            var cd = UnityEngine.Rendering.Universal.CameraExtensions.GetUniversalAdditionalCameraData(g.Player.Cam); cd.renderPostProcessing = true; cd.antialiasing = Quality == 0 ? UnityEngine.Rendering.Universal.AntialiasingMode.FastApproximateAntialiasing : UnityEngine.Rendering.Universal.AntialiasingMode.None; g.Player.Cam.fieldOfView = Player.Fov;
        }
    }
}
