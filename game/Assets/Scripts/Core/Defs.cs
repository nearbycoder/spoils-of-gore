using System;
using System.Collections.Generic;

namespace NightFell.Core
{
    /// <summary>Every numeric knob that a constellation star or a Named Star can turn.</summary>
    public enum Stat
    {
        // everything
        ToolSpeed, Reach, Walk, HumCap, HumGain, BagCap, SparkGain, PriceAll, LaunchSpeed,
        // act 1 tools
        HandsGrab, HandsSpeed, HandsGolden,
        ScoopGrab, ScoopSpeed, ScoopTwin,
        CaseGrab, CaseSpeed, CaseStuff,
        VacRate, VacWidth, VacSpin,
        CycRate, CycWidth, CycPolish, CycShine,
        NetHaul, NetWidth, NetSpeed, NetDrag,
        OwlPower, OwlSpeed, OwlCrit,
        LampCarry, LampSpeed, LampRest, LampLoads,
        // act 2
        CannonHaul, CannonWidth, CannonSpeed,
        StrawRate, StrawWidth, StrawReach, StrawLoose,
        GramRate, GramWidth,
        JarSparks, JarSense,
        // act 3
        FlyRate, FlyRadius, FlySpeed,
        WellRate, WellWidth,
        // per-kind prices, one per star kind, must stay last and in kind order
        Price0, Price1, Price2, Price3, Price4, Price5, Price6, Price7, Price8, Price9, Price10, Price11, Price12, Price13,
        Count
    }

    public enum Fmt { Num, Pct, Sec, Metre, Mult, Speed }

    public sealed class StatDef
    {
        public readonly double Base; public readonly string Label; public readonly Fmt Fmt;
        public StatDef(double b, string label, Fmt f) { Base = b; Label = label; Fmt = f; }
    }

    public sealed class StarDef
    {
        public readonly string Name; public readonly double Price; public readonly uint Rgb; public readonly int Act;
        public StarDef(string n, double p, uint rgb, int act) { Name = n; Price = p; Rgb = rgb; Act = act; }
    }

    public enum ToolMode { Grab, Stuff, Cone, Throw, Straw, Point }

    public sealed class ToolDef
    {
        public string Id, Name, Blurb; public int Act; public double Price; public ToolMode Mode; public float Reach;
    }

    public enum ItemKind { Tool, Bag, Owl, Lantern, Gramophone, Well, Swarm, Pocket, Keepsake }

    /// <summary>Anything sold at a counter for Shine. Lines are bought strictly in order.</summary>
    public sealed class ItemDef
    {
        public string Id, Name, Blurb; public ItemKind Kind; public int Act, Index; public double Price, Value;
    }

    public sealed class NodeDef
    {
        public string Name; public Stat Stat; public double Add; public int Cost; public float X, Y; public int Parent;
    }

    public sealed class ConstellationDef
    {
        public string Id, Name, Subject; public int Act; public uint Rgb; public NodeDef[] Nodes;
    }

    public sealed class NamedStarDef
    {
        public string Name, Perk; public int Act; public Stat Stat; public double Add; public double At; public uint Rgb;
    }

    public sealed class ActDef
    {
        public string Name, Place; public long Total; public int FirstKind, Kinds; public double[] Layers;
        public int W, H; public float Cell, Slope; public double SparkPool; public int Jars;
    }

    public static partial class Defs
    {
        public const int KindCount = 14;

        public static readonly StarDef[] Stars =
        {
            new StarDef("Ember",        8, 0xE2543A, 0),
            new StarDef("Marigold",    17, 0xF59A23, 0),
            new StarDef("Butter",      34, 0xFFD94F, 0),
            new StarDef("Pearl",       62, 0xF6EEDD, 0),
            new StarDef("Bluebell",   115, 0x4F8DFF, 0),
            new StarDef("Mint",       230, 0x63E0A6, 1),
            new StarDef("Lagoon",     430, 0x19B3C4, 1),
            new StarDef("Iris",       800, 0x9A63F2, 1),
            new StarDef("Rosewater", 1450, 0xFF7FA8, 1),
            new StarDef("Aurora",    2700, 0x7CF5D2, 1),
            new StarDef("Copper",    5200, 0xD9824A, 2),
            new StarDef("Frost",     9800, 0xBFE6FF, 2),
            new StarDef("Hush",     18000, 0x3A3357, 2),
            new StarDef("Firstlight",34000,0xFFF1B0, 2),
        };

        public static readonly ActDef[] Acts =
        {
            new ActDef { Name = "The Lido", Place = "Saltlamp Municipal Bathing Pool", Total = 1_000_000, FirstKind = 0, Kinds = 5,
                Layers = new[]{ .30, .24, .19, .15, .12 }, W = 176, H = 120, Cell = .25f, Slope = 1.05f, SparkPool = 400, Jars = 14 },
            new ActDef { Name = "The Harbour", Place = "Saltlamp Harbour, at the lowest tide there ever was", Total = 10_000_000, FirstKind = 5, Kinds = 5,
                Layers = new[]{ .28, .23, .20, .16, .13 }, W = 240, H = 180, Cell = .4f, Slope = 1.0f, SparkPool = 470, Jars = 36 },
            new ActDef { Name = "The Quiet Sea", Place = "Where the water used to be", Total = 100_000_000, FirstKind = 10, Kinds = 4,
                Layers = new[]{ .34, .27, .22, .17 }, W = 276, H = 226, Cell = .8f, Slope = .95f, SparkPool = 520, Jars = 24 },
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
            S(Stat.HumCap, 0, "Humming speeds digging up to", Fmt.Pct);
            S(Stat.HumGain, .02, "Humming builds each second", Fmt.Pct);
            S(Stat.BagCap, 1, "Bag capacity", Fmt.Mult);
            S(Stat.SparkGain, 1, "Sparks from digging", Fmt.Mult);
            S(Stat.PriceAll, 1, "Shine for every star", Fmt.Mult);
            S(Stat.LaunchSpeed, 1, "Slingshot speed", Fmt.Mult);
            S(Stat.HandsGrab, 4, "Stars per handful", Fmt.Num);
            S(Stat.HandsSpeed, 1, "Hand speed", Fmt.Mult);
            S(Stat.HandsGolden, 1, "Every 8th handful", Fmt.Mult);
            S(Stat.ScoopGrab, 13, "Stars per scoop", Fmt.Num);
            S(Stat.ScoopSpeed, 1, "Scoop speed", Fmt.Mult);
            S(Stat.ScoopTwin, 0, "Second scoop picks up", Fmt.Pct);
            S(Stat.CaseGrab, 52, "Stars per case", Fmt.Num);
            S(Stat.CaseSpeed, 1, "Pillowcase speed", Fmt.Mult);
            S(Stat.CaseStuff, 1.8, "Held to stuff, takes", Fmt.Mult);
            S(Stat.VacRate, 150, "Whirligig, stars a second", Fmt.Num);
            S(Stat.VacWidth, 1.2, "Whirligig width", Fmt.Metre);
            S(Stat.VacSpin, 0, "Spun up, pulls faster by", Fmt.Pct);
            S(Stat.CycRate, 390, "Thunderbox, stars a second", Fmt.Num);
            S(Stat.CycWidth, 1.6, "Thunderbox width", Fmt.Metre);
            S(Stat.CycPolish, 0, "Stars polished on the way in", Fmt.Pct);
            S(Stat.CycShine, .5, "Polished stars earn extra", Fmt.Pct);
            S(Stat.NetHaul, 3400, "Stars per throw", Fmt.Num);
            S(Stat.NetWidth, 2.4, "Net width", Fmt.Metre);
            S(Stat.NetSpeed, 1, "Net speed", Fmt.Mult);
            S(Stat.NetDrag, 0, "Dragging adds", Fmt.Pct);
            S(Stat.OwlPower, .22, "Each owl works at", Fmt.Pct);
            S(Stat.OwlSpeed, 1, "Owls swoop", Fmt.Mult);
            S(Stat.OwlCrit, .10, "Chance of a triple swoop", Fmt.Pct);
            S(Stat.LampCarry, .5, "A lantern lifts this much of a bag", Fmt.Pct);
            S(Stat.LampSpeed, 5, "Lantern speed", Fmt.Speed);
            S(Stat.LampRest, 12, "Lantern rests for", Fmt.Sec);
            S(Stat.LampLoads, 1, "Trips before resting", Fmt.Num);
            S(Stat.CannonHaul, 5200, "Stars per shot", Fmt.Num);
            S(Stat.CannonWidth, 4, "Trawl width", Fmt.Metre);
            S(Stat.CannonSpeed, 1, "Trawl speed", Fmt.Mult);
            S(Stat.StrawRate, 1900, "Long Straw, stars a second", Fmt.Num);
            S(Stat.StrawWidth, 2.6, "Straw width", Fmt.Metre);
            S(Stat.StrawReach, 42, "Drinks within this far of a mast", Fmt.Metre);
            S(Stat.StrawLoose, .2, "Away from a mast, works at", Fmt.Pct);
            S(Stat.GramRate, 42, "Each gramophone, stars a second", Fmt.Num);
            S(Stat.GramWidth, 3.2, "Gramophone horn", Fmt.Metre);
            S(Stat.JarSparks, 1, "Sparks in a wish", Fmt.Num);
            S(Stat.JarSense, 0, "Wishes glow from", Fmt.Metre);
            S(Stat.FlyRate, 74, "Each firefly, stars a second", Fmt.Num);
            S(Stat.FlyRadius, 3.2, "Swarm spreads", Fmt.Metre);
            S(Stat.FlySpeed, 14, "Firefly speed", Fmt.Speed);
            S(Stat.WellRate, 420, "Each moonwell row, stars a second", Fmt.Num);
            S(Stat.WellWidth, 2.5, "Moonwell mouth", Fmt.Metre);
            for (int k = 0; k < KindCount; k++) S(Stat.Price0 + k, 1, Stars[k].Name + " earns", Fmt.Mult);
            return d;
        }

        // ------------------------------------------------------------------ tools
        public static readonly ToolDef[] Tools =
        {
            new ToolDef{ Id="hands", Name="Bare Hands", Act=0, Price=0, Mode=ToolMode.Grab, Reach=3.2f, Blurb="Cold at first. You get used to it." },
            new ToolDef{ Id="scoop", Name="Sweetshop Scoop", Act=0, Price=1_900, Mode=ToolMode.Grab, Reach=3.4f, Blurb="Borrowed from Pomfrey's. He won't miss it, he's asleep." },
            new ToolDef{ Id="case", Name="Pillowcase", Act=0, Price=13_000, Mode=ToolMode.Stuff, Reach=3.6f, Blurb="Hold to stuff it. Stars weigh about as much as a dream." },
            new ToolDef{ Id="vac", Name="Whirligig", Act=0, Price=105_000, Mode=ToolMode.Cone, Reach=4.6f, Blurb="Tansy built it to dry wings. It does not dry wings." },
            new ToolDef{ Id="cyc", Name="Thunderbox", Act=0, Price=620_000, Mode=ToolMode.Cone, Reach=6f, Blurb="Wear it on your back. Do not ask what's in the box." },
            new ToolDef{ Id="net", Name="Cast Net", Act=0, Price=4_200_000, Mode=ToolMode.Throw, Reach=22f, Blurb="Throw, sink, drag. The oldest tool in Saltlamp." },
            new ToolDef{ Id="cannon", Name="Trawl Cannon", Act=1, Price=165_000_000, Mode=ToolMode.Throw, Reach=46f, Blurb="A net with opinions about distance." },
            new ToolDef{ Id="straw", Name="The Long Straw", Act=1, Price=900_000_000, Mode=ToolMode.Straw, Reach=11f, Blurb="One end in the harbour, the other in the sky. Drink up." },
            new ToolDef{ Id="lantern", Name="Firefly Lantern", Act=2, Price=16_000_000_000, Mode=ToolMode.Point, Reach=120f, Blurb="Point the light. They'll do the rest. They like you." },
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
            Bag(0, "Coat Pockets", 30, 0, "Two pockets, one hole.");
            Bag(0, "Odd Sock", 75, 420, "The other one is still out there.");
            Bag(0, "Lunch Pail", 150, 3_600, "Smells faintly of pickle.");
            Bag(0, "Tea Cosy", 300, 8_500, "Upside down, it's a bag.");
            Bag(0, "Satchel", 560, 24_000, "Someone's initials inside: W.");
            Bag(0, "Laundry Bag", 1_000, 58_000, "Fits a week of stars.");
            Bag(0, "Rucksack", 1_800, 165_000, "Has been up a mountain. Won't stop mentioning it.");
            Bag(0, "Duvet Cover", 3_200, 360_000, "The buttons never line up.");
            Bag(0, "Mail Sack", 6_000, 1_050_000, "Return to sender.");
            Bag(0, "Sail Bag", 11_000, 2_300_000, "There's nothing left to sail on.");
            Bag(0, "Bell Tent", 20_000, 6_800_000, "Sleeps six, or twenty thousand.");
            Bag(1, "Steamer Trunk", 40_000, 72_000_000, "Stickers from places the sea used to go.");
            Bag(1, "Hammock", 66_000, 125_000_000, "Swings when you walk.");
            Bag(1, "Bathtub", 105_000, 190_000_000, "Clawed feet. It follows you, a bit.");
            Bag(1, "Rowing Boat", 160_000, 370_000_000, "Carry it. It's carried enough people.");
            Bag(1, "Wardrobe", 240_000, 640_000_000, "Goes back further than you'd think.");
            Bag(1, "Bandstand", 360_000, 1_600_000_000, "Still has a trombonist in it.");
            Bag(1, "Omnibus", 540_000, 3_600_000_000, "Room on top.");
            Bag(1, "Church Hall", 800_000, 7_500_000_000, "Booked Tuesdays.");
            Bag(2, "Gasworks", 1_300_000, 30_000_000_000, "Empty. Allegedly.");
            Bag(2, "Pavilion", 2_000_000, 62_000_000_000, "Ice creams not included.");
            Bag(2, "Dry Dock", 3_000_000, 115_000_000_000, "Every dock is dry now.");
            Bag(2, "Cathedral", 4_400_000, 200_000_000_000, "It echoes when you set it down.");
            Bag(2, "Valley", 6_400_000, 340_000_000_000, "Sheep still in it. They're fine.");
            Bag(2, "Grandmother's Handbag", 12_000_000, 560_000_000_000, "There was always room in it.");

            void Line(ItemKind k, int act, string idp, string name, string blurb, double value, params double[] prices)
            {
                for (int i = 0; i < prices.Length; i++)
                {
                    int idx = 0; foreach (var x in l) if (x.Kind == k) idx++;
                    l.Add(new ItemDef { Id = idp + idx, Name = name + " " + Roman(idx + 1), Kind = k, Act = act, Index = idx, Price = prices[i], Value = value, Blurb = blurb });
                }
            }
            Line(ItemKind.Owl, 0, "owl", "Owl", "Awake anyway. Swoops where you dig.", 1, 150_000, 480_000, 1_300_000);
            Line(ItemKind.Owl, 1, "owl", "Owl", "A cousin. Bigger opinions, bigger claws.", 1, 60_000_000, 260_000_000, 520_000_000);
            Line(ItemKind.Lantern, 0, "lamp", "Paper Lantern", "When your bag fills, it floats down and takes the load.", 1, 850_000, 2_900_000, 5_400_000, 8_200_000);
            Line(ItemKind.Lantern, 1, "lamp", "Paper Lantern", "Folded from a sea chart nobody needs now.", 1, 120_000_000, 300_000_000);
            Line(ItemKind.Gramophone, 1, "gram", "Gramophone", "Played backwards, a lullaby pulls stars up out of the pile.", 1,
                32_000_000, 58_000_000, 95_000_000, 160_000_000, 280_000_000, 460_000_000, 780_000_000, 1_250_000_000, 2_100_000_000, 3_200_000_000);
            Line(ItemKind.Well, 2, "well", "Moonwell Row", "Opens a row of wells under the sea bed. Stars drain from below.", 1,
                5_000_000_000, 11_000_000_000, 22_000_000_000, 40_000_000_000, 66_000_000_000, 100_000_000_000, 150_000_000_000, 215_000_000_000);
            Line(ItemKind.Swarm, 2, "swarm", "Double the Swarm", "Word gets around, among fireflies.", 2, 38_000_000_000, 92_000_000_000, 190_000_000_000);
            l.Add(new ItemDef { Id = "pocket", Name = "Hole in the Pocket", Kind = ItemKind.Pocket, Act = 2, Index = 0, Price = 24_000_000_000, Value = 1, Blurb = "Your bag empties itself straight into the sky. Finally, a useful hole." });
            for (int i = 0; i < Keepsakes.Length; i++)
            {
                double p = 1_100 * Math.Pow(1.535, i), mag = Math.Pow(10, Math.Floor(Math.Log10(p)) - 1); p = Math.Round(p / mag) * mag;
                var parts = Keepsakes[i].Split('|');
                l.Add(new ItemDef { Id = "keep" + i, Name = parts[0], Blurb = parts[1], Kind = ItemKind.Keepsake, Act = 0, Index = i, Price = p, Value = KeepsakeBonus });
            }
            return l.ToArray();
        }
        public const double KeepsakeBonus = .03;
        /// <summary>Things people left behind. Something small and lovely to buy whenever the big things are far off.</summary>
        static string[] Keepsakes => new[]
        {
            "Brass Button|From a coat with somewhere to be.", "Jam Spoon|Still sticky.", "Bus Ticket|One way. Rainy.", "Thimble|Fits exactly one moth.", "Marble|It was never lost, it says.",
            "Bent Fork|Used once, on a tin.", "Blue Ribbon|Second prize, marrows.", "Dog's Collar|GOOD BOY, it says. No name.", "Tin Whistle|Knows half a song.", "Half a Postcard|\"-ish you were here.\"",
            "Left Glove|Waiting.", "Door Key|To a door that is now a wall.", "Teacup|No saucer. No regrets.", "Paper Crown|Worn seriously.", "Snow Globe|Of here.", "Harmonica|Full of sand.",
            "Lighthouse Matches|One left. There is always one left.", "Bicycle Bell|Ring it. Go on.", "Birthday Candle|Number unclear.", "Chess Knight|Escaped.", "Pressed Flower|From the good summer.", "Pocket Mirror|Only shows the sky.",
            "Fishing Float|Red, brave.", "Opera Glasses|For very small operas.", "Glass Eye|It winked. Probably.", "Music Stand|Stands for music.", "Egg Timer|Three minutes, forever.", "Cricket Ball|Six! Straight into the sea.",
            "Ship in a Bottle|Smug about the tide.", "Ship's Bell|The ship is fine. The ship is asleep.", "Barometer|Points at SORRY.", "Best Umbrella|Stars bounce off.", "Weathervane|Pointing at you.", "Accordion|Sighs when lifted.", "Gold Tooth|Finders keepers.",
            "Deckchair|Reserved since dawn.", "Sundial|On strike.", "Rocking Horse|Has seen things.", "Penny Arcade|Eats pennies.", "Stained Window|St. Nobody of the Shallows.", "Carousel Pig|Everyone wanted the horse.", "Town Clock|Ten past, always.",
            "Grand Piano|How did you carry this?", "Weather Balloon|Homesick.", "Pier (Small)|Goes nowhere, nicely.", "Hot Air|From a mayor.", "Lost Island|Under the sofa the whole time.", "The Horizon|Rolled up. Handle with care.",
        };
        static string Roman(int n) => new[] { "", "I", "II", "III", "IV", "V", "VI", "VII", "VIII", "IX", "X", "XI", "XII" }[n];

        // ------------------------------------------------------------------ the nine-and-three Named Stars
        public static readonly NamedStarDef[] Named =
        {
            new NamedStarDef{ Name="Old Tom", Act=0, At=.03, Stat=Stat.ToolSpeed, Add=.12, Perk="All tools dig 12% faster", Rgb=0xFFB37A },
            new NamedStarDef{ Name="Vesper", Act=0, At=.22, Stat=Stat.PriceAll, Add=.10, Perk="Every star earns 10% more", Rgb=0xFFE7A0 },
            new NamedStarDef{ Name="The Needle", Act=0, At=.45, Stat=Stat.Reach, Add=1, Perk="Reach 1 m further", Rgb=0xE8F4FF },
            new NamedStarDef{ Name="Little Sister", Act=0, At=.70, Stat=Stat.BagCap, Add=.25, Perk="Bags hold 25% more", Rgb=0xFFA8D0 },
            new NamedStarDef{ Name="The Kettle", Act=1, At=.08, Stat=Stat.OwlSpeed, Add=.25, Perk="Owls swoop 25% more often", Rgb=0xFFC861 },
            new NamedStarDef{ Name="Marrow", Act=1, At=.30, Stat=Stat.LampSpeed, Add=4, Perk="Lanterns fly 4 m/s faster", Rgb=0xB6FFD9 },
            new NamedStarDef{ Name="The Two Brothers", Act=1, At=.55, Stat=Stat.PriceAll, Add=.20, Perk="Every star earns 20% more", Rgb=0x9FC4FF },
            new NamedStarDef{ Name="Dorothea", Act=1, At=.80, Stat=Stat.HumCap, Add=.15, Perk="Humming reaches 15% higher", Rgb=0xE3B0FF },
            new NamedStarDef{ Name="The Ferryman", Act=2, At=.06, Stat=Stat.ToolSpeed, Add=.20, Perk="All tools dig 20% faster", Rgb=0xFFD3A0 },
            new NamedStarDef{ Name="Salt", Act=2, At=.28, Stat=Stat.SparkGain, Add=.15, Perk="15% more sparks from digging", Rgb=0xFFFFFF },
            new NamedStarDef{ Name="The Last Bus", Act=2, At=.52, Stat=Stat.FlyRate, Add=10, Perk="Fireflies carry 10 more a second", Rgb=0xBFFF8A },
            new NamedStarDef{ Name="Wick", Act=2, At=.985, Stat=Stat.PriceAll, Add=.5, Perk="Every star earns 50% more", Rgb=0xFFF6C8 },
        };
    }
}
