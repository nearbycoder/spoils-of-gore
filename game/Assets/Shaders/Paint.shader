// Vertex-painted world. RGB is colour, alpha is glow. Everything Angelo makes uses this.
Shader "Spoils/Paint"
{
    Properties { _Tint("Tint", Color) = (1,1,1,1) _Glow("Glow", Float) = 3.4 _Rim("Rim", Float) = .25 _Sway("Sway", Float) = 0 [Toggle] _Near("First person", Float) = 0 _Fade("Fade", Range(0,1)) = 0 }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry" }
        HLSLINCLUDE
        #include "Cel.hlsl"
        CBUFFER_START(UnityPerMaterial)
            float4 _Tint; float _Glow, _Rim, _Sway, _Near, _Fade;
        CBUFFER_END
        struct A { float4 p : POSITION; float3 n : NORMAL; float4 c : COLOR; float3 s : TEXCOORD3; UNITY_VERTEX_INPUT_INSTANCE_ID };
        float3 Move(float3 wp) { if (_Sway > 0) wp.xz += sin(_Time.y * float2(1.3, 1.1) + wp.x * .4 + wp.y * .7) * _Sway * .06; return wp; }
        ENDHLSL
        Pass
        {
            Name "Forward" Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            struct V { float4 p : SV_POSITION; float3 wp : TEXCOORD0; float3 n : TEXCOORD1; float4 c : COLOR; };
            V vert(A i) { V o; UNITY_SETUP_INSTANCE_ID(i); o.wp = Move(TransformObjectToWorld(i.p.xyz)); o.n = TransformObjectToWorldNormal(i.n); o.p = TransformWorldToHClip(o.wp); o.c = float4(SRGBToLinear(i.c.rgb), i.c.a); return o; }
            float4 frag(V i) : SV_Target
            {
                if (_Fade > 0 && Hash21(i.p.xy) < _Fade) discard;
                float3 n = normalize(i.n), v = normalize(_WorldSpaceCameraPos - i.wp); float3 a = i.c.rgb * _Tint.rgb; float sh = _Near > .5 ? 1 : MoonShadow(i.wp + n * .03);
                float3 c = CelLit(a, n, i.wp, sh); c += Step(.72, 1 - saturate(dot(n, v))) * Step(-.1, dot(n, _MoonDir.xyz)) * _Rim * _MoonCol.rgb * (.15 + a) * sh;
                c = lerp(c, a * _Glow, i.c.a); if (_Near < .5) c = CelFog(c, i.wp); return float4(c, 1);
            }
            ENDHLSL
        }
        Pass
        {
            Name "Ink" Tags { "LightMode"="SRPDefaultUnlit" } Cull Front
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            struct V { float4 p : SV_POSITION; float3 wp : TEXCOORD0; };
            V vert(A i) { V o; UNITY_SETUP_INSTANCE_ID(i); o.wp = Move(TransformObjectToWorld(i.p.xyz)); o.p = InkHull(o.wp, TransformObjectToWorldNormal(i.s)); return o; }
            float4 frag(V i) : SV_Target { if (_Fade > 0 && Hash21(i.p.xy) < _Fade) discard; float3 c = float3(.008, .006, .010); if (_Near < .5) c = CelFog(c, i.wp); return float4(c, 1); }
            ENDHLSL
        }
        Pass
        {
            Name "ShadowCaster" Tags { "LightMode"="ShadowCaster" } ColorMask 0
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            float3 _LightDirection;
            float4 vert(A i) : SV_POSITION { UNITY_SETUP_INSTANCE_ID(i); float3 wp = Move(TransformObjectToWorld(i.p.xyz)); float4 p = TransformWorldToHClip(ApplyShadowBias(wp, TransformObjectToWorldNormal(i.n), _LightDirection)); return ApplyShadowClamping(p); }
            float4 frag() : SV_Target { return 0; }
            ENDHLSL
        }
        Pass
        {
            Name "DepthOnly" Tags { "LightMode"="DepthOnly" } ColorMask R
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            float4 vert(A i) : SV_POSITION { UNITY_SETUP_INSTANCE_ID(i); return TransformWorldToHClip(Move(TransformObjectToWorld(i.p.xyz))); }
            float4 frag() : SV_Target { return 0; }
            ENDHLSL
        }
    }
}
