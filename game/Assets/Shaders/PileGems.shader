// Every individual gem near you. Position, kind and pose are pure functions of the grid cell and depth, so a gem stays
// exactly where it is until the surface drops past it, and what is underneath was always there.
Shader "Spoils/PileGems"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry" }
        Cull Back
        Pass
        {
            Name "Forward" Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #include "Pile.hlsl"
            float4 _GemView;   // xyz = viewer, w = distance scale
            struct A { float4 p : POSITION; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct V { float4 p : SV_POSITION; float3 wp : TEXCOORD0; nointerpolation float4 c : TEXCOORD1; nointerpolation float3 n : TEXCOORD2; nointerpolation float sh : TEXCOORD3; float3 b : TEXCOORD4; };
            float3x3 Turn(float yaw, float tilt, float dir)
            {
                float sy, cy, st, ct, sd, cd; sincos(yaw, sy, cy); sincos(tilt, st, ct); sincos(dir, sd, cd);
                float3x3 Y = float3x3(cy, 0, sy, 0, 1, 0, -sy, 0, cy); float3 a = float3(cd, 0, sd); float t = 1 - ct;
                float3x3 T = float3x3(t * a.x * a.x + ct, t * a.x * a.y - st * a.z, t * a.x * a.z + st * a.y, t * a.x * a.y + st * a.z, t * a.y * a.y + ct, t * a.y * a.z - st * a.x, t * a.x * a.z - st * a.y, t * a.y * a.z + st * a.x, t * a.z * a.z + ct);
                return mul(T, Y);
            }
            V vert(A i)
            {
                V o = (V)0; UNITY_SETUP_INSTANCE_ID(i);
                float4x4 M = GetObjectToWorldMatrix(); float2 org = float2(M._m03, M._m23); float lod = M._m13, sp = .18 * exp2(lod);
                float2 cell = org + i.p.xy; float3 h = Hash23(cell + lod * 131.7); float2 xz = (cell + .5 + (h.xy - .5) * .75) * sp;
                float dist = distance(float3(xz.x, _GemView.y, xz.y), _GemView.xyz); float R = 17 * exp2(lod) * _GemView.w; float r0 = lod < .5 ? -1 : R * .5;
                float s = saturate((R - dist) / (R * .16)) * (lod < .5 ? 1 : saturate((dist - r0 * .84) / (r0 * .16)));
                float2 lim = (_PileSize.xy - 1) * .5 * _PileSize.z; if (abs(xz.x) > lim.x || abs(xz.y) > lim.y) s = 0;
                o.p = float4(0, 0, 2, 1); if (s <= .001) return o;
                float H = HeightAt(xz); float3 st = StrataAt(xz); float step_ = sp * .82, k = floor((H - h.z * step_) / step_), y = (k + h.z) * step_; float3 h2 = Hash33(float3(cell, k + lod * 57));
                if (H - st.y < .015) return o; y = max(y, st.y + sp * .16); y = min(y, H);
                float kind = KindOf(LayerOf(st, y), h2.x); s *= sp * (.70 + .20 * h2.y) * saturate((H - st.y) / (sp * .5) + .35);
                float wet = step(PB(int2(round(ToGrid(xz)))) + (h2.y - .5) * .30, y); int id = (int)i.p.z; float4 lp4 = LOAD_TEXTURE2D_LOD(_GemShapes, int2(id, (int)kind * 2), 0); float3 lp = lp4.xyz, ln = LOAD_TEXTURE2D_LOD(_GemShapes, int2(id, (int)kind * 2 + 1), 0).xyz;
                int c3 = id % 3, msk = (int)lp4.w; o.b = float3(c3 == 0, c3 == 1, c3 == 2) + float3(msk & 1, (msk >> 1) & 1, (msk >> 2) & 1) * 9;
                float3x3 T = Turn(h2.z * 6.283, .10 + h2.y * .95, h2.x * 91); float3 w = mul(T, lp) * s; o.n = mul(T, ln);
                o.wp = float3(xz.x, y, xz.y) + w; o.p = TransformWorldToHClip(o.wp); kind = wet > .5 ? 14 : kind; o.c = float4(_KindCol[(int)kind].rgb, kind + h2.z * .49); o.sh = MoonShadow(float3(xz.x, y + .2, xz.y)); return o;
            }
            float4 frag(V i) : SV_Target
            {
                float kind = floor(i.c.a), r = frac(i.c.a) * 2; float3 v = normalize(_WorldSpaceCameraPos - i.wp); float3 c = GemLight(i.c.rgb, normalize(i.n), v, i.wp, r, i.sh, kind); c *= 1 - InkEdge(i.b, 1.5) * .88; return float4(CelFog(c, i.wp), 1);
            }
            ENDHLSL
        }
    }
}
