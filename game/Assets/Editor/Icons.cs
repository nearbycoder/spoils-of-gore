using System; using System.Collections.Generic; using System.IO; using Spoils.Core; using UnityEditor; using UnityEditor.SceneManagement; using UnityEngine; using UnityEngine.Rendering; using UnityEngine.Rendering.Universal;
namespace Spoils
{
    /// <summary>Photographs every model the shop sells, in the game's own ink. `tools/unity.sh Icons.Run` writes Resources/Icons.</summary>
    public static class Icons
    {
        static int Size = 192; const int Over = 4; const string Out = "Assets/Resources/Icons/";
        static Camera cam; static RenderTexture rt; static Material paint;
        [MenuItem("Spoils/Photograph icons")] public static void Run()
        {
            Stage(); int n = 0; Shoot("hands", "Assets/Resources/Models/tool_hands.fbx", 0, 60); // the first photograph is taken before the shader globals land, so it is thrown away
            string M(string s) => "Assets/Resources/Models/" + s + ".fbx"; string S(string s) => "Assets/Art/Shelf/" + s + ".fbx";
            foreach (var t in Defs.Tools) n += Shoot(t.Id, M("tool_" + t.Id), t.Id == "hands" ? 170 : t.Id == "flare" || t.Id == "vent" || t.Id == "turbine" || t.Id == "mortar" ? 118 : 215, t.Id == "hands" ? 62 : 24);
            for (int i = 0; i < 25; i++) n += Shoot("bag" + i, S("bag" + i), 24, 14); for (int i = 0; i < 48; i++) n += Shoot("keep" + i, S("keep" + i), 24, 14);
            n += Shoot("crow", M("crow"), 40, 14); n += Shoot("balloon", M("balloon"), 30, 4); n += Shoot("dredge", M("dredge"), 30, 10); n += Shoot("shaft", M("shaft"), 30, 12); n += Shoot("squadron", M("gnat"), 36, 26);
            for (int i = 0; i < 12; i++) n += Shoot("part_" + i, M("part_" + i), 28, 12);
            foreach (var w in new[] { "colonel", "dray", "juno", "general" }) n += Shoot("face_" + w, M(w), 16, 4, w == "colonel" ? 1 : w == "general" ? 1 : .36f);
            PileView.Warm(); for (int k = 0; k < Defs.KindCount; k++) n += Shell(k); Hole(); n++;
            RenderTexture.active = null; AssetDatabase.Refresh(); Debug.Log("BUILD icons: " + n);
        }
        static void Stage()
        {
            if (SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null) throw new Exception("needs a GPU: run without -nographics");
            Directory.CreateDirectory(Out); EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            paint = new Material(Shader.Find("Spoils/Paint")); paint.SetFloat("_Near", 1); paint.SetFloat("_Glow", 1.5f);
            cam = new GameObject("Camera").AddComponent<Camera>(); cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = Color.clear; cam.fieldOfView = 24; cam.nearClipPlane = .05f; cam.farClipPlane = 60; var d = cam.gameObject.AddComponent<UniversalAdditionalCameraData>(); d.renderPostProcessing = false; d.renderShadows = false;
            rt = new RenderTexture(Size * Over, Size * Over, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB); cam.targetTexture = rt;
        }
        /// <summary>The Colonel, large, for the app icon. art/appicon.py puts the rest of the picture behind him.</summary>
        public static void App() { Size = 768; try { Stage(); Directory.CreateDirectory("Assets/Art/Icon"); Shoot("hands", "Assets/Resources/Models/tool_hands.fbx", 0, 60); File.Delete(Out + "hands.png"); inkScale = 2.6f; Shoot("app", "Assets/Resources/Models/colonel.fbx", 16, 3); File.Copy(Out + "app.png", "Assets/Art/Icon/colonel.png", true); File.Delete(Out + "app.png"); } finally { Size = 192; inkScale = 1; } Run(); }
        static float inkScale = 1;
        static void Light()
        {
            Shader.SetGlobalVector("_MoonDir", new Vector3(-.45f, .62f, .64f).normalized); Shader.SetGlobalVector("_MoonCol", new Vector4(1.0f, .94f, .82f, 0) * .92f); Shader.SetGlobalVector("_AmbTop", new Vector4(.24f, .25f, .33f, 0)); Shader.SetGlobalVector("_AmbBot", new Vector4(.13f, .11f, .17f, 0)); Shader.SetGlobalVector("_FogParams", Vector4.zero); Shader.SetGlobalVectorArray("_LampPos", new Vector4[8]); Shader.SetGlobalVectorArray("_LampCol", new Vector4[8]); Shader.SetGlobalFloat("_Ink", 3.1f * Over * inkScale);
        }
        /// <param name="top">how much of the model, from the top down, to keep in frame</param>
        static int Shoot(string id, string path, float yaw, float pitch, float top = 1)
        {
            var src = AssetDatabase.LoadAssetAtPath<GameObject>(path); if (!src) { Debug.LogError("no model for icon " + id + " at " + path); return 0; }
            var g = (GameObject)UnityEngine.Object.Instantiate(src); foreach (var r in g.GetComponentsInChildren<Renderer>()) r.sharedMaterial = paint; Frame(g, yaw, pitch, top); Snap(id); UnityEngine.Object.DestroyImmediate(g); return 1;
        }
        static int Shell(int k)
        {
            var g = new GameObject("shell"); g.AddComponent<MeshFilter>().sharedMesh = PileView.KindMesh(k); var m = new Material(Shader.Find("Spoils/ShellFly")); m.SetFloat("_Kind", k); g.AddComponent<MeshRenderer>().sharedMaterial = m; g.transform.rotation = Quaternion.Euler(0, 24, 48); Frame(g, 24, 12, 1); Snap("shell_" + k, 10); UnityEngine.Object.DestroyImmediate(g); return 1;
        }
        static void Frame(GameObject g, float yaw, float pitch, float top)
        {
            var rot = Quaternion.Euler(pitch, 180 + yaw, 0); cam.transform.rotation = rot; var inv = Quaternion.Inverse(rot); var pts = new List<Vector3>(); float hi = -1e9f, lo = 1e9f;
            foreach (var f in g.GetComponentsInChildren<MeshFilter>()) foreach (var v in f.sharedMesh.vertices) { var w = f.transform.TransformPoint(v); pts.Add(w); hi = Mathf.Max(hi, w.y); lo = Mathf.Min(lo, w.y); }
            float cut = hi - (hi - lo) * top; Vector3 a = Vector3.one * 1e9f, b = -a; foreach (var w in pts) { if (w.y < cut) continue; var q = inv * w; a = Vector3.Min(a, q); b = Vector3.Max(b, q); }
            var c = (a + b) * .5f; float r = Mathf.Max(b.x - a.x, b.y - a.y) * .5f * 1.12f; float dist = r / Mathf.Tan(cam.fieldOfView * .5f * Mathf.Deg2Rad) + (b.z - a.z) * .5f; cam.transform.position = rot * new Vector3(c.x, c.y, c.z - dist); cam.farClipPlane = dist * 3 + 10; cam.nearClipPlane = Mathf.Max(.01f, dist * .05f);
        }
        static void Snap(string id, int rim = 0)
        {
            Light(); var rq = new UniversalRenderPipeline.SingleCameraRequest { destination = rt }; RenderPipeline.SubmitRenderRequest(cam, rq);
            RenderTexture.active = rt; var big = new Texture2D(rt.width, rt.height, TextureFormat.RGBA32, false); big.ReadPixels(new Rect(0, 0, rt.width, rt.height), 0, 0); var px = big.GetPixels32(); if (rim > 0) Rim(px, rt.width, rim); Save(id, px); UnityEngine.Object.DestroyImmediate(big);
        }
        /// <summary>Loose shells have no ink hull of their own, so they get one here.</summary>
        static void Rim(Color32[] p, int w, int r) { var a = new bool[p.Length]; for (int i = 0; i < p.Length; i++) a[i] = p[i].a > 127; for (int y = 0; y < w; y++) for (int x = 0; x < w; x++) { if (a[y * w + x]) continue; bool hit = false; for (int k = 0; k < 24 && !hit; k++) { float q = k * Mathf.PI / 12; int u = x + Mathf.RoundToInt(Mathf.Cos(q) * r), v = y + Mathf.RoundToInt(Mathf.Sin(q) * r); hit = u >= 0 && v >= 0 && u < w && v < w && a[v * w + u]; } if (hit) p[y * w + x] = new Color32(8, 6, 10, 255); } }
        // The mask comes from colour: everything the shaders draw writes alpha 1.
        static void Save(string id, Color32[] p)
        {
            int w = Size * Over; var o = new Color32[Size * Size];
            for (int y = 0; y < Size; y++) for (int x = 0; x < Size; x++) { float r = 0, g = 0, b = 0, a = 0; for (int j = 0; j < Over; j++) for (int i = 0; i < Over; i++) { var c = p[(y * Over + j) * w + x * Over + i]; float k = c.a / 255f; r += c.r * k; g += c.g * k; b += c.b * k; a += k; } o[y * Size + x] = a < .01f ? new Color32(8, 6, 10, 0) : new Color32((byte)(r / a), (byte)(g / a), (byte)(b / a), (byte)(a / (Over * Over) * 255)); }
            var t = new Texture2D(Size, Size, TextureFormat.RGBA32, false); t.SetPixels32(o); File.WriteAllBytes(Out + id + ".png", t.EncodeToPNG()); UnityEngine.Object.DestroyImmediate(t);
        }
        /// <summary>The Hole in You has no model. It is a hole.</summary>
        static void Hole()
        {
            int w = Size * Over; var p = new Color32[w * w];
            for (int y = 0; y < w; y++) for (int x = 0; x < w; x++) { float u = (x + .5f) / w * 2 - 1, v = (y + .5f) / w * 2 - 1, a = Mathf.Atan2(v, u), r = Mathf.Sqrt(u * u + v * v), e = .62f + .05f * Mathf.Sin(a * 5) + .03f * Mathf.Sin(a * 11 + 1); Color32 c = default; if (r < e + .24f) c = new Color32(8, 6, 10, 255); if (r < e + .20f) c = new Color32(214, 160, 132, 255); if (r < e + .20f && u - v > .75f) c = new Color32(160, 104, 92, 255); if (r < e + .10f) c = new Color32(8, 6, 10, 255); if (r < e + .07f) c = new Color32(176, 16, 26, 255); if (r < e - .06f) c = new Color32(98, 6, 16, 255); if (r < e - .20f) c = new Color32(8, 4, 10, 255); if (Mathf.Abs(u + .1f) < .03f && Mathf.Abs(v - .06f) < .13f || Mathf.Abs(v - .06f) < .03f && Mathf.Abs(u + .1f) < .13f) c = new Color32(255, 214, 92, 255); p[y * w + x] = c; }
            Save("hole", p);
        }
    }
}
