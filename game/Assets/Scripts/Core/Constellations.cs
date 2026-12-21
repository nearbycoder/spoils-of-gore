using System;
using System.Globalization;

namespace NightFell.Core
{
    public static partial class Defs
    {
        // name | stat | add | cost | x | y | parent      (x,y in 0..100, y down; parent -1 is where you start)
        public static readonly ConstellationDef[] Constellations =
        {
            C("hand", "The Open Hand", "Bare Hands", 0, 0xFF8A6B, @"
Warm Fingers|HandsSpeed|.2|1|50|92|-1
Cupped Palm|HandsGrab|2|1|50|70|0
Thumb and All|HandsGrab|2|1|28|62|1
Callus|HandsSpeed|.25|2|15|48|2
Quick Count|HandsSpeed|.25|2|36|46|1
Grabby|HandsGrab|3|2|32|24|4
Lucky Seven|HandsGolden|3|3|48|42|1
Lucky Eight|HandsGolden|4|4|48|14|6
Knuckle Down|ToolSpeed|.05|3|60|45|1
Elbow Grease|ToolSpeed|.06|4|64|20|8
Little Finger|SparkGain|.05|3|71|54|1
Pinky Promise|SparkGain|.08|5|82|36|10"),
            C("ladle", "The Ladle", "Sweetshop Scoop", 0, 0xFFC24D, @"
Good Handle|ScoopSpeed|.15|1|12|14|-1
Deeper Bowl|ScoopGrab|4|1|26|24|0
Second Scoop|ScoopTwin|.35|3|40|34|1
Wrist Work|ScoopSpeed|.2|2|52|46|2
Heaped|ScoopGrab|6|2|56|66|3
Matched Pair|ScoopTwin|.3|3|70|82|4
Never Level|ScoopGrab|8|3|88|74|5
Pick and Mix|SparkGain|.06|3|92|54|6
Sherbet Rush|ScoopSpeed|.3|3|76|42|7
Penny Sweet|Price0|.25|2|62|28|3
Both Hands Full|ScoopTwin|.35|4|80|22|8"),
            C("sleeper", "The Sleeper", "Pillowcase", 0, 0x7DB7FF, @"
Shake It Out|CaseSpeed|.15|1|10|70|-1
Extra Stuffing|CaseStuff|.4|2|24|60|0
King Size|CaseGrab|16|2|38|64|1
Thread Count|CaseGrab|22|2|52|58|2
Lie In|CaseStuff|.6|3|66|62|3
Hospital Corners|CaseSpeed|.25|3|82|56|4
Good Seams|BagCap|.08|2|92|70|5
Forty Winks|CaseGrab|30|3|30|38|1
Cool Side|CaseStuff|.7|4|22|22|7
Snore|CaseSpeed|.3|3|60|36|3
Dreamt It|SparkGain|.07|4|72|20|9"),
            C("whistler", "The Whistler", "Whirligig", 0, 0x5FE3C0, @"
Oil the Fan|VacRate|35|1|50|90|-1
Wider Mouth|VacWidth|.3|2|50|68|0
New Bearings|VacRate|50|2|34|54|1
Spin Up|VacSpin|.35|3|66|54|1
Bent Blades|VacRate|60|2|18|42|2
Hold the Note|VacSpin|.4|3|82|42|3
Big Bell|VacWidth|.4|3|12|22|4
Third Gear|VacRate|80|3|30|14|6
Fourth Gear|VacRate|95|4|50|24|7
Long Pipe|Reach|.5|4|70|14|8
Whole Tune|ToolSpeed|.06|4|88|22|9"),
            C("thunder", "The Thunderhead", "Thunderbox", 0, 0xB58CFF, @"
Static|CycRate|90|2|16|58|-1
Rumble|CycWidth|.35|2|28|38|0
Buffing Cloth|CycPolish|.25|2|46|28|1
Low Cloud|CycRate|120|2|64|34|2
Anvil Top|CycWidth|.45|3|80|46|3
Beeswax|CycPolish|.35|3|86|62|4
Deep Shine|CycShine|.3|4|66|60|5
Heavy Weather|CycRate|160|3|48|62|6
Mirror Finish|CycPolish|.4|4|30|62|7
Fork|CycRate|190|3|42|80|7
Lightning|CycRate|220|4|56|92|9
High Lustre|CycShine|.4|5|72|80|6"),
            C("fisher", "The Fisherman", "Cast Net", 0, 0xC6F04C, @"
Lead Weights|NetHaul|700|2|50|10|-1
Wider Cast|NetWidth|.5|2|50|28|0
Shoulder|NetSpeed|.12|2|30|34|1
Follow Through|NetSpeed|.16|3|14|46|2
Tight Mesh|NetHaul|900|2|70|34|1
Dragnet|NetDrag|.15|3|86|46|4
Old Knots|NetHaul|1100|3|32|58|2
Slack Tide|NetWidth|.6|3|50|66|6
Bottom Trawl|NetDrag|.2|3|68|58|4
Full Swing|NetSpeed|.2|3|26|82|6
Mended Twice|NetHaul|1500|4|50|90|7
The Big One|NetDrag|.25|4|74|82|8"),
            C("owl", "The Owl", "Owls", 0, 0xFF6FA5, @"
Wide Awake|OwlSpeed|.2|2|50|12|-1
Left Eye|OwlCrit|.05|2|34|26|0
Right Eye|OwlCrit|.05|2|66|26|0
Sharp Talons|OwlPower|.05|2|50|40|1
Left Wing|OwlSpeed|.25|3|22|48|1
Right Wing|OwlSpeed|.25|3|78|48|2
Silent Feather|OwlPower|.06|3|14|70|4
Loud Feather|OwlPower|.06|3|86|70|5
Triple Swoop|OwlCrit|.08|3|42|62|3
Night Shift|OwlSpeed|.3|3|58|62|3
Parliament|OwlPower|.08|4|50|84|8"),
            C("pocket", "The Coat", "Bags", 0, 0x4D7DFF, @"
Turned Hem|BagCap|.12|1|50|10|-1
Collar|BagCap|.12|1|34|18|0
Lapel|Walk|.08|1|66|18|0
Inside Pocket|BagCap|.15|2|26|36|1
Outside Pocket|BagCap|.15|2|74|36|2
Humming a Bit|HumCap|.2|3|44|40|0
Humming a Lot|HumCap|.15|4|44|60|5
In Tune|HumGain|.015|3|58|50|5
Good Boots|Walk|.12|2|18|58|3
Long Sleeves|Reach|.5|3|84|58|4
Double Stitched|BagCap|.2|3|30|78|8
Lining|BagCap|.2|3|70|78|9
Long Coat|BagCap|.25|4|50|90|10
Rolled Cuffs|Reach|.5|4|90|78|9"),
            C("sling", "The Slingshot", "Slingshot & prices", 0, 0x3FCF7F, @"
Fresh Elastic|LaunchSpeed|.3|1|50|94|-1
Ember Glow|Price0|.2|1|50|74|0
Marigold Glow|Price1|.2|2|50|56|1
Butter Glow|Price2|.2|2|34|42|2
Pearl Glow|Price3|.2|3|66|42|2
Bluebell Glow|Price4|.2|3|24|24|3
Second Ember|Price0|.3|2|76|24|4
Tight Pull|LaunchSpeed|.4|2|18|8|5
Second Marigold|Price1|.3|2|82|8|6
Second Butter|Price2|.25|3|36|12|7
Second Pearl|Price3|.25|4|64|12|8
Second Bluebell|Price4|.25|5|50|20|9
Snap|LaunchSpeed|.5|3|50|36|11"),
            C("lamp", "The Lamplighter", "Paper Lanterns", 0, 0xAFC8FF, @"
Dry Matches|LampRest|-2|2|50|8|-1
Strong Paper|LampCarry|.15|2|50|26|0
Warm Air|LampSpeed|1.5|2|34|34|1
Hot Air|LampSpeed|2|3|28|52|2
Bigger Basket|LampCarry|.15|2|66|34|1
Biggest Basket|LampCarry|.2|3|72|52|4
Short Rest|LampRest|-2.5|3|36|70|3
Two Trips|LampLoads|1|4|64|70|5
No Rest|LampRest|-2.5|4|50|78|6
Tail Wind|LampSpeed|2.5|3|50|52|1
Three Trips|LampLoads|1|5|50|94|8"),

            // ------------------------------------------------------------ the harbour
            C("whale", "The Whaler", "Trawl Cannon", 1, 0xFF9E6B, @"
Dry Powder|CannonHaul|880|7|8|50|-1
Wide Bore|CannonWidth|.8|7|22|36|0
Quick Fuse|CannonSpeed|.12|8|40|28|1
Heavy Trawl|CannonHaul|1170|8|58|30|2
Double Charge|CannonHaul|1365|9|74|40|3
Tarred Rope|CannonWidth|1|9|84|54|4
Quick Hands|CannonSpeed|.18|9|94|38|5
Quicker Hands|CannonSpeed|.2|10|95|66|5
Long Haul|CannonHaul|1755|10|66|66|5
Thar She Goes|CannonHaul|2050|11|44|70|8
Broadside|CannonWidth|1.2|10|24|64|9"),
            C("heron", "The Heron", "The Long Straw", 1, 0x7EE0F5, @"
First Sip|StrawRate|325|8|28|10|-1
Bendy Bit|StrawReach|5|7|40|18|0
Second Sip|StrawRate|395|9|36|34|1
Wide Straw|StrawWidth|.6|8|44|48|2
Gulp|StrawRate|505|10|60|50|3
Long Bend|StrawReach|7|8|78|44|4
Loose End|StrawLoose|.15|7|92|34|5
Slurp|StrawRate|610|11|64|66|4
Bottom of the Glass|StrawRate|755|12|58|80|7
Extra Wide|StrawWidth|.9|10|70|92|8
Loose Lips|StrawLoose|.2|8|46|92|8
All the Way Down|StrawRate|935|13|50|64|3"),
            C("music", "The Music Box", "Gramophones", 1, 0xE7C15A, @"
Wind It Up|GramRate|14|6|16|80|-1
Bigger Horn|GramWidth|.7|6|30|62|0
Second Verse|GramRate|19|7|22|40|1
Chorus|GramRate|23|8|40|24|2
Brass Section|GramWidth|.9|7|62|20|3
Louder|GramRate|28|8|80|32|4
Loudest|GramRate|35|9|84|54|5
Harmony|HumCap|.12|9|66|60|6
Encore|GramRate|45|10|52|44|7
From the Top|HumGain|.02|7|70|80|7"),
            C("bottle", "The Message Bottle", "Wishes", 1, 0x7CF5A8, @"
Loose Cork|JarSparks|1|7|70|10|-1
Glint|JarSense|14|5|62|24|0
Neat Writing|JarSparks|1|12|56|40|1
Second Glint|JarSense|18|6|76|48|2
Postscript|JarSparks|1|16|74|68|3
Both Sides of the Page|SparkGain|.08|10|54|82|4
Folded Small|SparkGain|.1|12|34|76|5
Sealed with Wax|SparkGain|.12|14|34|56|6
Yours Truly|JarSparks|1|20|42|46|7"),
            C("anchor", "The Anchor", "The harbour itself", 1, 0xFF7FA8, @"
Mint Glow|Price5|.25|5|50|8|-1
Lagoon Glow|Price6|.25|7|50|24|0
Iris Glow|Price7|.25|9|34|32|1
Rosewater Glow|Price8|.25|11|66|32|1
Aurora Glow|Price9|.25|13|50|46|1
Ballast|BagCap|.35|7|50|66|4
Sea Legs|Walk|.15|6|50|88|5
Second Mint|Price5|.35|6|30|80|6
Second Lagoon|Price6|.35|8|14|62|7
Second Iris|Price7|.3|10|8|46|8
Second Rosewater|Price8|.3|12|70|80|6
Second Aurora|Price9|.3|15|86|62|10
Strong Arms|ToolSpeed|.12|11|92|46|11"),

            // ------------------------------------------------------------ the quiet sea
            C("shepherd", "The Shepherd", "Firefly Lantern", 2, 0xFF7D6B, @"
Trim the Wick|FlySpeed|4|10|22|12|-1
Clean Glass|FlyRadius|.7|12|34|20|0
Come By|FlyRate|6|14|38|38|1
Away to Me|FlyRate|7|16|34|56|2
Steady|FlyRadius|.9|15|28|76|3
Walk On|FlySpeed|6|12|24|92|4
That'll Do|FlyRate|8|18|54|46|2
Lie Down|FlyRadius|1.1|18|70|54|6
Look Back|FlyRate|9|20|84|46|7
Counting Sheep|SparkGain|.1|18|88|68|7"),
            C("firefly", "The Fireflies", "The swarm", 2, 0x9BFFE8, @"
Sugar Water|FlyRate|4|10|50|50|-1
Bright Tail|FlyRate|5|12|66|38|0
Brighter Tail|FlyRate|6|14|82|28|1
Hum Along|HumCap|.12|14|34|38|0
Tiny Buckets|FlyRate|6|16|18|28|3
Tinier Buckets|FlyRate|7|18|30|64|0
Warm Night|FlySpeed|5|12|16|80|5
Bright Idea|FlyRate|8|20|68|64|0
Second Wind|FlyRate|9|22|84|78|7
Whole Meadow|FlyRadius|1.2|20|50|84|0"),
            C("well", "The Well", "Moonwells", 2, 0xC6FF5E, @"
Loose Bricks|WellRate|75|10|24|86|-1
Good Rope|WellRate|90|12|24|60|0
Wide Mouth|WellWidth|.8|12|24|36|1
Oak Beam|WellRate|110|14|50|22|2
Iron Crank|WellRate|125|16|76|36|3
Deep Water|WellRate|160|18|76|60|4
Undertow|WellRate|185|20|76|86|5
Whirlpool|WellWidth|1.1|16|50|86|6
No Bottom|WellRate|225|22|50|60|7
Echo|SparkGain|.1|16|50|40|8"),
            C("crown", "The Crown", "Everything", 2, 0xFFB347, @"
Copper Glow|Price10|.3|10|8|80|-1
Frost Glow|Price11|.3|14|10|40|0
Hush Glow|Price12|.3|18|28|60|1
Firstlight Glow|Price13|.3|22|38|26|2
Second Copper|Price10|.4|12|50|58|3
Second Frost|Price11|.4|16|62|26|4
Second Hush|Price12|.35|20|72|60|5
Second Firstlight|Price13|.35|26|90|40|6
Tireless|ToolSpeed|.15|20|92|80|7
Count Them All|SparkGain|.15|20|66|84|8
Every Last One|PriceAll|.25|30|36|84|9"),
        };

        static ConstellationDef C(string id, string name, string subject, int act, uint rgb, string rows)
        {
            var lines = rows.Split(new[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries); var nodes = new NodeDef[lines.Length];
            for (int i = 0; i < lines.Length; i++)
            {
                var p = lines[i].Trim().Split('|'); double D(int j) => double.Parse(p[j], CultureInfo.InvariantCulture);
                nodes[i] = new NodeDef { Name = p[0], Stat = (Stat)Enum.Parse(typeof(Stat), p[1]), Add = D(2), Cost = (int)D(3), X = (float)D(4), Y = (float)D(5), Parent = (int)D(6) };
            }
            return new ConstellationDef { Id = id, Name = name, Subject = subject, Act = act, Rgb = rgb, Nodes = nodes };
        }
    }
}
