Shader "Fizzlift/Portrait" {
 SubShader {
  Pass {
   Cull Off ZWrite On
   CGPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #include "UnityCG.cginc"
   struct app {float4 vertex:POSITION; float3 normal:NORMAL; fixed4 color:COLOR;};
   struct v2f {float4 pos:SV_POSITION; float3 n:TEXCOORD0; fixed4 color:COLOR;};
   v2f vert(app v){
     v2f o;
     float3 p=mul(unity_ObjectToWorld,v.vertex).xyz;
     #if UNITY_UV_STARTS_AT_TOP
       p.y=-p.y;
     #endif
     float depth=.5+p.z*.22;
     #if defined(UNITY_REVERSED_Z)
       depth=1-depth;
     #endif
     o.pos=float4(p.xy,depth,1);
     o.color=v.color;
     o.n=UnityObjectToWorldNormal(v.normal);
     return o;
   }
   fixed4 frag(v2f i):SV_Target {
     float3 n=normalize(i.n);
     float sun=saturate(dot(n,normalize(float3(-.6,.8,-.52))));
     float edge=pow(1-saturate(-n.z),3);
     float glint=pow(saturate(dot(n,normalize(float3(-.32,.53,-1)))),38);
     float3 c=i.color.rgb*(.612+.21*n.y+.61*sun);
     c+=glint*.199+edge*(.152+.12*sun);
     return float4(c,1);
   }
   ENDCG
  }
 }
}
