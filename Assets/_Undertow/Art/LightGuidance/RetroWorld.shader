Shader "Undertow/RetroWorld" {
Properties { _MainTex("World",2D)="white"{} }
SubShader { Tags { "Queue"="Overlay" } Cull Off ZWrite Off ZTest Always
Pass { HLSLPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "UnityCG.cginc"
sampler2D _MainTex;float4 _MainTex_TexelSize;float4 _Retro;float _ShadowLift;float _ScreenGrain;
struct appdata {float4 vertex:POSITION;float2 uv:TEXCOORD0;};struct v2f {float4 pos:SV_POSITION;float2 uv:TEXCOORD0;};
v2f vert(appdata v){v2f o;o.pos=UnityObjectToClipPos(v.vertex);o.uv=v.uv;return o;}
float hash(float2 p){return frac(sin(dot(p,float2(127.1,311.7)))*43758.5453);}
float4 frag(v2f i):SV_Target {
 float2 grid=float2(_Retro.x*abs(_MainTex_TexelSize.z/_MainTex_TexelSize.w),_Retro.x);
 float2 uv=lerp(i.uv,(floor(i.uv*grid)+.5)/grid,_Retro.y);
 float band=floor(uv.y*34);float n=hash(float2(band,floor(_Retro.w*18)));
 uv.x+=((n>.78)?(n-.5)*.07:0)*_Retro.z;
 float3 col=tex2D(_MainTex,saturate(uv)).rgb;
 col.r=lerp(col.r,tex2D(_MainTex,saturate(uv+float2(.005*_Retro.z,0))).r,_Retro.z);
 float noise=hash(uv*1000+floor(_Retro.w*24))-.5;
 col+=noise*(.0015*_Retro.y+.04*_Retro.z+_ScreenGrain);
 col*=1-.12*_Retro.z*(.5+.5*sin(uv.y*900));
 col=lerp(col,floor(saturate(col)*63+.5)/63,_Retro.y*.35);
 float3 tone=saturate(col);
 col+=_ShadowLift*float3(1.04,1,.94)*sqrt(tone)*(1-tone);
 return float4(saturate(col),1);
}
ENDHLSL }
}}
