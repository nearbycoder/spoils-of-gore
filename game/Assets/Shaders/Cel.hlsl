#ifndef CEL_INCLUDED
#define CEL_INCLUDED
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

// Set once a frame by Lighting.cs. One key light, one flat shadow colour, eight lamps. Nothing in this game is softly lit.
float4 _MoonDir, _MoonCol, _AmbTop, _AmbBot, _FogCol, _FogCol2, _FogParams;
float4 _LampPos[8]; float4 _LampCol[8];
float4 _KindCol[15];       // 14 shells and, last, blood
float _Ink;                // outline width in pixels, 0 on low quality

float Hash11(float n) { n = frac(n * .1031); n *= n + 33.33; n *= n + n; return frac(n); }
float Hash21(float2 p) { float3 q = frac(float3(p.xyx) * .1031); q += dot(q, q.yzx + 33.33); return frac((q.x + q.y) * q.z); }
float3 Hash23(float2 p) { float3 q = frac(float3(p.xyx) * float3(.1031, .1030, .0973)); q += dot(q, q.yxz + 33.33); return frac((q.xxy + q.yzz) * q.zyx); }
float3 Hash33(float3 p) { p = frac(p * float3(.1031, .1030, .0973)); p += dot(p, p.yxz + 33.33); return frac((p.xxy + p.yxx) * p.zyx); }
float VNoise(float2 p) { float2 i = floor(p), f = frac(p); f = f * f * (3 - 2 * f); return lerp(lerp(Hash21(i), Hash21(i + float2(1, 0)), f.x), lerp(Hash21(i + float2(0, 1)), Hash21(i + 1), f.x), f.y); }
float Fbm(float2 p) { float s = 0, a = .5; for (int i = 0; i < 4; i++) { s += a * VNoise(p); p = p * 2.03 + 17.1; a *= .5; } return s; }

// A hard step, one pixel soft.
float Step(float edge, float x) { float w = max(fwidth(x), 1e-4) * .75; return smoothstep(edge - w, edge + w, x); }
// Lamps fall off in three rings, like a poster.
float3 Lamps(float3 wp, float3 n)
{
    float3 c = 0;
    for (int i = 0; i < 8; i++)
    {
        float3 d = _LampPos[i].xyz - wp; float r = max(_LampPos[i].w, .001), l2 = dot(d, d), a = saturate(1 - l2 / (r * r)); a *= step(-.05, dot(n, d));
        c += _LampCol[i].rgb * (step(.06, a) * .22 + step(.42, a) * .33 + step(.74, a) * .45);
    }
    return c;
}
float3 CelLit(float3 albedo, float3 n, float3 wp, float shadow)
{
    float nl = dot(n, _MoonDir.xyz), s = smoothstep(.42, .58, shadow); float k = Step(.04, nl) * s; float hi = Step(.58, nl) * s;
    float3 l = lerp(_AmbBot.rgb, _AmbTop.rgb, step(.35, n.y) * .6 + step(-.35, n.y) * .4) + _MoonCol.rgb * (k * .70 + hi * .30) + Lamps(wp, n);
    return albedo * l;
}

float3 CelFog(float3 c, float3 wp)
{
    float3 v = wp - _WorldSpaceCameraPos; float d = length(v); float f = 1 - exp(-pow(max(0, d - _FogParams.y) * _FogParams.x, 1.4));
    float3 fc = lerp(_FogCol.rgb, _FogCol2.rgb, saturate(v.y / max(d, .01) * 2.5)); return lerp(c, fc, saturate(f) * _FogParams.z); // the one smooth thing
}

float MoonShadow(float3 wp)
{
#if defined(_MAIN_LIGHT_SHADOWS) || defined(_MAIN_LIGHT_SHADOWS_CASCADE)
    return MainLightRealtimeShadow(TransformWorldToShadowCoord(wp));
#else
    return 1;
#endif
}
// Pushes a vertex outwards along its smoothed normal by a fixed number of pixels.
float4 InkHull(float3 wp, float3 nws)
{
    float4 p = TransformWorldToHClip(wp); float2 d = mul((float3x3)UNITY_MATRIX_VP, nws).xy; d /= max(length(d), 1e-4); float px = _Ink * lerp(1, .42, saturate(p.w / 60));
    p.xy += d * px * 2 / _ScreenParams.xy * p.w; return p;
}
#endif
