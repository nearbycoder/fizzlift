Shader "Fizzlift/Study" {
 SubShader {
  Tags {"Queue"="Background"}
  Pass {
   Cull Off ZWrite Off ZTest Always
   CGPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #include "UnityCG.cginc"
   sampler2D _Stops;
   float4 _Frame;
   struct Varying { float4 pos:SV_POSITION; float2 uv:TEXCOORD0; };
   Varying vert(float4 p:POSITION){
      Varying o;
      o.pos=float4(p.xz*2.,.5,1);
      o.pos.y*=_ProjectionParams.x;
      o.uv=p.xz+.5;
      return o;
   }
   float4 frag(Varying i):SV_Target{
      float2 p=(i.uv-_Frame.xy)*float2(_Frame.z,1.);
      float2 uv=float2(saturate(.65+p.x*.37),1.-(_Frame.w*336.+168.-clamp(p.y*398.,-162.,162.))/2048.);
      float3 poster=tex2D(_Stops,uv).rgb;
      float depth=1.-smoothstep(.10,.69,length(p));
      float3 light=lerp(float3(.044,.1,.114),poster,.18+.32*depth);
      float vignette=smoothstep(.0,.31,i.uv.y)*(1.-smoothstep(.75,1.,i.uv.y));
      float3 c=lerp(float3(.045,.118,.133),light,vignette);
      float ring=length(p);
      float grid=saturate(.5-abs(frac(ring*19.-.26)-.5)*26.);
      c+=grid*float3(.045,.082,.081)*smoothstep(.1,.19,ring)*(1.-smoothstep(.29,.4,ring));
      float2 base=(p+float2(0.,.253))*float2(3.2,21.);
      c*=1.-.51*saturate(1.-dot(base,base));
      return float4(c,1);
   }
   ENDCG
  }
 }
}
