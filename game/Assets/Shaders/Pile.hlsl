#ifndef PILE_INCLUDED
#define PILE_INCLUDED
#include "Cel.hlsl"
// Height field shared by the pile's skin and every individual gem on it.
TEXTURE2D(_PileH); TEXTURE2D(_PileS); TEXTURE2D(_GemShapes);
float4 _PileSize;    // W, H, cell, slope
float4 _PileLayers;  // cumulative boundaries 1..4
float4 _PileMeta;    // first kind, kind count, time of last sparkle, progress
// Blood is a height too: anything standing above it is wet. Dig down and the pile comes up clean.
float PB(int2 c) { return LOAD_TEXTURE2D_LOD(_PileH, clamp(c, 0, int2(_PileSize.xy) - 1), 0).g; }
float PH(int2 c) { return LOAD_TEXTURE2D_LOD(_PileH, clamp(c, 0, int2(_PileSize.xy) - 1), 0).r; }
float3 PS(int2 c) { return LOAD_TEXTURE2D_LOD(_PileS, clamp(c, 0, int2(_PileSize.xy) - 1), 0).rgb; }   // top, floor, wobble
float2 ToGrid(float2 xz) { return xz / _PileSize.z + (_PileSize.xy - 1) * .5; }
float2 ToWorld(float2 g) { return (g - (_PileSize.xy - 1) * .5) * _PileSize.z; }
float HeightAt(float2 xz) { float2 g = ToGrid(xz); int2 c = int2(floor(g)); float2 f = g - c; return lerp(lerp(PH(c), PH(c + int2(1, 0)), f.x), lerp(PH(c + int2(0, 1)), PH(c + 1), f.x), f.y); }
float3 StrataAt(float2 xz) { float2 g = ToGrid(xz); int2 c = int2(floor(g)); float2 f = g - c; return lerp(lerp(PS(c), PS(c + int2(1, 0)), f.x), lerp(PS(c + int2(0, 1)), PS(c + 1), f.x), f.y); }
float LayerOf(float3 s, float y)
{
    float f = (s.x - y) / max(s.x - s.y, .001) + s.z; float l = 0;
    l += step(_PileLayers.x, f); l += step(_PileLayers.y, f); l += step(_PileLayers.z, f); l += step(_PileLayers.w, f); return min(l, _PileMeta.y - 1);
}
// Same mix as PileField.MixSame / MixNext / MixDeep
float KindOf(float layer, float r) { layer += r > .90 ? (r > .975 ? 2 : 1) : 0; return _PileMeta.x + min(layer, _PileMeta.y - 1); }

// Flat facets, five tones, a hard white glint. r is any per-gem random.
float3 GemLight(float3 col, float3 n, float3 v, float3 wp, float r, float shadow, float kind)
{
    float s = smoothstep(.42, .58, shadow); float f = dot(n, _MoonDir.xyz) * .5 + .5; f = f * lerp(.60, 1, s) + (frac(r * 7.31 + n.x * 1.7 + n.z * 2.3) - .5) * .30;
    float3 deep = col * .16 + _AmbBot.rgb * .05, dark = col * .42, lite = col * 1.35 + .07;
    if (kind > 8.5 && kind < 9.5) { float h = frac(r + n.x * .6 + n.z * .8 + dot(v, n) * .7); col = h < .25 ? float3(.95, .55, .62) : h < .5 ? float3(.45, .88, .80) : h < .75 ? float3(.98, .88, .52) : float3(.62, .60, .98); dark = col * .55; lite = 1; deep = float3(.12, .16, .20); }  // Opal
    if (kind > 11.5 && kind < 12.5) { deep = .006; dark = .020; col = float3(.050, .045, .075); lite = float3(.50, .52, .72); }   // Black Diamond
    if (kind > 12.5 && kind < 13.5) { deep = float3(.06, .09, .16); dark = float3(.28, .38, .56); col = float3(.68, .78, .95); lite = 1.05; }  // Diamond
    if (kind > 13.5) { deep = float3(.05, .0, .003); dark = float3(.16, .002, .008); col = float3(.42, .006, .012); lite = float3(.80, .03, .03); }  // whatever that is
    float3 o = f < .30 ? deep : f < .52 ? dark : f < .88 ? col : lite;
    float3 tint = lerp(_AmbTop.rgb * 2.1 + .10, _MoonCol.rgb * .92, lerp(.35, 1, s) * step(.30, f)); o *= max(tint, .30);
    o += col * Lamps(wp, n) * .8;
    float3 h = reflect(-v, n); float g = dot(h, _MoonDir.xyz); o = lerp(o, float3(2.4, 2.3, 2.1), step(.955, g) * s * step(.2, frac(r * 13.7)));
    float gl = frac(r * 91.7 + _Time.y * (.045 + r * .05)); o = lerp(o, float3(2.0, 2.0, 1.9), step(abs(gl - .5), .008) * step(.35, n.y) * step(.55, frac(r * 37.3)));   // every so often, one winks
    return o;
}
// Ink along a facet's edges. Fades when a gem is only a few pixels across, or the whole pile would go black.
float InkEdge(float3 b, float w) { float3 fw = fwidth(b); float3 q = b / max(fw, 1e-5); float d = min(q.x, min(q.y, q.z)); float big = max(fw.x, max(fw.y, fw.z)); return (1 - smoothstep(w * .5, w * .5 + 1, d)) * saturate(1.35 - big * 5.5); }
#endif
