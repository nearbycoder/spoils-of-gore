using System;
using System.Globalization;

namespace Spoils.Core
{
    public static partial class Defs
    {
        // name | stat | add | cost | x | y | parent      (x,y in 0..100, y down; parent -1 is where you start)
        public static readonly OrganDef[] Organs =
        {
            C("hand", "The Hands", "Bare Hands", 0, 0xFF6A4D, @"
Warm Fingers|HandsSpeed|.2|1|50|92|-1
Cupped Palm|HandsGrab|2|1|50|70|0
Borrowed Thumb|HandsGrab|2|1|28|62|1
Somebody's Callus|HandsSpeed|.25|2|15|48|2
Quick Fingers|HandsSpeed|.25|2|36|46|1
Grabby|HandsGrab|3|2|32|24|4
Lucky Seven|HandsGolden|3|3|48|42|1
Lucky Eight|HandsGolden|4|4|48|14|6
Knuckle Down|ToolSpeed|.05|3|60|45|1
Elbow Grease|ToolSpeed|.06|4|64|20|8
Pinky|StitchGain|.05|3|71|54|1
Pinky Promise|StitchGain|.08|5|82|36|10"),
            C("elbow", "The Elbows", "Spare Helmet", 0, 0xF0A431, @"
Good Hinge|HelmetSpeed|.15|1|12|14|-1
Deeper Dent|HelmetGrab|4|1|26|24|0
Second Helmet|HelmetTwin|.35|3|40|34|1
Tennis Elbow|HelmetSpeed|.2|2|52|46|2
Heaped|HelmetGrab|6|2|56|66|3
Matched Pair|HelmetTwin|.3|3|70|82|4
Never Level|HelmetGrab|8|3|88|74|5
Tip Jar|StitchGain|.06|3|92|54|6
Funny Bone|HelmetSpeed|.3|3|76|42|7
Red Shift|Price0|.25|2|62|28|3
Both Barrels|HelmetTwin|.35|4|80|22|8"),
            C("stomach", "The Stomach", "Body Bag", 0, 0x8FB8D8, @"
Shake It Out|SackSpeed|.15|1|10|70|-1
Extra Course|SackStuff|.4|2|24|60|0
King Size|SackGrab|16|2|38|64|1
Second Helping|SackGrab|22|2|52|58|2
Lie Down|SackStuff|.6|3|66|62|3
Good Zip|SackSpeed|.25|3|82|56|4
Tight Seams|BagCap|.08|2|92|70|5
Strong Acid|SackGrab|30|3|30|38|1
Cast Iron|SackStuff|.7|4|22|22|7
Belch|SackSpeed|.3|3|60|36|3
Chewed Properly|StitchGain|.07|4|72|20|9"),
            C("lungs", "The Lungs", "Ventilator", 0, 0x59C9A5, @"
Oil the Fan|VentRate|35|1|50|90|-1
Wider Mouth|VentWidth|.3|2|50|68|0
New Gaskets|VentRate|50|2|34|54|1
Deep Breath|VentSpin|.35|3|66|54|1
Bent Blades|VentRate|60|2|18|42|2
Hold It In|VentSpin|.4|3|82|42|3
Big Bell|VentWidth|.4|3|12|22|4
Third Lung|VentRate|80|3|30|14|6
Fourth Lung|VentRate|95|4|50|24|7
Long Windpipe|Reach|.5|4|70|14|8
Second Wind|ToolSpeed|.06|4|88|22|9"),
            C("heart", "The Heart", "Twin Turbine", 0, 0xD83A56, @"
Static|TurbineRate|90|2|16|58|-1
Rumble|TurbineWidth|.35|2|28|38|0
Buffing Cloth|TurbinePolish|.25|2|46|28|1
Murmur|TurbineRate|120|2|64|34|2
Wider Valve|TurbineWidth|.45|3|80|46|3
Boot Polish|TurbinePolish|.35|3|86|62|4
Deep Shine|TurbineShine|.3|4|66|60|5
Palpitations|TurbineRate|160|3|48|62|6
Mirror Finish|TurbinePolish|.4|4|30|62|7
Bypass|TurbineRate|190|3|42|80|7
Cardiac Event|TurbineRate|220|4|56|92|9
Officer's Lustre|TurbineShine|.4|5|72|80|6"),
            C("shoulder", "The Shoulders", "Camo Net", 0, 0x9DB548, @"
Lead Weights|NetHaul|700|2|50|10|-1
Wider Cast|NetWidth|.5|2|50|28|0
Popped Socket|NetSpeed|.12|2|30|34|1
Follow Through|NetSpeed|.16|3|14|46|2
Tight Mesh|NetHaul|900|2|70|34|1
Dragnet|NetDrag|.15|3|86|46|4
Better Knots|NetHaul|1100|3|32|58|2
Broad Back|NetWidth|.6|3|50|66|6
Dead Lift|NetDrag|.2|3|68|58|4
Full Swing|NetSpeed|.2|3|26|82|6
Stitched Twice|NetHaul|1500|4|50|90|7
The Big Heave|NetDrag|.25|4|74|82|8"),
            C("eyes", "The Eyes", "Crows", 0, 0xE8DDBF, @"
Wide Awake|CrowSpeed|.2|2|50|12|-1
Left Eye|CrowCrit|.05|2|34|26|0
Right Eye|CrowCrit|.05|2|66|26|0
Sharp Beaks|CrowPower|.05|2|50|40|1
Lazy Eye|CrowSpeed|.25|3|22|48|1
Private Eye|CrowSpeed|.25|3|78|48|2
Eye for Eye|CrowPower|.06|3|14|70|4
Evil Eye|CrowPower|.06|3|86|70|5
Triple Take|CrowCrit|.08|3|42|62|3
Night Shift|CrowSpeed|.3|3|58|62|3
A Proper Murder|CrowPower|.08|4|50|84|8"),
            C("skin", "The Skin", "Bags & boots", 0, 0xD99A7C, @"
Turned Hem|BagCap|.12|1|50|10|-1
Thick Neck|BagCap|.12|1|34|18|0
Loose Knees|Walk|.08|1|66|18|0
Inside Pocket|BagCap|.15|2|26|36|1
Another Inside Pocket|BagCap|.15|2|74|36|2
Bad Temper|FrenzyCap|.2|3|44|40|0
Worse Temper|FrenzyCap|.15|4|44|60|5
Red Mist|FrenzyGain|.015|3|58|50|5
Matching Feet|Walk|.12|2|18|58|3
Long Arms|Reach|.5|3|84|58|4
Double Stitched|BagCap|.2|3|30|78|8
New Lining|BagCap|.2|3|70|78|9
Roomy|BagCap|.25|4|50|90|10
Longer Arms|Reach|.5|4|90|78|9"),
            C("tongue", "The Tongue", "Gun & prices", 0, 0xE0607E, @"
Greased Breech|LaunchSpeed|.3|1|50|94|-1
Pip-Squeak Patter|Price0|.2|1|50|74|0
Tracer Patter|Price1|.2|2|50|56|1
Stinker Patter|Price2|.2|2|34|42|2
Woolly Patter|Price3|.2|3|66|42|2
Whizz-Bang Patter|Price4|.2|3|24|24|3
Pip-Squeak Lies|Price0|.3|2|76|24|4
Bigger Charge|LaunchSpeed|.4|2|18|8|5
Tracer Lies|Price1|.3|2|82|8|6
Stinker Lies|Price2|.25|3|36|12|7
Woolly Lies|Price3|.25|4|64|12|8
Whizz-Bang Lies|Price4|.25|5|50|20|9
Hair Trigger|LaunchSpeed|.5|3|50|36|11"),
            C("bladder", "The Bladder", "Balloons", 0, 0xF2C84B, @"
Hold It|BalloonRest|-2|2|50|8|-1
Tight Seal|BalloonCarry|.15|2|50|26|0
Warm Gas|BalloonSpeed|1.5|2|34|34|1
Hot Gas|BalloonSpeed|2|3|28|52|2
Bigger Basket|BalloonCarry|.15|2|66|34|1
Biggest Basket|BalloonCarry|.2|3|72|52|4
Short Break|BalloonRest|-2.5|3|36|70|3
Two Trips|BalloonLoads|1|4|64|70|5
No Break|BalloonRest|-2.5|4|50|78|6
Tail Wind|BalloonSpeed|2.5|3|50|52|1
Three Trips|BalloonLoads|1|5|50|94|8"),

            // ------------------------------------------------------------ the dry dock
            C("bowels", "The Bowels", "Net Mortar", 1, 0xB5764C, @"
Dry Powder|MortarHaul|880|7|8|50|-1
Wide Bore|MortarWidth|.8|7|22|36|0
Quick Fuse|MortarSpeed|.12|8|40|28|1
Heavy Lunch|MortarHaul|1170|8|58|30|2
Double Charge|MortarHaul|1365|9|74|40|3
Clenched|MortarWidth|1|9|84|54|4
Loosened|MortarSpeed|.18|9|94|38|5
Loosened Further|MortarSpeed|.2|10|95|66|5
Long Range|MortarHaul|1755|10|66|66|5
Full House|MortarHaul|2050|11|44|70|8
Broadside|MortarWidth|1.2|10|24|64|9"),
            C("throat", "The Throat", "Pipeline", 1, 0x5FC7DE, @"
First Swallow|PipeRate|325|8|28|10|-1
Rubber Neck|PipeReach|5|7|40|18|0
Second Swallow|PipeRate|395|9|36|34|1
Open Wide|PipeWidth|.6|8|44|48|2
Gulp|PipeRate|505|10|60|50|3
Long Neck|PipeReach|7|8|78|44|4
Gag Reflex|PipeLoose|.15|7|92|34|5
Guzzle|PipeRate|610|11|64|66|4
Bottoms Up|PipeRate|755|12|58|80|7
Unhinged|PipeWidth|.9|10|70|92|8
No Gag Reflex|PipeLoose|.2|8|46|92|8
All the Way Down|PipeRate|935|13|50|64|3"),
            C("jaws", "The Jaws", "Dredgers", 1, 0xE9E1C8, @"
Wind It Up|DredgeRate|14|6|16|80|-1
Bigger Bite|DredgeWidth|.7|6|30|62|0
Wisdom Teeth|DredgeRate|19|7|22|40|1
Molars|DredgeRate|23|8|40|24|2
Overbite|DredgeWidth|.9|7|62|20|3
Gnash|DredgeRate|28|8|80|32|4
Gnash Harder|DredgeRate|35|9|84|54|5
Grit|FrenzyCap|.12|9|66|60|6
Chew the Scenery|DredgeRate|45|10|52|44|7
Foam at It|FrenzyGain|.02|7|70|80|7"),
            C("nose", "The Nose", "Stiffs", 1, 0x86C06C, @"
Deep Pockets|StiffStitches|1|7|70|10|-1
First Whiff|StiffSense|14|5|62|24|0
Neat Handwriting|StiffStitches|1|12|56|40|1
Second Whiff|StiffSense|18|6|76|48|2
Postscript|StiffStitches|1|16|74|68|3
Both Sides of the Page|StitchGain|.08|10|54|82|4
Folded Small|StitchGain|.1|12|34|76|5
Sealed with Something|StitchGain|.12|14|34|56|6
Yours Truly|StiffStitches|1|20|42|46|7"),
            C("liver", "The Liver", "Dry Dock prices", 1, 0xA94A5B, @"
Biscuit Taste|Price5|.25|5|50|8|-1
Flying Fish Taste|Price6|.25|7|50|24|0
Pink Taste|Price7|.25|9|34|32|1
Dummy Taste|Price8|.25|11|66|32|1
Victory Taste|Price9|.25|13|50|46|1
Pickled|BagCap|.35|7|50|66|4
Sea Legs|Walk|.15|6|50|88|5
Biscuit Binge|Price5|.35|6|30|80|6
Flying Fish Binge|Price6|.35|8|14|62|7
Pink Binge|Price7|.3|10|8|46|8
Dummy Binge|Price8|.3|12|70|80|6
Victory Binge|Price9|.3|15|86|62|10
Dutch Courage|ToolSpeed|.12|11|92|46|11"),

            // ------------------------------------------------------------ no man's land
            C("brain", "The Brain", "Flare Pistol", 2, 0xF29BB0, @"
Finger Off the Trigger|GnatSpeed|4|10|22|12|-1
Bigger Boom|GnatRadius|.7|12|34|20|0
Left Half|GnatRate|6|14|38|38|1
Right Half|GnatRate|7|16|34|56|2
Steady|GnatRadius|.9|15|28|76|3
Long Fuse|GnatSpeed|6|12|24|92|4
Bright Idea|GnatRate|8|18|54|46|2
Terrible Idea|GnatRadius|1.1|18|70|54|6
Worse Idea|GnatRate|9|20|84|46|7
Headcount|StitchGain|.1|18|88|68|7"),
            C("nerves", "The Nerves", "Gnats", 2, 0x7FE3D0, @"
Sugar Water|GnatRate|4|10|50|50|-1
Tighter Springs|GnatRate|5|12|66|38|0
Tightest Springs|GnatRate|6|14|82|28|1
Twitch|FrenzyCap|.12|14|34|38|0
Tiny Buckets|GnatRate|6|16|18|28|3
Tinier Buckets|GnatRate|7|18|30|64|0
Knee Jerk|GnatSpeed|5|12|16|80|5
Spasm|GnatRate|8|20|68|64|0
Second Spring|GnatRate|9|22|84|78|7
Whole Hive|GnatRadius|1.2|20|50|84|0"),
            C("guts", "The Guts", "Shafts", 2, 0xC95C46, @"
Loose Bricks|ShaftRate|75|10|24|86|-1
Good Rope|ShaftRate|90|12|24|60|0
Wide Mouth|ShaftWidth|.8|12|24|36|1
Pit Props|ShaftRate|110|14|50|22|2
Iron Crank|ShaftRate|125|16|76|36|3
Lower Intestine|ShaftRate|160|18|76|60|4
Lower Still|ShaftRate|185|20|76|86|5
Whirlpool|ShaftWidth|1.1|16|50|86|6
No Bottom|ShaftRate|225|22|50|60|7
Echo|StitchGain|.1|16|50|40|8"),
            C("works", "The Works", "Everything", 2, 0xFFB02E, @"
Flying Pig Nose|Price10|.3|10|8|80|-1
Ox-Heart Nose|Price11|.3|14|10|40|0
Coal Nose|Price12|.3|18|28|60|1
Last Word Nose|Price13|.3|22|38|26|2
Flying Pig Fever|Price10|.4|12|50|58|3
Ox-Heart Fever|Price11|.4|16|62|26|4
Coal Fever|Price12|.35|20|72|60|5
Last Word Fever|Price13|.35|26|90|40|6
Tireless|ToolSpeed|.15|20|92|80|7
Count the Fingers|StitchGain|.15|20|66|84|8
Every Last One|PriceAll|.25|30|36|84|9"),
        };

        static OrganDef C(string id, string name, string subject, int act, uint rgb, string rows)
        {
            var lines = rows.Split(new[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries); var nodes = new NodeDef[lines.Length];
            for (int i = 0; i < lines.Length; i++)
            {
                var p = lines[i].Trim().Split('|'); double D(int j) => double.Parse(p[j], CultureInfo.InvariantCulture);
                nodes[i] = new NodeDef { Name = p[0], Stat = (Stat)Enum.Parse(typeof(Stat), p[1]), Add = D(2), Cost = (int)D(3), X = (float)D(4), Y = (float)D(5), Parent = (int)D(6) };
            }
            return new OrganDef { Id = id, Name = name, Subject = subject, Act = act, Rgb = rgb, Nodes = nodes };
        }
    }
}
