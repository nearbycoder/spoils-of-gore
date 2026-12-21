using System; using System.Collections.Generic; using Spoils.Core; using UnityEngine; using UnityEngine.Rendering;
namespace Spoils
{
    /// <summary>Draws a PileField: a displaced skin plus camera-centred rings of individual shells, all placed on the GPU.</summary>
    public sealed class PileView : MonoBehaviour
    {
        const int Slots = 12, Levels = 4, Near = 8, Far = 5, Verts = Near * 18;   // eighteen vertices a side: base, case, nose, tip
        PileField pile; Texture2D heightTex, strataTex; static Texture2D shapeTex; static Mesh[] kindMesh; Material skin, shells; Mesh patch, patchFar; readonly List<(Mesh m, Bounds b)> tiles = new List<(Mesh, Bounds)>();
        readonly Matrix4x4[] batch = new Matrix4x4[500]; int batched; readonly Plane[] planes = new Plane[6]; float nextUpload; float[] pixels; Camera cam;
        public static float Detail = 1;
        [Serializable] sealed class Shape { public string name; public float half, r, mouth, nose, shoulder, neck; }
        [Serializable] sealed class Shapes { public Shape[] shells; }

        public static Color KindColor(int k) { uint c = Defs.Shells[k].Rgb; return new Color((c >> 16 & 255) / 255f, (c >> 8 & 255) / 255f, (c & 255) / 255f); }
        public static Mesh KindMesh(int k) { LoadShapes(); return kindMesh[k]; }

        static void LoadShapes()
        {
            if (shapeTex) return;
            // Row 0-27 the near shells, 28-55 the far ones; two rows each: position + how far along (0-1 case, 1-2 nose, 2-3 tip, below 0 the base), then normal.
            var s = JsonUtility.FromJson<Shapes>(Resources.Load<TextAsset>("shells").text).shells; const int Rows = 56; shapeTex = new Texture2D(Verts, Rows, TextureFormat.RGBAFloat, false, true) { filterMode = FilterMode.Point, name = "ShellShapes" };
            var px = new Color[Verts * Rows]; kindMesh = new Mesh[14];
            for (int lod = 0; lod < 2; lod++) for (int k = 0; k < 14; k++)
            {
                int sides = lod == 0 ? Near : Far, n = sides * 18, v = 0; var pos = new Vector3[n]; var nor = new Vector3[n]; var along = new Vector2[n]; var q = s[k]; float L = q.half * 2;
                var ring = new[] { (x: -q.half, r: q.r), (x: -q.half + L * q.mouth, r: q.r), (x: -q.half + L * q.shoulder, r: q.neck), (x: q.half, r: 0f) };
                Vector3 Round(int i) { float a = (i + .5f) * Mathf.PI * 2 / sides; return new Vector3(0, Mathf.Cos(a), Mathf.Sin(a)); }
                void Put(Vector3 p, Vector3 m, float u) { pos[v] = p; nor[v] = m.normalized; along[v++] = new Vector2(u, 0); }
                Vector3 Lean(int seg) { var a = ring[seg]; var b = ring[seg + 1]; return new Vector3(a.r - b.r, b.x - a.x, 0).normalized; }   // x: towards the tip, y: outwards
                Vector3 At(int seg, int i, float mix) { var a = Lean(seg); var b = Lean(Mathf.Min(2, seg + 1)); var l = Vector3.Lerp(a, b, mix); return Round(i) * l.y + Vector3.right * l.x; }
                for (int i = 0; i < sides; i++)
                {
                    Vector3 a = Round(i), b = Round(i + 1), X = Vector3.right; Vector3 P(int g, Vector3 d) => X * ring[g].x + d * ring[g].r;
                    Put(X * ring[0].x, -X, -1); Put(P(0, a), -X, 0); Put(P(0, b), -X, 0);
                    for (int g = 0; g < 2; g++) { float hi = g == 1 ? .5f : 0; Vector3 n0 = At(g, i, 0), n1 = At(g, i + 1, 0), t0 = At(g, i, hi), t1 = At(g, i + 1, hi); Put(P(g, a), n0, g); Put(P(g + 1, a), t0, g + 1); Put(P(g + 1, b), t1, g + 1); Put(P(g, a), n0, g); Put(P(g + 1, b), t1, g + 1); Put(P(g, b), n1, g); }
                    Put(P(2, a), At(1, i, .5f), 2); Put(X * ring[3].x, At(2, i, 0) + X * .6f, 3); Put(P(2, b), At(1, i + 1, .5f), 2);
                }
                for (int i = 0; i < n; i += 3) if (Vector3.Dot(Vector3.Cross(pos[i + 1] - pos[i], pos[i + 2] - pos[i]), nor[i] + nor[i + 1] + nor[i + 2]) < 0) { (pos[i + 1], pos[i + 2]) = (pos[i + 2], pos[i + 1]); (nor[i + 1], nor[i + 2]) = (nor[i + 2], nor[i + 1]); (along[i + 1], along[i + 2]) = (along[i + 2], along[i + 1]); }
                int row = (lod * 28 + k * 2) * Verts; for (int i = 0; i < n; i++) { px[row + i] = new Color(pos[i].x, pos[i].y, pos[i].z, along[i].x); px[row + Verts + i] = new Color(nor[i].x, nor[i].y, nor[i].z, 0); }
                if (lod > 0) continue; var idx = new int[n]; for (int i = 0; i < n; i++) idx[i] = i; kindMesh[k] = new Mesh { name = Defs.Shells[k].Name, vertices = pos, normals = nor, triangles = idx }; kindMesh[k].SetUVs(0, along);
            }
            shapeTex.SetPixels(px); shapeTex.Apply(false, true); Shader.SetGlobalTexture("_ShellShapes", shapeTex);
            Color Hex(uint c) => new Color((c >> 16 & 255) / 255f, (c >> 8 & 255) / 255f, (c & 255) / 255f).linear; var body = new Vector4[15]; var nose = new Vector4[15]; for (int k = 0; k < 14; k++) { body[k] = Hex(Defs.Shells[k].Case); nose[k] = Hex(Defs.Shells[k].Nose); }
            body[14] = nose[14] = new Color(.70f, .02f, .04f).linear; Shader.SetGlobalVectorArray("_KindCol", body); Shader.SetGlobalVectorArray("_KindNose", nose);
        }
        public static void Warm() => LoadShapes();

        public void Bind(PileField p, Camera c)
        {
            LoadShapes(); cam = c; pile = p; if (heightTex) Destroy(heightTex); if (strataTex) Destroy(strataTex); foreach (var t in tiles) Destroy(t.m); tiles.Clear();
            heightTex = new Texture2D(p.W, p.H, TextureFormat.RGFloat, false, true) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp }; strataTex = new Texture2D(p.W, p.H, TextureFormat.RGBAFloat, false, true) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp };
            var s = new Vector4[p.W * p.H]; for (int i = 0; i < s.Length; i++) s[i] = new Vector4(p.Top[i], p.Floor[i], p.Wobble[i], 0); strataTex.SetPixelData(s, 0); strataTex.Apply(false, true);
            Shader.SetGlobalTexture("_PileH", heightTex); Shader.SetGlobalTexture("_PileS", strataTex); Shader.SetGlobalVector("_PileSize", new Vector4(p.W, p.H, p.Cell, p.Slope));
            var b = new float[4]; float a = 0; for (int i = 0; i < 4; i++) { a += i < p.Act.Kinds ? (float)p.Act.Layers[i] : 9; b[i] = i < p.Act.Kinds - 1 ? a : 99; }
            Shader.SetGlobalVector("_PileLayers", new Vector4(b[0], b[1], b[2], b[3])); Shader.SetGlobalVector("_PileMeta", new Vector4(p.Act.FirstKind, p.Act.Kinds, 0, 0));
            if (!skin) { skin = new Material(Shader.Find("Spoils/PileSkin")); shells = new Material(Shader.Find("Spoils/PileShells")) { enableInstancing = true }; }
            const int T = 40;
            for (int z = 0; z < p.H - 1; z += T) for (int x = 0; x < p.W - 1; x += T)
            {
                int w = Math.Min(T, p.W - 1 - x), h = Math.Min(T, p.H - 1 - z); var v = new Vector3[(w + 1) * (h + 1)]; var tri = new int[w * h * 6]; int t = 0; float lo = 1e9f, hi = -1e9f;
                for (int j = 0; j <= h; j++) for (int i = 0; i <= w; i++) { v[j * (w + 1) + i] = new Vector3(x + i, 0, z + j); int q = (z + j) * p.W + x + i; lo = Mathf.Min(lo, p.Floor[q]); hi = Mathf.Max(hi, p.Top[q]); }
                for (int j = 0; j < h; j++) for (int i = 0; i < w; i++) { int q = j * (w + 1) + i; tri[t++] = q; tri[t++] = q + w + 1; tri[t++] = q + 1; tri[t++] = q + 1; tri[t++] = q + w + 1; tri[t++] = q + w + 2; }
                var m = new Mesh { name = "PileTile", vertices = v, triangles = tri }; var c0 = new Vector3((x + w * .5f) * p.Cell - p.SizeX * .5f, (lo + hi) * .5f, (z + h * .5f) * p.Cell - p.SizeZ * .5f); var bounds = new Bounds(c0, new Vector3(w * p.Cell, hi - lo + 1, h * p.Cell)); m.bounds = bounds; m.UploadMeshData(true); tiles.Add((m, bounds));
            }
            if (!patch) { patch = Patch(Near); patchFar = Patch(Far); }
            Upload();
        }
        static Mesh Patch(int sides)
        {
            int c = sides * 18, n = 0; var v = new Vector3[Slots * Slots * c]; var idx = new int[v.Length]; for (int y = 0; y < Slots; y++) for (int x = 0; x < Slots; x++) for (int i = 0; i < c; i++) { v[n] = new Vector3(x, y, i); idx[n] = n; n++; }
            var m = new Mesh { name = "ShellPatch", indexFormat = IndexFormat.UInt32, vertices = v }; m.SetIndices(idx, MeshTopology.Triangles, 0); m.bounds = new Bounds(Vector3.zero, Vector3.one * 1e4f); m.UploadMeshData(true); return m;
        }
        void Upload() { int n = pile.Height.Length; if (pixels == null || pixels.Length != n * 2) pixels = new float[n * 2]; for (int i = 0; i < n; i++) { pixels[i * 2] = pile.Height[i]; pixels[i * 2 + 1] = Gore.On ? pile.Wet[i] : 999; } heightTex.SetPixelData(pixels, 0); heightTex.Apply(false); pile.ClearDirty(); }

        void LateUpdate()
        {
            if (pile == null || !cam) return;
            if (pile.DirtyX1 >= 0 && Time.unscaledTime >= nextUpload) { Upload(); nextUpload = Time.unscaledTime + 1 / 40f; }
            GeometryUtility.CalculateFrustumPlanes(cam, planes); if (pile.Volume <= 0) return;
            var rp = new RenderParams(skin) { receiveShadows = true, shadowCastingMode = ShadowCastingMode.Off, camera = null };
            foreach (var t in tiles) if (GeometryUtility.TestPlanesAABB(planes, t.b)) { rp.worldBounds = t.b; Graphics.RenderMesh(rp, t.m, 0, Matrix4x4.identity); }
            // rings of shells, each level twice as coarse and twice as far
            var eye = cam.transform.position; Shader.SetGlobalVector("_ShellView", new Vector4(eye.x, eye.y, eye.z, Detail)); float hx = pile.SizeX * .5f, hz = pile.SizeZ * .5f; int levels = pile.SizeX > 150 ? Levels : pile.SizeX > 60 ? 3 : 2;
            for (int l = 0; l < levels; l++)
            {
                float sp = .18f * (1 << l), size = sp * Slots, R = 17f * (1 << l) * Detail, r0 = l == 0 ? -1 : R * .5f * .84f; int x0 = Mathf.FloorToInt(Mathf.Max(-hx, eye.x - R) / size), x1 = Mathf.FloorToInt(Mathf.Min(hx, eye.x + R) / size), z0 = Mathf.FloorToInt(Mathf.Max(-hz, eye.z - R) / size), z1 = Mathf.FloorToInt(Mathf.Min(hz, eye.z + R) / size);
                for (int z = z0; z <= z1; z++) for (int x = x0; x <= x1; x++)
                {
                    float cx = (x + .5f) * size, cz = (z + .5f) * size, h = pile.HeightAt(Mathf.Clamp(cx, -hx, hx), Mathf.Clamp(cz, -hz, hz)); float ex = size * .5f, slack = size * pile.Slope * .75f + sp;
                    float nx = Mathf.Max(0, Mathf.Abs(eye.x - cx) - ex), nz = Mathf.Max(0, Mathf.Abs(eye.z - cz) - ex); float dy = Mathf.Max(0, Mathf.Abs(eye.y - h) - slack); if (nx * nx + nz * nz + dy * dy > R * R) continue;
                    float fx = Mathf.Abs(eye.x - cx) + ex, fz = Mathf.Abs(eye.z - cz) + ex, fy = Mathf.Abs(eye.y - h) + slack; if (r0 > 0 && fx * fx + fz * fz + fy * fy < r0 * r0) continue;
                    if (!GeometryUtility.TestPlanesAABB(planes, new Bounds(new Vector3(cx, h, cz), new Vector3(size + sp * 2, slack * 2 + sp, size + sp * 2)))) continue;
                    var m = Matrix4x4.identity; m.m03 = x * Slots; m.m13 = l; m.m23 = z * Slots; batch[batched++] = m; if (batched == batch.Length) Flush(l);
                }
                Flush(l);
            }
        }
        void Flush(int level) { if (batched == 0) return; var rp = new RenderParams(shells) { worldBounds = new Bounds(Vector3.zero, Vector3.one * 5000), receiveShadows = true, shadowCastingMode = ShadowCastingMode.Off }; Graphics.RenderMeshInstanced(rp, level == 0 ? patch : patchFar, 0, batch, batched); batched = 0; }
    }
}
