// Flagstones, brick, planks, mud and concrete, drawn from world position in flat tones so nothing needs UVs.
Shader "Spoils/Ground"
{
    Properties { _A("Colour A", Color) = (1,1,1,1) _B("Colour B", Color) = (.5,.5,.5,1) _Line("Line", Color) = (.2,.2,.3,1) _Size("Tile", Float) = 1 _Gap("Gap", Float) = .02 _Style("0 slabs 1 brick 2 plank 3 mud 4 concrete", Float) = 0 _Wet("Wet", Float) = 0 }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry" }
        HLSLINCLUDE
        #include "Cel.hlsl"
        CBUFFER_START(UnityPerMaterial)
            float4 _A, _B, _Line; float _Size, _Gap, _Style, _Wet;
        CBUFFER_END
        struct A { float4 p : POSITION; float3 n : NORMAL; };
        ENDHLSL
        Pass
        {
            Name "Forward" Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            struct V { float4 p : SV_POSITION; float3 wp : TEXCOORD0; float3 n : TEXCOORD1; };
            V vert(A i) { V o; o.wp = TransformObjectToWorld(i.p.xyz); o.n = TransformObjectToWorldNormal(i.n); o.p = TransformWorldToHClip(o.wp); return o; }
            float Grid(float2 u, float gap) { float2 f = abs(frac(u) - .5), w = fwidth(u); float2 l = smoothstep(.5 - gap - w * 1.2, .5 - gap + w * .2, f); return saturate(max(l.x, l.y)) * saturate(1.4 - max(w.x, w.y) * 2); }
            float4 frag(V i) : SV_Target
            {
                float3 n = normalize(i.n), an = abs(n); float2 uv = an.y > .6 ? i.wp.xz : an.x > an.z ? float2(i.wp.z, i.wp.y) : float2(i.wp.x, i.wp.y); float2 u = uv / _Size; float3 c; float gloss = 0;
                float fade = saturate(1.5 - max(fwidth(u).x, fwidth(u).y) * 1.6);
                if (_Style < .5) { // cracked slabs of mixed sizes
                    float2 k = floor(u); float big = step(.62, Hash21(floor(u * .5) + 3)); float2 q = lerp(u, u * .5, big); k = floor(q) + big * 57; float h = Hash21(k); c = h < .34 ? _B.rgb : h < .82 ? _A.rgb : lerp(_A.rgb, 1, .18); c = lerp(lerp(_A.rgb, _B.rgb, .4), c, fade);
                    float cr = abs(VNoise(uv * .9 + h * 40) - .5); c = lerp(c, _Line.rgb, saturate(1 - cr / max(fwidth(cr) * 1.6, .004)) * step(.72, Hash21(k + 9)) * fade); c = lerp(c, _Line.rgb, Grid(q, _Gap)); }
                else if (_Style < 1.5) { u.x += .5 * fmod(abs(floor(u.y * 2)), 2); float2 q = float2(u.x, u.y * 2); float h = Hash21(floor(q)); c = lerp(_A.rgb, h < .3 ? _B.rgb : h > .9 ? _B.rgb * .6 : _A.rgb, fade); c = lerp(c, _Line.rgb, Grid(q, _Gap)); }
                else if (_Style < 2.5) { float2 q = float2(u.x * .16 + Hash11(floor(u.y)) * 7, u.y); float h = Hash21(floor(q)); c = h < .4 ? _B.rgb : _A.rgb; float g = VNoise(float2(uv.x * 1.2, uv.y * 13)); c = lerp(c, _Line.rgb, step(.80, g) * fade * .6); c = lerp(c, _Line.rgb, Grid(q, _Gap)); }
                else if (_Style < 3.5) { // mud, in contour lines
                    float f = Fbm(uv * .23) + .10 * Fbm(uv * 1.7); c = f < .40 ? _Line.rgb : f < .52 ? _B.rgb : _A.rgb; float ed = min(abs(f - .40), abs(f - .52)); c = lerp(c, _Line.rgb * .35, saturate(1 - ed / max(fwidth(f) * 1.3, .001)) * saturate(2 - fwidth(uv.x) * 9)); gloss = _Wet * step(f, .40); float2 pb = floor(uv * 2.6); float3 h = Hash23(pb); float dd = length(frac(uv * 2.6) - .2 - h.xy * .6); c = lerp(c, _B.rgb * .55, step(dd, .10 * h.z) * step(.6, h.x) * saturate(1.5 - fwidth(uv.x) * 14)); }
                else { float f = VNoise(uv * float2(.55, .16) + 3) * .6 + VNoise(uv * float2(1.9, .3)) * .4; c = f < .44 ? _B.rgb : _A.rgb; float d = -i.wp.y; c = lerp(c, _Line.rgb, step(d, .30 + .5 * VNoise(uv.xx * .8)) * .55); c = lerp(c, _Line.rgb, Grid(u * float2(.5, 1), _Gap)); }
                float3 v = normalize(_WorldSpaceCameraPos - i.wp); float3 o = CelLit(c, n, i.wp, MoonShadow(i.wp + n * .04));
                float3 h2 = reflect(-v, n); o = lerp(o, _MoonCol.rgb * .8, step(.965, dot(h2, _MoonDir.xyz) + (VNoise(uv * 2.2) - .5) * .06) * gloss);
                return float4(CelFog(o, i.wp), 1);
            }
            ENDHLSL
        }
        Pass
        {
            Name "DepthOnly" Tags { "LightMode"="DepthOnly" } ColorMask R
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            float4 vert(A i) : SV_POSITION { return TransformObjectToHClip(i.p.xyz); }
            float4 frag() : SV_Target { return 0; }
            ENDHLSL
        }
    }
}
