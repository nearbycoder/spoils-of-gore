using System;
using System.Collections.Generic;

namespace NightFell.Core
{
    public enum Who { Moon, Vellum, Tansy, Wick }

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
        static Func<GameState, bool> Star(int i) => g => g.Found.Contains(i);
        static Func<GameState, bool> Kind(int k) => g => g.LayerSeen(k);
        static Beat B(string id, int act, Func<GameState, bool> when, string lines)
        {
            var l = new List<(Who, string)>();
            foreach (var raw in lines.Split('\n'))
            {
                var t = raw.Trim(); if (t.Length == 0) continue; int c = t.IndexOf(':'); var w = t.Substring(0, c);
                l.Add((w == "M" ? Who.Moon : w == "V" ? Who.Vellum : w == "T" ? Who.Tansy : Who.Wick, t.Substring(c + 1).Trim()));
            }
            return new Beat { Id = id, Act = act, When = when, Lines = l.ToArray() };
        }

        public static readonly Beat[] Beats =
        {
            // ============================================================ THE LIDO
            B("open", 0, g => true, @"
                M: Oh no. Oh no, oh no, oh no.
                M: Hello? Is that a lamp? Is somebody down there with a lamp on?
                M: Don't look up. There's nothing up here. That's rather the problem.
                M: They all came down. The stars. All of them. They're in your swimming pool."),
            B("firstgrab", 0, g => g.Pile.Taken > 0, @"
                M: You can pick them up! With your hands! They're not hot?
                M: ...I never asked. Nine billion years, and I never asked if they were hot."),
            B("bagfull", 0, g => g.BagCount >= g.Capacity - 1, @"
                M: Pockets full? There's a slingshot by the changing rooms. For seagulls, I think. Or at them.
                M: Load it up. Aim at me. I'll catch."),
            B("launch1", 0, g => g.Launches > 0 && g.QueueCount <= 0, @"
                M: Got them! Ha! Ow! Got them!
                M: Look. Up there. Thirty stars. It isn't dark any more. It's only nearly dark.
                M: I can pay you. In Shine. I've not been using it."),
            B("shop", 0, g => g.Shine >= 200, @"
                T: Dad. DAD. Somebody's got a light on.
                V: Shop's shut, Tansy. There's no night to be open in.
                T: There's a customer, Dad. With pockets.
                V: ...Moth & Daughter, Outfitters. We take Shine. We take it very seriously."),
            B("chart", 0, g => g.Sparks > 0, @"
                M: Did you feel that? Little snap in the fingers? That's a spark.
                M: Spend it on the star chart. I'm afraid I've lost the originals, so you'll be joining the dots yourself."),
            B("sock", 0, Has("bag1"), @"
                V: One sock, odd. No refunds, no pair."),
            B("scoop", 0, Has("scoop"), @"
                T: That's from Pomfrey's Sweetshop! He used to give us the broken ones. Broken sweets, not broken scoops.
                T: He's asleep. Everyone's asleep. It's been the same night for a while now, if you hadn't noticed."),
            B("tom", 0, Star(0), @"
                M: That's Old Tom! Oh, you found Old Tom. He's the one the fishermen steer by.
                M: He'll tell you he's the brightest. He's the ninth. Please don't tell him."),
            B("case", 0, Has("case"), @"
                V: A pillowcase. Hold it open, stuff it full, and try not to think about where the pillow went."),
            B("l1", 0, Kind(1), @"
                M: Marigolds! They were holding up the bit over the hills. Mind their corners."),
            B("ask1", 0, At(.02), @"
                T: Miss Moon? How did they all fall down at once?
                M: Oh, you know. Weather."),
            B("vac", 0, Has("vac"), @"
                T: IT WORKS! Dad, it works, I told you it works!
                V: It ate my hat, Tansy.
                T: It works SO well."),
            B("owl", 0, Has("owl0"), @"
                M: Is that an owl? I know that owl. She used to sit on my reflection."),
            B("l2", 0, Kind(2), @"
                M: The yellow ones are everybody's favourite. When people draw a star, they draw a Butter.
                M: Nobody has ever once drawn an Ember. I tell them it's because they're hard to draw."),
            B("vesper", 0, Star(1), @"
                M: Vesper. First one out, every evening. She hates to miss anything.
                M: Children wish on her because she's early. She's kept every one. Drawers and drawers."),
            B("ask2", 0, At(.25), @"
                V: I've seen weather, madam. Sixty years of it. Weather doesn't do that.
                M: It was very specific weather."),
            B("cyc", 0, Has("cyc"), @"
                T: Strap it on. If it hums, good. If it purrs, better. If it talks, put it down and walk away slowly."),
            B("lamp", 0, Has("lamp0"), @"
                T: Paper lanterns! They'll carry a load up by themselves. You can read the catalogue from anywhere now, too. I tied one to it."),
            B("l3", 0, Kind(3), @"
                M: Pearls. I'm partial to a Pearl. People say there's a resemblance."),
            B("needle", 0, Star(2), @"
                M: The Needle! He doesn't move, you know. Everyone else goes round and round and he just stands there being useful."),
            B("tide", 0, At(.5), @"
                T: Have you looked over the wall? At the harbour?
                T: There isn't any water in it.
                M: ...
                M: How odd."),
            B("net", 0, Has("net"), @"
                V: That's a proper net, that. Three generations of herring were very sorry to meet it.
                V: Belonged to nobody in particular. Mind the third knot, she never got it right."),
            B("l4", 0, Kind(4), @"
                M: Bluebells. The young ones. They burn too fast and they laugh too loud and I worry about them."),
            B("sister", 0, Star(3), @"
                M: Little Sister. She was always holding on to someone's sleeve.
                M: She's not cross with me. I thought she'd be cross with me."),
            B("confess", 0, At(.88), @"
                M: Lamplighter? It wasn't weather.
                M: I hold them up. That's all I do, really. I hold up the stars and I pull the tide.
                M: And I let go. Only for a second. I just wanted to see what it was like, not holding anything.
                M: And they all fell down."),
            B("lidodone", 0, g => g.ActEmpty, @"
                M: One million. You cleaned out an entire swimming pool. With a hat-eating machine.
                T: There's a gate at the deep end. It goes down to the harbour.
                T: It's full, isn't it. The harbour. It's full of stars.
                M: ...It's a bit full."),

            // ============================================================ THE HARBOUR
            B("harbour", 1, g => true, @"
                M: Ten million, give or take. I did say a bit.
                V: Thirty-one years I sold paraffin on this quay. Never seen the bottom of it. Smaller than I thought.
                M: The tide's my fault as well. When I let go, I let go of everything."),
            B("jar", 1, g => g.Wishes > 0, @"
                M: Oh, be careful with those. That's a wish. Someone stood on a wall and said that out loud to a star.
                M: You can open it. They only ever wanted somebody to hear."),
            B("mint", 1, At(.02), @"
                M: These ones used to hang over the water. They're very vain. They've never seen themselves dry."),
            B("gram", 1, Has("gram0"), @"
                T: So a lullaby puts things down, right? So a lullaby BACKWARDS...
                V: She's been like this since the egg."),
            B("cannon", 1, Has("cannon"), @"
                V: I'll need a signature for that one. And a hard hat. And your next of kin.
                T: Dad.
                V: The hat, then."),
            B("lamppost", 1, At(.12), @"
                M: There's a lamp on the end of the pier. An iron one, green, leaning a little.
                M: Is it lit?
                T: No, Miss. It's not been lit since October."),
            B("kettle", 1, Star(4), @"
                M: The Kettle! Seven stars and a handle. She put it up there. She said a sky ought to have a kettle in it.
                T: Who did?
                M: Hm? Nobody. Mind your step."),
            B("lagoon", 1, Kind(6), @"
                M: Lagoons. If you hold one to your ear, you can hear the sea. I miss the sea. I'd like to say sorry to it."),
            B("lamppost2", 1, At(.25), @"
                M: Someone used to light that lamp. Every night. She'd do it, and wipe her hands, and look up.
                M: And she'd say, 'Evening, you.'
                M: Sixty-one years. You can get used to a thing like that."),
            B("marrow", 1, Star(5), @"
                M: That's Marrow. He was named after a vegetable, for a bet. He's come to terms with it."),
            B("vellumwick", 1, At(.36), @"
                V: Wick, her name was. The lamplighter. I sold her paraffin.
                V: She'd haggle me down to the penny and then leave the penny on the counter.
                V: I've still got them. There's a jar."),
            B("straw", 1, Has("straw"), @"
                T: One end goes in the stars. The other goes in the sky. Miss Moon, you'll need to hold your end.
                M: I'm holding it! This is ridiculous! Do it more!"),
            B("iris", 1, Kind(7), @"
                M: Irises. They only come out for people who stay up too late. We've met, haven't we. I've seen your window."),
            B("grandchild", 1, At(.5), @"
                M: That coat's too big for you.
                M: It was hers. I thought it was. I'd know that top pocket anywhere, she kept toffees in it.
                M: You're her grandchild. You're the one who used to wave."),
            B("brothers", 1, Star(6), @"
                M: The Two Brothers. They haven't spoken in a thousand years and they've never been more than an inch apart."),
            B("rose", 1, Kind(8), @"
                M: Rosewaters. Someone asks someone to marry them under these about twice a week. I always look away. I mostly look away."),
            B("october", 1, At(.68), @"
                M: In October the lamp didn't come on.
                M: I thought, she's late. I thought, she's got a cold. I held everything up very carefully and I waited.
                M: I waited all of November."),
            B("dorothea", 1, Star(7), @"
                M: Dorothea. She sings, a little, if it's quiet. It hasn't been quiet, with you and that cannon. She says she likes the cannon."),
            B("aurora", 1, Kind(9), @"
                M: These aren't really stars. They're what's left over when a star is very, very happy. Don't tell the others."),
            B("nobody", 1, At(.86), @"
                M: Nobody told me. That's all. Nobody thinks to tell the Moon.
                V: ...I should have come out and said. I saw you up there. I thought, she'll know. I'm sorry, madam.
                M: You weren't to know I didn't."),
            B("harbourdone", 1, g => g.ActEmpty, @"
                M: Look at it up here. Look at it! It's nearly a sky!
                T: The harbour gate's open. You can see right out.
                T: Where the sea was.
                M: That's the rest of them. That's the old ones. A hundred million.
                M: You don't have to. You've done more than anybody. I'd understand."),

            // ============================================================ THE QUIET SEA
            B("sea", 2, g => true, @"
                M: You came.
                M: It's so quiet without the water. I never heard it stop before.
                V: Mind the whale. She's been here longer than any of us."),
            B("copper", 2, At(.01), @"
                M: These are the ones people forget. Not in any constellation. Just there, filling in the dark so it isn't so big."),
            B("ferry", 2, Star(8), @"
                M: The Ferryman. He'd take anyone across. He never once asked what they were leaving."),
            B("lantern", 2, Has("lantern"), @"
                V: I've been keeping this. It wasn't for sale. Then I thought, well. Who am I keeping it for?
                V: It's hers. It's Wick's own lamp.
                T: The fireflies know it, look. They're all coming."),
            B("lantern2", 2, At(.12), @"
                M: That light. I'd know that light anywhere.
                M: Would you hold it up a moment? No. Don't say anything. Just a moment."),
            B("well", 2, Has("well0"), @"
                T: There are wells under the sea bed. Dry ones. They go all the way down and come out in the sky. Don't think about it too hard, I did, and I had to sit down."),
            B("frost", 2, Kind(11), @"
                M: Frosts. They're so far away that their light's still arriving from before they fell. Isn't that a kind thing for light to do?"),
            B("salt", 2, Star(9), @"
                M: Salt. She's the one sailors talk to when there's nobody else awake. She's never told me a word of it."),
            B("swarm", 2, g => g.CountOf(ItemKind.Swarm) >= 1, @"
                T: Sixty-four! I counted! They won't hold still, but I counted!"),
            B("holding", 2, At(.34), @"
                M: Can I tell you why I really let go?
                M: It wasn't to see what it was like. I was tired. I was so tired, and I thought if I put it all down, somebody might notice.
                M: That's a terrible reason to drop a sky on people.
                V: I've heard worse, madam."),
            B("hush", 2, Kind(12), @"
                T: These ones are gone out.
                M: No, no. Hushes aren't out. They're only facing the other way.
                M: You turn them round, like this. See? You just have to be a bit patient with them."),
            B("bus", 2, Star(10), @"
                M: The Last Bus. Everyone's always so pleased to see it."),
            B("help", 2, At(.55), @"
                M: The ones you sent back. They're not heavy. I thought I'd forgotten how much they weighed, but they're not.
                M: I think they're holding on, too. I think they always were. I never checked."),
            B("first", 2, Kind(13), @"
                M: Oh. Oh, there they are.
                M: Firstlights. They were here before me. When I was new, they told me where to stand."),
            B("wave", 2, At(.72), @"
                M: You used to wave from the bedroom window. In pyjamas. She'd point me out to you and you'd wave with both hands.
                M: I couldn't wave back. I made the tide come in a bit, instead. I don't know if you saw."),
            B("bignight", 2, At(.86), @"
                T: I can see my own shadow. Dad, look! I've got a shadow!
                V: So you have. Fine big one, too."),
            B("wick", 2, Star(11), @"
                M: Stop. Wait. That one, just there, by your foot.
                M: That's a new one. I don't know that one. I know all of them.
                M: ...It's warm.
                W: Evening, you."),
            B("wick2", 2, At(.992), @"
                M: You were here. You were here the whole time, you were at the bottom of the sea, and I dropped a hundred million stars on you.
                W: I noticed. I thought, she's having a night of it.
                W: I'm sorry I didn't say goodnight, love. It was very sudden. I'd left the kettle on.
                M: I know. I put it back up. It's got its handle and everything."),
            B("seadone", 2, g => g.ActEmpty && g.BagCount < 1, @"
                M: That's all of them. All but one.
                W: Go on, then, sweetheart. Slingshot's ready. I always wanted a go.
                M: You don't have to go up. You could stay by the window.
                W: And who'd keep an eye on you? Budge over.
                M: Lamplighter. Would you do the honours?"),
        };

        /// <summary>Played over the ending, after the last star is fired.</summary>
        public static readonly (Who who, string text)[] Ending =
        {
            (Who.Moon, "There."),
            (Who.Moon, "A hundred and eleven million, and one."),
            (Who.Vellum, "Tide's turning, madam."),
            (Who.Moon, "It is, isn't it. I've got it. I've got all of it. We've got it."),
            (Who.Tansy, "Is it morning soon?"),
            (Who.Moon, "Soon. Let's just look at it for a minute."),
            (Who.Wick, "Lamp wants lighting, by the way. End of the pier."),
            (Who.Moon, "Evening, you."),
            (Who.Moon, "Same time tomorrow?"),
        };

        // ------------------------------------------------------------------ quests
        static Quest Q(int act, string text, Func<GameState, bool> done, Func<GameState, double> prog = null) => new Quest { Act = act, Text = text, Done = done, Progress = prog };
        static Quest Buy(int act, string id, string text) => Q(act, text, g => g.Owned.Contains(id), g => Math.Min(1, g.Shine / GameState.ItemById[id].Price));
        static Quest Reach(int act, double p, string text) => Q(act, text, g => P(g) >= p, g => P(g) / p);
        public static readonly Quest[] Quests =
        {
            Q(0, "Pick up a star", g => g.Pile.Taken > 0),
            Q(0, "Fill your pockets", g => g.BagCount >= g.Capacity - 1 || g.Launches > 0, g => g.BagCount / g.Capacity),
            Q(0, "Load the slingshot by the changing rooms", g => g.Launches > 0),
            Q(0, "Join a dot on the star chart", g => g.Cut.Count > 0),
            Buy(0, "bag1", "Buy the Odd Sock from Moth & Daughter"),
            Buy(0, "scoop", "Buy the Sweetshop Scoop"),
            Q(0, "Find a wish in the pile and open it", g => g.Wishes > 0),
            Buy(0, "case", "Buy the Pillowcase"),
            Q(0, "Join ten dots", g => g.Cut.Count >= 10, g => g.Cut.Count / 10.0),
            Buy(0, "vac", "Buy Tansy's Whirligig"),
            Buy(0, "owl0", "Hire an owl"),
            Q(0, "Dig down to the Butters", g => g.LayerSeen(2)),
            Buy(0, "cyc", "Buy the Thunderbox"),
            Buy(0, "lamp0", "Light a paper lantern"),
            Reach(0, .25, "Return 250,000 stars"),
            Buy(0, "net", "Buy the Cast Net"),
            Reach(0, .6, "Return 600,000 stars"),
            Q(0, "Empty the pool", g => g.ActEmpty, P),
            Q(0, "Send up the last of them", g => g.Act > 0 || g.ActDone),
            Q(0, "Go through the gate at the deep end", g => g.Act > 0),
            Buy(1, "gram0", "Buy a Gramophone"),
            Q(1, "Open five wishes", g => g.Wishes >= 5, g => g.Wishes / 5.0),
            Buy(1, "cannon", "Buy the Trawl Cannon"),
            Reach(1, .15, "Return 1.5 million stars"),
            Q(1, "Set four Gramophones playing", g => g.CountOf(ItemKind.Gramophone) >= 4, g => g.CountOf(ItemKind.Gramophone) / 4.0),
            Buy(1, "straw", "Buy the Long Straw"),
            Reach(1, .5, "Return 5 million stars"),
            Q(1, "Hire every owl", g => g.CountOf(ItemKind.Owl) >= 6, g => g.CountOf(ItemKind.Owl) / 6.0),
            Q(1, "Dig down to the Auroras", g => g.LayerSeen(9)),
            Q(1, "Empty the harbour", g => g.ActEmpty, P),
            Q(1, "Send up the last of them", g => g.Act > 1 || g.ActDone),
            Q(1, "Walk out through the harbour gate", g => g.Act > 1),
            Buy(2, "well0", "Open a row of Moonwells"),
            Buy(2, "lantern", "Buy the Firefly Lantern"),
            Reach(2, .1, "Return 10 million stars"),
            Buy(2, "swarm0", "Double the swarm"),
            Reach(2, .3, "Return 30 million stars"),
            Q(2, "Turn the Hushes round", g => g.LayerSeen(12)),
            Buy(2, "swarm2", "Bring every firefly there is"),
            Reach(2, .7, "Return 70 million stars"),
            Q(2, "Open every row of Moonwells", g => g.CountOf(ItemKind.Well) >= 8, g => g.CountOf(ItemKind.Well) / 8.0),
            Q(2, "Bring back every star in the sea", g => g.ActEmpty, P),
            Q(2, "Load the slingshot one last time", g => g.Finished),
        };

        // ------------------------------------------------------------------ medals
        static Medal M(string id, string name, string text, Func<GameState, bool> got) => new Medal { Id = id, Name = name, Text = text, Got = got };
        static bool Whole(GameState g, int c) => g.CutIn(c) == Defs.Constellations[c].Nodes.Length;
        static bool WholeAct(GameState g, int act) { for (int c = 0; c < Defs.Constellations.Length; c++) if (Defs.Constellations[c].Act == act && !Whole(g, c)) return false; return true; }
        static bool Jars(GameState g) => g.Wishes >= Wishes.Length;
        public static readonly Medal[] Medals =
        {
            M("first", "One", "Pick up a star.", g => g.TotalReturned >= 1),
            M("up", "Upsy-Daisy", "Fire the slingshot.", g => g.Launches >= 1),
            M("dot", "Join the Dot", "Join your first dot on the star chart.", g => g.Cut.Count >= 1),
            M("scoop", "Pick and Mix", "Buy the Sweetshop Scoop.", Has("scoop")),
            M("case", "Down Payment", "Buy the Pillowcase.", Has("case")),
            M("vac", "It Ate His Hat", "Buy the Whirligig.", Has("vac")),
            M("cyc", "If It Talks, Put It Down", "Buy the Thunderbox.", Has("cyc")),
            M("net", "Mind the Third Knot", "Buy the Cast Net.", Has("net")),
            M("cannon", "Next of Kin", "Buy the Trawl Cannon.", Has("cannon")),
            M("straw", "Drink Up", "Buy the Long Straw.", Has("straw")),
            M("lantern", "Evening, You", "Carry Wick's lamp.", Has("lantern")),
            M("k10", "Night Light", "Return 10,000 stars.", g => g.TotalReturned >= 1e4),
            M("k100", "Reading Light", "Return 100,000 stars.", g => g.TotalReturned >= 1e5),
            M("m5", "City Lights", "Return 5 million stars.", g => g.TotalReturned >= 5e6),
            M("m50", "Halfway to Morning", "Return 50 million stars.", g => g.TotalReturned >= 5e7),
            M("butter", "Everybody's Favourite", "Dig down to the Butters.", g => g.Act > 0 || g.LayerSeen(2)),
            M("blue", "Laughs Too Loud", "Dig down to the Bluebells.", g => g.Act > 0 || g.LayerSeen(4)),
            M("aurora", "Very, Very Happy", "Dig down to the Auroras.", g => g.Act > 1 || g.LayerSeen(9)),
            M("hush", "Facing the Other Way", "Dig down to the Hushes.", g => g.LayerSeen(12)),
            M("first14", "Where to Stand", "Dig down to the Firstlights.", g => g.LayerSeen(13)),
            M("lido", "No Running, No Diving", "Empty the Lido.", g => g.ActTaken[0] >= Defs.Acts[0].Total),
            M("harbour", "Low Tide", "Empty the Harbour.", g => g.ActTaken[1] >= Defs.Acts[1].Total),
            M("sea", "A Hundred Million", "Empty the Quiet Sea.", g => g.ActTaken[2] >= Defs.Acts[2].Total),
            M("end", "And One", "Put the last star back.", g => g.Finished),
            M("one", "Astronomer", "Complete a constellation.", g => { for (int c = 0; c < Defs.Constellations.Length; c++) if (Whole(g, c)) return true; return false; }),
            M("sky0", "Summer Sky", "Complete every constellation in the Lido.", g => WholeAct(g, 0)),
            M("sky1", "Autumn Sky", "Complete every constellation in the Harbour.", g => WholeAct(g, 1)),
            M("sky2", "Winter Sky", "Complete every constellation in the Quiet Sea.", g => WholeAct(g, 2)),
            M("pole", "True North", "Feed the Pole Star ten times.", g => g.Pole >= 10),
            M("pole2", "Truer North", "Feed the Pole Star twenty-five times.", g => g.Pole >= 25),
            M("owls", "Parliament", "Hire all six owls.", g => g.CountOf(ItemKind.Owl) >= 6),
            M("lamps", "Festival", "Light all six paper lanterns.", g => g.CountOf(ItemKind.Lantern) >= 6),
            M("grams", "Full Orchestra", "Set all ten Gramophones playing.", g => g.CountOf(ItemKind.Gramophone) >= 10),
            M("wells", "All's Well", "Open every row of Moonwells.", g => g.CountOf(ItemKind.Well) >= 8),
            M("swarm", "Two Hundred and Fifty-Six", "Bring every firefly.", g => g.CountOf(ItemKind.Swarm) >= 3),
            M("bag", "There Was Always Room in It", "Carry Grandmother's Handbag.", g => g.BagBase >= 12_000_000),
            M("keep10", "Magpie", "Collect ten keepsakes.", g => g.CountOf(ItemKind.Keepsake) >= 10),
            M("keep48", "Museum of Saltlamp", "Collect every keepsake.", g => g.CountOf(ItemKind.Keepsake) >= 48),
            M("wish1", "Somebody Heard", "Open a wish.", g => g.Wishes >= 1),
            M("wish25", "Drawers and Drawers", "Open 25 wishes.", g => g.Wishes >= 25),
            M("wishall", "They Only Ever Wanted Somebody to Hear", "Open every wish.", Jars),
            M("names", "On First-Name Terms", "Find all twelve Named Stars.", g => g.Found.Count >= 12),
            M("rich", "Not Been Using It", "Earn a billion Shine.", g => g.Earned >= 1e9),
            M("encore", "Same Time Tomorrow", "Begin another night.", g => g.Encore >= 1),
        };

        // ------------------------------------------------------------------ wishes, in the order they turn up
        public static readonly string[] Wishes =
        {
            // lido (14)
            "I wish for a dog. Any size. — Bea, 7", "Let it be sunny for the regatta.", "I wish Pomfrey would do the green ones again.", "I wish I could do a cartwheel in front of everybody.",
            "A dog please. A small one is fine. — Bea, 7 and a half", "I wish he'd ask me to dance. I'm standing right here.", "Wish I'd asked her to dance. She was standing right there.", "I wish the diving board was lower.",
            "I wish the diving board was higher.", "Please let me find my other sock.", "I don't need anything. I just like saying hello.", "I wish for a very quiet dog that nobody would notice. — Bea, 8",
            "I wish my brother would come home from sea.", "Bigger wings. — T.",
            // harbour (36)
            "I wish the boat would start.", "Home from sea. Nobody's in. I wish I'd written ahead.", "He's home. He's HOME. Never mind the last one.", "I wish I knew what to say at the funeral.", "I wish I could whistle.",
            "I WISH I COULD UN-WISH THE WHISTLING. — his wife", "Let the exam be about the bit I read.", "I wish I had read any of it.", "I found a dog. He was under the pier. He's mine. THANK YOU. — Bea, 8", "I wish for a longer weekend.",
            "I asked her to dance.", "He asked me to dance!!", "I wish my knee would tell me about the weather more politely.", "I wish the herring luck. They'll need it.", "Let the baby sleep. Let anybody sleep.",
            "I wish to be taller than Colin.", "I wish to be taller than Colin's new shoes.", "Make the light in her window come on.", "I wish I hadn't said it like that.", "I wish I'd said it sooner, but I'm glad I said it.",
            "I wish they sold the smell of rain.", "His name is Biscuit. He's not quiet at all. — Bea, 9", "Let it be benign.", "It was benign. I don't know who to tell. So, you.", "I wish for one more summer at the lido.",
            "I wish my daughter would sleep in the day like a normal moth. — V.", "I wish Dad would let me fix the big light. — T.", "I wish someone would invent a machine that dries wings.", "I wish I'd kept her letters.", "I kept your letters.",
            "We're getting married. We don't wish for anything. We just thought you'd like to know.", "I wish for a slightly better hat.", "I wish the sea weren't so loud when you can't sleep.", "I wish everyone would stop asking if I'm all right.", "Nobody's asked if I'm all right.",
            "Evening, you. Nothing tonight. Just checking you're up. — W.",
            // quiet sea (24)
            "I wish I could see the bottom of the sea.", "I wish the war would stop for a day so we could all have a proper sleep.", "It stopped.", "Biscuit is poorly. Please. — Bea, 21", "He had a good long go of it. Thank you for lending him. — Bea, 21",
            "Let me get there in time.", "I got there in time.", "I wish I'd been kinder to the boy who drew stars.", "I still draw them.", "Is it all right to be happy again? I keep looking round for somebody to ask.",
            "It's all right. Someone down here thinks it's all right.", "I wish for snow.", "I wish for my mother's soup.", "I made the soup. It wasn't the same. It was good, though.", "I wish I knew how it ends.",
            "I wish it didn't.", "Little one stayed up to see you tonight. Waved with both hands. You'd have laughed. — W.", "The doctor's got cold hands and a long face. I'd not worry about it, if I were you. — W.", "I can see you got the tide to wave back. Soft old thing. — W.", "If the lamp's late one night, don't fret. — W.",
            "Somebody'll be along. Somebody always is. — W.", "I wish her a bit of company. — W.", "I've left them my coat. It's miles too big. They'll grow. — W.", "Goodnight, you. — W.",
        };
    }
}
