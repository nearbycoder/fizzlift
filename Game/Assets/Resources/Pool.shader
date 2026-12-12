Shader "Fizzlift/Pool" {
 Properties{_Tint("Tint",Color)=(1,1,1,1)}
 SubShader{
  Tags {"Queue"="Transparent" "RenderType"="Transparent"}
  ZWrite Off Cull Off Blend SrcAlpha OneMinusSrcAlpha
  Pass{
   CGPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #include "UnityCG.cginc"
   struct v2f {float4 pos:SV_POSITION;float2 uv:TEXCOORD0;};
   fixed4 _Tint;
   v2f vert(float4 p:POSITION){v2f o;o.uv=p.xz*2;o.pos=UnityObjectToClipPos(p);return o;}
   fixed4 frag(v2f i):SV_Target{return fixed4(_Tint.rgb,_Tint.a*(1-smoothstep(.42,1,length(i.uv))));}
   ENDCG
  }
 }
}
