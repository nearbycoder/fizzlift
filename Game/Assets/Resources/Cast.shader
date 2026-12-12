Shader "Fizzlift/FactoryOcclusion" {
 SubShader {
  Pass {
   Cull Off ZWrite Off ZTest Always
   Blend One One
   BlendOp Max
   CGPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #pragma target 3.0
   #include "UnityCG.cginc"
   struct samplePoint {float4 pos:SV_POSITION; float h:TEXCOORD0;};
   samplePoint vert(float4 vertex:POSITION){
     float3 p=mul(unity_ObjectToWorld,vertex).xyz;
     samplePoint o;
     o.pos=float4((p.xz+float2(.42,-.27)*p.y)/36.,.5,1.);
     #if UNITY_UV_STARTS_AT_TOP
       o.pos.y=-o.pos.y;
     #endif
     o.h=p.y;
     return o;
   }
   fixed4 frag(samplePoint i):SV_Target {
     clip(14.65-i.h);
     return float4(saturate(i.h/16.),0,0,1);
   }
   ENDCG
  }
 }
}
