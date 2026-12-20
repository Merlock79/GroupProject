Shader "LoopDash/FinishVortex"
{
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            Blend One One
            Cull Off
            ZWrite Off
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 p : TEXCOORD0;
            };

            Varyings Vert(float3 positionOS : POSITION)
            {
                Varyings o;
                o.positionCS = TransformObjectToHClip(positionOS);
                o.p = positionOS.xy * 2;
                return o;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                float2 p = i.p;
                float t = _Time.y;
                float r = length(p);
                float angle = atan2(p.y, p.x + 0.00001);
                float swirl = angle + r * 5.5 - 2.4 * t;
                float drift = sin(3 * angle - 1.6 * t + r * 8);
                float filament = abs(sin(2 * swirl + 0.4 * drift));
                float glow = exp2(-6 * r) * (0.65 + 0.15 * sin(5 * t));
                half3 light = half3(0.38,0.88,1.2) * (glow + 1.5 * exp2(-36 * r));
                light += half3(0.08,0.58,0.86) * exp2(-13 * filament - 4 * r);

                // Split the spiral into lanes of falling sparks with different angular speeds.
                for (int lane = 0; lane < 3; lane++)
                {
                    float phase = (angle + r * (2.1 + lane) - t * (1.2 + lane * 0.4)) / TWO_PI;
                    float segment = frac(phase) * (19 + lane * 4);
                    float seed = frac((floor(segment) + 7 * lane) * 0.618034);
                    float radius = frac(seed - t * (0.29 + 0.08 * lane));
                    float2 delta = float2((frac(segment) - 0.5) * max(r,0.15), r - radius);
                    float spark = exp2(-dot(delta * delta, float2(5500,1350)));
                    light += lerp(half3(0.2,0.95,1.4),half3(1.45,0.87,0.34),seed) * spark;
                }
                return half4(light * (1 - smoothstep(0.54,0.96,r)), 1);
            }
            ENDHLSL
        }
    }
}
