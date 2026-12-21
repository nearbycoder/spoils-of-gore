using System; using System.Collections; using System.IO; using Spoils.Core; using UnityEngine;
namespace Spoils
{
    /// <summary>Drives the game without hands, for screenshots and soak tests: -qa &lt;script&gt; -out &lt;dir&gt;.</summary>
    public sealed class QA : MonoBehaviour
    {
        public static bool NoSave; static string script, dir; Game g; RenderTexture rt; int shot;
        static string Arg(string n) { var a = Environment.GetCommandLineArgs(); int i = Array.IndexOf(a, n); return i >= 0 && i + 1 < a.Length ? a[i + 1] : null; }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)] static void Boot() { if (Application.platform == RuntimePlatform.WebGLPlayer || Application.isMobilePlatform) return; script = Arg("-qa"); if (script == null) return; dir = Arg("-out") ?? "."; NoSave = true; Inputs.Fake = true; AudioListener.volume = 0; }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)] static void Begin() { if (script != null) new GameObject("QA").AddComponent<QA>(); }
        IEnumerator Start()
        {
            g = Game.I; int w = int.Parse(Arg("-w") ?? "1600"), h = int.Parse(Arg("-h") ?? "900"); rt = new RenderTexture(w, h, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB); rt.Create(); g.Player.Cam.targetTexture = rt; g.Hud.Target(rt); QualitySettings.vSyncCount = 0; Application.targetFrameRate = 60; yield return null;
            foreach (var raw in File.ReadAllLines(script)) { var line = raw.Trim(); if (line.Length == 0 || line[0] == '#') continue; var a = line.Split(' '); yield return Do(a); }
            Debug.Log("QA done"); Application.Quit(0);
        }
        /// <summary>Batch mode never draws interface, so ask the UI system directly. Test builds only.</summary>
        static void Panels()
        {
            var asm = typeof(UnityEngine.UIElements.UIDocument).Assembly; foreach (var n in new[] { "UpdatePanels", "RepaintPanels", "RenderOffscreenPanels" }) { var hit = false; foreach (var tn in new[] { "UnityEngine.UIElements.UIElementsRuntimeUtility", "UnityEngine.UIElements.UIElementsRuntimeUtilityNative" }) { var ty = asm.GetType(tn); if (ty == null) continue; foreach (var m in ty.GetMethods(System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public)) if (m.Name == n && !hit) { var ps = m.GetParameters(); try { m.Invoke(null, ps.Length == 0 ? null : ps.Length == 1 && ps[0].ParameterType == typeof(bool) ? new object[] { false } : new object[ps.Length]); hit = true; } catch (Exception e) { Debug.Log("QA panel " + n + " " + (e.InnerException ?? e).Message); } } } if (!hit) Debug.Log("QA panel method missing: " + n); }
        }
        static float F(string s) => float.Parse(s, System.Globalization.CultureInfo.InvariantCulture);
        void Snap(string file)
        {
            if (Application.isBatchMode) { g.Player.Cam.Render(); Panels(); } var old = RenderTexture.active; RenderTexture.active = rt; var t = new Texture2D(rt.width, rt.height, TextureFormat.RGB24, false); t.ReadPixels(new Rect(0, 0, rt.width, rt.height), 0, 0); t.Apply(); RenderTexture.active = old; File.WriteAllBytes(Path.Combine(dir, file), file.EndsWith("jpg") ? t.EncodeToJPG(93) : t.EncodeToPNG()); Destroy(t);
        }
        IEnumerator Do(string[] a)
        {
            var S = g.S; switch (a[0])
            {
                case "wait": yield return new WaitForSeconds(F(a[1])); break;
                case "begin": g.Begin(true); yield return new WaitForSeconds(2.6f); break;
                case "act": { g.S.EnterAct(int.Parse(a[1])); for (int i = 0; i < S.Act; i++) S.ActTaken[i] = Defs.Acts[i].Total; g.SendMessage("EnterWorld"); g.Mode = Mode.Play; g.Hud.HideTitle(); yield return null; break; }
                case "pos": { var p = new Vector3(F(a[1]), 0, F(a[2])); p.y = g.World.GroundAt(p.x, p.z) + (a.Length > 5 ? F(a[5]) : 0); g.Player.Place(p, F(a[3])); g.Player.Pitch = F(a[4]); break; }
                case "give": { foreach (var i in Defs.Items) if (a.Length < 2 || a[1] == "all" && i.Act <= S.Act || Array.IndexOf(a, i.Id) > 0) S.Owned.Add(i.Id); S.Recompute(); break; }
                case "burst": g.Gore.Burst(g.Player.Feet + g.Player.Cam.transform.forward * F(a[1]) + Vector3.up * .5f, F(a[2]), 12); break; case "cash": S.Cash += double.Parse(a[1]); break; case "stitches": S.Stitches += int.Parse(a[1]); break;
                case "cut": { int n = int.Parse(a[1]); while (n-- > 0) { bool did = false; for (int c = 0; c < Defs.Organs.Length && !did; c++) for (int k = 0; k < Defs.Organs[c].Nodes.Length; k++) if (!S.IsCut(c, k) && S.Reachable(c, k)) { S.Stitches += Defs.Organs[c].Nodes[k].Cost; S.CutNode(c, k); did = true; break; } if (!did) break; } break; }
                case "tool": S.Tool = a[1]; break; case "dig": Inputs.FakeDig = a[1] == "1"; break; case "move": Inputs.FakeMove = new Vector2(F(a[1]), F(a[2])); break;
                case "take": { double want = F(a[1]) * S.Pile.Total; var got = new long[Defs.KindCount]; var r = new System.Random(3); int guard = 0; while (S.Pile.Taken < want && guard++ < 400000) if (S.Pile.FindShells(r, out var x, out var z)) S.DigToSky(x, z, S.Pile.Act.Cell * 6, S.Pile.Total / 3000.0, got, out _); break; }
                case "open": g.Hud.Open(a[1]); yield return new WaitForSeconds(.6f); break; case "close": g.Hud.CloseScreen(true); yield return new WaitForSeconds(.4f); break;
                case "use": Inputs.TouchUse = true; yield return null; yield return null; break; case "lift": Inputs.TouchLift = true; yield return null; break;
                case "beat": foreach (var b in Story.Beats) if (b.Id == a[1]) { g.Teller.Clear(); g.Teller.Say(b.Lines); } break; case "nostory": foreach (var b in Story.Beats) S.Beats.Add(b.Id); g.Teller.Clear(); break;
                case "film": { Time.captureFramerate = 30; int fr = (int)(F(a[2]) * 30); for (int i = 0; i < fr; i++) { if (a.Length > 3) Inputs.TouchLook = new Vector2(F(a[3]), F(a[4])); yield return new WaitForEndOfFrame(); Snap($"{a[1]}_{i:0000}.jpg"); yield return null; } Time.captureFramerate = 0; break; }
                case "hud": g.Hud.gameObject.GetComponent<UnityEngine.UIElements.UIDocument>().rootVisualElement.style.opacity = F(a[1]); break;
                case "goto": foreach (var st in g.World.Stations) if (st.Id == a[1]) g.Player.Place(new Vector3(st.At.x, g.World.GroundAt(st.At.x, st.At.z - 1.5f), st.At.z - 1.5f), 0); break;
                case "tour": g.Tour(); yield return new WaitForSeconds(3); break; case "touch": Inputs.Touching = a[1] == "1"; break; case "loadgun": if (a.Length > 1) { double n = double.Parse(a[1]); for (int k = 0; k < 5; k++) S.Bag[Defs.Acts[S.Act].FirstKind + Math.Min(k, Defs.Acts[S.Act].Kinds - 1)] += n / (1 + k * k * 2); S.BagCount = 0; foreach (var b in S.Bag) S.BagCount += b; } g.LoadGun(); break;
                case "roundtrip": { var j1 = JsonUtility.ToJson(S.ToSave()); var n = new GameState(); n.FromSave(JsonUtility.FromJson<SaveData>(j1)); var j2 = JsonUtility.ToJson(n.ToSave()); foreach (var f in typeof(SaveData).GetFields()) { string v1 = Str(f.GetValue(JsonUtility.FromJson<SaveData>(j1))), v2 = Str(f.GetValue(JsonUtility.FromJson<SaveData>(j2))); if (v1 != v2) Debug.Log($"QA field {f.Name} changes on reload ({v1.Length} chars)"); } string Str(object v) => v is Array ar ? string.Join(",", System.Linq.Enumerable.Cast<object>(ar)) : v is IEnumerable en && !(v is string) ? string.Join(",", System.Linq.Enumerable.Cast<object>(en)) : "" + v; double e = 0; for (int i = 0; i < S.Pile.Height.Length; i++) e = Math.Max(e, Math.Abs(S.Pile.Height[i] - n.Pile.Height[i])); Debug.Log($"QA save {j1.Length / 1024} KB, same {j1 == j2}, worst height error {e:0.0000} m, left {S.Pile.Remaining} / {n.Pile.Remaining}"); break; }
                case "tab": g.Hud.Tab(int.Parse(a[1])); yield return new WaitForSeconds(.3f); break;
                case "gore": Gore.On = a[1] == "1"; Gore.I.Paint(); break;
                case "stiff": { var p = g.World.StiffById[int.Parse(a[1])].position + new Vector3(-.9f, 0, -2.1f); p.y = g.World.GroundAt(p.x, p.z); g.Player.Place(p, 23); g.Player.Pitch = 2; break; }
                case "speed": Time.timeScale = F(a[1]); break; case "call": g.Hud.SendMessage(a[1]); yield return new WaitForSeconds(.4f); break; case "finish": S.Beats.Add("landdone"); break; case "game": g.SendMessage(a[1]); break;
                case "bloom": { FindAnyObjectByType<UnityEngine.Rendering.Volume>().profile.TryGet<UnityEngine.Rendering.Universal.Bloom>(out var bb); bb.intensity.value = F(a[1]); bb.threshold.value = F(a[2]); break; } case "look": { var st = UnityEngine.Rendering.VolumeManager.instance.stack; Debug.Log("QA bloom " + st.GetComponent<UnityEngine.Rendering.Universal.Bloom>().intensity.value + " post " + UnityEngine.Rendering.Universal.CameraExtensions.GetUniversalAdditionalCameraData(g.Player.Cam).renderPostProcessing + " hdr " + g.Player.Cam.allowHDR + " rp " + UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline + " vols " + FindObjectsByType<UnityEngine.Rendering.Volume>().Length); break; } case "stats": Debug.Log($"QA {S.PlayTime:0}s act {S.Act} taken {S.Pile.Taken} bag {S.BagCount} cash {S.Cash:0} stitches {S.Stitches} fps {1 / Time.smoothDeltaTime:0} ms {Time.smoothDeltaTime * 1000:0.0}"); break;
                case "shot": yield return new WaitForEndOfFrame(); Snap((a.Length > 1 ? a[1] : "s" + shot++) + ".png"); break;
                default: Debug.LogError("QA? " + a[0]); break;
            }
        }
    }
}
