using System;
using System.Collections.Generic;

namespace Spoils.Core
{
    /// <summary>What gets written to disk. Public fields only, so JsonUtility can read it.</summary>
    [Serializable]
    public sealed class SaveData
    {
        public int version = 1, pints, act, tool, tour, quest, letters, launches;
        public double cash, stitches, stitchBank, earned, playTime; public double[] actTaken = new double[3];
        public string[] items = new string[0]; public int[] nodes = new int[0]; public int[] named = new int[0];
        public string[] beats = new string[0], medals = new string[0]; public int[] stiffs = new int[0], read = new int[0];
        public double[] bag = new double[Defs.KindCount]; public double[] queue = new double[Defs.KindCount];
        public long[] takenByKind = new long[Defs.KindCount]; public string pile = ""; public bool finished, gateOpen;
        public double[] actTime = new double[3];
    }

    public sealed class GameState
    {
        public int Act { get; private set; }
        public PileField Pile { get; private set; }
        public double Cash, StitchBank; public int Stitches, Pints;
        public double Earned, PlayTime; public double[] ActTime = new double[3]; public long[] ActTaken = new long[3];
        public int Tour, Letters, Launches, Quest; public bool Finished, GateOpen;
        public string Tool = "hands";
        public readonly HashSet<string> Owned = new HashSet<string>();
        public readonly HashSet<int> Cut = new HashSet<int>();                 // organ * 100 + node
        public readonly HashSet<int> Found = new HashSet<int>();               // pieces of the Colonel
        public readonly HashSet<string> Beats = new HashSet<string>(), Medals = new HashSet<string>();
        public readonly HashSet<int> Stiffs = new HashSet<int>();
        public readonly SortedSet<int> Read = new SortedSet<int>();            // letters opened, kept across nights
        public readonly double[] Bag = new double[Defs.KindCount], Queue = new double[Defs.KindCount];
        public double BagCount, QueueCount; double queueRate;
        readonly double[] stats = new double[(int)Stat.Count];
        readonly int[] counts = new int[Enum.GetValues(typeof(ItemKind)).Length];
        public double BagBase { get; private set; }

        public event Action<ItemDef> Bought; public event Action<OrganDef, int> NodeCut; public event Action<int> StitchesGained; public event Action<int> PartFound; public event Action<int> LayerReached;
        readonly bool[] layerSeen = new bool[Defs.KindCount];

        public GameState() { StartFresh(0); }

        public void StartFresh(int tour)
        {
            Tour = tour; Cash = 0; Stitches = 0; StitchBank = 0; Earned = 0; PlayTime = 0; Array.Clear(ActTime, 0, 3); Array.Clear(ActTaken, 0, 3);
            Launches = 0; Pints = 0; Quest = 0; Letters = 0; Finished = false; GateOpen = false; Tool = "hands";
            Owned.Clear(); Cut.Clear(); Found.Clear(); Beats.Clear(); Stiffs.Clear(); Array.Clear(Bag, 0, Bag.Length); Array.Clear(Queue, 0, Queue.Length); BagCount = QueueCount = 0;
            Owned.Add("hands"); Owned.Add("bag0"); Array.Clear(layerSeen, 0, layerSeen.Length); EnterAct(0);
        }

        public void EnterAct(int act)
        {
            Act = act; Pile = new PileField(act); GateOpen = false; Stiffs.Clear();
            layerSeen[Pile.Act.FirstKind] = true; Recompute();
        }

        // ------------------------------------------------------------------ stats
        public double this[Stat s] => stats[(int)s];
        public int CountOf(ItemKind k) => counts[(int)k];
        public double Capacity => Math.Floor(BagBase * this[Stat.BagCap]);
        public double Price(int kind) => Defs.Shells[kind].Price * this[Stat.Price0 + kind] * this[Stat.PriceAll] * (1 + Tour);

        public void Recompute()
        {
            for (int i = 0; i < stats.Length; i++) stats[i] = Defs.Stats[i].Base;
            foreach (int c in Cut) { var n = Defs.Organs[c / 100].Nodes[c % 100]; stats[(int)n.Stat] += n.Add; }
            foreach (int f in Found) stats[(int)Defs.Parts[f].Stat] += Defs.Parts[f].Add;
            stats[(int)Stat.ToolSpeed] += Pints * PintStep; Array.Clear(counts, 0, counts.Length); BagBase = 30;
            foreach (var it in Defs.Items) if (Owned.Contains(it.Id)) { counts[(int)it.Kind]++; if (it.Kind == ItemKind.Bag) BagBase = Math.Max(BagBase, it.Value); }
            stats[(int)Stat.PriceAll] += counts[(int)ItemKind.Effect] * Defs.EffectBonus;
        }
        /// <summary>Transfusions: an endless place to put spare stitches.</summary>
        public const double PintStep = .02; public int PintCost => 5 + Pints + Act * 6;
        public bool Transfuse() { if (Stitches < PintCost) return false; Stitches -= PintCost; Pints++; Recompute(); return true; }
        public double StatIf(Stat s, double add) => this[s] + add;
        public int SquadronSize => 32 << CountOf(ItemKind.Squadron);

        // ------------------------------------------------------------------ buying
        public static readonly Dictionary<string, ItemDef> ItemById = IndexItems();
        static Dictionary<string, ItemDef> IndexItems() { var d = new Dictionary<string, ItemDef>(); foreach (var i in Defs.Items) d[i.Id] = i; return d; }

        /// <summary>The next unowned item of each line that is on sale in this act.</summary>
        public ItemDef NextOf(ItemKind k)
        {
            foreach (var i in Defs.Items) if (i.Kind == k && !Owned.Contains(i.Id)) return i.Act <= Act ? i : null;
            return null;
        }
        public bool CanBuy(ItemDef i) => i != null && !Owned.Contains(i.Id) && i.Act <= Act && Cash >= i.Price && NextOf(i.Kind) == i;
        public bool Buy(ItemDef i)
        {
            if (!CanBuy(i)) return false; Cash -= i.Price; Owned.Add(i.Id); if (i.Kind == ItemKind.Tool) Tool = i.Id; Recompute(); Bought?.Invoke(i); return true;
        }

        public bool IsCut(int c, int n) => Cut.Contains(c * 100 + n);
        public bool Reachable(int c, int n) { var d = Defs.Organs[c].Nodes[n]; if (Defs.Organs[c].Act > Act) return false; if (d.Parent < 0 || IsCut(c, d.Parent)) return true; for (int i = 0; i < Defs.Organs[c].Nodes.Length; i++) if (Defs.Organs[c].Nodes[i].Parent == n && IsCut(c, i)) return true; return false; }
        public bool CanCut(int c, int n) => !IsCut(c, n) && Reachable(c, n) && Stitches >= Defs.Organs[c].Nodes[n].Cost;
        public bool CutNode(int c, int n)
        {
            if (!CanCut(c, n)) return false; Stitches -= Defs.Organs[c].Nodes[n].Cost; Cut.Add(c * 100 + n); Recompute(); NodeCut?.Invoke(Defs.Organs[c], n); return true;
        }
        public int CutIn(int c) { int t = 0; for (int i = 0; i < Defs.Organs[c].Nodes.Length; i++) if (IsCut(c, i)) t++; return t; }
        public int AffordableIn(int c) { int t = 0; for (int i = 0; i < Defs.Organs[c].Nodes.Length; i++) if (CanCut(c, i)) t++; return t; }
        public int AffordableNodes() { int t = 0; for (int c = 0; c < Defs.Organs.Length; c++) t += AffordableIn(c); return t; }

        // ------------------------------------------------------------------ collecting
        static double StitchCurve(ActDef a, double taken) => a.StitchPool * Math.Sqrt(taken / a.Total);
        public double ShellsToNextStitch()
        {
            var a = Pile.Act; double need = (1 - StitchBank) / (this[Stat.StitchGain] * (1 + .25 * Tour)); double now = StitchCurve(a, Pile.Taken), r = (now + need) / a.StitchPool; return Math.Max(1, r * r * a.Total - Pile.Taken);
        }

        void Credit(long[] got, long n)
        {
            ActTaken[Act] = Pile.Taken; var a = Pile.Act;
            StitchBank += (StitchCurve(a, Pile.Taken) - StitchCurve(a, Pile.Taken - n)) * this[Stat.StitchGain] * (1 + .25 * Tour);
            int s = (int)StitchBank; if (s > 0) { StitchBank -= s; Stitches += s; StitchesGained?.Invoke(s); }
            for (int k = a.FirstKind; k < a.FirstKind + a.Kinds; k++)
                if (!layerSeen[k] && Pile.TakenByKind[k] > Pile.TotalByKind[k] * .035) { layerSeen[k] = true; LayerReached?.Invoke(k); }
            double p = Pile.Taken / (double)Pile.Total;
            for (int i = 0; i < Defs.Parts.Length; i++) if (Defs.Parts[i].Act == Act && p >= Defs.Parts[i].At && Found.Add(i)) { Recompute(); PartFound?.Invoke(i); }
        }
        public bool LayerSeen(int k) => layerSeen[k];

        /// <summary>Digs into the bag. Returns the count actually taken, never more than the room left.</summary>
        public long DigToBag(float x, float z, float radius, double want, long[] got)
        {
            double room = Capacity - BagCount; if (room < 1) { Array.Clear(got, 0, got.Length); return 0; }
            long n = Pile.Dig(x, z, radius, Math.Min(want, room), got); if (n == 0) return 0;
            for (int k = 0; k < got.Length; k++) Bag[k] += got[k]; BagCount += n; Credit(got, n); return n;
        }
        /// <summary>Digs straight into the sky, paying at once. Used by the Long Straw, fireflies, gramophones and wells.</summary>
        public long DigToSky(float x, float z, float radius, double want, long[] got, out double paid, double bonus = 1)
        {
            paid = 0; long n = Pile.Dig(x, z, radius, want, got); if (n == 0) return 0;
            for (int k = 0; k < got.Length; k++) if (got[k] > 0) paid += got[k] * Price(k); paid *= bonus; Pay(paid); Credit(got, n); return n;
        }
        public void Pay(double s) { Cash += s; Earned += s; }
        /// <summary>Polish is paid the moment a shell is polished, so the bag only has to remember kinds.</summary>
        public double PolishBonus(long[] got) { double v = 0; for (int k = 0; k < got.Length; k++) v += got[k] * Price(k); v *= Math.Min(1, this[Stat.TurbinePolish]) * this[Stat.TurbineShine]; return v; }

        public double BagValue() { double v = 0; for (int k = 0; k < Bag.Length; k++) v += Bag[k] * Price(k); return v; }

        /// <summary>Moves a share of the bag into the slingshot's hopper.</summary>
        public double Load(double share)
        {
            if (BagCount < 1) return 0; double moved = 0; share = Math.Min(1, share);
            for (int k = 0; k < Bag.Length; k++) { double m = share >= 1 ? Bag[k] : Math.Floor(Bag[k] * share); Bag[k] -= m; Queue[k] += m; moved += m; }
            BagCount = Math.Max(0, BagCount - moved); if (share >= 1) BagCount = 0; QueueCount += moved; queueRate = Math.Max(queueRate, QueueCount); Launches++; return moved;
        }
        /// <summary>A share of the bag goes straight over the river, no gun (balloons, the Hole in You).</summary>
        public double SendUp(double share, out double count)
        {
            double paid = 0; count = 0; share = Math.Min(1, share);
            for (int k = 0; k < Bag.Length; k++) { double m = share >= 1 ? Bag[k] : Math.Floor(Bag[k] * share); Bag[k] -= m; count += m; paid += m * Price(k); }
            BagCount = share >= 1 ? 0 : Math.Max(0, BagCount - count); Pay(paid); return paid;
        }

        public const double LaunchSeconds = 2.6;
        /// <summary>Fires the hopper. Returns the Cash paid this tick.</summary>
        public double TickGun(double dt, out double fired)
        {
            fired = 0; if (QueueCount <= 0) { queueRate = 0; return 0; }
            double want = queueRate * this[Stat.LaunchSpeed] / LaunchSeconds * dt, share = Math.Min(1, want / QueueCount), paid = 0;
            for (int k = 0; k < Queue.Length; k++) { double m = Queue[k] * share; Queue[k] -= m; paid += m * Price(k); fired += m; }
            QueueCount -= fired; if (QueueCount < .5) { for (int k = 0; k < Queue.Length; k++) { paid += Queue[k] * Price(k); Queue[k] = 0; } QueueCount = 0; }
            Pay(paid); return paid;
        }

        public bool ActEmpty => Pile.Remaining == 0;
        public bool ActDone => ActEmpty && BagCount < 1 && QueueCount <= 0;
        public double TotalReturned { get { double t = 0; for (int i = 0; i < 3; i++) t += ActTaken[i]; return t; } }
        /// <summary>0..1 across the whole story, weighted so every act lights the city about the same amount.</summary>
        public double Progress { get { double t = 0; for (int i = 0; i < 3; i++) t += ActTaken[i] / (double)Defs.Acts[i].Total / 3; return t; } }
        public int NodesTotal { get { int t = 0; foreach (var c in Defs.Organs) t += c.Nodes.Length; return t; } }

        // ------------------------------------------------------------------ save
        public SaveData ToSave()
        {
            var s = new SaveData { act = Act, pints = Pints, tour = Tour, quest = Quest, letters = Letters, launches = Launches, cash = Cash, stitches = Stitches, stitchBank = StitchBank, earned = Earned, playTime = PlayTime, finished = Finished, gateOpen = GateOpen };
            s.tool = Array.FindIndex(Defs.Tools, t => t.Id == Tool); for (int i = 0; i < 3; i++) { s.actTaken[i] = ActTaken[i]; s.actTime[i] = ActTime[i]; }
            s.items = new List<string>(Owned).ToArray(); s.nodes = new List<int>(Cut).ToArray(); s.named = new List<int>(Found).ToArray(); s.beats = new List<string>(Beats).ToArray(); s.medals = new List<string>(Medals).ToArray(); s.stiffs = new List<int>(Stiffs).ToArray(); s.read = new List<int>(Read).ToArray();
            Array.Copy(Bag, s.bag, Bag.Length); Array.Copy(Queue, s.queue, Queue.Length); Array.Copy(Pile.TakenByKind, s.takenByKind, s.takenByKind.Length); s.pile = Convert.ToBase64String(Pile.Pack()); return s;
        }
        public void FromSave(SaveData s)
        {
            Owned.Clear(); Cut.Clear(); Found.Clear(); Beats.Clear(); Medals.Clear(); Read.Clear();
            Owned.Add("hands"); Owned.Add("bag0");
            foreach (var i in s.items) if (ItemById.ContainsKey(i)) Owned.Add(i);
            foreach (var n in s.nodes) if (n / 100 < Defs.Organs.Length && n % 100 < Defs.Organs[n / 100].Nodes.Length) Cut.Add(n);
            foreach (var n in s.named) if (n < Defs.Parts.Length) Found.Add(n);
            if (s.read != null) foreach (var r in s.read) Read.Add(r); foreach (var b in s.beats) Beats.Add(b); foreach (var m in s.medals) Medals.Add(m);
            EnterAct(Math.Max(0, Math.Min(2, s.act))); foreach (var j in s.stiffs) Stiffs.Add(j);
            Tour = s.tour; Pints = s.pints; Quest = s.quest; Letters = s.letters; Launches = s.launches; Cash = s.cash; Stitches = (int)s.stitches; StitchBank = s.stitchBank; Earned = s.earned; PlayTime = s.playTime; Finished = s.finished; GateOpen = s.gateOpen;
            Tool = Defs.Tools[Math.Max(0, Math.Min(Defs.Tools.Length - 1, s.tool))].Id; if (!Owned.Contains(Tool)) Tool = "hands";
            for (int i = 0; i < 3; i++) { ActTaken[i] = (long)s.actTaken[i]; if (i < s.actTime.Length) ActTime[i] = s.actTime[i]; }
            BagCount = QueueCount = 0; for (int k = 0; k < Defs.KindCount; k++) { Bag[k] = s.bag[k]; BagCount += Bag[k]; Queue[k] = s.queue[k]; QueueCount += Queue[k]; } queueRate = QueueCount;
            if (!string.IsNullOrEmpty(s.pile)) Pile.Unpack(Convert.FromBase64String(s.pile), s.takenByKind);
            for (int k = Pile.Act.FirstKind; k < Pile.Act.FirstKind + Pile.Act.Kinds; k++) layerSeen[k] = k == Pile.Act.FirstKind || Pile.TakenByKind[k] > Pile.TotalByKind[k] * .035;
            Recompute();
        }
    }

    public static class Words
    {
        static readonly string[] Suffix = { "", "K", "M", "B", "T", "Q" };
        public static string Big(double v)
        {
            if (v < 0) return "-" + Big(-v); if (v < 10000) return Math.Floor(v).ToString("#,0", System.Globalization.CultureInfo.InvariantCulture);
            int s = 0; while (v >= 1000 && s < Suffix.Length - 1) { v /= 1000; s++; }
            v = Math.Floor(v * (v < 10 ? 100 : v < 100 ? 10 : 1)) / (v < 10 ? 100 : v < 100 ? 10 : 1);
            return v.ToString(v < 10 ? "0.##" : v < 100 ? "0.#" : "0", System.Globalization.CultureInfo.InvariantCulture) + Suffix[s];
        }
        public static string Full(double v) => Math.Floor(v).ToString("#,0", System.Globalization.CultureInfo.InvariantCulture);
        public static string Of(Stat s, double v)
        {
            var c = System.Globalization.CultureInfo.InvariantCulture;
            switch (Defs.Stats[(int)s].Fmt)
            {
                case Fmt.Pct: return (v * 100).ToString("0.#", c) + "%";
                case Fmt.Sec: return v.ToString("0.#", c) + "s";
                case Fmt.Metre: return v.ToString("0.#", c) + " m";
                case Fmt.Mult: return "×" + v.ToString("0.##", c);
                case Fmt.Speed: return v.ToString("0.#", c) + " m/s";
                default: return Full(v);
            }
        }
        public static string Clock(double sec) { int t = (int)sec; return t >= 3600 ? $"{t / 3600}:{t / 60 % 60:00}:{t % 60:00}" : $"{t / 60}:{t % 60:00}"; }
    }
}
