Shader "LoopDash/NeonHorizon"
{
    Properties
    {
        [Enum(Horizon,0,Aurora,1,Eclipse,2,Prism,3)] _Sky ("Sky", Float) = 0
    }
    SubShader
    {
        Tags { "Queue"="Geometry+490" "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            Cull Off
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float _Sky;
            CBUFFER_END

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 screen : TEXCOORD0;
            };

            Varyings Vert(float3 positionOS : POSITION)
            {
                Varyings o;
                o.positionCS = TransformObjectToHClip(positionOS);
                o.screen = o.positionCS.xy * float2(_ScreenParams.x / _ScreenParams.y, _ProjectionParams.x)
                         / (2 * o.positionCS.w);
                return o;
            }

            float Hash(float2 p)
            {
                float3 h = frac(p.xyx * float3(0.1031, 0.1030, 0.0973));
                h += dot(h, h.yzx + 33.33);
                return frac((h.x + h.y) * h.z);
            }

            float Stars(float2 p, float density)
            {
                float2 cell = p * density;
                float2 id = floor(cell);
                float seed = Hash(id);
                float2 offset = float2(seed, Hash(id + 13)) * 0.72 + 0.14;
                float d = length(frac(cell) - offset) / density;
                return smoothstep(0.7, 1, seed) * (1 - smoothstep(0, 0.0024, d));
            }

            half3 Ridge(half3 sky, float2 p, float width, float seed, half3 color, half3 rim)
            {
                float cell = p.x / width;
                float index = floor(cell);
                float u = frac(cell);
                float left = Hash(float2(index, seed));
                float right = Hash(float2(index + 1, seed));
                float depth = lerp(left, right, u) * 0.2 - p.y;
                float facet = step(u, 0.5 + p.y * 1.6);
                half3 rock = color * (0.6 + left * 0.45 + facet * 0.32);
                rock *= 1 - 0.6 * smoothstep(0, 0.28, depth);
                half3 result = lerp(sky, rock, smoothstep(-0.001, 0.001, depth));
                return result + rim * exp2(-520 * abs(depth));
            }

            half3 PrismSky(half3 color, float2 sky)
            {
                float2 p = sky - float2(0.42, 0.225);
                float2 q = float2(dot(p,float2(0.985,-0.174)), dot(p,float2(0.174,0.985)));
                float diamond = abs(q.x) * 1.46 + abs(q.y);
                float edge = abs(diamond - 0.137);
                float halo = abs(diamond - 0.19);
                half3 tint = lerp(half3(0.32,0.10,0.45), half3(0.09,0.34,0.49),
                                  smoothstep(-0.14,0.14,q.y + q.x));
                color *= half3(1.16,0.82,1.08);
                color += tint * 0.34 * exp2(-13 * edge);
                float facet = 0.42 + 0.26 * step(0,q.x) + 0.18 * step(0,q.y);
                float body = 1 - smoothstep(0.135,0.138,diamond);
                color = lerp(color, tint * facet, body);
                float seam = min(abs(q.x), abs(q.y));
                color += tint * (0.36 * body * exp2(-540 * seam) + 0.65 * exp2(-430 * edge));
                color += tint * 0.55 * exp2(-390 * halo);

                float2 orbit = float2(p.x, (p.y - p.x * 0.24) * 4.5);
                float arc = abs(length(orbit) - 0.255);
                float visible = 1 - body * step(0,orbit.y);
                color += half3(0.19,0.12,0.28) * visible * (1 - smoothstep(0,0.006,arc));
                float phase = 0.38 * _Time.y;
                float2 glint = 0.255 * float2(cos(phase),sin(phase));
                color += half3(0.28,0.32,0.42) * visible * exp2(-130 * length((orbit - glint) * float2(1,0.222)));
                return color;
            }

            half3 PlanetSky(half3 color, float2 sky)
            {
                float2 p = sky - float2(0.43, 0.19);
                if (_Sky == 1)
                {
                    float wave = sky.y - 0.26 - 0.055 * sin(8 * sky.x + 0.15 * _Time.y);
                    float curtain = exp2(-13 * abs(wave)) * (0.78 + 0.22 * sin(98 * sky.x + wave * 3));
                    color = color.rbg * half3(0.46,0.62,1.2) + half3(0.018,0.15,0.12) * curtain;
                    color += half3(0.06,0.22,0.24) * (1 - smoothstep(0.051,0.053,length(p + float2(0.32,-0.08))));
                    p *= 1.45;
                }
                if (_Sky == 2)
                {
                    p = (sky - float2(0.28,0.205)) * 0.84;
                    color = color.brg * half3(0.84,0.32,0.8) + half3(0.006,0.01,0.055);
                }
                float radius = length(p);
                half3 sunset = lerp(half3(0.31,0.085,0.32), half3(0.12,0.32,0.5),
                                    smoothstep(-0.14, 0.14, p.y));
                color += half3(0.13,0.05,0.16) * exp2(-11 * abs(radius - 0.142));
                float disk = 1 - smoothstep(0.141,0.143,radius);
                float stripes = smoothstep(0,0.09,frac((p.y + 0.15) * 54) + min(0, p.y * 4));
                color = lerp(color, sunset, disk * lerp(stripes, 1, smoothstep(-0.03,0.03,p.y)));
                float2 orbit = float2(dot(p,float2(0.94,-0.342)), dot(p,float2(0.342,0.94)) * 3.6);
                float arc = abs(length(orbit) - 0.29);
                color += half3(0.13,0.2,0.31) * (1 - smoothstep(0,0.005,arc)) * (1 - disk * step(0,orbit.y));
                color += half3(0.13,0.09,0.2) * (1 - smoothstep(0,0.0016,abs(radius - 0.185)));
                if (_Sky == 2)
                {
                    color = lerp(color, half3(0.046,0.023,0.086), disk);
                    color += half3(0.58,0.22,0.065) * exp2(-145 * abs(radius - 0.142));
                }
                return color;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                float2 uv = i.screen;
                float2 travel = _WorldSpaceCameraPos.xy - float2(-48, 2);
                float2 sky = uv + travel * float2(0.0018, 0.003);
                half3 color = lerp(half3(0.024,0.025,0.088), half3(0.14,0.074,0.24),
                                   exp2(-7 * abs(sky.y + 0.1)));
                color += half3(0.04,0.09,0.15) * exp2(-5 * abs(sky.y + 0.12 + 0.08 * sin(sky.x * 5)));
                color += half3(0.26,0.35,0.5) * (Stars(sky, 23) + Stars(uv + travel * 0.006, 14));

                if (_Sky == 3)
                    color = PrismSky(color, sky);
                else
                    color = PlanetSky(color, sky);

                color = Ridge(color, uv + travel * float2(0.008,0.006) + float2(0,0.19),
                              0.16, 17, half3(0.105,0.085,0.21), half3(0.11,0.06,0.15));
                color = Ridge(color, uv + travel * float2(0.016,0.009) + float2(0,0.29),
                              0.21, 45, half3(0.055,0.065,0.15), half3(0.026,0.095,0.16));
                color = Ridge(color, uv + travel * float2(0.028,0.012) + float2(0,0.42),
                              0.24, 73, half3(0.033,0.033,0.095), half3(0.07,0.04,0.1));
                if (_Sky == 1) color = half3(color.r * 0.66, color.g + color.b * 0.21, color.b);
                return half4(color * (1 - 0.34 * smoothstep(0.24,0.62,length(uv * float2(0.65,1)))), 1);
            }
            ENDHLSL
        }
    }
}
