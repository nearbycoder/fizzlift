Shader "Fizzlift/Vapor" {
 Properties { _Tint("Tint",Color)=(1,1,1,1) _Flash("Swirl",Float)=0 }
 SubShader {
  Tags {"Queue"="Transparent+10" "RenderType"="Transparent"}
  ZWrite Off Cull Off Blend SrcAlpha OneMinusSrcAlpha
  Pass {
   CGPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #include "UnityCG.cginc"
   struct v2f {float4 pos:SV_POSITION;float2 uv:TEXCOORD0;};
   fixed4 _Tint;
   float _Flash;
   sampler2D _Wear;
   v2f vert(float4 p:POSITION) {v2f o;o.uv=p.xz*2;o.pos=UnityObjectToClipPos(p);return o;}
   fixed4 frag(v2f i):SV_Target {
     float r2=dot(i.uv,i.uv);
     float mist=tex2D(_Wear,i.uv*.23+_Flash*.14).r;
     float soft=saturate(1-r2);
     float glow=soft*soft/(1+8*r2);
     float smoke=soft*soft*saturate((mist-.25)*2.6);
     return float4(_Tint.rgb,_Tint.a*(_Flash>0?smoke:glow));
   }
   ENDCG
  }
 }
}
