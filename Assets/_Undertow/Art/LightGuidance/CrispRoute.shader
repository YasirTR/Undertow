Shader "Undertow/CrispRoute" {
Properties { _Color("Color",Color)=(.65,.48,.22,1) }
SubShader { Tags { "RenderPipeline"="UniversalPipeline" "Queue"="AlphaTest" "RenderType"="TransparentCutout" } Cull Off ZWrite Off
Pass { HLSLPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
float4 _Color;struct A{float4 vertex:POSITION;float2 uv:TEXCOORD0;};struct V{float4 pos:SV_POSITION;float2 uv:TEXCOORD0;};
V vert(A v){V o;o.pos=TransformObjectToHClip(v.vertex.xyz);o.uv=v.uv;return o;}
float4 frag(V i):SV_Target {clip(.64-frac(i.uv.y/1.2));return _Color;}
ENDHLSL }
}}
