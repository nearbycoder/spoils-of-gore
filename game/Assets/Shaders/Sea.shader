// The river, with the city's lights lying in it.
Shader "Spoils/Sea"
{
    Properties { _Deep("Deep", Color) = (.02,.03,.05,1) _Lit("Lit", Float) = 0 }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry+5" }
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Cel.hlsl"
            CBUFFER_START(UnityPerMaterial)
                float4 _Deep; float _Lit;
            CBUFFER_END
            float4 _SkyFill, _SkyLow, _SkyMid;
            struct V { float4 p : SV_POSITION; float3 wp : TEXCOORD0; };
            V vert(float4 p : POSITION) { V o; o.wp = TransformObjectToWorld(p.xyz); o.p = TransformWorldToHClip(o.wp); return o; }
            float4 frag(V i) : SV_Target
            {
                float3 v = i.wp - _WorldSpaceCameraPos; float d = length(v); float2 p = i.wp.xz; float t = _Time.y; float fw = saturate(1.6 - fwidth(p.y) * .55);
                float w = VNoise(float2(p.x * .16 + t * .12, p.y * .9 - t * .25)) * .6 + VNoise(float2(p.x * .4 - t * .2, p.y * 2.1)) * .4; float3 c = _Deep.rgb; c = lerp(c, _SkyLow.rgb * .55, step(.60, w) * fw); c = lerp(c, _SkyLow.rgb * .95, step(.74, w) * fw);
                float az = atan2(v.x, v.z); float col = floor(az * 90); float2 h = Hash23(float2(col, 3)).xy; float lit = step(h.x, _SkyFill.w * .8) * step(.52, VNoise(float2(col * 3.1, p.y * .55 - t * .8))) * step(abs(az - .25), 1.25) * smoothstep(60, 200, d); c = lerp(c, float3(1.5, 1.05, .45), lit * .8);
                return float4(CelFog(c, i.wp), 1);
            }
            ENDHLSL
        }
    }
}
