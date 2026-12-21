#ifndef PILE_INCLUDED
#define PILE_INCLUDED
#include "Cel.hlsl"
// Height field shared by the pile's skin and every individual shell on it.
TEXTURE2D(_PileH); TEXTURE2D(_PileS); TEXTURE2D(_ShellShapes);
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

// What a shell is made of, by how far along it you are: primer, rim, painted case, nose. ink is how much of this pixel is a drawn line.
float4 _KindNose[15];
float3 ShellPaint(float3 body, float3 nose, float u, float fine, out float ink)
{
    float w = max(fwidth(u), 1e-4); float3 brass = float3(.80, .36, .025); float3 c = u > 1 ? nose : body; ink = 0;
    if (u < 0) { c = brass; ink = max(1 - smoothstep(0, w * 1.5, abs(u + .55) - .03), smoothstep(-.10 - w, -.10, u)); if (u < -.55) c = float3(.42, .12, .04); }
    else { if (u < .10) c = brass; if (u > 1.10 && u < 1.28) c = brass * .8; ink = max(1 - smoothstep(.012, .012 + w * 1.5, abs(u - .11)), 1 - smoothstep(.022, .022 + w * 1.5, abs(u - 1))); }
    ink *= fine; return c;
}
// Four flat tones round the barrel, a hard white glint down it, and ink where it turns away. r is any per-shell random.
float3 ShellLight(float3 col, float3 n, float3 v, float3 wp, float r, float shadow, float kind)
{
    float s = smoothstep(.42, .58, shadow); float f = dot(n, _MoonDir.xyz) * .5 + .5; f = f * lerp(.62, 1, s) + (frac(r * 7.31) - .5) * .20;
    float3 deep = col * .16 + _AmbBot.rgb * .05, dark = col * .42, lite = col * 1.35 + .07;
    if (kind > 8.5 && kind < 9.5) { float h = frac(r + n.x * .35 + n.z * .5 + dot(v, n) * .8); float3 p = h < .25 ? float3(.95, .55, .62) : h < .5 ? float3(.45, .88, .80) : h < .75 ? float3(.98, .88, .52) : float3(.62, .60, .98); col *= p; dark = col * .55; lite = col * 1.3 + .12; deep = float3(.12, .16, .20); }  // Victory Round
    if (kind > 11.5 && kind < 12.5) { float m = max(col.r, max(col.g, col.b)); if (m < .1) { deep = .006; dark = .020; col = float3(.050, .045, .075); lite = float3(.42, .43, .62); } }   // Coal Box
    if (kind > 12.5 && kind < 13.5 && col.b > .5) { deep = float3(.06, .09, .16); dark = float3(.28, .38, .56); col = float3(.68, .78, .95); lite = 1.05; }  // Last Word, chromed
    if (kind > 13.5) { deep = float3(.05, .0, .003); dark = float3(.16, .002, .008); col = float3(.42, .006, .012); lite = float3(.80, .03, .03); }  // whatever that is
    float3 o = f < .32 ? deep : f < .54 ? dark : f < .90 ? col : lite;
    float3 tint = lerp(_AmbTop.rgb * 2.1 + .10, _MoonCol.rgb * .92, lerp(.35, 1, s) * step(.30, f)); o *= max(tint, .30);
    o += col * Lamps(wp, n) * .8;
    float3 h = reflect(-v, n); float g = dot(h, _MoonDir.xyz); o = lerp(o, float3(2.4, 2.3, 2.1), step(.965, g) * s * step(.35, frac(r * 13.7)));
    float gl = frac(r * 91.7 + _Time.y * (.045 + r * .05)); o = lerp(o, float3(2.0, 2.0, 1.9), step(abs(gl - .5), .006) * step(.55, n.y) * step(.6, frac(r * 37.3)));   // every so often, one winks
    return o;
}
// Fades the drawing out when a shell is only a few pixels across, or the whole pile would go black.
float ShellFine(float3 n) { float3 q = fwidth(n); return saturate(1.5 - length(q) * 1.7); }
float ShellEdge(float3 n, float3 v) { return 1 - smoothstep(.27, .38, dot(n, v)); }
#endif
