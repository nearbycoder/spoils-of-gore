using System; using System.Collections.Generic; using Spoils.Core; using UnityEngine; using UnityEngine.UIElements;
namespace Spoils
{
    /// <summary>Shorthand for building interface in code, and the hand-drawn bits.</summary>
    public static class Ui
    {
        public static VisualElement Box(this VisualElement p, string cls = null, bool hit = false) { var e = new VisualElement { pickingMode = hit ? PickingMode.Position : PickingMode.Ignore }; Cls(e, cls); p.Add(e); return e; }
        public static Label Text(this VisualElement p, string cls, string t = "") { var e = new Label(t) { pickingMode = PickingMode.Ignore }; Cls(e, cls); p.Add(e); return e; }
        public static Button Btn(this VisualElement p, string cls, string t, Action a) { var e = new Button(() => { Sound.Play("click", .5f); a(); }) { text = t }; e.RemoveFromClassList("unity-button"); Cls(e, cls); p.Add(e); return e; }
        public static void Cls(VisualElement e, string cls) { if (cls != null) foreach (var c in cls.Split(' ')) e.AddToClassList(c); }
        public static VisualElement Bar(this VisualElement p, string cls = "bar") { var b = p.Box(cls); return b.Box("in"); }
        public static void Fill(VisualElement bar, double k) => bar.style.width = Length.Percent(Mathf.Clamp01((float)k) * 100);
        public static void Show(this VisualElement e, bool on) { var d = on ? DisplayStyle.Flex : DisplayStyle.None; if (e.style.display != d) e.style.display = d; }
        static readonly Dictionary<string, Texture2D> icons = new Dictionary<string, Texture2D>();
        public static Texture2D IconTex(string id) { if (!icons.TryGetValue(id, out var t)) { t = Resources.Load<Texture2D>("Icons/" + id); if (!t) Debug.LogWarning("missing icon " + id); icons[id] = t; } return t; }
        public static VisualElement Icon(this VisualElement p, string id, string cls = "ic") { var e = p.Box(cls); Set(e, id); return e; }
        public static void Set(VisualElement e, string id) { var t = IconTex(id); e.style.backgroundImage = t ? new StyleBackground(t) : new StyleBackground(StyleKeyword.None); e.style.backgroundSize = new BackgroundSize(BackgroundSizeType.Contain); e.style.backgroundRepeat = new BackgroundRepeat(Repeat.NoRepeat, Repeat.NoRepeat); e.style.backgroundPositionX = new BackgroundPosition(BackgroundPositionKeyword.Center); e.style.backgroundPositionY = new BackgroundPosition(BackgroundPositionKeyword.Center); }
        public static Color Hex(uint c, float a = 1) => new Color((c >> 16 & 255) / 255f, (c >> 8 & 255) / 255f, (c & 255) / 255f, a);
        public static readonly Color Ink = Hex(0x100E13), Cream = Hex(0xEFE2C2), Red = Hex(0xC9302C), Blood = Hex(0xA8060F), Brass = Hex(0xD79A28);
    }

    /// <summary>The bag, drawn as strata of whatever is in it.</summary>
    public sealed class BagBar : VisualElement
    {
        public GameState S; public float Shown;
        public BagBar() { pickingMode = PickingMode.Ignore; AddToClassList("fill"); generateVisualContent += Draw; }
        void Draw(MeshGenerationContext c)
        {
            if (S == null || S.BagCount <= 0) return; var p = c.painter2D; float w = contentRect.width * Shown, h = contentRect.height, x = 0; double tot = S.BagCount;
            for (int k = 0; k < Defs.KindCount; k++) { if (S.Bag[k] <= 0) continue; float q = (float)(S.Bag[k] / tot) * w; var col = k == 12 ? Ui.Hex(0x4A4560) : Ui.Hex(Defs.Shells[k].Rgb); p.fillColor = col; p.BeginPath(); p.MoveTo(new Vector2(x, 0)); p.LineTo(new Vector2(x + q, 0)); p.LineTo(new Vector2(x + q, h)); p.LineTo(new Vector2(x, h)); p.ClosePath(); p.Fill(); p.fillColor = Color.Lerp(col, Color.white, .35f); p.BeginPath(); p.MoveTo(new Vector2(x, 0)); p.LineTo(new Vector2(x + q, 0)); p.LineTo(new Vector2(x + q, h * .28f)); p.LineTo(new Vector2(x, h * .28f)); p.ClosePath(); p.Fill(); x += q; }
        }
    }

    /// <summary>Blood on your glasses. Blobs land, run, and are wiped by time.</summary>
    public sealed class Splatter : VisualElement
    {
        struct B { public Vector2 p; public float r, age, run, seed; } readonly List<B> blobs = new List<B>(); public Splatter() { pickingMode = PickingMode.Ignore; AddToClassList("fill"); generateVisualContent += Draw; }
        public void Add(int n) { if (!Gore.On) return; for (int i = 0; i < n && blobs.Count < 26; i++) { var u = UnityEngine.Random.insideUnitCircle.normalized * UnityEngine.Random.Range(.30f, .56f); blobs.Add(new B { p = new Vector2(.5f + u.x * 1.05f, .5f + u.y), r = UnityEngine.Random.Range(14f, 62f), run = UnityEngine.Random.Range(.1f, 1f), seed = UnityEngine.Random.value * 10 }); } }
        public void Tick(float dt) { if (blobs.Count == 0) return; for (int i = blobs.Count - 1; i >= 0; i--) { var b = blobs[i]; b.age += dt; blobs[i] = b; if (b.age > 3.4f) blobs.RemoveAt(i); } MarkDirtyRepaint(); }
        public void Clean() { blobs.Clear(); MarkDirtyRepaint(); }
        void Draw(MeshGenerationContext c)
        {
            var p = c.painter2D; foreach (var b in blobs)
            {
                float fade = Mathf.Clamp01((3.4f - b.age) / 1.1f), pop = Mathf.Min(1, b.age * 14), r = b.r * pop; var o = new Vector2(b.p.x * contentRect.width, b.p.y * contentRect.height); float run = b.run * 120 * (1 - Mathf.Exp(-b.age * .9f)); var col = Ui.Blood; col.a = .92f * fade; Blob(p, o, r, b.seed, col);
                p.strokeColor = col; p.lineCap = LineCap.Round; p.lineWidth = Mathf.Max(3, r * .22f); p.BeginPath(); p.MoveTo(o + new Vector2(r * .2f, 0)); p.LineTo(o + new Vector2(r * .2f, r * .6f + run)); p.Stroke(); var hi = new Color(1, .45f, .42f, .8f * fade); p.fillColor = hi; p.BeginPath(); p.Arc(o + new Vector2(-r * .3f, -r * .32f), r * .13f, 0, 360); p.Fill();
            }
        }
        public static void Blob(Painter2D p, Vector2 o, float r, float seed, Color col)
        {
            p.fillColor = col; p.BeginPath(); const int N = 22; Vector2 P(int i) { i %= N; float a = i * 6.2832f / N, k = r * (i % 2 == 0 ? .74f : .82f + .62f * Mathf.Pow(Mathf.PerlinNoise(seed + i * 1.7f, seed), 2) * 1.6f); return o + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * k; }
            p.MoveTo((P(0) + P(N - 1)) * .5f); for (int i = 0; i < N; i++) p.QuadraticCurveTo(P(i), (P(i) + P(i + 1)) * .5f); p.ClosePath(); p.Fill();
            for (int i = 0; i < 4; i++) { float a = seed * 7 + i * 1.9f, d = r * (1.5f + .5f * Mathf.PerlinNoise(seed, i)); p.BeginPath(); p.Arc(o + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * d, r * (.08f + .06f * (i % 3)), 0, 360); p.Fill(); }
        }
    }

    /// <summary>Paint running down from the title.</summary>
    public sealed class Drips : VisualElement
    {
        float t; public Drips() { pickingMode = PickingMode.Ignore; AddToClassList("fill"); generateVisualContent += Draw; schedule.Execute(() => { t += .033f; if (t < 9) MarkDirtyRepaint(); }).Every(33); }
        void Draw(MeshGenerationContext c)
        {
            var p = c.painter2D; float w = contentRect.width, h = contentRect.height; if (!Gore.On) return; p.lineCap = LineCap.Round; float[] xs = { .06f, .115f, .21f, .30f, .335f, .47f, .56f, .665f, .74f, .86f, .93f };
            for (int i = 0; i < xs.Length; i++) { float len = (.10f + .55f * Mathf.PerlinNoise(i * 3.1f, 2)) * h * .5f * (1 - Mathf.Exp(-Mathf.Max(0, t - i % 4 * .3f) * (.25f + .12f * (i % 3)))); float z = 5 + i % 3 * 4; var a = new Vector2(xs[i] * w, h * .72f); p.strokeColor = Ui.Hex(0xC9181E); p.lineWidth = z; p.BeginPath(); p.MoveTo(a); p.LineTo(a + new Vector2(0, len)); p.Stroke(); p.fillColor = Ui.Hex(0xC9181E); p.BeginPath(); p.Arc(a + new Vector2(0, len), z * .8f, 0, 360); p.Fill(); }
        }
    }

    /// <summary>One organ on the slab, drawn round its own tree: a fat ink outline, flesh, and sutures along whatever has been sewn.</summary>
    public sealed class OrganSheet : VisualElement
    {
        public GameState S; public int Organ; public OrganSheet() { pickingMode = PickingMode.Ignore; AddToClassList("fill"); generateVisualContent += Draw; }
        public static Vector2 Place(Rect r, NodeDef n) => new Vector2(r.width * (.12f + n.X / 100 * .76f), r.height * (.17f + n.Y / 100 * .73f));
        void Draw(MeshGenerationContext c)
        {
            if (S == null) return; var p = c.painter2D; var d = Defs.Organs[Organ]; var r = contentRect; if (r.width < 10) return; var flesh = Ui.Hex(d.Rgb); float z = r.height / 640f;
            // ruled paper
            p.strokeColor = new Color(.45f, .36f, .24f, .22f); p.lineWidth = 1; for (float y = 0; y < r.height; y += 32 * z) { p.BeginPath(); p.MoveTo(new Vector2(0, y)); p.LineTo(new Vector2(r.width, y)); p.Stroke(); }
            p.lineCap = LineCap.Round; p.lineJoin = LineJoin.Round; void Tree(float w, Color col, Vector2 off)
            {
                p.strokeColor = p.fillColor = col; foreach (var n in d.Nodes) { var a = Place(r, n) + off; float k = w * (.86f + .3f * Mathf.PerlinNoise(n.X * .1f, n.Y * .1f)); p.BeginPath(); p.Arc(a, k * .56f, 0, 360); p.Fill(); if (n.Parent < 0) continue; var b = Place(r, d.Nodes[n.Parent]) + off; p.lineWidth = w * .80f; p.BeginPath(); p.MoveTo(a); p.LineTo(b); p.Stroke(); }
            }
            Tree(134 * z, new Color(.12f, .09f, .10f, .30f), new Vector2(9, 12) * z); Tree(130 * z, Ui.Ink, Vector2.zero); Tree(116 * z, Color.Lerp(flesh, Ui.Ink, .38f), Vector2.zero); Tree(104 * z, flesh, new Vector2(-4, -5) * z); Tree(56 * z, Color.Lerp(flesh, Color.white, .24f), new Vector2(-12, -14) * z);
            for (int i = 0; i < d.Nodes.Length; i++)
            {
                var n = d.Nodes[i]; if (n.Parent < 0) continue; var a = Place(r, n); var b = Place(r, d.Nodes[n.Parent]); bool sewn = S.IsCut(Organ, i) && S.IsCut(Organ, n.Parent), open = S.IsCut(Organ, i) || S.IsCut(Organ, n.Parent); var v = b - a; float L = v.magnitude; v /= L; var s = new Vector2(-v.y, v.x);
                p.strokeColor = sewn ? Ui.Ink : new Color(.1f, .06f, .07f, open ? .75f : .35f); p.lineWidth = sewn ? 4 * z : 3 * z; if (sewn) { p.BeginPath(); p.MoveTo(a); p.LineTo(b); p.Stroke(); for (float q = 30 * z; q < L - 26 * z; q += 15 * z) { var m = a + v * q; float tilt = (Mathf.PerlinNoise(q, i) - .5f) * 8 * z; p.lineWidth = 3.4f * z; p.BeginPath(); p.MoveTo(m + s * 9 * z + v * tilt); p.LineTo(m - s * 9 * z - v * tilt); p.Stroke(); } } else for (float q = 28 * z; q < L - 28 * z; q += 14 * z) { p.BeginPath(); p.MoveTo(a + v * q); p.LineTo(a + v * (q + 6 * z)); p.Stroke(); }
            }
        }
    }
}
