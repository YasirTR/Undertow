Shader "Undertow/InteractionHalo"
{
    Properties
    {
        [HDR] _Color ("Glow color", Color) = (2.5, 1.35, 0.35, 1)
        _Width ("World width", Float) = 0.018
        [HideInInspector] _Cull ("Cull", Float) = 1
        [HideInInspector] _ColorMask ("Color mask", Float) = 15
        [HideInInspector] _StencilComp ("Stencil comparison", Float) = 8
        [HideInInspector] _StencilPass ("Stencil pass", Float) = 0
        [HideInInspector] _StencilWriteMask ("Stencil write mask", Float) = 0
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent+10" "RenderType"="Transparent" }
        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        CBUFFER_START(UnityPerMaterial)
            half4 _Color;
            float _Width;
        CBUFFER_END
        struct Attributes { float4 positionOS : POSITION; float3 normalOS : NORMAL; };
        struct Varyings { float4 positionCS : SV_POSITION; };
        Varyings Expanded(Attributes input, float width)
        {
            Varyings output;
            float3 positionWS = TransformObjectToWorld(input.positionOS.xyz);
            positionWS += TransformObjectToWorldNormal(input.normalOS) * width;
            output.positionCS = TransformWorldToHClip(positionWS);
            return output;
        }
        Varyings Inner(Attributes input) { return Expanded(input, _Width); }
        half4 Bright(Varyings input) : SV_Target { return half4(_Color.rgb, _Color.a * 0.65); }
        ENDHLSL
        Pass
        {
            Name "Bright edge"
            Cull [_Cull]
            ColorMask [_ColorMask]
            Stencil
            {
                Ref 4
                ReadMask 4
                WriteMask [_StencilWriteMask]
                Comp [_StencilComp]
                Pass [_StencilPass]
            }
            ZWrite Off
            ZTest LEqual
            Blend SrcAlpha One
            HLSLPROGRAM
            #pragma vertex Inner
            #pragma fragment Bright
            ENDHLSL
        }
    }
}
