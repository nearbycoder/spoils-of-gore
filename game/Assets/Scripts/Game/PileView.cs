using System; using System.Collections.Generic; using Spoils.Core; using UnityEngine; using UnityEngine.Rendering;
namespace Spoils
{
    /// <summary>Draws a PileField: a displaced skin plus camera-centred rings of individual gems, all placed on the GPU.</summary>
    public sealed class PileView : MonoBehaviour
    {
        const int Slots = 12, Levels = 4, Verts = 90;
        PileField pile; Texture2D heightTex, strataTex; static Texture2D shapeTex; static Mesh[] kindMesh; Material skin, gems; Mesh patch; readonly List<(Mesh m, Bounds b)> tiles = new List<(Mesh, Bounds)>();
        readonly Matrix4x4[] batch = new Matrix4x4[500]; int batched; readonly Plane[] planes = new Plane[6]; float nextUpload; float[] pixels; Camera cam;
        public static float Detail = 1;
        [Serializable] sealed class Shape { public string name; public float[] rim; public float table, up, down; }
        [Serializable] sealed class Shapes { public Shape[] gems; }

        public static Color KindColor(int k) { uint c = Defs.Gems[k].Rgb; return new Color((c >> 16 & 255) / 255f, (c >> 8 & 255) / 255f, (c & 255) / 255f); }
        public static Mesh KindMesh(int k) { LoadShapes(); return kindMesh[k]; }

        static void LoadShapes()
        {
            if (shapeTex) return;
            // Six triangles of table, sixteen of crown, eight of pavilion. Alpha carries which edges are real facet edges, so the
            // shader can ink those and leave the triangulation alone.
            var s = JsonUtility.FromJson<Shapes>(Resources.Load<TextAsset>("gems").text).gems; shapeTex = new Texture2D(Verts, 28, TextureFormat.RGBAFloat, false, true) { filterMode = FilterMode.Point, name = "GemShapes" };
            var px = new Color[Verts * 28]; kindMesh = new Mesh[14];
            for (int k = 0; k < 14; k++)
            {
                var pos = new Vector3[Verts]; var nor = new Vector3[Verts]; var mask = new int[Verts]; int v = 0; var tip = new Vector3(0, -s[k].down, 0); float lift = s[k].up * .5f;
                Vector3 R(int i) { i %= 8; return new Vector3(s[k].rim[i * 2], 0, s[k].rim[i * 2 + 1]); } Vector3 T(int i) => R(i) * s[k].table + Vector3.up * s[k].up;
                void Tri(Vector3 a, Vector3 b, Vector3 c, int plain) // bit n of plain: the edge opposite corner n is not a facet edge
                {
                    var n = Vector3.Cross(b - a, c - a).normalized; if (Vector3.Dot(n, a + b + c - Vector3.up * .1f) < 0) { (b, c) = (c, b); plain = plain & 1 | (plain & 2) << 1 | (plain & 4) >> 1; n = -n; }
                    pos[v] = a; pos[v + 1] = b; pos[v + 2] = c; for (int q = 0; q < 3; q++) { nor[v] = n; mask[v] = plain; v++; }
                }
                for (int i = 1; i < 7; i++) Tri(T(0), T(i), T(i + 1), (i == 1 ? 0 : 4) | (i == 6 ? 0 : 2));
                for (int i = 0; i < 8; i++) { Tri(T(i), R(i), R(i + 1), 2); Tri(T(i), R(i + 1), T(i + 1), 4); } for (int i = 0; i < 8; i++) Tri(tip, R(i + 1), R(i), 0);
                var idx = new int[Verts]; var bary = new Vector3[Verts];
                for (int i = 0; i < Verts; i++) { pos[i].y += lift; idx[i] = i; int c = i % 3; bary[i] = new Vector3((c == 0 ? 1 : 0) + (mask[i] & 1) * 9, (c == 1 ? 1 : 0) + (mask[i] >> 1 & 1) * 9, (c == 2 ? 1 : 0) + (mask[i] >> 2 & 1) * 9); px[k * 2 * Verts + i] = new Color(pos[i].x, pos[i].y, pos[i].z, mask[i]); px[(k * 2 + 1) * Verts + i] = new Color(nor[i].x, nor[i].y, nor[i].z, 0); }
                kindMesh[k] = new Mesh { name = Defs.Gems[k].Name, vertices = pos, normals = nor, triangles = idx }; kindMesh[k].SetUVs(0, bary);
            }
            shapeTex.SetPixels(px); shapeTex.Apply(false, true); Shader.SetGlobalTexture("_GemShapes", shapeTex);
            var cols = new Vector4[15]; for (int k = 0; k < 14; k++) cols[k] = KindColor(k).linear; cols[14] = new Color(.70f, .02f, .04f).linear; Shader.SetGlobalVectorArray("_KindCol", cols);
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
            if (!skin) { skin = new Material(Shader.Find("Spoils/PileSkin")); gems = new Material(Shader.Find("Spoils/PileGems")) { enableInstancing = true }; }
            const int T = 40;
            for (int z = 0; z < p.H - 1; z += T) for (int x = 0; x < p.W - 1; x += T)
            {
                int w = Math.Min(T, p.W - 1 - x), h = Math.Min(T, p.H - 1 - z); var v = new Vector3[(w + 1) * (h + 1)]; var tri = new int[w * h * 6]; int t = 0; float lo = 1e9f, hi = -1e9f;
                for (int j = 0; j <= h; j++) for (int i = 0; i <= w; i++) { v[j * (w + 1) + i] = new Vector3(x + i, 0, z + j); int q = (z + j) * p.W + x + i; lo = Mathf.Min(lo, p.Floor[q]); hi = Mathf.Max(hi, p.Top[q]); }
                for (int j = 0; j < h; j++) for (int i = 0; i < w; i++) { int q = j * (w + 1) + i; tri[t++] = q; tri[t++] = q + w + 1; tri[t++] = q + 1; tri[t++] = q + 1; tri[t++] = q + w + 1; tri[t++] = q + w + 2; }
                var m = new Mesh { name = "PileTile", vertices = v, triangles = tri }; var c0 = new Vector3((x + w * .5f) * p.Cell - p.SizeX * .5f, (lo + hi) * .5f, (z + h * .5f) * p.Cell - p.SizeZ * .5f); var bounds = new Bounds(c0, new Vector3(w * p.Cell, hi - lo + 1, h * p.Cell)); m.bounds = bounds; m.UploadMeshData(true); tiles.Add((m, bounds));
            }
            if (!patch)
            {
                var v = new Vector3[Slots * Slots * Verts]; var idx = new int[v.Length]; int n = 0; for (int y = 0; y < Slots; y++) for (int x = 0; x < Slots; x++) for (int i = 0; i < Verts; i++) { v[n] = new Vector3(x, y, i); idx[n] = n; n++; }
                patch = new Mesh { name = "GemPatch", indexFormat = IndexFormat.UInt32, vertices = v }; patch.SetIndices(idx, MeshTopology.Triangles, 0); patch.bounds = new Bounds(Vector3.zero, Vector3.one * 1e4f); patch.UploadMeshData(true);
            }
            Upload();
        }
        void Upload() { int n = pile.Height.Length; if (pixels == null || pixels.Length != n * 2) pixels = new float[n * 2]; for (int i = 0; i < n; i++) { pixels[i * 2] = pile.Height[i]; pixels[i * 2 + 1] = Gore.On ? pile.Wet[i] : 999; } heightTex.SetPixelData(pixels, 0); heightTex.Apply(false); pile.ClearDirty(); }

        void LateUpdate()
        {
            if (pile == null || !cam) return;
            if (pile.DirtyX1 >= 0 && Time.unscaledTime >= nextUpload) { Upload(); nextUpload = Time.unscaledTime + 1 / 40f; }
            GeometryUtility.CalculateFrustumPlanes(cam, planes); if (pile.Volume <= 0) return;
            var rp = new RenderParams(skin) { receiveShadows = true, shadowCastingMode = ShadowCastingMode.Off, camera = null };
            foreach (var t in tiles) if (GeometryUtility.TestPlanesAABB(planes, t.b)) { rp.worldBounds = t.b; Graphics.RenderMesh(rp, t.m, 0, Matrix4x4.identity); }
            // rings of gems, each level twice as coarse and twice as far
            var eye = cam.transform.position; Shader.SetGlobalVector("_GemView", new Vector4(eye.x, eye.y, eye.z, Detail)); float hx = pile.SizeX * .5f, hz = pile.SizeZ * .5f; int levels = pile.SizeX > 150 ? Levels : pile.SizeX > 60 ? 3 : 2;
            for (int l = 0; l < levels; l++)
            {
                float sp = .18f * (1 << l), size = sp * Slots, R = 17f * (1 << l) * Detail, r0 = l == 0 ? -1 : R * .5f * .84f; int x0 = Mathf.FloorToInt(Mathf.Max(-hx, eye.x - R) / size), x1 = Mathf.FloorToInt(Mathf.Min(hx, eye.x + R) / size), z0 = Mathf.FloorToInt(Mathf.Max(-hz, eye.z - R) / size), z1 = Mathf.FloorToInt(Mathf.Min(hz, eye.z + R) / size);
                for (int z = z0; z <= z1; z++) for (int x = x0; x <= x1; x++)
                {
                    float cx = (x + .5f) * size, cz = (z + .5f) * size, h = pile.HeightAt(Mathf.Clamp(cx, -hx, hx), Mathf.Clamp(cz, -hz, hz)); float ex = size * .5f, slack = size * pile.Slope * .75f + sp;
                    float nx = Mathf.Max(0, Mathf.Abs(eye.x - cx) - ex), nz = Mathf.Max(0, Mathf.Abs(eye.z - cz) - ex); float dy = Mathf.Max(0, Mathf.Abs(eye.y - h) - slack); if (nx * nx + nz * nz + dy * dy > R * R) continue;
                    float fx = Mathf.Abs(eye.x - cx) + ex, fz = Mathf.Abs(eye.z - cz) + ex, fy = Mathf.Abs(eye.y - h) + slack; if (r0 > 0 && fx * fx + fz * fz + fy * fy < r0 * r0) continue;
                    if (!GeometryUtility.TestPlanesAABB(planes, new Bounds(new Vector3(cx, h, cz), new Vector3(size + sp * 2, slack * 2 + sp, size + sp * 2)))) continue;
                    var m = Matrix4x4.identity; m.m03 = x * Slots; m.m13 = l; m.m23 = z * Slots; batch[batched++] = m; if (batched == batch.Length) Flush();
                }
            }
            Flush();
        }
        void Flush() { if (batched == 0) return; var rp = new RenderParams(gems) { worldBounds = new Bounds(Vector3.zero, Vector3.one * 5000), receiveShadows = true, shadowCastingMode = ShadowCastingMode.Off }; Graphics.RenderMeshInstanced(rp, patch, 0, batch, batched); batched = 0; }
    }
}
