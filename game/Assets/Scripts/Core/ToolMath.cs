using System;

namespace NightFell.Core
{
    /// <summary>Turns stats into digging numbers. Shared by the game and the pacing bot, so tuning can be trusted.</summary>
    public static class ToolMath
    {
        public struct Bite { public double Amount, Interval; public float Radius; public double Rate => Amount / Interval; }

        public static Bite Of(GameState g, string tool, double hum = 0, double charge = 1, double spin = 1, bool plugged = true)
        {
            double sp = g[Stat.ToolSpeed] * (1 + hum); var b = new Bite();
            switch (tool)
            {
                case "hands": b.Amount = g[Stat.HandsGrab]; b.Interval = .45 / (g[Stat.HandsSpeed] * sp); b.Radius = .35f; break;
                case "scoop": b.Amount = g[Stat.ScoopGrab] * (1 + g[Stat.ScoopTwin]); b.Interval = .5 / (g[Stat.ScoopSpeed] * sp); b.Radius = .5f; break;
                case "case": b.Amount = g[Stat.CaseGrab] * (1 + (g[Stat.CaseStuff] - 1) * charge); b.Interval = (.55 + .45 * charge) / (g[Stat.CaseSpeed] * sp); b.Radius = .7f; break;
                case "vac": b.Interval = .1; b.Amount = g[Stat.VacRate] * (1 + g[Stat.VacSpin] * spin) * sp * .1; b.Radius = (float)g[Stat.VacWidth]; break;
                case "cyc": b.Interval = .1; b.Amount = g[Stat.CycRate] * sp * .1; b.Radius = (float)g[Stat.CycWidth]; break;
                case "net": b.Interval = 5.2 / (g[Stat.NetSpeed] * sp); b.Amount = g[Stat.NetHaul] * (1 + g[Stat.NetDrag]); b.Radius = (float)g[Stat.NetWidth]; break;
                case "cannon": b.Interval = 4.6 / (g[Stat.CannonSpeed] * sp); b.Amount = g[Stat.CannonHaul]; b.Radius = (float)g[Stat.CannonWidth]; break;
                case "straw": b.Interval = .1; b.Amount = g[Stat.StrawRate] * (plugged ? 1 : g[Stat.StrawLoose]) * sp * .1; b.Radius = (float)g[Stat.StrawWidth]; break;
                case "lantern": b.Interval = .1; b.Amount = g.SwarmSize * g[Stat.FlyRate] * g[Stat.ToolSpeed] * .1; b.Radius = (float)g[Stat.FlyRadius]; break;
            }
            return b;
        }
        public const double OwlPeriod = 4;
        /// <summary>One owl's haul per swoop. Owls scale with whatever you are holding.</summary>
        public static double OwlHaul(GameState g, double toolRate, bool triple) => Math.Max(3, toolRate * g[Stat.OwlPower] * OwlPeriod) * (triple ? 3 : 1);
        public static double OwlInterval(GameState g) => OwlPeriod / g[Stat.OwlSpeed];
        public static double GramRate(GameState g) => g[Stat.GramRate];
        public static double LampTrip(GameState g, double metres) => metres * 2 / g[Stat.LampSpeed];
        public static double LampRest(GameState g) => Math.Max(2, g[Stat.LampRest]);
    }
}
