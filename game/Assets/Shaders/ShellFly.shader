// Loose shells in the air: into the bag, out of the gun, across the river. Instanced, colour by kind via _Kind.
Shader "Spoils/ShellFly"
{
    Properties { _Kind("Kind", Float) = 0 _Bright("Bright", Float) = 1 _Tint("Tint", Color) = (1,1,1,1) _UseTint("Use tint", Float) = 0 }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry" }
        Pass
        {
            Name "Forward" Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #include "Pile.hlsl"
            CBUFFER_START(UnityPerMaterial)
                float _Kind, _Bright, _UseTint; float4 _Tint;
            CBUFFER_END
            struct A { float4 p : POSITION; float3 n : NORMAL; float2 u : TEXCOORD0; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct V { float4 p : SV_POSITION; float4 wp : TEXCOORD0; float3 n : TEXCOORD1; };
            V vert(A i) { V o; UNITY_SETUP_INSTANCE_ID(i); o.wp = float4(TransformObjectToWorld(i.p.xyz), i.u.x); o.n = TransformObjectToWorldNormal(i.n); o.p = TransformWorldToHClip(o.wp.xyz); return o; }
            float4 frag(V i) : SV_Target
            {
                int k = (int)_Kind; float fine = ShellFine(i.n), ink; float3 n = normalize(i.n), v = normalize(_WorldSpaceCameraPos - i.wp.xyz); float3 col = ShellPaint(lerp(_KindCol[k].rgb, _Tint.rgb, _UseTint), lerp(_KindNose[k].rgb, _Tint.rgb, _UseTint), i.wp.w, fine, ink); if (k == 14) { col = _KindCol[14].rgb; ink = 0; }
                return float4(CelFog(ShellLight(col, n, v, i.wp.xyz, .5, 1, _Kind) * _Bright * (1 - max(ink, ShellEdge(n, v) * fine) * .90), i.wp.xyz), 1);
            }
            ENDHLSL
        }
    }
}
