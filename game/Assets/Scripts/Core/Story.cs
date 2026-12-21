using System;
using System.Collections.Generic;

namespace Spoils.Core
{
    public enum Who { Colonel, Dray, Juno, General }

    public sealed class Beat
    {
        public string Id; public int Act; public Func<GameState, bool> When; public (Who who, string text)[] Lines;
    }

    public sealed class Quest { public int Act; public string Text; public Func<GameState, bool> Done; public Func<GameState, double> Progress; }
    public sealed class Medal { public string Id, Name, Text; public Func<GameState, bool> Got; }

    public static class Story
    {
        static double P(GameState g) => g.Pile.Taken / (double)g.Pile.Total;
        static Func<GameState, bool> At(double p) => g => P(g) >= p;
        static Func<GameState, bool> Has(string id) => g => g.Owned.Contains(id);
        static Func<GameState, bool> Part(int i) => g => g.Found.Contains(i);
        static Func<GameState, bool> Kind(int k) => g => g.LayerSeen(k);
        static Beat B(string id, int act, Func<GameState, bool> when, string lines)
        {
            var l = new List<(Who, string)>();
            foreach (var raw in lines.Split('\n'))
            {
                var t = raw.Trim(); if (t.Length == 0) continue; int c = t.IndexOf(':'); var w = t.Substring(0, c);
                l.Add((w == "C" ? Who.Colonel : w == "D" ? Who.Dray : w == "J" ? Who.Juno : Who.General, t.Substring(c + 1).Trim()));
            }
            return new Beat { Id = id, Act = act, When = when, Lines = l.ToArray() };
        }

        public static readonly Beat[] Beats =
        {
            // ============================================================ THE MINT
            B("open", 0, g => true, @"
                C: Private! PRIVATE! Down here. No, on the crate. The head. I'm the head.
                C: Colonel Pike, Ninth Foot. Eight stone lighter than yesterday. Don't gawp.
                C: What's your name, lad? Says here on your tag... ""PARTS"".
                C: Private Parts. God help us. Well, Private Parts, pick up a shell. Gently."),
            B("firstgrab", 0, g => g.Pile.Taken > 0, @"
                C: A hundred and eleven million of those came down on Tuesday, at lunchtime. Hardly any went off.
                C: It was the weight that ended the war. We ran out of people."),
            B("bagfull", 0, g => g.BagCount >= g.Capacity - 1, @"
                C: Pockets full? Load the field gun. Point it across the river.
                C: Every bell, bedstead and frying pan in that city got melted down to make these. The Widows' Fund wants its brass back. I'm told they are cross."),
            B("launch1", 0, g => g.Launches > 0 && g.QueueCount <= 0, @"
                C: Good shot! See that, over the river? That was a shell a minute ago. Now it's a street lamp.
                C: They pay by the round. Hazard pay. You've earned it, you're standing in Corporal Finch."),
            B("lift", 0, g => g.Launches > 0 && g.BagCount >= g.Capacity - 1, @"
                C: Full again? Don't walk it. Tread on a landmine, there's plenty.
                C: Throws you straight back to the gun. You land in one piece, more or less. You came in several."),
            B("shop", 0, g => g.Cash >= 200, @"
                J: Dray. There's a stiff walking about with money.
                D: Is it our money?
                J: Not yet.
                D: Then good evening, sir. Dray's Surplus. One previous owner, no returns, mind the arm, it's mine, I'm looking for it."),
            B("chart", 0, g => g.Stitches > 0, @"
                J: You're leaking. Come here, I've got thread.
                J: Bring me stitches and I'll sew better bits on you. There's no shortage of bits."),
            B("sock", 0, Has("bag1"), @"
                D: One sock, odd. The foot's extra."),
            B("helmet", 0, Has("helmet"), @"
                D: Lovely helmet, that. You'll want to rinse it.
                J: He didn't rinse it."),
            B("tom", 0, Part(0), @"
                C: That's my hand! Still got the cigar in it. Bring it here. Careful. CAREFUL. That's my smoking hand.
                C: There'll be more of me about. I was standing next to a shell at the time. Several, briefly."),
            B("sack", 0, Has("sack"), @"
                D: Body bag. Holds one adult, or fifty-two shells and a very gentle shove."),
            B("l1", 0, Kind(1), @"
                C: Tracers, with the red noses. So you can see where you've missed.
                C: Give the nose a lick. If it's salty, it isn't a tracer."),
            B("ask1", 0, At(0.02), @"
                J: Colonel, how did it end? One minute there's two armies. Next minute, soup.
                C: Enemy shelling. Terrible thing. Let's not dwell."),
            B("vent", 0, Has("vent"), @"
                J: It was the bunker ventilator. I've reversed it. If it goes quiet, that's a finger. If it goes bang, that's a bigger finger."),
            B("crow", 0, Has("crow0"), @"
                C: Crow! Get that crow away from me. It's looking at my eye.
                D: It's very well trained, Colonel.
                C: It's LICKING its BEAK."),
            B("l2", 0, Kind(2), @"
                C: Stinkers. Gas shells. It's mostly onion. My wife can't abide onion. Couldn't. Can't. She's across the river. I expect she's heard."),
            B("vesper", 0, Part(1), @"
                C: MY MOUSTACHE. Oh, you beauty. Twenty-two years of wax.
                J: It moved.
                C: It's pleased to see me."),
            B("ask2", 0, At(0.25), @"
                J: Only, I looked at the shell holes. They all come from our side.
                C: Do they? The enemy were very cunning."),
            B("turbine", 0, Has("turbine"), @"
                J: Two bomber engines on a rucksack. Don't look into the intake. Private Lowe looked into the intake.
                D: We're still finding Private Lowe."),
            B("balloon", 0, Has("balloon0"), @"
                J: Balloons come down when your bag's full and take it over the river. I've tied Dray's catalogue to one, too. You can shop from anywhere.
                D: It's what they died for."),
            B("l3", 0, Kind(3), @"
                C: Woolly Bears! Burst with a puff of brown smoke. I got a christening mug made out of one. The baby was very brave about it."),
            B("needle", 0, Part(2), @"
                C: Left arm! Look at that salute. Eleven weeks in a hole and still saluting. That's discipline.
                J: That's rigor mortis.
                C: It's BOTH."),
            B("tide", 0, At(0.5), @"
                J: Private, hold still. This left leg I've got you on. It's got a tattoo. ""Ma"".
                J: And the right one says ""Votes for Badgers"". I don't think you're all the same bloke.
                C: He's a regiment, that lad. I've always said so."),
            B("net", 0, Has("net"), @"
                D: Camouflage net. We've had it in stock for years, it turns out."),
            B("l4", 0, Kind(4), @"
                C: Whizz-Bangs, right at the bottom. That's the good stuff. You hear the whizz, and then you don't hear the bang.
                C: The Marshal ordered those. He's fine, by the way, the Marshal. He was watching from Switzerland."),
            B("sister", 0, Part(3), @"
                C: Ah. My stomach. I wondered why I wasn't hungry.
                J: There's a whole goose in here.
                C: It was an officers' lunch. There were only the four of us."),
            B("confess", 0, At(0.88), @"
                C: Private. About the shelling.
                C: One reads the map reference off to the gunners, you see. Across, then up. Everyone knows that.
                C: I may have gone up, then across.
                J: You shelled US?
                C: I shelled everybody. Every gun we had, all of them at once. I was very thorough."),
            B("mintdone", 0, g => g.ActEmpty, @"
                C: One million. Clean as a whistle. A whistle with some teeth in it.
                J: There's a gate out to the dry dock. It's worse out there. It's got the navy in.
                C: Best foot forward, Private. Whoever's it is."),

            // ============================================================ THE DRY DOCK
            B("dock", 1, g => true, @"
                D: Ten million, this one. The navy sank here. In the dry dock. On a Thursday.
                C: There wasn't any water. They went down with the ship out of politeness."),
            B("stiff", 1, g => g.Letters > 0, @"
                J: They've all got a letter on them. Every one. Never got posted.
                J: Read them, would you? Somebody ought to. Then give us the thread out of their collars, I'm nearly out."),
            B("mint", 1, At(0.02), @"
                C: Ship's Biscuits. Navy shells. The green is so they'd match the seasickness."),
            B("dredge", 1, Has("dredge0"), @"
                J: It's a dredger's jaw on a chain. It doesn't know the difference between a shell and a midshipman. Shells complain less.
                D: That's reflected in the price."),
            B("mortar", 1, Has("mortar"), @"
                D: Sign here. And here. And next of kin?
                J: Which bit of him?
                D: I'll put ""various""."),
            B("lamppost", 1, At(0.12), @"
                J: Colonel, I've been doing sums. Ninth Foot was nine hundred men. I've got parts for eleven thousand.
                C: There were several Ninth Foots. We kept running out and starting again."),
            B("kettle", 1, Part(4), @"
                C: That's my good eye! Now I can see you properly, Private. Oh.
                C: Oh dear. Juno, did you do that with a SPOON?"),
            B("topaz", 1, Kind(6), @"
                D: Flying Fish. My wife gave them our bedstead for one of these. Brass knobs and all. She's across the river. On the floor, I expect."),
            B("lamppost2", 1, At(0.25), @"
                J: You write to them, Colonel? The widows. That's meant to be your job.
                C: I started to. ""Dear Madam."" That's as far as I got. It's a very hard letter to write eleven thousand times.
                C: I'd got quite good at the ""Dear Madam""."),
            B("marrow", 1, Part(5), @"
                C: My lungs! At last! I've been doing all this shouting from memory."),
            B("draywife", 1, At(0.36), @"
                D: She doesn't know I'm dead, my wife. I thought I'd leave it.
                J: Dray, you're not dead.
                D: I'm not? ...I've been letting myself go terribly."),
            B("pipe", 1, Has("pipe"), @"
                J: One end in the pile, the other on a standpipe, straight under the river. If it gurgles, that's normal. If it screams, that's also happened."),
            B("tourmaline", 1, Kind(7), @"
                C: Pink 'Uns. They ran out of grey paint. The Marshal said pink wouldn't win a war. Well. He was right, but so were all the other colours."),
            B("private", 1, At(0.5), @"
                J: Private, I did a count. You've got two men's legs, one man's back, a sailor's neck, and hands off three different lads.
                J: That's seven widows, over there. That's all yours.
                C: Married well, for a private."),
            B("brothers", 1, Part(6), @"
                C: My liver. Put it down gently. That liver has seen things. It saw most of them twice."),
            B("spinel", 1, Kind(8), @"
                C: Dummy Rounds. Wooden noses, for practice. Eleven years everybody thought they were shells. Lived whole lives as shells. Nobody had the heart to say.
                J: The widows pay extra for those. They're the only ones that never hurt anybody."),
            B("honest", 1, At(0.68), @"
                C: I should have checked it. The map. It would have taken a second.
                C: I'd had the goose. I was sleepy. I said ""that'll do.""
                C: ""That'll do."" Eleven thousand men, Private. I'd like that not to have been the last thing I said to them."),
            B("dorothea", 1, Part(7), @"
                J: Found your backside, Colonel. There's a bullet in it.
                C: Shrapnel. From the front.
                J: It's in the BACK.
                C: I was facing the men. Inspiring them. At speed."),
            B("opal", 1, Kind(9), @"
                C: Victory Rounds. Fireworks, for when we'd won. Somebody ordered them in the first week. Bad luck, that. I don't see how we'd notice."),
            B("letter", 1, At(0.86), @"
                J: I'll help you write it. The letter. If you like. When you've got your other hand.
                C: ...That's decent of you, Juno. What would I put?
                J: ""It was me."" Then ""sorry"". It's not long. It's just heavy."),
            B("dockdone", 1, g => g.ActEmpty, @"
                D: That's the navy cleared. Never looked better.
                J: Harbour gate's open. You can see right out. All of it.
                C: No Man's Land. Hundred million. That's where I dropped them. All the shells, and then all the men.
                C: You needn't, Private. I'd understand. I'm a head, I can't make you."),

            // ============================================================ NO MAN'S LAND
            B("land", 2, g => true, @"
                C: Here we are, then. No Man's Land. Quiet, isn't it? It was never quiet.
                D: I've brought the van. I've got a feeling about today."),
            B("ruby", 2, At(0.01), @"
                J: Flying Pigs. They say you could hear one coming for a whole minute.
                C: Long enough to stand up. Not long enough to have anywhere to go."),
            B("ferry", 2, Part(8), @"
                C: My legs! Where were they?
                J: Four miles that way. Still going.
                C: Good lads. Wouldn't leave without orders."),
            B("general", 2, At(0.04), @"
                G: You. The one with the hands. Stop treading on my face.
                C: That voice. It can't be.
                G: General Vant, Fourth Imperial. Is that PIKE? I'd shake your hand, but I see you've only just got it back."),
            B("flare", 2, Has("flare"), @"
                J: Flare pistol. You point, they go. Little wind-up planes. We built them to end the war.
                D: They've got a sticker. ""Do not wind up near war""."),
            B("general2", 2, At(0.12), @"
                G: Eleven years I tried to kill you, Pike.
                C: Eleven years I tried to kill YOU.
                G: And then you did both in one afternoon. I was quite annoyed. I'd booked a holiday."),
            B("shaft", 2, Has("shaft0"), @"
                J: The sappers dug tunnels right under here. Both sides. They met in the middle in the third year and opened a café.
                D: Best scones on the front."),
            B("aqua", 2, Kind(11), @"
                J: Ox-Hearts, the red ones. At least, I hope they're the red ones. Give one a wipe."),
            B("salt", 2, Part(9), @"
                J: Colonel. We found your spine.
                C: That's not mine.
                J: It's got your name in it.
                C: I know. I just hadn't expected to need it."),
            B("squad", 2, g => g.CountOf(ItemKind.Squadron) >= 1, @"
                J: Sixty-four Gnats. They're breeding. I didn't build them to breed."),
            B("holding", 2, At(0.34), @"
                G: The guns, that last day. I rang my own battery to fire back. Do you know what I read them?
                C: Don't tell me.
                G: Up, then across.
                C: ...Vant. You absolute idiot.
                G: I thought, that'll do."),
            B("black", 2, Kind(12), @"
                J: Coal Boxes. You'd miss them if you weren't looking. Loads of the lads were like that."),
            B("bus", 2, Part(10), @"
                J: Got your ears, Colonel. There's three.
                G: One is mine.
                C: Then you were listening.
                G: Only to check you were still there."),
            B("both", 2, At(0.55), @"
                C: So we both did it. Same day, same mistake.
                G: We both sent the goose back for more gravy, too, I imagine.
                C: I had thought I was the only one who'd ever been that stupid. I can't tell you what a weight that is off my... well. You can see what's left."),
            B("diamond", 2, Kind(13), @"
                C: Last Words. The very last ones up. There. That's how it finished.
                G: They're quite small, aren't they?
                C: I was just thinking that."),
            B("names", 2, At(0.72), @"
                J: I've been making a list. Out of the letters. Everyone's name, and what bits I found.
                J: There's one name over. No body, no letter, only a tag. ""Parts, Pte."" There was a real one, once.
                J: Hope you don't mind. I'd already sewn it in."),
            B("bignight", 2, At(0.86), @"
                D: Look at that over the river. Whole city lit up. You can see every window.
                D: That one's mine. Third along. She's left the porch light on."),
            B("heart", 2, Part(11), @"
                J: Private. There. By your boot. Don't tread on it.
                C: Is that my heart? Is it... it's very small.
                G: It's going, though. Listen.
                C: So it is. Well, I'll be damned.
                G: We both will, Bartholomew. Budge up."),
            B("letter2", 2, At(0.992), @"
                C: Juno. I've done the letter. ""Dear Madam. It was me. I'm sorry."" Then all the names, both sides. It's quite long after all.
                J: You want me to post it?
                C: No. No, I think I'd better take it round myself."),
            B("landdone", 2, g => g.ActEmpty && g.BagCount < 1, @"
                J: That's all of them. Every last round. And that's all of you, Colonel, bar the stuffing.
                C: Is the gun loaded?
                D: What with? There's nothing left.
                C: With me. Put me in it. Point me at the widows.
                G: You'll come apart, you old fool.
                C: I know. I've had practice. Coming?
                G: ...Budge over."),
        };

        /// <summary>Played over the ending, once the Colonel has been fired.</summary>
        public static readonly (Who who, string text)[] Ending =
        {
            (Who.Colonel, "Private Parts. You're the finest body of men I ever served with."),
            (Who.General, "Get ON with it."),
            (Who.Colonel, "Across. THEN up."),
            (Who.Juno, "...Did he just wave?"),
            (Who.Dray, "That was his arm. It waved separately."),
            (Who.Juno, "They're coming out. Look. They've all come out on the bank. Some of them brought umbrellas."),
            (Who.Dray, "My porch light's still on. I might go home, Juno. I might just walk in."),
            (Who.Juno, "Go on, then. Mind the river."),
            (Who.Colonel, "Private? PRIVATE! Down here. The head. I'm the head."),
            (Who.General, "So am I."),
            (Who.Colonel, "They were very nice about it. Bit of screaming, but I think it broke the ice."),
            (Who.Colonel, "Listen, there's one more thing. It's about the next war."),
        };

        // ------------------------------------------------------------------ orders
        static Quest Q(int act, string text, Func<GameState, bool> done, Func<GameState, double> prog = null) => new Quest { Act = act, Text = text, Done = done, Progress = prog };
        static Quest Buy(int act, string id, string text) => Q(act, text, g => g.Owned.Contains(id), g => Math.Min(1, g.Cash / GameState.ItemById[id].Price));
        static Quest Reach(int act, double p, string text) => Q(act, text, g => P(g) >= p, g => P(g) / p);
        public static readonly Quest[] Quests =
        {
            Q(0, "Pick up a shell, gently", g => g.Pile.Taken > 0),
            Q(0, "Fill your pockets", g => g.BagCount >= g.Capacity - 1 || g.Launches > 0, g => g.BagCount / g.Capacity),
            Q(0, "Load the field gun", g => g.Launches > 0),
            Q(0, "Have Juno sew something on", g => g.Cut.Count > 0),
            Buy(0, "bag1", "Buy the Odd Sock from Dray's van"),
            Buy(0, "helmet", "Buy the Spare Helmet"),
            Q(0, "Dig out a stiff and read his letter", g => g.Letters > 0),
            Buy(0, "sack", "Buy the Body Bag"),
            Q(0, "Get ten grafts", g => g.Cut.Count >= 10, g => g.Cut.Count / 10.0),
            Buy(0, "vent", "Buy the Ventilator"),
            Buy(0, "crow0", "Hire a crow"),
            Q(0, "Dig down to the Stinkers", g => g.LayerSeen(2)),
            Buy(0, "turbine", "Buy the Twin Turbine"),
            Buy(0, "balloon0", "Send up a balloon"),
            Reach(0, .25, "Return 250,000 shells"),
            Buy(0, "net", "Buy the Camo Net"),
            Reach(0, .6, "Return 600,000 shells"),
            Q(0, "Empty the Mint", g => g.ActEmpty, P),
            Q(0, "Fire off the last of them", g => g.Act > 0 || g.ActDone),
            Q(0, "Go through the gate to the dry dock", g => g.Act > 0),
            Buy(1, "dredge0", "Buy a Dredger"),
            Q(1, "Read five letters", g => g.Letters >= 5, g => g.Letters / 5.0),
            Buy(1, "mortar", "Buy the Net Mortar"),
            Reach(1, .15, "Return 1.5 million shells"),
            Q(1, "Set four Dredgers biting", g => g.CountOf(ItemKind.Dredge) >= 4, g => g.CountOf(ItemKind.Dredge) / 4.0),
            Buy(1, "pipe", "Buy the Pipeline"),
            Reach(1, .5, "Return 5 million shells"),
            Q(1, "Hire every crow", g => g.CountOf(ItemKind.Crow) >= 6, g => g.CountOf(ItemKind.Crow) / 6.0),
            Q(1, "Dig down to the Victory Rounds", g => g.LayerSeen(9)),
            Q(1, "Empty the dry dock", g => g.ActEmpty, P),
            Q(1, "Fire off the last of them", g => g.Act > 1 || g.ActDone),
            Q(1, "Walk out into No Man's Land", g => g.Act > 1),
            Buy(2, "shaft0", "Open a row of Shafts"),
            Buy(2, "flare", "Buy the Flare Pistol"),
            Reach(2, .1, "Return 10 million shells"),
            Buy(2, "squad0", "Double the Gnats"),
            Reach(2, .3, "Return 30 million shells"),
            Q(2, "Dig down to the Coal Boxes", g => g.LayerSeen(12)),
            Buy(2, "squad2", "Wind up every last Gnat"),
            Reach(2, .7, "Return 70 million shells"),
            Q(2, "Open every row of Shafts", g => g.CountOf(ItemKind.Shaft) >= 8, g => g.CountOf(ItemKind.Shaft) / 8.0),
            Q(2, "Clear No Man's Land", g => g.ActEmpty, P),
            Q(2, "Load the gun one last time", g => g.Finished),
        };

        // ------------------------------------------------------------------ medals
        static Medal M(string id, string name, string text, Func<GameState, bool> got) => new Medal { Id = id, Name = name, Text = text, Got = got };
        static bool Whole(GameState g, int c) => g.CutIn(c) == Defs.Organs[c].Nodes.Length;
        static bool WholeAct(GameState g, int act) { for (int c = 0; c < Defs.Organs.Length; c++) if (Defs.Organs[c].Act == act && !Whole(g, c)) return false; return true; }
        static bool AllRead(GameState g) => g.Letters >= Letters.Length;
        public static readonly Medal[] Medals =
        {
            M("first", "Finders Keepers", "Pick up a shell.", g => g.TotalReturned >= 1),
            M("up", "Return to Sender", "Fire the field gun.", g => g.Launches >= 1),
            M("dot", "Good as New", "Have your first graft.", g => g.Cut.Count >= 1),
            M("helmet", "He Didn't Rinse It", "Buy the Spare Helmet.", Has("helmet")),
            M("sack", "Room for One More", "Buy the Body Bag.", Has("sack")),
            M("vent", "That's a Finger", "Buy the Ventilator.", Has("vent")),
            M("turbine", "Still Finding Private Lowe", "Buy the Twin Turbine.", Has("turbine")),
            M("net", "Never Saw It", "Buy the Camo Net.", Has("net")),
            M("mortar", "Next of Kin: Various", "Buy the Net Mortar.", Has("mortar")),
            M("pipe", "That's Also Happened", "Buy the Pipeline.", Has("pipe")),
            M("flare", "Do Not Wind Up Near War", "Buy the Flare Pistol.", Has("flare")),
            M("k10", "Pocket Money", "Return 10,000 shells.", g => g.TotalReturned >= 1e4),
            M("k100", "Danger Money", "Return 100,000 shells.", g => g.TotalReturned >= 1e5),
            M("m5", "Blood Money", "Return 5 million shells.", g => g.TotalReturned >= 5e6),
            M("m50", "Obscene Money", "Return 50 million shells.", g => g.TotalReturned >= 5e7),
            M("peri", "She's Heard", "Dig down to the Stinkers.", g => g.Act > 0 || g.LayerSeen(2)),
            M("blue", "The Good Stuff", "Dig down to the Whizz-Bangs.", g => g.Act > 0 || g.LayerSeen(4)),
            M("opal", "Bad Luck", "Dig down to the Victory Rounds.", g => g.Act > 1 || g.LayerSeen(9)),
            M("black", "You'd Miss Them", "Dig down to the Coal Boxes.", g => g.LayerSeen(12)),
            M("dia", "Quite Small, Aren't They", "Dig down to the Last Words.", g => g.LayerSeen(13)),
            M("mint", "Freshly Minted", "Empty the Mint.", g => g.ActTaken[0] >= Defs.Acts[0].Total),
            M("dock", "Went Down Politely", "Empty the Dry Dock.", g => g.ActTaken[1] >= Defs.Acts[1].Total),
            M("land", "Every Man's Land", "Clear No Man's Land.", g => g.ActTaken[2] >= Defs.Acts[2].Total),
            M("end", "Dear Madam", "Deliver the Colonel's apology.", g => g.Finished),
            M("one", "Organ Donor", "Complete a body part.", g => { for (int c = 0; c < Defs.Organs.Length; c++) if (Whole(g, c)) return true; return false; }),
            M("body0", "Able-Bodied", "Complete every part from the Mint.", g => WholeAct(g, 0)),
            M("body1", "Full-Bodied", "Complete every part from the Dry Dock.", g => WholeAct(g, 1)),
            M("body2", "It's Alive", "Complete every part from No Man's Land.", g => WholeAct(g, 2)),
            M("pint", "Top Up", "Have ten transfusions.", g => g.Pints >= 10),
            M("pint2", "Mostly Somebody Else", "Have twenty-five transfusions.", g => g.Pints >= 25),
            M("crows", "A Murder", "Hire all six crows.", g => g.CountOf(ItemKind.Crow) >= 6),
            M("balloons", "Hot Air", "Send up all six balloons.", g => g.CountOf(ItemKind.Balloon) >= 6),
            M("dredges", "Not Fussy", "Set all ten Dredgers biting.", g => g.CountOf(ItemKind.Dredge) >= 10),
            M("shafts", "Best Scones on the Front", "Open every row of Shafts.", g => g.CountOf(ItemKind.Shaft) >= 8),
            M("gnats", "They're Breeding", "Wind up 256 Gnats.", g => g.CountOf(ItemKind.Squadron) >= 3),
            M("bag", "He Swore There Was Nothing in It", "Carry the Marshal's Briefcase.", g => g.BagBase >= 12_000_000),
            M("fx10", "Light Fingers", "Collect ten personal effects.", g => g.CountOf(ItemKind.Effect) >= 10),
            M("fx48", "War Museum", "Collect every personal effect.", g => g.CountOf(ItemKind.Effect) >= 48),
            M("read1", "Somebody Ought To", "Read a letter.", g => g.Letters >= 1),
            M("read25", "Dead Letter Office", "Read 25 letters.", g => g.Letters >= 25),
            M("readall", "All Present", "Read every letter.", AllRead),
            M("whole", "Pull Yourself Together", "Find every piece of the Colonel.", g => g.Found.Count >= 12),
            M("rich", "War Profiteer", "Earn a billion in cash.", g => g.Earned >= 1e9),
            M("tour", "It's About the Next War", "Begin another tour.", g => g.Tour >= 1),
        };

        // ------------------------------------------------------------------ letters, in the order they turn up
        public static readonly string[] Letters =
        {
            // the mint (14)
            "Dear Mum, I have lost my foot. Not badly. I know roughly where it is. Your Alfie",
            "Dear Rosie, will you marry me? I'm all yours. Every bit of me. Tull",
            "Recipe for stew: boil the boots. Remove the feet FIRST this time. Cook Sgt Mabb",
            "I.O.U. one arm (left). Pte Crisp",
            "Dear Mum, found the foot. It isn't mine. It's nicer. Keeping it. Your Alfie",
            "Dear Rosie, that's wonderful news!! Slight change. All yours except a hand. Tull",
            "Whoever is stealing teeth from Hut 4: they are MY teeth and I want them back. They are in a glass. They have my name on.",
            "To whom it may concern. I have been dead since Wednesday and nobody has noticed. I'm still on the rota.",
            "Sarge says keep your head down. Easy for him. He keeps his in a box now.",
            "Dear Rosie, it was the ring hand. Do they do them for toes? Tull",
            "Stew, day 40: the men say there was a button in it. There was a WAISTCOAT in it. Say thank you. Sgt Mabb",
            "I.O.U. one leg, to replace the arm. Pte Crisp",
            "Dear Mum, this new foot keeps walking east. I think it's one of theirs. Your Alfie",
            "If you're reading this I've been dug up. Hello! What's the food like?",
            // the dry dock (36)
            "Ship's log. Dry dock, day one. We have struck an iceberg. Nobody can explain it.",
            "Ship's log. The band played on. We've asked them to stop. We're not even sinking.",
            "Dear Rosie, good news and bad news. Both legs. The good news is I'm on the lighter duties. Tull",
            "Dear Mum, I followed the foot over to their side. They were very nice. They've got a chap who's been hopping. Your Alfie",
            "Stew, day 61: vegetarian option introduced. It is grass. The grass has been through a lot. Sgt Mabb",
            "Dear Papa, today a man hopped after me shouting \"that's my foot\". I gave him soup. He has a lovely mum. Dieter, 4th Imperial",
            "Captain says a good sailor always goes down with his ship. Captain is wearing three lifejackets.",
            "I.O.U. one kidney. Final offer. Pte Crisp",
            "Notice: the officers' lavatory has been shelled. The officers' lavatory was OCCUPIED. Service on Sunday.",
            "Dear Rosie, your mother needn't come all this way to look me over. There's less to see each time. Tull",
            "My darling. If you get this, I'm dead. If you don't get this, I'm still dead, and the post is a disgrace.",
            "Whoever wins the sweepstake on Colonel Pike's moustache, it is 9 inches. I measured it while he slept. Worth it.",
            "Dear Mum, me and Dieter have gone halves on the foot. He has it Mondays to Wednesdays. Your Alfie",
            "Fell in love at the eye test. She said \"read the bottom line.\" I said \"marry me.\" She said \"that isn't what it says.\"",
            "Stew, day 90: somebody has complimented the stew. We have sent him to the doctor. Sgt Mabb",
            "To the enemy sniper at the windmill: you keep missing. Left a bit. We're all rooting for you.",
            "To the men in the trench: I am not missing. I am very lonely and I like the shouting. The windmill.",
            "Dear Rosie, they've put me in the band. I'm the drum. Tull",
            "Lost: one glass eye. If found, please stop playing marbles with it. It's still quite attached to me, emotionally.",
            "Doctor says I've got a week to live. I said, that's marvellous, I'd been told Thursday.",
            "I.O.U. everything. You win. Good game. Pte Crisp",
            "Would whoever won Pte Crisp please come and collect him, he's in four buckets and they're needed for the stew. Sgt Mabb",
            "Dear Papa, Alfie has taught me football. We used a helmet. It was not empty. We won. Dieter",
            "The horse outranks me. The horse has been MENTIONED IN DISPATCHES. The horse is dead and it still outranks me.",
            "Dear Rosie, I've been reading your letters to the lads. They all want to marry you now. I said form an orderly queue. Tull",
            "Ship's log. The lookout reports land ahead. Also behind. Also underneath.",
            "My darling, I've left you the house, the piano, and a brother-in-law I hadn't mentioned.",
            "Sorry about your window. Sorry about your cow. Sorry about your barn. Artillery.",
            "Windmill, us again. We've put a man up with a big target on him. It's his birthday. Give it a go.",
            "HIT! I HIT HIM! I heard you all cheering! Tell him happy birthday. The windmill.",
            "He says thank you, it was the best birthday he's had. It took his hat clean off. Come down for cake.",
            "Dear Mum, there's talk of stopping for Christmas. Dieter's bringing the foot. Your Alfie",
            "Notice: men are reminded that grenades are to be thrown AWAY.",
            "Will the man who keeps replying to the notices please stop. No. Will he please stop. No.",
            "Dear Rosie, you should know there isn't much of me left. I'll understand. Just my head, and most of a good idea. Tull",
            "Letter from R. Marsh, forwarded: \"Tull, you fool. I was only ever marrying you for the head. Rosie\".",
            // no man's land (24)
            "Day 1 in the café under No Man's Land. Two sugars. Both sides. Nobody talks about upstairs.",
            "If the scones run out there will be a proper war. Café, No Man's Land.",
            "Dear Mum, the new Colonel seems nice. He told us \"nearly done, lads\". He had gravy on his chin. Your Alfie",
            "Will: I leave my boots to whoever's reading this. You're standing on them. I'm still in them.",
            "Lads, if I don't make it: the money's in the tin, the tin's in the wall, the wall's in several places.",
            "Dear Papa, our General says it is nearly over too. She said it kindly. I do not think she knows. Dieter",
            "Stew, last day: ran out of everything. Made it anyway. They ate it all and sang. Never been so proud. Sgt Mabb",
            "I was never any good at being brave. I just didn't want to be the only one who went home.",
            "My darling. I've worked out what I should have said at the station. It was \"goodbye\". I said \"have you got the sandwiches\".",
            "We had. They were egg. They were lovely.",
            "The horse got a statue. I'm the one holding the horse. They've left my face blank so it can be anybody.",
            "Windmill to trench. Coming down for the café. Save me a chair. I've got my hands where you can see them.",
            "The windmill's a girl called Agnes. She takes four sugars. Nobody's ever going to shoot straight again.",
            "Dear Mum, Tuesday lunchtime we're going to try stopping. Just us lot, both sides. Nobody's told the officers. Your Alfie",
            "Dear Papa, at noon we all stand up together. Alfie says somebody has to go first, so everybody will. Dieter",
            "Agnes says if it works she'll dance with me. Agnes says if it doesn't she'll dance with me anyway.",
            "Dear Rosie, they're carrying me up in a bucket so I can see. It's a lovely morning. I can see right over the river. Tull",
            "It's eleven fifty-eight. I'm not scared. That's a lie. But it's quite a small one.",
            "We stood up. All of us. You should have seen it.",
            "Nobody fired. For four whole minutes nobody fired. I shook hands with a man from the other end of the world.",
            "There's a noise.",
            "P.S. If anybody finds this: four minutes. We did it for four minutes. Somebody ought to know it can be done.",
            "Dear Mum, I've got my arm round Dieter and we're looking up. It's rather pretty from here. Your Alfie",
            "To whoever sews us back together: mix us up a bit. We'd like that. All of us.",
        };
    }
}
