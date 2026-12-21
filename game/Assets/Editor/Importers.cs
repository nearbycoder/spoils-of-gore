using UnityEditor; using UnityEngine;
namespace Spoils
{
    public sealed class Importers : AssetPostprocessor
    {
        public override uint GetVersion() => 5;
        void OnPreprocessModel() { if (!assetPath.Contains("/Models/")) return; var m = (ModelImporter)assetImporter; m.materialImportMode = ModelImporterMaterialImportMode.None; m.importAnimation = false; m.animationType = ModelImporterAnimationType.None; m.importCameras = m.importLights = m.importBlendShapes = false; m.importNormals = ModelImporterNormals.Import; m.importTangents = ModelImporterTangents.None; m.isReadable = true; m.meshCompression = ModelImporterMeshCompression.Off; m.generateSecondaryUV = false; }
        /// <summary>Hard-edged models split their vertices at every crease. The outline shader needs one shared normal per point, kept in UV3.</summary>
        void OnPostprocessModel(GameObject g)
        {
            foreach (var f in g.GetComponentsInChildren<MeshFilter>())
            {
                var m = f.sharedMesh; var p = m.vertices; var t = m.triangles; var sum = new System.Collections.Generic.Dictionary<Vector3Int, Vector3>(); float q = 20000; Vector3Int K(Vector3 v) => Vector3Int.RoundToInt(v * q);
                for (int i = 0; i < t.Length; i += 3) { Vector3 a = p[t[i]], b = p[t[i + 1]], c = p[t[i + 2]], n = Vector3.Cross(b - a, c - a).normalized; for (int k = 0; k < 3; k++) { Vector3 o = p[t[i + k]], u = p[t[i + (k + 1) % 3]] - o, w = p[t[i + (k + 2) % 3]] - o; var key = K(o); sum.TryGetValue(key, out var s); sum[key] = s + n * Vector3.Angle(u, w); } }
                var smooth = new Vector3[p.Length]; for (int i = 0; i < p.Length; i++) smooth[i] = sum.TryGetValue(K(p[i]), out var s) ? s.normalized : Vector3.up; m.SetUVs(3, smooth);
            }
        }
        void OnPreprocessAudio() { var a = (AudioImporter)assetImporter; var s = a.defaultSampleSettings; bool music = assetPath.Contains("/Music/"); s.loadType = music ? AudioClipLoadType.CompressedInMemory : AudioClipLoadType.DecompressOnLoad; s.compressionFormat = AudioCompressionFormat.Vorbis; s.quality = music ? .45f : .6f; s.preloadAudioData = !music; a.defaultSampleSettings = s; a.loadInBackground = music; }
        void OnPreprocessTexture() { if (!assetPath.Contains("/Resources/Icons/")) return; var t = (TextureImporter)assetImporter; t.mipmapEnabled = true; t.alphaIsTransparency = true; t.maxTextureSize = 256; t.npotScale = TextureImporterNPOTScale.None; t.wrapMode = TextureWrapMode.Clamp; }
    }
}
