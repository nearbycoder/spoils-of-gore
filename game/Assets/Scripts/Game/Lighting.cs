using Spoils.Core; using UnityEngine;
namespace Spoils
{
    /// <summary>Feeds the shaders: one hard key light, one flat shadow colour, eight lamps, and a skyline that lights up as the shells arrive.</summary>
    public sealed class Lighting : MonoBehaviour
    {
        public static Lighting I; Light sun; Material sky; readonly Vector4[] lampPos = new Vector4[8], lampCol = new Vector4[8]; public readonly System.Collections.Generic.List<(Vector3 p, float r, Color c)> Lamps = new System.Collections.Generic.List<(Vector3, float, Color)>();
        public float Shown, Dawn, Party; Transform eye; public Vector3 KeyDir; Vector3 disc;
        /// <summary>Where the city is, seen from anywhere: roughly down the barrel of the gun.</summary>
        public static Vector3 City(float az = .1f, float up = 14, float dist = 420) => new Vector3(Mathf.Sin(az) * dist, up, Mathf.Cos(az) * dist);
        static Color Hex(uint c) => new Color((c >> 16 & 255) / 255f, (c >> 8 & 255) / 255f, (c & 255) / 255f).linear;
        sealed class Look { public uint Top, Mid, Low, Smoke, City, Disc, Disc2, Key, Shade, Under; public float KeyK, Size, Fog, Night; public Vector3 Dir, Disc3; }
        static readonly Look[] Looks =
        {
            // The Mint: a cold clear night, one enormous moon
            new Look { Top = 0x0B0F1A, Mid = 0x14213A, Low = 0x2E4A63, Smoke = 0x0E1522, City = 0x080B14, Disc = 0xF4E7C4, Disc2 = 0xC9B78E, Key = 0xFFF0CF, Shade = 0x26344F, Under = 0x121A2C, KeyK = 1.02f, Size = .135f, Fog = .0050f, Night = 1, Dir = new Vector3(-.46f, .62f, -.42f), Disc3 = new Vector3(-.34f, .34f, .86f) },
            // The Dry Dock: a filthy yellow evening
            new Look { Top = 0x5C4420, Mid = 0xA8761F, Low = 0xE8B23C, Smoke = 0x3C2B1A, City = 0x1D1413, Disc = 0xFFF3C0, Disc2 = 0xFFD257, Key = 0xFFE3A0, Shade = 0x4C3340, Under = 0x24171F, KeyK = 1.08f, Size = .105f, Fog = .0042f, Night = 0, Dir = new Vector3(.56f, .50f, -.40f), Disc3 = new Vector3(.52f, .17f, .84f) },
            // No Man's Land: the whole sky is on fire
            new Look { Top = 0x3A0F1C, Mid = 0x8E1F20, Low = 0xF0632A, Smoke = 0x1C0A10, City = 0x120709, Disc = 0xFFE9A8, Disc2 = 0xFF9A3C, Key = 0xFFD9A8, Shade = 0x4A2230, Under = 0x210E18, KeyK = 1.08f, Size = .22f, Fog = .0030f, Night = 0, Dir = new Vector3(-.42f, .54f, -.50f), Disc3 = new Vector3(.20f, .10f, .97f) },
        };
        // The morning after: what the ending fades to
        static readonly Look After = new Look { Top = 0x3E8FB0, Mid = 0x86C4C4, Low = 0xFBE3A6, Smoke = 0xE9C9A6, City = 0x2C3A4A, Disc = 0xFFF6D8, Disc2 = 0xFFD27A, Key = 0xFFF1D0, Shade = 0x5B5E78, Under = 0x33344A, KeyK = 1.12f, Size = .16f, Fog = .0030f, Night = 0, Dir = Looks[2].Dir, Disc3 = new Vector3(.20f, .16f, .96f) };
        public void Init(Transform cam)
        {
            I = this; eye = cam; sun = new GameObject("Key light").AddComponent<Light>(); sun.type = LightType.Directional; sun.shadows = LightShadows.Soft; sun.shadowStrength = 1; sun.shadowBias = .06f; sun.shadowNormalBias = .4f;
            sky = new Material(Shader.Find("Spoils/Sky")); RenderSettings.skybox = sky; RenderSettings.fog = false; RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat; RenderSettings.ambientLight = Color.black; RenderSettings.sun = sun;
        }
        static float Lit(GameState g) => g.Finished ? 1 : .015f + .93f * Mathf.Pow((float)g.Progress, .42f);
        public void Snap(GameState g) => Shown = Lit(g);
        public void Tick(GameState g, float dt)
        {
            Shown = Mathf.Lerp(Shown, Lit(g), 1 - Mathf.Exp(-dt * .8f)); var a = Looks[g.Act]; float d = Dawn; Color C(uint x, uint y) => d > 0 ? Color.Lerp(Hex(x), Hex(y), d) : Hex(x); KeyDir = a.Dir.normalized; disc = Vector3.Lerp(a.Disc3, After.Disc3, d);
            Shader.SetGlobalVector("_MoonDir", KeyDir); Shader.SetGlobalVector("_MoonCol", C(a.Key, After.Key) * Mathf.Lerp(a.KeyK, After.KeyK, d)); Shader.SetGlobalVector("_AmbTop", C(a.Shade, After.Shade)); Shader.SetGlobalVector("_AmbBot", C(a.Under, After.Under));
            var low = C(a.Low, After.Low); var mid = C(a.Mid, After.Mid); Shader.SetGlobalVector("_SkyLow", low); Shader.SetGlobalVector("_SkyMid", mid); Shader.SetGlobalVector("_SkyTop", C(a.Top, After.Top)); Shader.SetGlobalVector("_SkyFill", new Vector4(0, 0, 0, Shown)); Shader.SetGlobalVector("_SkySmoke", C(a.Smoke, After.Smoke));
            var city = C(a.City, After.City); city.a = a.Night * (1 - d); Shader.SetGlobalVector("_SkyCity", city); Shader.SetGlobalVector("_DiscAt", new Vector4(disc.x, disc.y, disc.z, Mathf.Lerp(a.Size, After.Size, d))); Shader.SetGlobalVector("_DiscCol", C(a.Disc, After.Disc) * 1.05f); Shader.SetGlobalVector("_DiscCol2", C(a.Disc2, After.Disc2)); Shader.SetGlobalVector("_Party", new Vector4(Party, 0, 0, 0));
            Shader.SetGlobalVector("_FogCol", Color.Lerp(low, mid, .35f) * .8f); Shader.SetGlobalVector("_FogCol2", mid); Shader.SetGlobalVector("_FogParams", new Vector4(a.Fog, g.Act == 2 ? 34 : 24, .90f, 0));
            Shader.SetGlobalFloat("_Ink", Settings.Quality == 0 ? 1.5f : 2.3f * Mathf.Max(.75f, Screen.height / 1000f)); sun.transform.rotation = Quaternion.LookRotation(-KeyDir); sun.intensity = 1; sun.color = Color.white;
            // the eight lamps nearest the player
            var e = eye.position; Lamps.Sort((p, q) => ((p.p - e).sqrMagnitude - p.r * p.r).CompareTo((q.p - e).sqrMagnitude - q.r * q.r));
            for (int i = 0; i < 8; i++) { if (i < Lamps.Count) { var l = Lamps[i]; lampPos[i] = new Vector4(l.p.x, l.p.y, l.p.z, l.r); lampCol[i] = l.c; } else { lampPos[i] = new Vector4(0, -999, 0, .01f); lampCol[i] = Vector4.zero; } }
            Shader.SetGlobalVectorArray("_LampPos", lampPos); Shader.SetGlobalVectorArray("_LampCol", lampCol);
        }
        public void AddLamp(Vector3 p, float r = 9, float k = 1.0f, uint c = 0xFFC060) => Lamps.Add((p, r, Hex(c) * k));
    }
}
