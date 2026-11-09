Shader "Undertow/Skybox/OvercastPanorama"
{
 Properties {
  _MainTex("Approved panorama",2D)="gray"{}
  _Exposure("Brightness",Range(0,3))=1
  _Rotation("Rotation",Range(0,360))=0
  _SeamWidth("Edge blend",Range(0.005,0.15))=0.06
  _ZenithColor("Zenith",Color)=(0.08,0.1,0.13,1)
  _HorizonColor("Horizon haze",Color)=(0.18,0.17,0.16,1)
 }
 SubShader {
  Tags {"Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox"}
  Cull Off ZWrite Off
  Pass {
   CGPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #include "UnityCG.cginc"
   sampler2D _MainTex;float _Exposure,_Rotation,_SeamWidth;float4 _ZenithColor,_HorizonColor;
   struct appdata {float4 vertex:POSITION;};
   struct v2f {float4 position:SV_POSITION;float3 direction:TEXCOORD0;};
   v2f vert(appdata v){v2f o;o.position=UnityObjectToClipPos(v.vertex);o.direction=v.vertex.xyz;return o;}
   fixed4 frag(v2f i):SV_Target {
    float3 d=normalize(i.direction);
    float u=frac(atan2(d.x,d.z)/UNITY_TWO_PI+0.5+_Rotation/360.0);
    // The approved concept is a sky hemisphere, not a full-sphere photograph.
    float elevation=asin(clamp(d.y,-1,1))/(UNITY_PI*0.5);
    float v=saturate(elevation);
    float3 sky=tex2D(_MainTex,float2(u,v)).rgb;
    // Blend both edge strips symmetrically, making longitude 0/1 continuous.
    float seam=1-smoothstep(0,_SeamWidth,min(u,1-u));
    sky=lerp(sky,tex2D(_MainTex,float2(1-u,v)).rgb,seam*0.5);
    sky=lerp(sky,_ZenithColor.rgb,smoothstep(.8,1,v));
    sky=lerp(_HorizonColor.rgb,sky,smoothstep(-.06,.05,elevation));
    return float4(sky*_Exposure,1);
   }
   ENDCG
  }
 }
 Fallback Off
}
