using System; using System.Collections.Generic; using System.Linq; using Spoils.Core; using UnityEngine; using UnityEngine.UIElements;
namespace Spoils
{
    public sealed partial class Hud
    {
        string open = ""; bool dirty; int openedAt; VisualElement title; float refresh; Label moneyLabel; int organ, tab; int hover = -1; ScrollView scroll; readonly List<(VisualElement e, Func<bool> on, string cls)> live = new List<(VisualElement, Func<bool>, string)>(); readonly List<(VisualElement bar, Func<double> k)> liveBars = new List<(VisualElement, Func<double>)>();

        public void Open(string what)
        {
            if (what == "named") what = "mantel"; if (open == "") Sound.Play("open", .5f); open = what; openedAt = Time.frameCount; if (g.Mode == Mode.Play) g.Mode = Mode.Screen; Inputs.TouchMove = Vector2.zero; Inputs.TouchDig = false; Game.Lock(false); Cap(false); if (what == "chart") organ = Best(); Rebuild(true);
        }
        public void Tab(int k) { tab = k; dirty = true; }
        void Cap(bool on) { if (!on) letter.EnableInClassList("on", false); }
        public void CloseScreen(bool resume)
        {
            if (open == "") return; if (open == "pause") Settings.Save(); open = ""; screenRoot.Clear(); live.Clear(); liveBars.Clear(); if (title != null) { title.Show(true); FocusFirst(title); return; } if (resume) { g.Mode = Mode.Play; Game.Lock(true); Sound.Play("click", .4f); }
        }
        void ScreenTick(float dt)
        {
            if (open == "") return; if (Time.frameCount > openedAt + 1 && (Inputs.Back || Inputs.Chart && open == "chart" || Inputs.Shop && open == "shop" || Inputs.Pause && open == "pause")) { if (open == "credits" && g.Mode == Mode.Screen && title == null) g.AfterCredits(); else CloseScreen(true); return; }
            if (moneyLabel != null) moneyLabel.text = open == "chart" ? Words.Full(S.Stitches) + (S.Stitches == 1 ? " stitch" : " stitches") : "$" + Words.Big(S.Cash); if (dirty) { dirty = false; Rebuild(false); return; }
            if ((refresh -= dt) < 0) { refresh = .2f; foreach (var l in live) l.e.EnableInClassList(l.cls, l.on()); foreach (var b in liveBars) Ui.Fill(b.bar, b.k()); }
        }
        void FocusFirst(VisualElement e) => e.schedule.Execute(() => { if (Inputs.Pad) e.Query<Button>().First()?.Focus(); }).StartingIn(60);
        void Rebuild(bool fresh)
        {
            float y = scroll != null ? scroll.scrollOffset.y : 0; screenRoot.Clear(); live.Clear(); liveBars.Clear(); moneyLabel = null; scroll = null; refresh = 0; var s = screenRoot.Box("screen", true); s.style.paddingLeft = 40 + insetL; s.style.paddingRight = 40 + insetR;
            switch (open) { case "shop": Shop(s); break; case "chart": Theatre(s); break; case "mantel": File(s); break; case "pause": Pause(s); break; case "credits": Credits(s); break; default: Settings_(s); break; }
            if (fresh) FocusFirst(s); else if (scroll != null) { var sv = scroll; sv.schedule.Execute(() => sv.scrollOffset = new Vector2(0, y)); }
        }
        VisualElement Top(VisualElement s, string ti, string su, bool money)
        {
            var t = s.Box("top"); t.Text("ti h", ti); t.Text("su", su); if (money) moneyLabel = t.Text("money h"); t.Btn("x", Inputs.Hint("Close  [Esc]", "Close  (B)", "Close"), () => CloseScreen(true)); return t;
        }

        // ------------------------------------------------------------------ Dray's van
        static readonly string[] KindName = { "TOOL", "BAG", "CROW", "BALLOON", "DREDGER", "SHAFTS", "GNATS", "SURGERY", "EFFECTS" };
        void Shop(VisualElement s)
        {
            Top(s, "Dray's van", "Surplus and salvage. All sales final, like the customers.", true); var shelf = s.Box("shelf"); var goods = shelf.Box("goods");
            for (int k = 0; k < 8; k++)
            {
                var kind = Kinds[k]; if (!Defs.Items.Any(i => i.Kind == kind && i.Act <= S.Act && i.Price > 0)) continue; var it = S.NextOf(kind); int have = S.CountOf(kind); if (it == null) { ItemDef lastOne = Defs.Items.Last(i => i.Kind == kind && S.Owned.Contains(i.Id)); var sold = goods.Box("tag sold"); sold.Icon(IconId(lastOne)); sold.Text("kd", KindName[k]); sold.Text("nm", "Sold out"); sold.Text("bl", S.Act < 2 && Defs.Items.Any(i => i.Kind == kind && i.Act > S.Act) ? "Dray says there'll be more where you're going." : "You have cleaned him out."); continue; }
                var b = goods.Btn("tag", "", () => Buy(it)); b.Icon(IconId(it)); b.Text("kd", KindName[k] + (have > 0 && kind != ItemKind.Tool && kind != ItemKind.Bag && kind != ItemKind.Hole ? "  ×" + have : "")); b.Text("nm", it.Name); b.Text("bl", it.Blurb); b.Text("fx", What(it)); b.Box("sp"); b.Text("pr", "$" + Words.Big(it.Price)); var bar = b.Bar(); liveBars.Add((bar, () => S.Cash / it.Price)); live.Add((b, () => S.CanBuy(it), "can")); live.Add((b, () => !S.CanBuy(it), "no"));
            }
            var ef = shelf.Box("effects"); int got = S.CountOf(ItemKind.Effect); ef.Text("hd h", "Personal effects"); ef.Text("sb", $"What was in their pockets. Every one makes every shell pay {Defs.EffectBonus * 100:0}% more. So far: +{got * Defs.EffectBonus * 100:0}%."); var nx = S.NextOf(ItemKind.Effect);
            if (nx != null) { var b = ef.Btn("nextef", "", () => Buy(nx)); b.Icon(nx.Id); var t = b.Box("grow"); t.Text("nm", nx.Name); t.Text("bl", nx.Blurb); t.Text("pr", "$" + Words.Big(nx.Price)); live.Add((b, () => S.CanBuy(nx), "can")); live.Add((b, () => !S.CanBuy(nx), "no")); } else ef.Text("sb", "You have the lot. There is nobody left with pockets.");
            var grid = ef.Box("wrap"); foreach (var i in Defs.Items) if (i.Kind == ItemKind.Effect) { bool own = S.Owned.Contains(i.Id); var e = grid.Box("ef" + (own ? " have" : i == nx ? " next" : "")); if (own) e.Icon(i.Id); }
        }
        void Buy(ItemDef it) { if (S.Buy(it)) { dirty = true; } else Sound.Play("nope", .5f); }
        string What(ItemDef i)
        {
            switch (i.Kind)
            {
                case ItemKind.Tool: { var b = ToolMath.Of(S, i.Id, 0, 1, 1, true); var now = ToolMath.Of(S, S.Tool, 0, 1, 1, true); return "About " + Words.Big(b.Rate) + " shells a second (now " + Words.Big(Math.Max(1, now.Rate)) + ")"; }
                case ItemKind.Bag: return "Holds " + Words.Big(Math.Floor(i.Value * S[Stat.BagCap])) + " (now " + Words.Big(S.Capacity) + ")"; case ItemKind.Crow: return "Each works at " + Words.Of(Stat.CrowPower, S[Stat.CrowPower]) + " of your tool"; case ItemKind.Balloon: return "Lifts " + Words.Of(Stat.BalloonCarry, Math.Min(1, S[Stat.BalloonCarry])) + " of a full bag";
                case ItemKind.Dredge: return Words.Full(S[Stat.DredgeRate]) + " shells a second, forever"; case ItemKind.Shaft: return Words.Full(S[Stat.ShaftRate]) + " shells a second a row"; case ItemKind.Squadron: return S.SquadronSize + " Gnats become " + S.SquadronSize * 2; default: return "Empties your bag wherever you stand";
            }
        }

        // ------------------------------------------------------------------ Juno's table
        int Best() { if (S.AffordableIn(organ) > 0 && Defs.Organs[organ].Act <= S.Act) return organ; for (int c = 0; c < Defs.Organs.Length; c++) if (S.AffordableIn(c) > 0) return c; return organ; }
        void Theatre(VisualElement s)
        {
            Top(s, "Juno's table", "Hold still. It's all been worn by somebody braver.", true); var th = s.Box("theatre"); var list = new ScrollView(ScrollViewMode.Vertical) { horizontalScrollerVisibility = ScrollerVisibility.Hidden, verticalScrollerVisibility = ScrollerVisibility.Hidden }; list.AddToClassList("organs"); th.Add(list); scroll = list;
            for (int c = 0; c < Defs.Organs.Length; c++) { var d = Defs.Organs[c]; if (d.Act > S.Act) continue; int k = c; var b = list.contentContainer.Btn("org" + (c == organ ? " on" : ""), "", () => { organ = k; hover = -1; dirty = true; }); b.style.borderLeftColor = Ui.Hex(d.Rgb); b.Text("q", d.Name); int cut = S.CutIn(c), af = S.AffordableIn(c); b.Text("c", cut == d.Nodes.Length ? "done" : cut + "/" + d.Nodes.Length); if (af > 0) b.Text("badge", af.ToString()); }
            var o = Defs.Organs[organ]; var sheet = th.Box("sheet"); var paint = new OrganSheet { S = S, Organ = organ }; sheet.Add(paint); sheet.Text("cap2 h", o.Name); sheet.Text("cap3", "for: " + o.Subject); var side = th.Box("chart"); note = side.Box("note"); var layer = sheet.Box("fill");
            for (int i = 0; i < o.Nodes.Length; i++)
            {
                int n = i; var nd = o.Nodes[i]; bool cut = S.IsCut(organ, i), near = S.Reachable(organ, i), can = S.CanCut(organ, i); var b = layer.Btn("node" + (cut ? " done" : can ? " can" : near ? " near" : " far"), cut ? "×" : nd.Cost.ToString(), () => { if (S.CanCut(organ, n)) { S.CutNode(organ, n); splatter.Add(2); hover = n; dirty = true; } else { Note(n); if (!S.IsCut(organ, n)) Sound.Play("nope", .4f); } });
                b.style.left = Length.Percent(12 + nd.X * .76f); b.style.top = Length.Percent(17 + nd.Y * .73f); b.RegisterCallback<PointerEnterEvent>(_ => Note(n)); b.RegisterCallback<FocusInEvent>(_ => Note(n));
            }
            if (hover < 0 || hover >= o.Nodes.Length) { hover = 0; for (int i = 0; i < o.Nodes.Length; i++) if (S.CanCut(organ, i)) { hover = i; break; } } Note(hover);
            var pt = side.Box("pint"); pt.Text("nm h", "A pint of somebody"); pt.Text("bl", "Every transfusion makes every tool dig 2% faster. There is no limit. You have had " + S.Pints + ", so +" + S.Pints * 2 + "%."); var pb = pt.Btn("btn small red", "Top me up: " + S.PintCost + " stitches", () => { if (S.Transfuse()) { Sound.Play("glug", .8f, UnityEngine.Random.Range(.9f, 1.15f)); splatter.Add(3); dirty = true; } else Sound.Play("nope", .4f); }); live.Add((pb, () => S.Stitches < S.PintCost, "off"));
            var ch = side.Box("pint"); ch.Text("nm h", "Let Juno choose"); ch.Text("bl", "She sews on the cheapest thing that fits, anywhere."); var cb = ch.Btn("btn small", "Go on, then", () => { if (Cheapest(out int c, out int n)) { organ = c; hover = n; S.CutNode(c, n); splatter.Add(2); dirty = true; } else Sound.Play("nope", .4f); }); live.Add((cb, () => S.AffordableNodes() == 0, "off"));
        }
        bool Cheapest(out int oc, out int on) { oc = on = -1; int best = int.MaxValue; for (int c = 0; c < Defs.Organs.Length; c++) for (int n = 0; n < Defs.Organs[c].Nodes.Length; n++) if (S.CanCut(c, n) && Defs.Organs[c].Nodes[n].Cost < best) { best = Defs.Organs[c].Nodes[n].Cost; oc = c; on = n; } return oc >= 0; }
        VisualElement note;
        void Note(int i)
        {
            hover = i; var o = Defs.Organs[organ]; var n = o.Nodes[i]; note.Clear(); bool cut = S.IsCut(organ, i); note.Text("nm h", n.Name); note.Text("of", o.Name); note.Text("fx", Defs.Stats[(int)n.Stat].Label); double v = S[n.Stat]; note.Text("ch h", cut ? Words.Of(n.Stat, v) : Words.Of(n.Stat, v) + " > " + Words.Of(n.Stat, v + n.Add));
            note.Text("co", cut ? "Sewn on." : !S.Reachable(organ, i) ? "Needs something to be attached to." : S.CanCut(organ, i) ? n.Cost + (n.Cost == 1 ? " stitch. Click to have it done." : " stitches. Click to have it done.") : "Needs " + n.Cost + (n.Cost == 1 ? " stitch" : " stitches") + ". You have " + S.Stitches + ".");
        }

        // ------------------------------------------------------------------ the Colonel's file
        void File(VisualElement s)
        {
            Top(s, "The file", "Everything we've found, and who it used to be.", false); var tabs = s.Box("tabs"); string[] names = { $"The Colonel  {S.Found.Count}/{Defs.Parts.Length}", $"Letters  {S.Read.Count}/{Story.Letters.Length}", $"Medals  {S.Medals.Count}/{Story.Medals.Length}", "Shells" }; for (int i = 0; i < names.Length; i++) { int k = i; tabs.Btn("tab" + (tab == i ? " on" : ""), names[i], () => { tab = k; scroll = null; dirty = true; }); }
            var sv = new ScrollView(ScrollViewMode.Vertical) { horizontalScrollerVisibility = ScrollerVisibility.Hidden }; sv.style.flexGrow = 1; s.Add(sv); scroll = sv; var w = sv.contentContainer.Box("wrap");
            if (tab == 0) for (int i = 0; i < Defs.Parts.Length; i++) { var p = Defs.Parts[i]; bool got = S.Found.Contains(i); var e = w.Box("part" + (got ? " got" : "")); if (got) e.Icon("part_" + i); var t = e.Box("grow"); t.style.flexShrink = 1; t.style.flexBasis = 0; t.Text("nm h", got ? p.Name : "Missing"); t.Text("bl", got ? p.Line : "Last seen above " + Defs.Acts[p.Act].Name + "."); if (got) t.Text("fx", p.Perk + "."); }
            else if (tab == 1) { if (S.Read.Count == 0) w.Text("none", "Every stiff in the pile has a letter on him that never got posted. Dig one out and open him up."); foreach (var i in S.Read) w.Text("post", Story.Letters[i]); }
            else if (tab == 2) foreach (var m in Story.Medals) { bool got = S.Medals.Contains(m.Id); var e = w.Box("medal" + (got ? " got" : "")); e.Text("nm h", m.Name); e.Text("bl", m.Text); }
            else for (int k = 0; k < Defs.KindCount; k++) { var d = Defs.Shells[k]; bool seen = S.Act > d.Act || S.Act == d.Act && S.LayerSeen(k); var e = w.Box("part" + (seen ? " got" : "")); if (seen) e.Icon("shell_" + k); var t = e.Box("grow"); t.style.flexShrink = 1; t.style.flexBasis = 0; t.Text("nm h", seen ? d.Name : "Deeper down"); t.Text("bl", Defs.Acts[d.Act].Name); if (seen) t.Text("fx", "$" + Words.Big(S.Price(k)) + " each"); }
        }

        // ------------------------------------------------------------------ title, pause, settings, credits
        public void ShowTitle()
        {
            HideTitle(); title = root.Box("fill", true); root.Insert(root.IndexOf(screenRoot), title); Margins(); var t = title.Box("title"); t.Text("t1 h", "SPOILS OF"); var big = t.Text("t2 h", "GORE"); big.Add(new Drips()); t.Text("tagline", "111,000,000 shells. One of you. Several people's hands."); var m = t.Box("menu");
            if (g.HasSave) m.Btn("btn red", "Carry on digging", () => g.Begin(false)); bool sure = false; Button nb = null; nb = m.Btn(g.HasSave ? "btn" : "btn red", g.HasSave ? "Start again" : "Report for duty", () => { if (g.HasSave && !sure) { sure = true; nb.text = "Sure? This wipes your game"; return; } g.Begin(true); });
            m.Btn("btn", "Settings", () => { title.Show(false); Open("settings"); }); m.Btn("btn", "Credits", () => { title.Show(false); Open("credits"); }); if (!Application.isMobilePlatform && Application.platform != RuntimePlatform.WebGLPlayer) m.Btn("btn", "Desert", () => Application.Quit());
            title.Text("foot", "Contains cartoon gore, lots of it. You can swap it for confetti in Settings.\nv" + Game.Version); FocusFirst(title);
        }
        public void HideTitle() { if (title != null) { title.RemoveFromHierarchy(); title = null; } if (open != "") { open = ""; screenRoot.Clear(); } }
        void Pause(VisualElement s)
        {
            Top(s, "At ease", Defs.Acts[S.Act].Name + ", " + Words.Clock(S.PlayTime) + " in", false); var r = s.Box("row"); r.style.alignItems = Align.FlexStart; var m = r.Box("pausebox"); m.Btn("btn red", "Carry on", () => CloseScreen(true)); m.Btn("btn", "Dray's van", () => { if (CanShopAnywhere) Open("shop"); else Sound.Play("nope", .5f); }).Show(CanShopAnywhere); m.Btn("btn", "Juno's table", () => Open("chart")); m.Btn("btn", "The file", () => Open("mantel")); m.Btn("btn", "Save and quit to title", () => { CloseScreen(false); g.ToTitle(); }); SettingRows(r.Box("grow"));
        }
        void Settings_(VisualElement s) { Top(s, "Settings", "", false); SettingRows(s.Box()); }
        void SettingRows(VisualElement p)
        {
            void Slide(string n, Func<float> get, Action<float> set, float lo, float hi, float st, Func<float, string> show) { var r = p.Box("set"); r.Text("l", n); var tr = r.Box("track", true); var f = tr.Box("in"); Label v = null; void Up() { Ui.Fill(f, (get() - lo) / (hi - lo)); v.text = show(get()); } void Set(float x) { set(Mathf.Clamp(Mathf.Round(x / st) * st, lo, hi)); Up(); Settings.Apply(g); Settings.Save(); } r.Btn("step", "-", () => Set(get() - st)); r.Btn("step", "+", () => Set(get() + st)); v = r.Text("v"); tr.RegisterCallback<PointerDownEvent>(e => { tr.CapturePointer(e.pointerId); Set(lo + (hi - lo) * e.localPosition.x / tr.contentRect.width); }); tr.RegisterCallback<PointerMoveEvent>(e => { if (tr.HasPointerCapture(e.pointerId)) Set(lo + (hi - lo) * e.localPosition.x / tr.contentRect.width); }); tr.RegisterCallback<PointerUpEvent>(e => tr.ReleasePointer(e.pointerId)); Up(); }
            void Pick(string n, Func<string> get, Action turn) { var r = p.Box("set"); r.Text("l", n); Button b = null; b = r.Btn("btn small", get(), () => { turn(); b.text = get(); Settings.Apply(g); Settings.Save(); }); }
            string Pct(float x) => Mathf.RoundToInt(x * 100) + "%"; Pick("Gore", () => Gore.On ? "Lots" : "Confetti", () => { Gore.On = !Gore.On; Gore.I.Paint(); splatter.Clean(); S.Pile.MarkAllDirty(); }); Slide("Volume", () => Sound.Master, x => Sound.Master = x, 0, 1, .05f, Pct); Slide("Music", () => Sound.Music, x => Sound.Music = x, 0, 1, .05f, Pct); Slide("Effects", () => Sound.Fx, x => Sound.Fx = x, 0, 1, .05f, Pct); Slide("Look speed", () => Inputs.Sens, x => Inputs.Sens = x, .2f, 3, .1f, x => x.ToString("0.0")); Slide("Field of view", () => Player.Fov, x => Player.Fov = x, 55, 100, 1, x => x.ToString("0")); Slide("Text size", () => Settings.Text, x => { Settings.Text = x; Resize(); }, .8f, 1.3f, .05f, Pct);
            Pick("Picture", () => new[] { "Fast", "Good", "Best" }[Settings.Quality], () => Settings.Quality = (Settings.Quality + 1) % 3); Pick("Camera shake", () => Player.Calm ? "Off" : "On", () => Player.Calm = !Player.Calm); Pick("Look up and down", () => Inputs.InvertY ? "Flipped" : "Normal", () => Inputs.InvertY = !Inputs.InvertY); Pick("Clock", () => Settings.ShowTimer ? "Shown" : "Hidden", () => Settings.ShowTimer = !Settings.ShowTimer);
            if (!Inputs.Mobile) p.Text("keys", "WASD move    Mouse look    Hold click dig    E use    Q landmine to the gun and back    Shift run    Space jump\n1 to 9 or wheel change tool    Tab grafts    B Dray's catalogue    Esc pause    Controllers work too");
        }
        void Credits(VisualElement s)
        {
            s.AddToClassList("cred"); bool end = title == null; s.Text("big h", end ? "At ease, Private." : "Spoils of Gore"); s.Text("st", end ? "111,000,000 shells, all of them where they belong." : "A game about cleaning up after yourself, and everybody else.");
            if (end) { var st = s.Box("stats"); void Stat(string n, string l) { var b = st.Box("stat"); b.Text("n h", n); b.Text("l", l); } Stat(Words.Clock(S.PlayTime), "tour of duty"); Stat("$" + Words.Big(S.Earned), "sent to the Widows' Fund"); Stat(S.Cut.Count + "/" + S.NodesTotal, "grafts"); Stat(S.Pints.ToString(), "pints of somebody"); Stat(S.Read.Count + "/" + Story.Letters.Length, "letters read"); Stat(S.Found.Count + "/" + Defs.Parts.Length, "pieces of the Colonel"); Stat(S.Medals.Count + "/" + Story.Medals.Length, "medals"); Stat(S.CountOf(ItemKind.Effect) + "/48", "personal effects"); }
            else s.Text("st", "Built in Unity with models made in Angelo and sound made from scratch in Python. Inspired by the joy of games where a very big pile gets smaller.\nType: Saira Stencil One, Barlow Condensed (OFL) and Special Elite (Apache 2.0). The code is open source.");
            var r = s.Box("row"); r.style.marginTop = 24; if (end) { var a = r.Btn("btn red", "Another tour. Shells pay ×" + (S.Tour + 2), () => g.Tour()); a.style.marginRight = 14; r.Btn("btn", "Stay and enjoy the quiet", () => g.AfterCredits()); } else r.Btn("btn red", "Back", () => CloseScreen(false));
        }
    }
}
