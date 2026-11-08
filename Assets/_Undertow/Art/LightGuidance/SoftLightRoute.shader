Shader "Undertow/SoftLightRoute"
{
    Properties { [HDR] _Color ("Light color", Color) = (2.3, 1.05, 0.24, 1) }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent" }
        Pass
        {
            Blend SrcAlpha One
            ZWrite Off
            Cull Off
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
                half4 _Color;
            CBUFFER_END
            struct Attributes { float4 positionOS : POSITION; float2 uv : TEXCOORD0; half4 color : COLOR; };
            struct Varyings { float4 positionCS : SV_POSITION; float2 uv : TEXCOORD0; half4 color : COLOR; };
            Varyings Vert(Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.uv = input.uv;
                output.color = input.color;
                return output;
            }
            half4 Frag(Varyings input) : SV_Target
            {
                float edge = pow(saturate(1.0 - abs(input.uv.x * 2.0 - 1.0)), 1.7);
                float flow = pow(saturate(sin(input.uv.y * 2.0 - _Time.y * 1.6) * 0.5 + 0.5), 5.0);
                return half4(_Color.rgb * (0.65 + flow * 0.65), edge * input.color.a * _Color.a);
            }
            ENDHLSL
        }
    }
}
