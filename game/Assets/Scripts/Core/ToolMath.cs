using System;

namespace Spoils.Core
{
    /// <summary>Turns stats into digging numbers. Shared by the game and the pacing bot, so tuning can be trusted.</summary>
    public static class ToolMath
    {
        public struct Bite { public double Amount, Interval; public float Radius; public double Rate => Amount / Interval; }

        public static Bite Of(GameState g, string tool, double frenzy = 0, double charge = 1, double spin = 1, bool plugged = true)
        {
            double sp = g[Stat.ToolSpeed] * (1 + frenzy); var b = new Bite();
            switch (tool)
            {
                case "hands": b.Amount = g[Stat.HandsGrab]; b.Interval = .45 / (g[Stat.HandsSpeed] * sp); b.Radius = .35f; break;
                case "helmet": b.Amount = g[Stat.HelmetGrab] * (1 + g[Stat.HelmetTwin]); b.Interval = .5 / (g[Stat.HelmetSpeed] * sp); b.Radius = .5f; break;
                case "sack": b.Amount = g[Stat.SackGrab] * (1 + (g[Stat.SackStuff] - 1) * charge); b.Interval = (.55 + .45 * charge) / (g[Stat.SackSpeed] * sp); b.Radius = .7f; break;
                case "vent": b.Interval = .1; b.Amount = g[Stat.VentRate] * (1 + g[Stat.VentSpin] * spin) * sp * .1; b.Radius = (float)g[Stat.VentWidth]; break;
                case "turbine": b.Interval = .1; b.Amount = g[Stat.TurbineRate] * sp * .1; b.Radius = (float)g[Stat.TurbineWidth]; break;
                case "net": b.Interval = 5.2 / (g[Stat.NetSpeed] * sp); b.Amount = g[Stat.NetHaul] * (1 + g[Stat.NetDrag]); b.Radius = (float)g[Stat.NetWidth]; break;
                case "mortar": b.Interval = 4.6 / (g[Stat.MortarSpeed] * sp); b.Amount = g[Stat.MortarHaul]; b.Radius = (float)g[Stat.MortarWidth]; break;
                case "pipe": b.Interval = .1; b.Amount = g[Stat.PipeRate] * (plugged ? 1 : g[Stat.PipeLoose]) * sp * .1; b.Radius = (float)g[Stat.PipeWidth]; break;
                case "flare": b.Interval = .1; b.Amount = g.SquadronSize * g[Stat.GnatRate] * g[Stat.ToolSpeed] * .1; b.Radius = (float)g[Stat.GnatRadius]; break;
            }
            return b;
        }
        public const double CrowPeriod = 4;
        /// <summary>One crow's haul per swoop. Crows scale with whatever you are holding.</summary>
        public static double CrowHaul(GameState g, double toolRate, bool triple) => Math.Max(3, toolRate * g[Stat.CrowPower] * CrowPeriod) * (triple ? 3 : 1);
        public static double CrowInterval(GameState g) => CrowPeriod / g[Stat.CrowSpeed];
        public static double DredgeRate(GameState g) => g[Stat.DredgeRate];
        public static double BalloonTrip(GameState g, double metres) => metres * 2 / g[Stat.BalloonSpeed];
        public static double BalloonRest(GameState g) => Math.Max(2, g[Stat.BalloonRest]);
    }
}
