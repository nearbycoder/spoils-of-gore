using System; using System.Collections; using System.Collections.Generic; using System.Linq; using Spoils.Core; using UnityEngine; using UnityEngine.InputSystem; using UnityEngine.UIElements; using Random = UnityEngine.Random;
namespace Spoils
{
    /// <summary>Everything flat: the counters while you dig, and (in Screens.cs) the van, the operating theatre, the file, the title and the pause menu.</summary>
    public sealed partial class Hud : MonoBehaviour
    {
        Game g; GameState S => g.S; UIDocument doc; PanelSettings panel; VisualElement root, play, over, screenRoot; float scale = 1; Vector2Int size; RenderTexture target;
        Label cash, stitch, badge, questText, place, left, timer, bagText, bagName, frenzyText, goalName, goalPrice, promptText, toolHint, capName, capText, cardA, cardB, earn, promptKey, goalHint; VisualElement questBox, questBar, pileBar, bag, frenzy, frenzyBar, goal, goalIcon, goalBar, prompt, cross, tools, toasts, pops, cap, capFace, card, cineT, cineB, black, letter; BagBar bagBar; Splatter splatter;
        readonly Dictionary<string, (VisualElement e, VisualElement cool)> slots = new Dictionary<string, (VisualElement, VisualElement)>(); double shownCash, rate, lastEarned; float cardLeft, earnLeft, bagPulse, goalIn, lookLost; double earnSum; double popSum; float popIn; ItemDef next; string questShown; float letterLeft; int lastSlots = -1;

        public void Init(Game game)
        {
            g = game; panel = Instantiate(Resources.Load<PanelSettings>("UI/Panel")); panel.scaleMode = PanelScaleMode.ConstantPixelSize; doc = gameObject.AddComponent<UIDocument>(); doc.panelSettings = panel; root = doc.rootVisualElement; root.pickingMode = PickingMode.Ignore; root.styleSheets.Add(Resources.Load<StyleSheet>("UI/Main")); root.AddToClassList("root");
            root.RegisterCallback<PointerDownEvent>(e => { if (e.pointerType == UnityEngine.UIElements.PointerType.touch) Inputs.Touching = true; }, TrickleDown.TrickleDown); shownCash = S.Cash; lastEarned = S.Earned; Build(); Resize();
        }
        public void Target(RenderTexture rt) { target = rt; panel.targetTexture = rt; Resize(); }
        void Resize() { int w = target ? target.width : Screen.width, h = target ? target.height : Screen.height; size = new Vector2Int(w, h); scale = Mathf.Min(w / 1600f, h / 900f) * (Application.isMobilePlatform || Inputs.Touching && h < 900 ? 1.28f : 1) * Settings.Text; panel.scale = Mathf.Max(.3f, scale); Margins(); }
        /// <summary>Keeps everything you have to touch or read clear of a phone's notch.</summary>
        void Margins() { var a = target ? new Rect(0, 0, size.x, size.y) : Screen.safeArea; insetL = Mathf.Max(0, a.xMin) / panel.scale; insetR = Mathf.Max(0, size.x - a.xMax) / panel.scale; foreach (var e in new[] { play, touch, title }) if (e != null) { e.style.left = insetL; e.style.right = insetR; } }
        float insetL, insetR;

        // ------------------------------------------------------------------ building the play layer
        void Build()
        {
            splatter = new Splatter(); root.Add(splatter); play = root.Box("fill"); pops = play.Box("fill"); cross = play.Box("cross");
            var tl = play.Box("tl"); var p1 = tl.Box("plate"); cash = p1.Text("num", "$0"); var p2 = tl.Box("plate st"); stitch = p2.Text("num", "0"); p2.Text("unit", "stitches"); badge = p2.Text("badge"); questBox = tl.Box("quest"); questBox.Text("who", "ORDERS"); questText = questBox.Text("t"); questBar = questBox.Bar(); earn = p1.Text("earn");
            var tr = play.Box("tr"); place = tr.Text("place h"); left = tr.Text("left"); pileBar = tr.Bar(); timer = tr.Text("timer"); mini = tr.Box("mini", true);
            var bc = play.Box("bc"); frenzy = bc.Box("frenzy"); frenzyText = frenzy.Text("t h", "FRENZY"); frenzyBar = frenzy.Bar(); bag = bc.Box("bag"); bagBar = new BagBar { S = S }; bag.Add(bagBar); bagText = bag.Text("bagtext"); bagName = bc.Text("bagname");
            tools = play.Box("tools"); var br = play.Box("br"); goalHint = br.Text("hint"); goal = br.Box("goal"); goalIcon = goal.Box("ic"); var gt = goal.Box("grow"); goalName = gt.Text("nm"); goalPrice = gt.Text("pr"); goalBar = gt.Bar();
            var pr = play.Box("prompt"); prompt = pr.Box("in"); promptKey = prompt.Text("key", "E"); promptText = prompt.Text(null); toolHint = play.Box("toolhint").Text(null); toasts = play.Box("toasts"); letter = play.Box("letter"); 
            card = root.Box("card"); cardA = card.Text("a h"); cardB = card.Text("b"); cineT = root.Box("cine"); cineT.style.top = 0; cineB = root.Box("cine"); cineB.style.bottom = 0; var cp = root.Box("cap"); cap = cp.Box("in"); capFace = cap.Box("face"); var ct = cap.Box(); capName = ct.Text("nm"); capText = ct.Text("tx"); cap.Show(false);
            touch = root.Box("fill"); BuildTouch(); screenRoot = root.Box("fill"); over = root.Box("fill"); black = over.Box("black"); play.Show(false);
        }
        void Slots()
        {
            int n = 0; foreach (var t in Defs.Tools) if (S.Owned.Contains(t.Id)) n++; if (n == lastSlots) return; lastSlots = n; tools.Clear(); slots.Clear(); int i = 0;
            foreach (var t in Defs.Tools) { i++; if (!S.Owned.Contains(t.Id)) continue; var e = tools.Box("slot", true); e.Icon(t.Id); var cool = e.Box("cool"); e.Text("n", Inputs.Mobile ? "" : i.ToString()); var id = t.Id; e.RegisterCallback<PointerDownEvent>(_ => { S.Tool = id; Sound.Play("click", .5f); }); slots[id] = (e, cool); }
        }

        // ------------------------------------------------------------------ frame
        public void Tick(float dt)
        {
            int w = target ? target.width : Screen.width, h = target ? target.height : Screen.height; if (size.x != w || size.y != h) Resize(); splatter.Tick(dt); ScreenTick(dt); bool playing = g.Mode == Mode.Play || g.Mode == Mode.Screen && open != "credits"; play.Show(playing && g.Mode == Mode.Play); touch.Show(g.Mode == Mode.Play && Inputs.Mobile); root.EnableInClassList("touch", Inputs.Mobile); if (!playing) return;
            // earnings: smooth the counter, remember the rate
            shownCash += (S.Cash - shownCash) * Math.Min(1, dt * 9); if (Math.Abs(S.Cash - shownCash) < 1) shownCash = S.Cash; cash.text = "$" + Words.Big(shownCash); stitch.text = Words.Full(S.Stitches); double made = Math.Max(0, S.Earned - lastEarned); lastEarned = S.Earned; if (dt > 0) rate += (made / dt - rate) * (1 - Math.Exp(-dt / 18)); int can = S.AffordableNodes(); badge.Show(can > 0); badge.text = Inputs.Hint("TAB", "SELECT") is var k && k != "" ? k + "  " + can : can.ToString();
            earnLeft -= dt; if (earnLeft < 0) { earnSum = 0; earn.text = ""; } else earn.style.opacity = Mathf.Clamp01(earnLeft * 2);
            var q = S.Quest < Story.Quests.Length ? Story.Quests[S.Quest] : null; if (q != null && q.Act > S.Act) q = null; questBox.Show(q != null); if (q != null) { if (questShown != q.Text) { questShown = q.Text; questText.text = q.Text; } bool has = q.Progress != null; questBar.parent.Show(has); if (has) Ui.Fill(questBar, q.Progress(S)); }
            place.text = S.Finished ? "Peacetime" : Defs.Acts[S.Act].Name; left.text = S.Pile.Remaining > 0 ? Words.Full(S.Pile.Remaining) + " shells left" : S.Finished ? "All 111,000,000 returned" : "Not a shell left"; Ui.Fill(pileBar, S.Pile.Taken / (double)S.Pile.Total); timer.Show(Settings.ShowTimer); if (Settings.ShowTimer) timer.text = Words.Clock(S.PlayTime);
            // bag
            double cap_ = S.Capacity, n = S.BagCount; bagBar.Shown = Mathf.Lerp(bagBar.Shown, (float)(n / cap_), dt * 14); bagBar.S = S; bagBar.MarkDirtyRepaint(); bagText.text = n >= cap_ - 1 ? "FULL   " + Words.Big(n) : Words.Big(n) + " / " + Words.Big(cap_); bag.EnableInClassList("full", n >= cap_ - 1); bagPulse = Mathf.MoveTowards(bagPulse, 0, dt * 4); bag.style.scale = new Scale(Vector3.one * (1 + .06f * bagPulse)); bagName.text = BagName();
            float fz = g.Tools.Frenzy; frenzy.EnableInClassList("on", fz > .02f); frenzyText.text = "FRENZY +" + Mathf.RoundToInt(fz * 100) + "%"; Ui.Fill(frenzyBar, fz / Math.Max(.01, S[Stat.FrenzyCap]));
            Slots(); foreach (var s in slots) { s.Value.e.EnableInClassList("on", s.Key == S.Tool); s.Value.cool.style.height = s.Key == S.Tool ? Length.Percent(g.Tools.Cool01 * 100) : 0; }
            cross.EnableInClassList("hot", g.Tools.HasTarget); var use = g.Mode == Mode.Play ? g.UsePrompt() : ""; prompt.Show(use != ""); if (use != "") { promptText.text = use; promptKey.text = Inputs.Hint("E", "X", "!"); } useBtn.Show(use != ""); toolHint.text = use == "" && !S.ActDone ? g.Tools.Prompt : ""; toolHint.Show(toolHint.text != "");
            goalIn -= dt; if (goalIn < 0) { goalIn = .25f; Goal(); }
            if ((popIn -= dt) < 0 && popSum > 0) { PopNow(popSum, false); popSum = 0; popIn = .24f; }
            cardLeft -= dt; card.EnableInClassList("on", cardLeft > 0); if (letterLeft > 0 && g.Mode == Mode.Play && (letterLeft -= dt) <= 0) letter.EnableInClassList("on", false);
            // a browser can take the mouse away at any time
            if (g.Mode == Mode.Play && !Inputs.Mobile && !Inputs.Fake && !Inputs.Pad) { bool lost = UnityEngine.Cursor.lockState != CursorLockMode.Locked; lookLost = lost ? lookLost + dt : 0; if (lost && Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame) Game.Lock(true); if (lookLost > 1.2f) { lookLost = -3; Toast("Click to get your hands back.", 2); } }
        }
        string BagName() { ItemDef b = null; foreach (var i in Defs.Items) if (i.Kind == ItemKind.Bag && S.Owned.Contains(i.Id)) b = i; string t = b == null ? "" : b.Name; if (S.CountOf(ItemKind.Balloon) > 0 && S.BagCount >= S.Capacity * .97) t += g.Helpers.BalloonComing ? "   balloon coming down" : g.Helpers.BalloonEta > 0 && g.Helpers.BalloonEta < 100 ? "   balloon in " + Mathf.CeilToInt(g.Helpers.BalloonEta) + "s" : ""; return t; }
        static readonly ItemKind[] Kinds = { ItemKind.Tool, ItemKind.Bag, ItemKind.Crow, ItemKind.Balloon, ItemKind.Dredge, ItemKind.Shaft, ItemKind.Squadron, ItemKind.Hole, ItemKind.Effect };
        void Goal()
        {
            ItemDef best = null; foreach (var k in Kinds) { var i = S.NextOf(k); if (i != null && (best == null || i.Price < best.Price)) best = i; } if (best != next) { next = best; if (next != null) { Ui.Set(goalIcon, IconId(next)); goalName.text = next.Name; } } goal.Show(next != null); goalHint.Show(false); if (next == null) return;
            bool ready = S.Cash >= next.Price; goal.EnableInClassList("ready", ready); Ui.Fill(goalBar, S.Cash / next.Price); goalBar.parent.Show(!ready); double eta = rate > 0 ? (next.Price - S.Cash) / rate : 1e9; goalPrice.text = ready ? "$" + Words.Big(next.Price) + (CanShopAnywhere ? "   " + Inputs.Hint("press B", "D-pad down", "ready to buy") : "   go and see Dray") : "$" + Words.Big(next.Price) + (eta < 3600 && S.PlayTime > 30 ? "   in about " + (eta < 60 ? Math.Ceiling(eta / 5) * 5 + "s" : Math.Ceiling(eta / 60) + " min") : "");
            if (Near("chart") || !CanShopAnywhere && !ready) { } if (S.BagCount >= S.Capacity - 1 && S.CountOf(ItemKind.Balloon) == 0) { goalHint.Show(true); goalHint.text = Inputs.Hint("Q", "Y", "Mine") + "  Step on a landmine back to the gun"; }
        }
        bool Near(string id) => g.Near != null && g.Near.Id == id; bool CanShopAnywhere => S.CountOf(ItemKind.Balloon) > 0;
        public static string IconId(ItemDef i) => i.Kind == ItemKind.Tool || i.Kind == ItemKind.Bag || i.Kind == ItemKind.Effect ? i.Id : i.Kind.ToString().ToLowerInvariant();

        // ------------------------------------------------------------------ things that happen
        public void Splatter(int n) => splatter.Add(n);
        public void Pulse() => bagPulse = 1;
        public void Earned(double paid) { if (paid <= 0) return; earnSum += paid; earnLeft = 1.4f; earn.text = "+$" + Words.Big(earnSum); }
        public void Pop(double n, bool big = false) { if (big) PopNow(n, true); else popSum += n; }
        void PopNow(double n, bool big)
        {
            if (g.Mode != Mode.Play || pops.childCount > 14) return; var l = pops.Text(big ? "pop big" : "pop", "+" + Words.Big(n)); float x = 50 + Random.Range(-7f, 5f), y = 44 + Random.Range(-5f, 3f), t = 0, dur = big ? 1.1f : .75f; var dx = Random.Range(-3f, 3f); l.style.left = Length.Percent(x); l.style.top = Length.Percent(y);
            l.schedule.Execute(ts => { t += ts.deltaTime / 1000f; float k = t / dur; l.style.left = Length.Percent(x + dx * k); l.style.top = Length.Percent(y - 9 * k * (2 - k)); l.style.opacity = Mathf.Clamp01((1 - k) * 2.5f); l.style.scale = new Scale(Vector3.one * (big ? 1.5f - .5f * Mathf.Min(1, k * 6) : 1.25f - .25f * Mathf.Min(1, k * 8))); if (k >= 1) l.RemoveFromHierarchy(); }).Every(16).Until(() => t >= dur);
        }
        public void Toast(string s, float t = 3) => Toast(s, null, t);
        void Toast(string s, string sub, float t) { foreach (var c in toasts.Children()) if (c.userData as string == s) return; if (toasts.childCount > 3) toasts.RemoveAt(0); var e = toasts.Box("toast"); e.userData = s; e.Text(null, s); if (sub != null) e.Text("s", sub); e.schedule.Execute(() => e.AddToClassList("out")).StartingIn((long)(t * 1000)); e.schedule.Execute(() => e.RemoveFromHierarchy()).StartingIn((long)(t * 1000) + 300); }
        public void Bought(ItemDef i) { if (i.Kind == ItemKind.Bag) bagPulse = 1; goalIn = 0; dirty = true; }
        public void StitchUp(int n) { stitch.style.scale = new Scale(Vector3.one * 1.35f); stitch.schedule.Execute(() => stitch.style.scale = new Scale(Vector3.one)).StartingIn(110); }
        public void Layer(int k) { if (k > Defs.Acts[S.Act].FirstKind) Toast(Defs.Shells[k].Name + ".", "Worth $" + Words.Big(S.Price(k)) + " each.", 4); }
        public void Parts(int i) { var p = Defs.Parts[i]; Toast("Found a piece of the Colonel: " + p.Name, p.Line + "  " + p.Perk + ".", 6.5f); }
        public void Card(string a, string b) { cardA.text = a; cardB.text = b; cardLeft = 3.6f; }
        public void QuestDone(Quest q) => Toast("Done: " + q.Text, "+1 stitch", 2.6f);
        public void Medal(Medal m) => Toast("Medal: " + m.Name, m.Text, 4);
        public void Letter(string text, int n)
        {
            letter.Clear(); letter.Text("tx", text); letter.Text("gain", "+" + n + (n == 1 ? " stitch, out of his collar" : " stitches, out of his collar")); letter.EnableInClassList("on", true); letterLeft = 3.5f + text.Length * .045f; Sound.Play("paper", .6f);
        }
        public void Cinema(bool on) { cineT.EnableInClassList("on", on); cineB.EnableInClassList("on", on); splatter.Clean(); }
        static readonly string[] Faces = { "face_colonel", "face_dray", "face_juno", "face_general" }; Who faceShown = (Who)99; string fullShown;
        public void Caption(string name, string text, Who who, string full = null)
        {
            cap.Show(name != null); if (name == null) return; if (faceShown != who) { faceShown = who; Ui.Set(capFace, Faces[(int)who]); capName.text = name; capName.style.color = who == Who.Colonel ? Ui.Hex(0xE8604C) : who == Who.Dray ? Ui.Brass : who == Who.Juno ? Ui.Hex(0x7FC0BA) : Ui.Hex(0xB9A2DC); }
            // reserve the whole line so nothing reflows while it types; the rest is there but invisible
            if (full != null) capText.text = text.Length < full.Length ? text + "<alpha=#00>" + full.Substring(text.Length) : full;
        }
        public IEnumerator Fade(float to, float secs) { float from = black.resolvedStyle.opacity; if (float.IsNaN(from)) from = 1 - to; float k = 0; while (k < 1) { k += Time.unscaledDeltaTime / Mathf.Max(.01f, secs); black.style.opacity = Mathf.Lerp(from, to, k); yield return null; } black.style.opacity = to; }

        // ------------------------------------------------------------------ thumbs
        VisualElement touch, mini, stickBase, stick; Button useBtn; int movePtr = -1; Vector2 moveAt; readonly Dictionary<int, Vector2> last = new Dictionary<int, Vector2>();
        void BuildTouch()
        {
            var pad = touch.Box("pad", true); stickBase = pad.Box("stickbase"); stick = pad.Box("stick"); stickBase.Show(false); stick.Show(false); var eyes = touch.Box("eyes", true);
            pad.RegisterCallback<PointerDownEvent>(e => { if (movePtr >= 0) return; movePtr = e.pointerId; pad.CapturePointer(movePtr); moveAt = e.localPosition; stickBase.style.left = stick.style.left = moveAt.x; stickBase.style.top = stick.style.top = moveAt.y; stickBase.Show(true); stick.Show(true); });
            pad.RegisterCallback<PointerMoveEvent>(e => { if (e.pointerId != movePtr) return; var d = Vector2.ClampMagnitude((Vector2)e.localPosition - moveAt, 66); stick.style.left = moveAt.x + d.x; stick.style.top = moveAt.y + d.y; d /= 58; Inputs.TouchMove = Vector2.ClampMagnitude(new Vector2(d.x, -d.y), 1); });
            void Up(int id) { if (id != movePtr) return; pad.ReleasePointer(id); movePtr = -1; Inputs.TouchMove = Vector2.zero; stickBase.Show(false); stick.Show(false); } pad.RegisterCallback<PointerUpEvent>(e => Up(e.pointerId)); pad.RegisterCallback<PointerCancelEvent>(e => Up(e.pointerId)); pad.RegisterCallback<PointerCaptureOutEvent>(e => Up(e.pointerId));
            void Look(VisualElement v, Action<bool> held)
            {
                v.RegisterCallback<PointerDownEvent>(e => { v.CapturePointer(e.pointerId); last[e.pointerId] = e.position; held?.Invoke(true); }); v.RegisterCallback<PointerMoveEvent>(e => { if (!last.TryGetValue(e.pointerId, out var p) || !v.HasPointerCapture(e.pointerId)) return; var d = (Vector2)e.position - p; last[e.pointerId] = e.position; Inputs.TouchLook += new Vector2(d.x, -d.y) * .19f; });
                void End(int id) { if (!last.Remove(id)) return; if (v.HasPointerCapture(id)) v.ReleasePointer(id); held?.Invoke(false); } v.RegisterCallback<PointerUpEvent>(e => End(e.pointerId)); v.RegisterCallback<PointerCancelEvent>(e => End(e.pointerId)); v.RegisterCallback<PointerCaptureOutEvent>(e => End(e.pointerId));
            }
            Look(eyes, null); var dig = touch.Text("tb dig h", "DIG"); dig.pickingMode = PickingMode.Position; Look(dig, on => Inputs.TouchDig = on);
            void Tap(string cls, string t, Action a) { var b = touch.Text("tb " + cls, t); b.pickingMode = PickingMode.Position; b.RegisterCallback<PointerDownEvent>(e => a()); } Tap("jump", "Jump", () => Inputs.TouchJump = true); Tap("lift", "Mine", () => Inputs.TouchLift = true);
            useBtn = new Button { text = "Use" }; useBtn.RemoveFromClassList("unity-button"); Ui.Cls(useBtn, "tb use"); useBtn.RegisterCallback<PointerDownEvent>(e => Inputs.TouchUse = true, TrickleDown.TrickleDown); touch.Add(useBtn);
            mini.Btn(null, "Van", () => { if (CanShopAnywhere || Near("shop")) Open("shop"); else Toast("Walk over to Dray's van. The catalogue comes with your first Balloon.", 3); }); mini.Btn(null, "Grafts", () => Open("chart")); mini.Btn(null, "File", () => Open("mantel")); mini.Btn(null, "II", () => Open("pause")); mini.schedule.Execute(() => mini.Show(Inputs.Mobile)).Every(300);
        }
    }
}
