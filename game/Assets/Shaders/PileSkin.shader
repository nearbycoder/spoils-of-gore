// The body of the pile: what you see between, beneath and beyond the individual shells.
Shader "Spoils/PileSkin"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry-10" }
        Pass
        {
            Name "Forward" Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #include "Pile.hlsl"
            struct A { float4 p : POSITION; };
            struct V { float4 p : SV_POSITION; float3 wp : TEXCOORD0; float3 s : TEXCOORD1; float3 n : TEXCOORD2; };
            V vert(A i)
            {
                V o; int2 c = int2(round(i.p.xz)); float h = PH(c); o.s = PS(c); float2 w = ToWorld(i.p.xz); float gone = h - o.s.y < .02 ? 1 : 0;
                o.wp = float3(w.x, h - .13 - gone * .3, w.y); float e = _PileSize.z * 2; o.n = normalize(float3(PH(c - int2(1, 0)) - PH(c + int2(1, 0)), e, PH(c - int2(0, 1)) - PH(c + int2(0, 1)))); o.p = TransformWorldToHClip(o.wp); return o;
            }
            float4 frag(V i) : SV_Target
            {
                float3 v = _WorldSpaceCameraPos - i.wp; float d = length(v); v /= d; float px = fwidth(i.wp.x) + fwidth(i.wp.z);
                float sz = max(.24, px * 2.2); sz = .24 * exp2(ceil(log2(sz / .24))); float2 q = i.wp.xz / sz, b = floor(q); float m = 9, id = 0; float2 best = 0;
                for (int y = -1; y <= 1; y++) for (int x = -1; x <= 1; x++) { float2 k = b + float2(x, y); float3 hh = Hash23(k + 71.3); float2 e = k + .5 + (hh.xy - .5) * .8 - q; float sa, ca; sincos(hh.z * 6.283, sa, ca); float2 el = float2(e.x * ca + e.y * sa, (e.y * ca - e.x * sa) * 1.9); float dd = dot(el, el); if (dd < m) { m = dd; id = hh.z; best = e; } }
                float3 r3 = Hash23(floor(q + best) + id * 97.0); float k = KindOf(LayerOf(i.s, i.wp.y + .1), r3.x); float3 col = r3.y > .68 ? _KindNose[(int)k].rgb : _KindCol[(int)k].rgb;
                float3 n = normalize(normalize(i.n) + (r3 - .5) * float3(1.7, .5, 1.7)); if (i.wp.y + .1 > PB(int2(round(ToGrid(i.wp.xz)))) + (r3.z - .5) * .3) k = 14;
                float3 c = ShellLight(col, n, v, i.wp, r3.y, MoonShadow(i.wp + float3(0, .15, 0)), k); float near = saturate((d - 9) / 22); float e = sqrt(m); c *= lerp(.12, 1, step(e, .62)) * 1; c = lerp(min(c, .55) * .13, c, near);
                return float4(CelFog(c, i.wp), 1);
            }
            ENDHLSL
        }
        Pass
        {
            Name "DepthOnly" Tags { "LightMode"="DepthOnly" } ColorMask R
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #include "Pile.hlsl"
            float4 vert(float4 p : POSITION) : SV_POSITION { int2 c = int2(round(p.xz)); float2 w = ToWorld(p.xz); return TransformWorldToHClip(float3(w.x, PH(c) - .13, w.y)); }
            float4 frag() : SV_Target { return 0; }
            ENDHLSL
        }
    }
}
