Shader "Undertow/PeripheralMist"
{
    Properties
    {
        _MistColor ("Mist tint", Color) = (.095,.115,.15,1)
        _Opacity ("Opacity", Range(0,1)) = .5
        _InnerOpacity ("Central opacity", Range(0,1)) = 0
        _Mode ("Mode (sheet, curtain, horizon)", Float) = 0
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent-20" "RenderType"="Transparent" }
        Cull Off
        ZWrite Off
        Blend SrcAlpha OneMinusSrcAlpha
        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _MistColor;
                float _Opacity;
                float _InnerOpacity;
                float _Mode;
            CBUFFER_END

            struct Attributes { float4 positionOS : POSITION; float2 uv : TEXCOORD0; };
            struct Varyings { float4 positionCS : SV_POSITION; float3 world : TEXCOORD0; float2 uv : TEXCOORD1; };
            Varyings Vert(Attributes input)
            {
                Varyings output;
                output.world = TransformObjectToWorld(input.positionOS.xyz);
                output.positionCS = TransformWorldToHClip(output.world);
                output.uv = input.uv;
                return output;
            }

            float Hash(float2 samplePosition)
            {
                return frac(sin(dot(samplePosition, float2(127.1, 311.7))) * 43758.5453);
            }

            float Noise(float2 samplePosition)
            {
                float2 cell = floor(samplePosition);
                float2 t = frac(samplePosition);
                t = t * t * (3 - 2 * t);
                return lerp(lerp(Hash(cell), Hash(cell + float2(1, 0)), t.x),
                    lerp(Hash(cell + float2(0, 1)), Hash(cell + 1), t.x), t.y);
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float2 drift = input.world.xz * .065 + float2(_Time.y * .018, 0) + input.world.y * .19;
                float densityVariation = .7 + .3 * Noise(drift) + .09 * Noise(drift * 2.1);
                float edge = max(smoothstep(38, 86, abs(input.world.x)), smoothstep(19, 30, abs(input.world.z)));
                float alpha = lerp(_InnerOpacity, _Opacity, edge) * densityVariation;
                if (_Mode > 1.5)
                {
                    alpha = max(smoothstep(87, 105, abs(input.world.x)), smoothstep(23, 35, abs(input.world.z))) * _Opacity;
                    alpha *= 1 - smoothstep(145, 410, distance(input.world.xz, _WorldSpaceCameraPos.xz));
                }
                else if (_Mode > .5)
                {
                    float ends = smoothstep(0, .09, input.uv.x) * (1 - smoothstep(.91, 1, input.uv.x));
                    float height = 1 - smoothstep(.18, .97, input.uv.y);
                    alpha = _Opacity * ends * height * densityVariation;
                }
                else
                {
                    float2 rim = smoothstep(0, .08, input.uv) * (1 - smoothstep(.92, 1, input.uv));
                    alpha *= rim.x * rim.y;
                }
                return half4(_MistColor.rgb, saturate(alpha));
            }
            ENDHLSL
        }
    }
}


