using System;
using System.Collections.Generic;

namespace Spoils.Core
{
    /// <summary>Every numeric knob that a graft or a piece of the Colonel can turn.</summary>
    public enum Stat
    {
        // everything
        ToolSpeed, Reach, Walk, FrenzyCap, FrenzyGain, BagCap, StitchGain, PriceAll, LaunchSpeed,
        // act 1 tools
        HandsGrab, HandsSpeed, HandsGolden,
        HelmetGrab, HelmetSpeed, HelmetTwin,
        SackGrab, SackSpeed, SackStuff,
        VentRate, VentWidth, VentSpin,
        TurbineRate, TurbineWidth, TurbinePolish, TurbineShine,
        NetHaul, NetWidth, NetSpeed, NetDrag,
        CrowPower, CrowSpeed, CrowCrit,
        BalloonCarry, BalloonSpeed, BalloonRest, BalloonLoads,
        // act 2
        MortarHaul, MortarWidth, MortarSpeed,
        PipeRate, PipeWidth, PipeReach, PipeLoose,
        DredgeRate, DredgeWidth,
        StiffStitches, StiffSense,
        // act 3
        GnatRate, GnatRadius, GnatSpeed,
        ShaftRate, ShaftWidth,
        // per-kind prices, one per shell kind, must stay last and in kind order
        Price0, Price1, Price2, Price3, Price4, Price5, Price6, Price7, Price8, Price9, Price10, Price11, Price12, Price13,
        Count
    }

    public enum Fmt { Num, Pct, Sec, Metre, Mult, Speed }

    public sealed class StatDef
    {
        public readonly double Base; public readonly string Label; public readonly Fmt Fmt;
        public StatDef(double b, string label, Fmt f) { Base = b; Label = label; Fmt = f; }
    }

    public sealed class ShellDef
    {
        public readonly string Name; public readonly double Price; public readonly uint Rgb, Case, Nose; public readonly int Act;
        public ShellDef(string n, double p, uint rgb, uint body, uint nose, int act) { Name = n; Price = p; Rgb = rgb; Case = body; Nose = nose; Act = act; }
    }

    public enum ToolMode { Grab, Stuff, Cone, Throw, Pipe, Point }

    public sealed class ToolDef
    {
        public string Id, Name, Blurb; public int Act; public double Price; public ToolMode Mode; public float Reach;
    }

    public enum ItemKind { Tool, Bag, Crow, Balloon, Dredge, Shaft, Squadron, Hole, Effect }

    /// <summary>Anything sold at a counter for Cash. Lines are bought strictly in order.</summary>
    public sealed class ItemDef
    {
        public string Id, Name, Blurb; public ItemKind Kind; public int Act, Index; public double Price, Value;
    }

    public sealed class NodeDef
    {
        public string Name; public Stat Stat; public double Add; public int Cost; public float X, Y; public int Parent;
    }

    public sealed class OrganDef
    {
        public string Id, Name, Subject; public int Act; public uint Rgb; public NodeDef[] Nodes;
    }

    public sealed class PartDef
    {
        public string Name, Perk, Line; public int Act; public Stat Stat; public double Add; public double At; public uint Rgb;
    }

    public sealed class ActDef
    {
        public string Name, Place; public long Total; public int FirstKind, Kinds; public double[] Layers;
        public int W, H; public float Cell, Slope; public double StitchPool; public int Stiffs;
    }

    public static partial class Defs
    {
        public const int KindCount = 14;

        /// <summary>Name, what the widows pay, then three colours: the one it goes by, its case and its nose.</summary>
        public static readonly ShellDef[] Shells =
        {
            new ShellDef("Pip-Squeak", 8, 0xF2A516, 0xF2A516, 0xC4602A, 0),
            new ShellDef("Tracer", 17, 0xD8142F, 0xEE9F1E, 0xD8142F, 0),
            new ShellDef("Stinker", 34, 0x9CCB1E, 0x93C21F, 0xF3E3B4, 0),
            new ShellDef("Woolly Bear", 62, 0x9A3FE0, 0x8B3AD0, 0xF2B52C, 0),
            new ShellDef("Whizz-Bang", 115, 0x1D55F2, 0x2258EE, 0xF6D25A, 0),
            new ShellDef("Ship's Biscuit", 230, 0x0FA35A, 0x0FA35A, 0xF0A21E, 1),
            new ShellDef("Flying Fish", 430, 0x2FC4F5, 0x2FC4F5, 0xF4F1E2, 1),
            new ShellDef("Pink 'Un", 800, 0xFF2D86, 0xFF2D86, 0xF6C44A, 1),
            new ShellDef("Dummy Round", 1450, 0xFF5B1C, 0xFF6A22, 0xE2BE86, 1),
            new ShellDef("Victory Round", 2700, 0xDDF3E8, 0xDDF3E8, 0xF2B52C, 1),
            new ShellDef("Flying Pig", 5200, 0x46DDE4, 0x46DDE4, 0xC9643A, 2),
            new ShellDef("Ox-Heart", 9800, 0xE4002B, 0xE4002B, 0xF2E4C4, 2),
            new ShellDef("Coal Box", 18000, 0x1C1B26, 0x1C1B26, 0xE8A21E, 2),
            new ShellDef("Last Word", 34000, 0xF3F7FF, 0xF3F7FF, 0xF6C84E, 2),
        };

        public static readonly ActDef[] Acts =
        {
            new ActDef { Name = "The Mint", Place = "Where the money was, before the shells", Total = 1_000_000, FirstKind = 0, Kinds = 5,
                Layers = new[]{ .30, .24, .19, .15, .12 }, W = 176, H = 120, Cell = .25f, Slope = 1.05f, StitchPool = 400, Stiffs = 14 },
            new ActDef { Name = "The Dry Dock", Place = "Where the navy was, before the navy", Total = 10_000_000, FirstKind = 5, Kinds = 5,
                Layers = new[]{ .28, .23, .20, .16, .13 }, W = 240, H = 180, Cell = .4f, Slope = 1.0f, StitchPool = 470, Stiffs = 36 },
            new ActDef { Name = "No Man's Land", Place = "Where everybody was", Total = 100_000_000, FirstKind = 10, Kinds = 4,
                Layers = new[]{ .34, .27, .22, .17 }, W = 276, H = 226, Cell = .8f, Slope = .95f, StitchPool = 520, Stiffs = 24 },
        };

        // ------------------------------------------------------------------ stats
        public static readonly StatDef[] Stats = BuildStats();
        static StatDef[] BuildStats()
        {
            var d = new StatDef[(int)Stat.Count];
            void S(Stat s, double b, string l, Fmt f) => d[(int)s] = new StatDef(b, l, f);
            S(Stat.ToolSpeed, 1, "All tools dig", Fmt.Mult);
            S(Stat.Reach, 0, "Extra reach", Fmt.Metre);
            S(Stat.Walk, 1, "Walking speed", Fmt.Mult);
            S(Stat.FrenzyCap, 0, "Frenzy speeds digging up to", Fmt.Pct);
            S(Stat.FrenzyGain, .02, "Frenzy builds each second", Fmt.Pct);
            S(Stat.BagCap, 1, "Bag capacity", Fmt.Mult);
            S(Stat.StitchGain, 1, "Stitches from digging", Fmt.Mult);
            S(Stat.PriceAll, 1, "Cash for every shell", Fmt.Mult);
            S(Stat.LaunchSpeed, 1, "Gun speed", Fmt.Mult);
            S(Stat.HandsGrab, 4, "Shells per handful", Fmt.Num);
            S(Stat.HandsSpeed, 1, "Hand speed", Fmt.Mult);
            S(Stat.HandsGolden, 1, "Every 8th handful", Fmt.Mult);
            S(Stat.HelmetGrab, 13, "Shells per helmet", Fmt.Num);
            S(Stat.HelmetSpeed, 1, "Helmet speed", Fmt.Mult);
            S(Stat.HelmetTwin, 0, "Second helmet picks up", Fmt.Pct);
            S(Stat.SackGrab, 52, "Shells per stuffing", Fmt.Num);
            S(Stat.SackSpeed, 1, "Body Bag speed", Fmt.Mult);
            S(Stat.SackStuff, 1.8, "Held to stuff, takes", Fmt.Mult);
            S(Stat.VentRate, 150, "Ventilator, shells a second", Fmt.Num);
            S(Stat.VentWidth, 1.2, "Ventilator width", Fmt.Metre);
            S(Stat.VentSpin, 0, "Spun up, pulls faster by", Fmt.Pct);
            S(Stat.TurbineRate, 390, "Turbine, shells a second", Fmt.Num);
            S(Stat.TurbineWidth, 1.6, "Turbine width", Fmt.Metre);
            S(Stat.TurbinePolish, 0, "Shells polished on the way in", Fmt.Pct);
            S(Stat.TurbineShine, .5, "Polished shells earn extra", Fmt.Pct);
            S(Stat.NetHaul, 3400, "Shells per throw", Fmt.Num);
            S(Stat.NetWidth, 2.4, "Net width", Fmt.Metre);
            S(Stat.NetSpeed, 1, "Net speed", Fmt.Mult);
            S(Stat.NetDrag, 0, "Dragging adds", Fmt.Pct);
            S(Stat.CrowPower, .22, "Each crow works at", Fmt.Pct);
            S(Stat.CrowSpeed, 1, "Crows swoop", Fmt.Mult);
            S(Stat.CrowCrit, .10, "Chance of a triple swoop", Fmt.Pct);
            S(Stat.BalloonCarry, .5, "A balloon lifts this much of a bag", Fmt.Pct);
            S(Stat.BalloonSpeed, 5, "Balloon speed", Fmt.Speed);
            S(Stat.BalloonRest, 12, "Balloon rests for", Fmt.Sec);
            S(Stat.BalloonLoads, 1, "Trips before resting", Fmt.Num);
            S(Stat.MortarHaul, 5200, "Shells per shot", Fmt.Num);
            S(Stat.MortarWidth, 4, "Net width", Fmt.Metre);
            S(Stat.MortarSpeed, 1, "Mortar speed", Fmt.Mult);
            S(Stat.PipeRate, 1900, "Pipeline, shells a second", Fmt.Num);
            S(Stat.PipeWidth, 2.6, "Pipeline width", Fmt.Metre);
            S(Stat.PipeReach, 42, "Works within this far of a standpipe", Fmt.Metre);
            S(Stat.PipeLoose, .2, "Away from a standpipe, works at", Fmt.Pct);
            S(Stat.DredgeRate, 42, "Each dredger, shells a second", Fmt.Num);
            S(Stat.DredgeWidth, 3.2, "Dredger bite", Fmt.Metre);
            S(Stat.StiffStitches, 1, "Stitches in a stiff", Fmt.Num);
            S(Stat.StiffSense, 0, "Letters glow from", Fmt.Metre);
            S(Stat.GnatRate, 74, "Each gnat, shells a second", Fmt.Num);
            S(Stat.GnatRadius, 3.2, "Squadron spreads", Fmt.Metre);
            S(Stat.GnatSpeed, 14, "Gnat speed", Fmt.Speed);
            S(Stat.ShaftRate, 420, "Each row of shafts, shells a second", Fmt.Num);
            S(Stat.ShaftWidth, 2.5, "Shaft mouth", Fmt.Metre);
            for (int k = 0; k < KindCount; k++) S(Stat.Price0 + k, 1, Shells[k].Name + " earns", Fmt.Mult);
            return d;
        }

        // ------------------------------------------------------------------ tools
        public static readonly ToolDef[] Tools =
        {
            new ToolDef{ Id="hands", Name="Bare Hands", Act=0, Price=0, Mode=ToolMode.Grab, Reach=3.2f, Blurb="They came with you. Mostly." },
            new ToolDef{ Id="helmet", Name="Spare Helmet", Act=0, Price=1_900, Mode=ToolMode.Grab, Reach=3.4f, Blurb="One careful owner. One careless Tuesday." },
            new ToolDef{ Id="sack", Name="Body Bag", Act=0, Price=13_000, Mode=ToolMode.Stuff, Reach=3.6f, Blurb="Hold to stuff it. Unused, technically." },
            new ToolDef{ Id="vent", Name="Ventilator", Act=0, Price=105_000, Mode=ToolMode.Cone, Reach=4.6f, Blurb="Kept a bunker breathing. The bunker has stopped." },
            new ToolDef{ Id="turbine", Name="Twin Turbine", Act=0, Price=620_000, Mode=ToolMode.Cone, Reach=6f, Blurb="Off a bomber. Worn as a backpack. Tie your hair up." },
            new ToolDef{ Id="net", Name="Camo Net", Act=0, Price=4_200_000, Mode=ToolMode.Throw, Reach=22f, Blurb="Throw, sink, drag. We'd have sold it sooner if we'd seen it." },
            new ToolDef{ Id="mortar", Name="Net Mortar", Act=1, Price=165_000_000, Mode=ToolMode.Throw, Reach=46f, Blurb="A net with opinions about distance." },
            new ToolDef{ Id="pipe", Name="The Pipeline", Act=1, Price=900_000_000, Mode=ToolMode.Pipe, Reach=11f, Blurb="Clip on near a standpipe. Shells go straight across the river." },
            new ToolDef{ Id="flare", Name="Flare Pistol", Act=2, Price=16_000_000_000, Mode=ToolMode.Point, Reach=120f, Blurb="Point at a thing. The Gnats will go and ruin it." },
        };

        // ------------------------------------------------------------------ counters
        public static readonly ItemDef[] Items = BuildItems();
        static ItemDef[] BuildItems()
        {
            var l = new List<ItemDef>();
            int ti = 0;
            foreach (var t in Tools) l.Add(new ItemDef { Id = t.Id, Name = t.Name, Blurb = t.Blurb, Kind = ItemKind.Tool, Act = t.Act, Index = ti++, Price = t.Price });
            int bi = 0;
            void Bag(int act, string name, double cap, double price, string blurb)
                => l.Add(new ItemDef { Id = "bag" + bi, Name = name, Kind = ItemKind.Bag, Act = act, Index = bi++, Price = price, Value = cap, Blurb = blurb });
            Bag(0, "Pockets", 30, 0, "Two of them. One has a finger in.");
            Bag(0, "Odd Sock", 75, 420, "The other one is still on somebody.");
            Bag(0, "Mess Tin", 150, 3_600, "Someone has scratched SORRY in the lid.");
            Bag(0, "Gas Mask Case", 300, 8_500, "The mask leaked anyway.");
            Bag(0, "Satchel", 560, 24_000, "Contains a map of here with THERE written on it.");
            Bag(0, "Kit Bag", 1_000, 58_000, "Named, numbered and unclaimed.");
            Bag(0, "Rucksack", 1_800, 165_000, "Carried a man up a hill. Only half of it came down.");
            Bag(0, "Two Trousers, Tied", 3_200, 360_000, "Four legs' worth of storage.");
            Bag(0, "Mail Sack", 6_000, 1_050_000, "Nobody's writing back.");
            Bag(0, "Parachute", 11_000, 2_300_000, "Barely used. Opened a bit late.");
            Bag(0, "Hospital Tent", 20_000, 6_800_000, "Sleeps forty, permanently.");
            Bag(1, "Officer's Trunk", 40_000, 72_000_000, "Seven dress uniforms and no ammunition.");
            Bag(1, "Hammock", 66_000, 125_000_000, "Previous occupant included on request.");
            Bag(1, "Bathtub", 105_000, 190_000_000, "The Colonel's. He had it brought to the front.");
            Bag(1, "Lifeboat", 160_000, 370_000_000, "Capacity: everyone except whoever's reading this.");
            Bag(1, "Family Coffin", 240_000, 640_000_000, "Buy one, get in free.");
            Bag(1, "Bandstand", 360_000, 1_600_000_000, "There's still a trombonist in it. Bits of one.");
            Bag(1, "Troop Carrier", 540_000, 3_600_000_000, "No brakes. It was never an issue.");
            Bag(1, "Chapel", 800_000, 7_500_000_000, "Deconsecrated by direct hit.");
            Bag(2, "Gasworks", 1_300_000, 30_000_000_000, "Empty. Allegedly.");
            Bag(2, "Zeppelin", 2_000_000, 62_000_000_000, "No naked flames. No naked anything, please.");
            Bag(2, "Submarine", 3_000_000, 115_000_000_000, "Found up a tree. Nobody's talking about it.");
            Bag(2, "Cathedral", 4_400_000, 200_000_000_000, "It echoes when you set it down.");
            Bag(2, "Valley", 6_400_000, 340_000_000_000, "Won and lost eleven times. Yours for cash.");
            Bag(2, "The Marshal's Briefcase", 12_000_000, 560_000_000_000, "He swore there was nothing in it. There's room for everything.");

            void Line(ItemKind k, int act, string idp, string name, string blurb, double value, params double[] prices)
            {
                for (int i = 0; i < prices.Length; i++)
                {
                    int idx = 0; foreach (var x in l) if (x.Kind == k) idx++;
                    l.Add(new ItemDef { Id = idp + idx, Name = name + " " + Roman(idx + 1), Kind = k, Act = act, Index = idx, Price = prices[i], Value = value, Blurb = blurb });
                }
            }
            Line(ItemKind.Crow, 0, "crow", "Crow", "Eats eyes, likes shiny things. Swoops where you dig.", 1, 150_000, 480_000, 1_300_000);
            Line(ItemKind.Crow, 1, "crow", "Crow", "A cousin. Fatter. It's been a good war for crows.", 1, 60_000_000, 260_000_000, 520_000_000);
            Line(ItemKind.Balloon, 0, "balloon", "Balloon", "When your bag fills, it drifts down and takes the load.", 1, 850_000, 2_900_000, 5_400_000, 8_200_000);
            Line(ItemKind.Balloon, 1, "balloon", "Balloon", "Patched with what we're calling leather.", 1, 120_000_000, 300_000_000);
            Line(ItemKind.Dredge, 1, "dredge", "Dredger", "A steel jaw on a chain. It bites, it lifts, it isn't fussy.", 1,
                32_000_000, 58_000_000, 95_000_000, 160_000_000, 280_000_000, 460_000_000, 780_000_000, 1_250_000_000, 2_100_000_000, 3_200_000_000);
            Line(ItemKind.Shaft, 2, "shaft", "Row of Shafts", "The sappers' old tunnels. Open the traps and the pile drains from below.", 1,
                5_000_000_000, 11_000_000_000, 22_000_000_000, 40_000_000_000, 66_000_000_000, 100_000_000_000, 150_000_000_000, 215_000_000_000);
            Line(ItemKind.Squadron, 2, "squad", "Double the Gnats", "They're wind-up. Nobody is flying them. Nobody is left.", 2, 38_000_000_000, 92_000_000_000, 190_000_000_000);
            l.Add(new ItemDef { Id = "hole", Name = "Hole in You", Kind = ItemKind.Hole, Act = 2, Index = 0, Price = 24_000_000_000, Value = 1, Blurb = "Straight through. Your bag empties itself out the back and over the river. Juno calls it a feature." });
            for (int i = 0; i < Effects.Length; i++)
            {
                double p = 1_100 * Math.Pow(1.535, i), mag = Math.Pow(10, Math.Floor(Math.Log10(p)) - 1); p = Math.Round(p / mag) * mag;
                var parts = Effects[i].Split('|');
                l.Add(new ItemDef { Id = "keep" + i, Name = parts[0], Blurb = parts[1], Kind = ItemKind.Effect, Act = 0, Index = i, Price = p, Value = EffectBonus });
            }
            return l.ToArray();
        }
        public const double EffectBonus = .03;
        /// <summary>What was in their pockets. Something small to buy whenever the big things are far off.</summary>
        static string[] Effects => new[]
        {
            "Brass Button|From a coat with somewhere to be.",
            "Spoon|Bent the wrong way by a bullet.",
            "Bus Ticket|Return. Unused half attached.",
            "Thimble|Still has the thumb.",
            "Glass Marble|It's an eye. It's just a glass one.",
            "Bent Fork|Used once, on a sergeant.",
            "Second-Place Ribbon|Marrows.",
            "Dog Tag|GOOD BOY, it says. An actual dog's.",
            "Tin Whistle|For going over the top. Slightly chewed.",
            "Half a Postcard|\"-ish you were here.\"",
            "Left Glove|Occupied.",
            "Door Key|To a door that is now a view.",
            "Teacup|Officers' mess. No officers. Some mess.",
            "Paper Crown|From the Christmas they played football. We lost.",
            "Snow Globe|That isn't snow.",
            "Harmonica|Full of teeth.",
            "Last Match|There is always one left.",
            "Bicycle Bell|All that was found of the bicycle regiment.",
            "Birthday Candle|Number nineteen.",
            "Chess Knight|Deserted.",
            "Pressed Flower|And the page of the manual on not picking them.",
            "Shaving Mirror|Stopped a bullet. Badly.",
            "Lucky Coin|Heads both sides. So was he, by the end.",
            "Opera Glasses|The generals watched from very far away.",
            "Glass Eye|It winked. Probably.",
            "Music Stand|Stood its ground. Only one that did.",
            "Egg Timer|Three minutes. Longer than the average charge.",
            "Cricket Ball|A grenade. It's a grenade. Put it down.",
            "Ship in a Bottle|More seaworthy than the navy.",
            "Ship's Bell|Rings on its own. Nobody asks.",
            "Barometer|Points at SORRY.",
            "Umbrella|Issued instead of a roof.",
            "Weathervane|Pointing at you.",
            "Accordion|It was an accident. It was a landmine. Same accordion.",
            "Gold Tooth|Finders keepers. Finders pliers.",
            "Deckchair|The Colonel led from it.",
            "Sundial|On strike.",
            "Rocking Horse|The cavalry, final budget.",
            "Penny Arcade|What the Marshal Saw.",
            "Stained Window|St. Nobody of the Splinters.",
            "Carousel Pig|Mentioned in dispatches.",
            "Town Clock|Stopped at lunchtime on the last day.",
            "Grand Piano|How did you carry this?",
            "Weather Balloon|Homesick.",
            "Victory Arch|Built early. Optimists.",
            "Hot Air|From a speech.",
            "Small Nation|Under the sofa the whole time.",
            "The Horizon|Rolled up. Handle with care.",
        };
        static string Roman(int n) => new[] { "", "I", "II", "III", "IV", "V", "VI", "VII", "VIII", "IX", "X", "XI", "XII" }[n];

        // ------------------------------------------------------------------ the Colonel, in order of discovery
        public static readonly PartDef[] Parts =
        {
            new PartDef{ Name="Right Hand", Act=0, At=.03, Stat=Stat.ToolSpeed, Add=.12, Perk="All tools dig 12% faster", Line="Still holding a cigar. Still lit.", Rgb=0xE7B48C },
            new PartDef{ Name="Moustache", Act=0, At=.22, Stat=Stat.PriceAll, Add=.10, Perk="Every shell earns 10% more", Line="People trust a moustache. That was the whole problem.", Rgb=0xB9672E },
            new PartDef{ Name="Left Arm", Act=0, At=.45, Stat=Stat.Reach, Add=1, Perk="Reach 1 m further", Line="Saluting. Won't stop.", Rgb=0x5A6B4A },
            new PartDef{ Name="Stomach", Act=0, At=.70, Stat=Stat.BagCap, Add=.25, Perk="Bags hold 25% more", Line="Contains one entire officers' lunch.", Rgb=0xD9736A },
            new PartDef{ Name="Good Eye", Act=1, At=.08, Stat=Stat.CrowSpeed, Add=.25, Perk="Crows swoop 25% more often", Line="The crows haven't stopped staring at it. It's staring back.", Rgb=0xF3EFE0 },
            new PartDef{ Name="Lungs, Pair", Act=1, At=.30, Stat=Stat.BalloonSpeed, Add=4, Perk="Balloons fly 4 m/s faster", Line="Full of speeches.", Rgb=0xE58FA0 },
            new PartDef{ Name="Liver", Act=1, At=.55, Stat=Stat.PriceAll, Add=.20, Perk="Every shell earns 20% more", Line="Aged twenty years in oak.", Rgb=0x7A2A34 },
            new PartDef{ Name="Left Buttock", Act=1, At=.80, Stat=Stat.FrenzyCap, Add=.15, Perk="Frenzy reaches 15% higher", Line="Shot. In retreat. He says it was a very fast advance.", Rgb=0xE9B79A },
            new PartDef{ Name="Legs, Running", Act=2, At=.06, Stat=Stat.ToolSpeed, Add=.20, Perk="All tools dig 20% faster", Line="Found four miles behind the lines.", Rgb=0x4C5A40 },
            new PartDef{ Name="Spine", Act=2, At=.28, Stat=Stat.StitchGain, Add=.15, Perk="15% more stitches from digging", Line="First time anybody's seen it.", Rgb=0xEFE6D0 },
            new PartDef{ Name="Ears, Assorted", Act=2, At=.52, Stat=Stat.GnatRate, Add=10, Perk="Gnats carry 10 more a second", Line="Never used.", Rgb=0xE2A98A },
            new PartDef{ Name="Heart", Act=2, At=.985, Stat=Stat.PriceAll, Add=.5, Perk="Every shell earns 50% more", Line="Smaller than expected. Bigger than he thought.", Rgb=0xE4002B },
        };
    }
}
