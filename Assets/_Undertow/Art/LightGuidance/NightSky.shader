Shader "Undertow/NightSky"
{
    Properties
    {
        _Zenith ("Zenith", Color) = (0.006,0.012,0.033,1)
        _Horizon ("Horizon", Color) = (0.038,0.055,0.095,1)
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" }
        Cull Off
        ZWrite Off
        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
                half4 _Zenith;
                half4 _Horizon;
            CBUFFER_END
            struct Attributes { float4 positionOS:POSITION; };
            struct Varyings { float4 positionCS:SV_POSITION; float3 direction:TEXCOORD0; };
            Varyings Vert(Attributes input)
            {
                Varyings output;
                output.positionCS=TransformObjectToHClip(input.positionOS.xyz);
                output.direction=input.positionOS.xyz;
                return output;
            }
            half4 Frag(Varyings input):SV_Target
            {
                float altitude=saturate(normalize(input.direction).y);
                return half4(lerp(_Horizon.rgb,_Zenith.rgb,pow(altitude,.45)),1);
            }
            ENDHLSL
        }
    }
}
