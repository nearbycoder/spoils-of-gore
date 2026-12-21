// Additive, vertex coloured: streaks, beams and starbursts, hard edged like everything else.
Shader "Spoils/Glow"
{
    Properties { _Tint("Tint", Color) = (1,1,1,1) _Soft("Soft edge from UV", Float) = 1 _Scroll("Scroll", Float) = 0 }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent" }
        Blend One One ZWrite Off Cull Off
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #include "Cel.hlsl"
            CBUFFER_START(UnityPerMaterial)
                float4 _Tint; float _Soft, _Scroll;
            CBUFFER_END
            struct A { float4 p : POSITION; float4 c : COLOR; float2 uv : TEXCOORD0; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct V { float4 p : SV_POSITION; float4 c : COLOR; float2 uv : TEXCOORD0; };
            V vert(A i) { V o; UNITY_SETUP_INSTANCE_ID(i); o.p = TransformObjectToHClip(i.p.xyz); o.c = i.c * _Tint; o.uv = i.uv; return o; }
            float4 frag(V i) : SV_Target
            {
                float a = 1; if (_Soft > 1.5) { float2 q = i.uv * 2 - 1; float r = length(q), an = atan2(q.y, q.x); float k = .62 + .34 * step(0, sin(an * 9)) * (.7 + .3 * sin(an * 5)); a = Step(0, k - r) * .55 + Step(0, k * .62 - r) * .8; } else if (_Soft > .5) { float x = i.uv.x * 2 - 1; a = step(abs(x), .55) + step(abs(x), .95) * .35; }
                if (_Scroll > 0) a *= .45 + .55 * sin(i.uv.y * 18 - _Time.y * _Scroll) * .5 + .3; return float4(i.c.rgb * i.c.a * a, 0);
            }
            ENDHLSL
        }
    }
}
