Shader "Undertow/Week4/MirrorDistortion"
{
    Properties { _ReflectionTex("Reflection",2D)="black"{} _Distortion("Distortion",Range(0,1))=0 _EffectTime("Clock",Float)=0 }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
        Pass
        {
            Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            TEXTURE2D(_ReflectionTex); SAMPLER(sampler_ReflectionTex);
            CBUFFER_START(UnityPerMaterial)
            float4x4 _MirrorVP;
            float _Distortion,_EffectTime;
            CBUFFER_END
            struct Attributes { float4 positionOS:POSITION; float2 uv:TEXCOORD0; };
            struct Varyings { float4 positionCS:SV_POSITION; float4 reflection:TEXCOORD0; float2 uv:TEXCOORD1; };
            Varyings vert(Attributes input)
            {
                Varyings o; float3 world=TransformObjectToWorld(input.positionOS.xyz);
                o.positionCS=TransformWorldToHClip(world); o.reflection=mul(_MirrorVP,float4(world,1));o.uv=input.uv;return o;
            }
            half4 frag(Varyings i):SV_Target
            {
                float2 uv=i.reflection.xy/i.reflection.w*.5+.5;
                #if UNITY_UV_STARTS_AT_TOP
                uv.y=1-uv.y;
                #endif
                float wave=sin(i.uv.y*32+_EffectTime*1.8)*.004+sin(i.uv.y*83-_EffectTime*.7)*.002;
                uv.x+=wave*_Distortion;
                float shift=.003*_Distortion;
                half3 c=SAMPLE_TEXTURE2D(_ReflectionTex,sampler_ReflectionTex,saturate(uv)).rgb;
                c.r=SAMPLE_TEXTURE2D(_ReflectionTex,sampler_ReflectionTex,saturate(uv+float2(shift,0))).r;
                c.b=SAMPLE_TEXTURE2D(_ReflectionTex,sampler_ReflectionTex,saturate(uv-float2(shift,0))).b;
                return half4(c*.94,1);
            }
            ENDHLSL
        }
    }
}
