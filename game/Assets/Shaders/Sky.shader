// Flat bands of colour, cut-paper smoke, and across the river a city whose windows are the progress bar.
Shader "Spoils/Sky"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Background" "Queue"="Background" "PreviewType"="Skybox" }
        Cull Off ZWrite Off
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Cel.hlsl"
            float4 _SkyTop, _SkyMid, _SkyLow, _SkyFill, _SkySmoke, _SkyCity;   // fill.w: share of windows lit
            float4 _DiscAt, _DiscCol, _DiscCol2;                              // direction and size of the moon or sun
            float4 _Party;                                                    // x: how much the city is celebrating
            struct V { float4 p : SV_POSITION; float3 d : TEXCOORD0; };
            V vert(float4 p : POSITION) { V o; o.p = TransformObjectToHClip(p.xyz); o.d = p.xyz; return o; }
            // One row of rooftops. Returns 1 inside a building, 2 in a lit window.
            float2 Roofs(float az, float y, float n, float lo, float hi, float seed)
            {
                float u = az * n; float c = floor(u), f = frac(u); float3 h = Hash23(float2(c, seed)); float top = lo + (hi - lo) * h.x * h.x; float roof = 0;
                if (h.y > .72) roof = (1 - abs(f * 2 - 1)) * .034; else if (h.y > .5) roof = step(abs(f - .3), .09) * .013; else if (h.y > .42) roof = step(abs(f - .5), .05) * .075 * step(.5, h.z); else if (h.y < .1) roof = sqrt(saturate(1 - pow(f * 2 - 1, 2))) * .02;
                float in_ = step(y, top + roof) * step(.02, f); float2 g = float2(f * floor(3 + h.z * 3), y * 96); float2 k = floor(g), q = frac(g); float w = step(abs(q.x - .5), .24) * step(abs(q.y - .5), .30) * step(y, top - .004) * step(.002, y); float r = Hash21(k + c * 13.7 + seed);
                float lit = step(r, _SkyFill.w); float broken = step(.94, Hash21(k + c * 3.1 + seed + 50)); return float2(in_, in_ * w * lit * (1 - broken));
            }
            float4 frag(V i) : SV_Target
            {
                float3 d = normalize(i.d); float y = d.y; float az = atan2(d.x, d.z); float2 rd = d.xz / max(length(d.xz), 1e-4);   // noise is sampled on a cylinder, so there is no seam behind you
                float e = y + (Fbm(rd * 3 + float2(0, y * 6) + 20) - .5) * .05; float3 c = _SkyLow.rgb; c = lerp(c, lerp(_SkyLow.rgb, _SkyMid.rgb, .5), step(.09, e)); c = lerp(c, _SkyMid.rgb, step(.18, e)); c = lerp(c, lerp(_SkyMid.rgb, _SkyTop.rgb, .5), step(.33, e)); c = lerp(c, _SkyTop.rgb, step(.52, e));
                // moon or sun: a disc with a flat ring round it
                float3 m = normalize(_DiscAt.xyz), r = normalize(cross(float3(0, 1, 0), m)), u = cross(m, r); float2 q = float2(dot(d, r), dot(d, u)) / _DiscAt.w; float R = dot(d, m) > 0 ? length(q) : 99;
                c = lerp(c, lerp(c, _DiscCol2.rgb, .22), Step(R, 1.9 + .03 * sin(_Time.y))); c = lerp(c, lerp(c, _DiscCol2.rgb, .40), Step(R, 1.35)); float3 mc = _DiscCol.rgb; float cr = min(length((q - float2(-.32, .28)) / float2(1, .9)) - .24, min(length(q - float2(.36, -.10)) - .16, min(length(q - float2(-.08, -.46)) - .13, length(q - float2(.18, .52)) - .09))); mc = lerp(mc, _DiscCol2.rgb, step(cr, 0) * _SkyCity.w); c = lerp(c, mc, Step(R, 1.0));
                // stars, only at night, only a few
                { float2 g = float2(az * 26, y * 34); float3 h = Hash23(floor(g)); c = lerp(c, _DiscCol.rgb, step(.93, h.z) * step(length(frac(g) - .2 - h.xy * .6), .05 + .05 * h.x) * _SkyCity.w * step(.22, y) * step(1.9, R)); }
                // smoke in cut-paper layers, drifting
                float t = _Time.y * .006; float s1 = Fbm(rd * 1.7 + float2(t, y * 5.5 + 23)) + (.20 - y) * .55, s2 = Fbm(rd * 2.4 + float2(29 - t * 1.6, y * 8 + 20)) + (.10 - y) * .9; c = lerp(c, _SkySmoke.rgb, step(.62, s1) * step(0, y)); c = lerp(c, _SkySmoke.rgb * .55, step(.70, s1) * step(0, y)); 
                // the city
                float reach = step(abs(az - .25), 1.45); float fall = 1 - smoothstep(.75, 1.45, abs(az - .25)) * .75; float yy = y + .004; if (yy < .30 && reach > 0) {
                    float2 a = Roofs(az + .37, yy / fall, 30, .07, .235, 5); c = lerp(c, _SkyCity.rgb * 1.9, a.x); c = lerp(c, float3(1.25, .80, .30), a.y * .85);
                    float2 b = Roofs(az, yy / fall, 20, .035, .15, 1); c = lerp(c, _SkyCity.rgb, b.x); c = lerp(c, float3(1.7, 1.15, .48), b.y); }
                c = lerp(c, _SkySmoke.rgb, step(.70, s2) * step(0, y) * step(y, .10) * .8);
                // fireworks, at the very end
                if (_Party.x > 0) for (int k = 0; k < 7; k++) { float tt = _Time.y * .55 + k * .371; float id = floor(tt); float ph = frac(tt); float3 h = Hash23(float2(k, id)); float2 ce = float2(-.55 + h.x * 1.6, .16 + h.y * .26); float2 dq = float2(az, y) - ce; float rr = length(dq); float an = atan2(dq.y, dq.x); float ray = step(.55, cos(an * 14 + h.z * 9)); float rad = .16 * (1 - pow(1 - ph, 3)); float on = step(rr, rad) * step(rad * (.25 + ph * .72), rr) * ray * step(ph, .85); c = lerp(c, _KindCol[(int)(h.z * 13.9)].rgb * 1.6 + .15, on * _Party.x); }
                if (y < 0) c = _SkyCity.rgb * .6; return float4(c, 1);
            }
            ENDHLSL
        }
    }
}
