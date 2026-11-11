Shader "Undertow/PowderSmoke"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent" }
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Cull Off
        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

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
                float2 p = input.uv * 2 - 1;
                float radius = length(p);
                float angle = atan2(p.y, p.x);
                float edge = .78 + .11 * sin(angle * 3 + radius * 5) + .06 * cos(angle * 7 - radius * 8);
                float density = 1 - smoothstep(.02, edge, radius);
                density *= .73 + .15 * sin(p.x * 13 + p.y * 7) + .12 * cos(p.y * 18 - p.x * 8);
                return half4(input.color.rgb, input.color.a * density);
            }
            ENDHLSL
        }
    }
}
