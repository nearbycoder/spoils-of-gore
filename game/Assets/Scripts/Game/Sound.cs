using System.Collections.Generic; using UnityEngine;
namespace Spoils
{
    /// <summary>Effects, ambience, and a score in four stems that opens up while you frenzy.</summary>
    public sealed class Sound : MonoBehaviour
    {
        static Sound I; readonly Dictionary<string, AudioClip> clips = new Dictionary<string, AudioClip>(); readonly List<AudioSource> pool = new List<AudioSource>(); int next; readonly Dictionary<string, (AudioSource s, float want, float pitch)> loops = new Dictionary<string, (AudioSource, float, float)>(); readonly Dictionary<string, float> last = new Dictionary<string, float>();
        readonly AudioSource[] stems = new AudioSource[4]; readonly float[] level = new float[4]; string tune = ""; public static float Master = .9f, Music = .7f, Fx = .85f; public static float Energy; float fade = 1; string pending;
        static readonly float[] StemMax = { .62f, .62f, .55f, .5f };
        public static void Init(GameObject host) { I = host.AddComponent<Sound>(); for (int i = 0; i < 20; i++) { var a = host.AddComponent<AudioSource>(); a.playOnAwake = false; a.spatialBlend = 0; I.pool.Add(a); } for (int i = 0; i < 4; i++) { var a = I.stems[i] = host.AddComponent<AudioSource>(); a.loop = true; a.playOnAwake = false; a.priority = 0; a.volume = 0; } }
        AudioClip Clip(string n, string dir = "Sfx") { if (!clips.TryGetValue(n, out var c)) { c = Resources.Load<AudioClip>("Audio/" + dir + "/" + n); if (!c) Debug.LogWarning("no sound " + n); clips[n] = c; } return c; }
        public static void Play(string n, float vol = 1, float pitch = 1, float gap = .03f)
        {
            if (!I) return; float now = Time.unscaledTime; if (I.last.TryGetValue(n, out var t) && now - t < gap) return; I.last[n] = now; var c = I.Clip(n); if (!c) return; var s = I.pool[I.next = (I.next + 1) % I.pool.Count]; s.pitch = pitch; s.volume = vol * Fx * Master; s.clip = c; s.Play();
        }
        public static float Scale(int step) { int[] p = { 0, 2, 4, 7, 9 }; int o = Mathf.FloorToInt(step / 5f); return Mathf.Pow(2, (p[((step % 5) + 5) % 5] + o * 12) / 12f); }
        /// <summary>Call every frame while a loop should sound; it fades itself out when you stop.</summary>
        public static void Loop(string n, float vol, float pitch = 1) { if (!I) return; if (!I.loops.TryGetValue(n, out var l)) { var s = I.gameObject.AddComponent<AudioSource>(); s.clip = I.Clip(n); s.loop = true; s.volume = 0; s.Play(); l = (s, 0, 1); } I.loops[n] = (l.s, vol, pitch); }
        public static void Score(string name) { if (I && I.tune != name) { I.pending = name; } }
        public static void Say(string who, float pitch) { Play("say_" + who + "_" + Random.Range(0, 4), .55f, pitch, .045f); }
        void Update()
        {
            float dt = Time.unscaledDeltaTime; foreach (var k in new List<string>(loops.Keys)) { var l = loops[k]; float v = l.want * Fx * Master; l.s.volume = Mathf.MoveTowards(l.s.volume, v, dt * 4); l.s.pitch = Mathf.Lerp(l.s.pitch, l.pitch, dt * 8); if (l.want > 0 && !l.s.isPlaying) l.s.Play(); if (l.want <= 0 && l.s.volume <= 0 && l.s.isPlaying) l.s.Pause(); loops[k] = (l.s, k == "wind" ? l.want : 0, l.pitch); }
            if (pending != null) { fade = Mathf.MoveTowards(fade, 0, dt * (tune == "" ? 99 : .8f)); if (fade <= 0) { tune = pending; pending = null; bool solo = tune == "end"; for (int i = 0; i < 4; i++) { stems[i].Stop(); stems[i].clip = solo ? i == 0 ? Clip("mus_end", "Music") : null : Clip("mus_" + tune + "_" + i, "Music"); stems[i].time = 0; } double at = AudioSettings.dspTime + .25; foreach (var s in stems) if (s.clip) s.PlayScheduled(at); } } else fade = Mathf.MoveTowards(fade, 1, dt * .5f);
            for (int i = 0; i < 4; i++) { float w = tune == "end" ? 1 : i == 0 ? 1 : i == 1 ? .55f + .45f * Energy : Mathf.Clamp01(Energy * 2.4f - (i - 2) * .9f); level[i] = Mathf.MoveTowards(level[i], w, dt * .35f); stems[i].volume = level[i] * StemMax[i] * fade * Music * Master; }
        }
    }
}
