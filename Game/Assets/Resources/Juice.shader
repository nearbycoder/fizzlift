Shader "Fizzlift/Juice" {
 SubShader {
  Tags {"Queue"="Transparent+7" "RenderType"="Transparent"}
  ZWrite Off Cull Off Blend SrcAlpha OneMinusSrcAlpha
  Pass {
   CGPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #pragma target 3.0
   #include "UnityCG.cginc"
   struct v2f {float4 pos:SV_POSITION;float4 uv:TEXCOORD0;float4 color:COLOR;float3 world:TEXCOORD1;};
   float _Night,_PressCount;
   sampler2D _Wear;
   v2f vert(float4 vertex:POSITION,float4 uv:TEXCOORD0,float4 color:COLOR) {
     v2f o;o.pos=UnityObjectToClipPos(vertex);if(uv.z==4) {
       o.pos=float4(vertex.x,vertex.y*_ProjectionParams.x,UNITY_NEAR_CLIP_VALUE,1);
     }
     o.uv=uv;o.color=color;o.world=vertex.xyz;return o;
   }
   fixed4 frag(v2f i):SV_Target {
     float mode=floor(i.uv.z+.5);
     float2 p=i.uv.xy;
     float3 c=i.color.rgb;
     float a=i.color.a;
     if(mode==5) {
       float2 field=tex2D(_Wear,p*.449+i.uv.w).ra;
       float mist=saturate(1-dot(p,p));
       a*=mist*mist*saturate(field.x*3.+field.y-1.264);
     }
     else if(mode==4) {
       float2 field=tex2D(_Wear,p*.321+i.uv.w).ra;
       float2 w=p+(field-.5)*.311;
       float r=length(w);
       float fleck=(1-smoothstep(.59,.79,r))*smoothstep(.482,.653,field.y);
       float mask=1-smoothstep(.281,.36,r);
       c=lerp(c*.544,c*1.24,saturate(.5-p.y))+.479*exp2(-211*dot(w-float2(-.128,.193),w-float2(-.128,.193)));
       a*=max(fleck,mask);
     }
     else if(mode==1 || mode==2) {
       float2 at=i.world.xz;
       clip(min(29.95-abs(at.x),23.88-abs(at.y)));
       float lane=abs(at.x);
       if(_PressCount>1.5)lane=min(lane,abs(at.x+13.9));
       if(_PressCount>2.5)lane=min(lane,abs(at.x-13.9));
       clip(max(lane-1.58,abs(at.y-.9)-1.35));
       float seed=i.uv.w;
       float2 n=tex2D(_Wear,p*.37+seed).ra-.5;
       float2 u=p+n*.095;
       float r=length(u);
       float angle=atan2(u.y,u.x)+seed*5.26;
       float fringe=.081*sin(angle*7)+.072*cos(angle*4)+.065*sin(13*angle+1.63)+.065*sin(angle*22+n.y);
       float stream=pow(max(0.,sin(19*angle+cos(angle*9)+n.x*1.63)),8);
       float radius=.493+.33*n.x+fringe+.191*stream;
       if(mode==2)radius=.662+fringe*.44+.094*n.x;
       float edge=radius-r;
       float aa=clamp(fwidth(edge)*.67,.005,.085);
       float2 cells=u*12.+seed*21;
       float2 centre=frac(sin(float2(127.1,311.7)*dot(floor(cells),float2(17,3)))*1941.17);
       float speck=length(frac(cells)-.25-centre*.5);
       float flecks=(1-smoothstep(.011,.095+centre.y*.17,speck))*smoothstep(.18,.64,centre.x)*(1-smoothstep(.63,.95,r));
       float mask=smoothstep(-aa,aa,edge);
       float3 lit=c*(.817+.373*n.x+.251*n.y+.18*sin(angle*4+r*6.21));
       float bevel=1-smoothstep(.004,.049,abs(edge-.024));
       float2 glare=tex2D(_Wear,at*float2(.46,1.732)).rb;
       float sheen=smoothstep(.551,.724,glare.x*.73+glare.y*.27);
       lit+=float3(.651,.421,.413)*(sheen*.321+bevel*max(0.,u.y+u.x)*.94);
       lit*=.631+.369*smoothstep(.0,.021,edge);
       c=lit;
       a*=max(mask,flecks);
     }else if(mode==3){
       float t=p.y*.5+.5;
       float width=(.103+.524*t*t)+.069*sin(12*t+i.uv.w);
       float d=abs(p.x+.171*sin(5*t+i.uv.w)*sin(t*3.14159));
       a*=1-smoothstep(width*.78,width,d);
       c=c*(.81+.434*t)+.14*smoothstep(.37,.68,p.x)*t;
     }else{
     p.x*=1.-.332*p.y;
     float r=dot(p,p);
     float glint=dot(p-float2(-.32,.43),p-float2(-.32,.43));
     c=c*(.743+.52*p.y+.22*sqrt(saturate(1-r)))+float3(.99,.813,.722)*exp2(-36*glint);
     a*=1-smoothstep(.74,.989,r);
     }
     return float4(c*(1-.353*_Night),a);
   }
   ENDCG
  }
 }
}
