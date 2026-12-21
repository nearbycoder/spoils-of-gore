// Every individual shell near you. Position, kind and pose are pure functions of the grid cell and depth, so a shell stays
// exactly where it is until the surface drops past it, and what is underneath was always there.
Shader "Spoils/PileShells"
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
            float4 _ShellView;   // xyz = viewer, w = distance scale
            struct A { float4 p : POSITION; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct V { float4 p : SV_POSITION; float4 wp : TEXCOORD0; nointerpolation float4 c : TEXCOORD1; nointerpolation float4 d : TEXCOORD2; float3 n : TEXCOORD3; };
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
                float dist = distance(float3(xz.x, _ShellView.y, xz.y), _ShellView.xyz); float R = 17 * exp2(lod) * _ShellView.w; float r0 = lod < .5 ? -1 : R * .5;
                float s = saturate((R - dist) / (R * .16)) * (lod < .5 ? 1 : saturate((dist - r0 * .84) / (r0 * .16)));
                float2 lim = (_PileSize.xy - 1) * .5 * _PileSize.z; if (abs(xz.x) > lim.x || abs(xz.y) > lim.y) s = 0;
                o.p = float4(0, 0, 2, 1); if (s <= .001) return o;
                float H = HeightAt(xz); float3 st = StrataAt(xz); float step_ = sp * .82, k = floor((H - h.z * step_) / step_), y = (k + h.z) * step_; float3 h2 = Hash33(float3(cell, k + lod * 57));
                if (H - st.y < .015) return o; y = max(y, st.y + sp * .16); y = min(y, H);
                float kind = KindOf(LayerOf(st, y), h2.x); s *= sp * (.84 + .20 * h2.y) * saturate((H - st.y) / (sp * .5) + .35);
                float wet = step(PB(int2(round(ToGrid(xz)))) + (h2.y - .5) * .30, y); int id = (int)i.p.z, row = (int)kind * 2 + (lod < .5 ? 0 : 28); float4 lp = LOAD_TEXTURE2D_LOD(_ShellShapes, int2(id, row), 0); float3 ln = LOAD_TEXTURE2D_LOD(_ShellShapes, int2(id, row + 1), 0).xyz;
                float3x3 T = Turn(h2.z * 6.283, .06 + h2.y * h2.y * .80, h2.x * 91); float3 w = mul(T, lp.xyz) * s; o.n = mul(T, ln);
                o.wp = float4(float3(xz.x, y, xz.y) + w, lp.w); o.p = TransformWorldToHClip(o.wp.xyz); kind = wet > .5 ? 14 : kind; o.c = float4(_KindCol[(int)kind].rgb, kind + h2.z * .49); o.d = float4(_KindNose[(int)kind].rgb, MoonShadow(float3(xz.x, y + .2, xz.y))); return o;
            }
            float4 frag(V i) : SV_Target
            {
                float kind = floor(i.c.a), r = frac(i.c.a) * 2, fine = ShellFine(i.n), ink; float3 n = normalize(i.n), v = normalize(_WorldSpaceCameraPos - i.wp.xyz); float3 col = kind > 13.5 ? i.c.rgb : ShellPaint(i.c.rgb, i.d.rgb, i.wp.w, fine, ink); if (kind > 13.5) ink = 0;
                float3 c = ShellLight(col, n, v, i.wp.xyz, r, i.d.a, kind); c *= 1 - max(ink, ShellEdge(n, v) * fine) * .90; return float4(CelFog(c, i.wp.xyz), 1);
            }
            ENDHLSL
        }
    }
}
