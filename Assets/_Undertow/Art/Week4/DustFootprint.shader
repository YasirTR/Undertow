Shader "Undertow/Week4/DustFootprint"
{
    Properties { _Color("Dust",Color)=(0.24,0.20,0.14,0.55) }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent" }
        Pass
        {
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Off
            Offset -1,-1
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
            half4 _Color;
            CBUFFER_END
            struct A {float4 positionOS:POSITION;float2 uv:TEXCOORD0;};
            struct V {float4 positionCS:SV_POSITION;float2 uv:TEXCOORD0;};
            V vert(A i){V o;o.positionCS=TransformObjectToHClip(i.positionOS.xyz);o.uv=i.uv;return o;}
            half4 frag(V i):SV_Target
            {
                float2 p=abs(i.uv-.5)*2;
                float edge=max(p.x,p.y);
                float ring=smoothstep(.52,.7,edge)*(1-smoothstep(.85,1,edge));
                float speckle=frac(sin(dot(floor(i.uv*220),float2(12.9898,78.233)))*43758.5453);
                return half4(_Color.rgb,_Color.a*ring*(.65+.35*speckle));
            }
            ENDHLSL
        }
    }
}
