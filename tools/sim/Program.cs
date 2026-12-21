using System; using System.Collections.Generic; using System.Linq; using NightFell.Core;
// Plays the whole game with a plausible, slightly lazy player and reports how often something new happens.
static class Program
{
    static void Main(string[] a)
    {
        bool verbose = a.Contains("-v"); int seeds = 3; var all = new System.Collections.Concurrent.ConcurrentBag<(int, string)>();
        System.Threading.Tasks.Parallel.For(0, seeds, s => all.Add((s, Play(s, verbose && s == 0))));
        foreach (var r in all.OrderBy(r => r.Item1)) Console.WriteLine(r.Item2);
    }
    static string Play(int seed, bool verbose)
    {
        var rng = new Random(seed); var g = new GameState(); var got = new long[Defs.KindCount]; var sb = new System.Text.StringBuilder();
        double t = 0, hum = 0, x = 0, z = 0, lastChart = 0, lastAny = 0; var ups = new List<(double t, string n, bool item, int act)>(); var actEnd = new double[3]; int jars = 0;
        var lampReady = new double[8]; double owlT = 0, gramT = 0, flyT = 0, spotT = 0; double actStart = 0;
        void Log(string n, bool item) { ups.Add((t, n, item, g.Act)); if (verbose) sb.AppendLine($"{Words.Clock(t),8} +{t - lastAny,5:0}s  {(item ? "BUY " : "    ")}{n,-28} {Words.Big(g.Shine),8} left  {g.Sparks,4} sp  {100.0 * g.Pile.Taken / g.Pile.Total,5:0.0}%"); lastAny = t; }
        void Shop()
        {
            for (int guard = 0; guard < 40; guard++)
            {
                var opts = Enum.GetValues(typeof(ItemKind)).Cast<ItemKind>().Select(k => g.NextOf(k)).Where(i => i != null).ToList();
                // people save up for the next tool once it is within reach, otherwise take the cheapest thing
                var tool = opts.FirstOrDefault(i => i.Kind == ItemKind.Tool || i.Kind == ItemKind.Swarm); var buy = opts.Where(i => g.CanBuy(i)).OrderBy(i => i.Kind == ItemKind.Tool || i.Kind == ItemKind.Swarm ? 0 : 1).ThenBy(i => i.Price).FirstOrDefault();
                if (buy == null) break; if (tool != null && buy != tool && tool.Price < g.Shine * 1.6 && buy.Price > tool.Price * .25) break;
                g.Buy(buy); Log(buy.Name, true); t += 2.5;
            }
        }
        double Want(int c, NodeDef n)
        {
            var s = n.Stat.ToString(); double w = 1; string tool = g.Tool;
            var pre = new Dictionary<string, string> { ["hands"] = "Hands", ["scoop"] = "Scoop", ["case"] = "Case", ["vac"] = "Vac", ["cyc"] = "Cyc", ["net"] = "Net", ["cannon"] = "Cannon", ["straw"] = "Straw", ["lantern"] = "Fly" };
            if (s.StartsWith(pre[tool])) w = 5; else if (s.StartsWith("Price")) { int k = s == "PriceAll" ? -1 : int.Parse(s.Substring(5)); w = k < 0 ? 6 : k >= g.Pile.Act.FirstKind && g.Pile.Remaining > 0 ? 4 : .1; }
            else if (s == "SparkGain" || s == "JarSparks") w = 4; else if (s == "ToolSpeed") w = 5; else if (s == "BagCap") w = 3; else if (s.StartsWith("Owl")) w = g.CountOf(ItemKind.Owl) > 0 ? 4 : .1; else if (s.StartsWith("Lamp")) w = g.CountOf(ItemKind.Lantern) > 0 ? 3 : .1; else if (s.StartsWith("Gram")) w = 2; else if (s.StartsWith("Well")) w = g.CountOf(ItemKind.Well) > 0 ? 4 : .2; else if (s.StartsWith("Hum")) w = 3; else if (s == "LaunchSpeed" || s == "Walk" || s == "Reach") w = 1.5; else w = .2;
            return w / n.Cost;
        }
        void Chart()
        {
            lastChart = t; int done = 0;
            while (done < 6)
            {
                (int c, int n)? best = null; double bw = 0; int cheapest = int.MaxValue;
                for (int c = 0; c < Defs.Constellations.Length; c++) for (int n = 0; n < Defs.Constellations[c].Nodes.Length; n++) { if (g.IsCut(c, n) || !g.Reachable(c, n)) continue; cheapest = Math.Min(cheapest, Defs.Constellations[c].Nodes[n].Cost); if (!g.CanCut(c, n)) continue; double w = Want(c, Defs.Constellations[c].Nodes[n]); if (w > bw) { bw = w; best = (c, n); } }
                if (best == null) { if (g.FeedPole()) { Log("* Pole Star " + g.Pole, false); t += 1; done++; continue; } break; } g.CutNode(best.Value.c, best.Value.n); Log("* " + Defs.Constellations[best.Value.c].Nodes[best.Value.n].Name + " (" + Defs.Constellations[best.Value.c].Name + ")", false); t += 1.2; done++;
            }
            if (done > 0) t += 2;
        }
        void Move() { for (int i = 0; i < 12; i++) { float sx = g.Pile.SizeX, sz = g.Pile.SizeZ; double nx = (rng.NextDouble() - .5) * sx, nz = (rng.NextDouble() - .5) * sz; int c = g.Pile.Index((float)nx, (float)nz); if (g.Pile.Height[c] - g.Pile.Floor[c] > .3f) { x = nx; z = nz; return; } } if (g.Pile.FindStars(rng, out var fx, out var fz)) { x = fx; z = fz; } }
        Move();
        while (t < 6 * 3600)
        {
            var act = g.Pile.Act; double scale = g.Act == 0 ? 1 : g.Act == 1 ? 1.9 : 3.6, p = g.Pile.Taken / (double)g.Pile.Total;
            // 72% of the time a person is actually holding the button
            double eff = .72, dt = .5; var b = ToolMath.Of(g, g.Tool, hum); double rate = b.Rate * eff; long n = 0;
            bool sky = g.Tool == "straw" || g.Tool == "lantern"; double want = rate * dt;
            if (g.Tool == "lantern") { var st = ToolMath.Of(g, "straw", hum); g.DigToSky((float)x, (float)z, b.Radius, want, got, out _); n = got.Sum(); double x2 = -x * .6, z2 = -z * .6; if (g.Owned.Contains("straw")) n += g.DigToSky((float)x2, (float)z2, st.Radius, st.Rate * eff * dt, got, out _); }
            else if (sky) n = g.DigToSky((float)x, (float)z, b.Radius, want, got, out _);
            else { n = g.DigToBag((float)x, (float)z, b.Radius, want, got); if (g.Tool == "cyc") g.Pay(g.PolishBonus(got)); }
            owlT += dt; if (owlT > ToolMath.OwlInterval(g)) { owlT = 0; for (int i = 0; i < g.CountOf(ItemKind.Owl); i++) { double h = ToolMath.OwlHaul(g, Math.Min(rate, 60000), rng.NextDouble() < g[Stat.OwlCrit]); if (sky) g.DigToSky((float)x, (float)z, 1, h, got, out _); else g.DigToBag((float)x, (float)z, 1, h, got); } }
            if (g.Act >= 1) for (int i = 0; i < g.CountOf(ItemKind.Gramophone) && g.Act == 1; i++) g.DigToSky(((i % 5) - 2) * 18, (i / 5 * 2 - 1) * 17, (float)g[Stat.GramWidth], g[Stat.GramRate] * dt, got, out _);
            if (g.Act == 2) for (int i = 0; i < g.CountOf(ItemKind.Well); i++) for (int q = 0; q < 4; q++) g.DigToSky((i - 3.5f) * 20, (q - 1.5f) * 32, (float)g[Stat.WellWidth], g[Stat.WellRate] * dt / 4, got, out _);
            hum = Math.Min(g[Stat.HumCap], hum + g[Stat.HumGain] * dt); t += dt; g.TickSlingshot(dt, out _); spotT += dt;
            if (g.Tool != "hands" && jars < act.Jars * p * .8) { jars++; int js = (int)g[Stat.JarSparks]; g.Sparks += js; t += 1.0; }
            if (n < want * .3 && g.BagCount < g.Capacity - 1 || spotT > 9) { Move(); t += 1.4; spotT = 0; }
            bool catalogue = g.CountOf(ItemKind.Lantern) > 0;
            if (!sky && g.BagCount >= g.Capacity - 1)
            {
                bool served = false; for (int i = 0; i < g.CountOf(ItemKind.Lantern) && !served; i++) if (lampReady[i] <= t) { g.SendUp(g[Stat.LampCarry], out _); lampReady[i] = t + ToolMath.LampRest(g) / g[Stat.LampLoads] + ToolMath.LampTrip(g, 14 * scale) * .5; served = true; t += .8; }
                if (!served) { double trip = (9 + 9 * p) * Math.Sqrt(scale) / g[Stat.Walk]; if (g.CountOf(ItemKind.Lantern) > 0) { double wait = Enumerable.Range(0, g.CountOf(ItemKind.Lantern)).Min(i => lampReady[i]) - t; trip = Math.Min(trip, Math.Max(.5, wait)); if (trip >= wait) { t += trip; continue; } } t += trip * .5; for (double q = 0; q < trip * .5; q += .5) g.TickSlingshot(.5, out _); g.Load(1); for (double q = 0; q < 2.5; q += .5) g.TickSlingshot(.5, out _); t += 1.5; Shop(); t += trip * .5; hum = 0; }
            }
            if (catalogue && g.PlayTime == 0 && (int)(t / 6) != (int)((t - dt) / 6)) Shop();
            if (t - lastChart > 22) Chart();
            if (g.ActEmpty)
            {
                g.Load(1); while (g.QueueCount > 0) { g.TickSlingshot(.5, out _); t += .5; } Shop(); lastChart = 0; for (int i = 0; i < 6; i++) Chart(); actEnd[g.Act] = t; 
                sb.AppendLine($"--- {act.Name} done {Words.Clock(t)} (took {Words.Clock(t - actStart)})  earned {Words.Big(g.Earned)}  shine {Words.Big(g.Shine)}  sparks {g.Sparks}  stars cut {g.Cut.Count}/{g.NodesTotal}  unowned: {string.Join(", ", Defs.Items.Where(i => i.Act <= g.Act && !g.Owned.Contains(i.Id)).Select(i => i.Name + " " + Words.Big(i.Price)))}");
                sb.AppendLine("    uncut: " + string.Join(", ", Defs.Constellations.Select((c, i) => (c, i)).Where(q => q.c.Act <= g.Act && g.CutIn(q.i) < q.c.Nodes.Length).Select(q => $"{q.c.Name} {g.CutIn(q.i)}/{q.c.Nodes.Length}")));
                var ga = Gaps(ups.Where(u => u.act == g.Act).Select(u => u.t)); var gi = Gaps(ups.Where(u => u.act == g.Act && u.item).Select(u => u.t));
                sb.AppendLine($"    any upgrade: median gap {ga.med:0}s  p90 {ga.p90:0}s  worst {ga.max:0}s   |  shop: median {gi.med:0}s  p90 {gi.p90:0}s  worst {gi.max:0}s");
                if (g.Act == 2) break; g.EnterAct(g.Act + 1); actStart = t; jars = 0; Move();
            }
        }
        sb.AppendLine($"=== seed {seed}: total {Words.Clock(t)}, {ups.Count} upgrades, act {g.Act}, taken {Words.Full(g.TotalReturned)}"); return sb.ToString();
    }
    static (double med, double p90, double max) Gaps(IEnumerable<double> ts)
    {
        // several things bought in one visit count as one moment
        var l = ts.OrderBy(q => q).ToList(); var gs = new List<double>(); for (int i = 1; i < l.Count; i++) if (l[i] - l[i - 1] > 4) gs.Add(l[i] - l[i - 1]); if (gs.Count == 0) return (0, 0, 0); gs.Sort(); return (gs[gs.Count / 2], gs[(int)(gs.Count * .9)], gs[gs.Count - 1]);
    }
}
