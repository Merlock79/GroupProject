Shader "LoopDash/ModeGate"
{
    Properties
    {
        _Color ("Light", Color) = (0.3,1,0.7,1)
        _Ship ("Ship glyph", Float) = 0
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            Cull Off
            ZWrite Off
            Blend SrcAlpha OneMinusSrcAlpha
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _Color;
                float _Ship;
            CBUFFER_END

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 p : TEXCOORD0;
            };

            Varyings Vert(float3 positionOS : POSITION)
            {
                Varyings o;
                o.positionCS = TransformObjectToHClip(positionOS);
                o.p = positionOS.xy;
                return o;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                float2 p = i.p;
                float2 q = abs(p) - float2(0.54, 1.2);
                float edge = max(max(q.x, q.y), (q.x + q.y + 0.26) * 0.7071);
                float rim = abs(edge);
                float aa = max(fwidth(edge), 0.006);
                float core = 1 - smoothstep(0.028, 0.028 + aa, rim);
                float shell = (1 - smoothstep(0.018, 0.018 + aa, abs(edge - 0.14)))
                            * smoothstep(0.25, 0.32, abs(p.y));
                float pulse = 0.5 + 0.5 * cos(5 * p.y - 4 * _Time.y);
                float halo = exp2(-10 * rim);
                float fill = 1 - smoothstep(-aa, aa, edge);

                // A square or a swept wing identifies the destination without relying on hue.
                float square = abs(max(abs(p.x), abs(p.y)) - 0.235) - 0.035;
                float wing = max(abs(p.y) - (0.38 - p.x) * 0.44, abs(p.y) * 0.62 - p.x - 0.13);
                float glyph = 1 - smoothstep(0, aa, lerp(square, wing, _Ship));
                float bright = max(core, glyph);
                half3 tint = _Color.rgb;
                half3 light = tint * (0.25 + halo + shell * 0.8 + pulse * 0.12)
                            + bright * (tint * 0.7 + 0.65);
                float alpha = saturate(fill * 0.48 + halo + shell + bright);
                return half4(light, alpha);
            }
            ENDHLSL
        }
    }
}
