Shader "Fizzlift/Sherbet" {
 Properties { _Tint("Tint",Color)=(1,1,1,1) _Flash("Flash",float)=0 _Mode("Kind",float)=0 }
 SubShader {
  Pass {
   CGPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #pragma target 3.0
   #include "UnityCG.cginc"
   struct app {float4 vertex:POSITION; float3 normal:NORMAL; fixed4 color:COLOR;};
   struct v2f {float4 pos:SV_POSITION; float3 world:TEXCOORD0; float3 n:TEXCOORD1; fixed4 color:COLOR;};
   fixed4 _Tint; float _Flash,_Mode;
   float4 _Sky,_Haze,_Deck;
   v2f vert(app v){
     v2f o;o.pos=UnityObjectToClipPos(v.vertex);o.world=mul(unity_ObjectToWorld,v.vertex).xyz;
     o.n=UnityObjectToWorldNormal(v.normal);o.color=v.color*_Tint;return o;
   }
   float dash(float v,float start,float end){return smoothstep(start-.02,start+.01,v)*(1-smoothstep(end-.01,end+.02,v));}
   fixed4 frag(v2f i):SV_Target {
     float3 v=_WorldSpaceCameraPos-i.world;
     float distanceToView=length(v);
     v=normalize(v);
     if(_Mode==1){
       float t=saturate(.095-v.y*1.38);
       float3 col=lerp(_Haze.rgb,_Sky.rgb,sqrt(t));
       float sun=dot(v,normalize(float3(.57,-.41,-1)));
       col+=float3(1,.76,.32)*(.16*pow(saturate(sun),24)+.68*smoothstep(.991,.992,sun));
       return float4(col,1);
     }
     if(_Mode==2){
       float2 p=i.world.xz;
       float r=length(p);
       float band=floor(p.y*1.52);
       float2 coord=float2(p.x*.234+band*.382,p.y*1.52);
       float2 edge=abs(frac(coord)-.5);
       float2 aa=min(fwidth(coord),.5);
       float gap=max(1-smoothstep(.0,.009+aa.x,.5-edge.x),1-smoothstep(.0,.043+aa.y,.5-edge.y));
       float3 col=_Deck.rgb*(.965+.06*frac(sin(band*44.135+floor(coord.x)*11.7)*137.86));
       col*=1-gap*.155;
       col+=.018*sin(p.y*59+sin(p.x*2)+cos(p.x));
       float angle=atan2(p.y,p.x);
       float paint=dash(r,11.65,11.82)+dash(r,5.46,5.56)+dash(r,2.85,3.03);
       paint+=dash(r,3.19,3.37)*step(.5,frac(angle*6.3662));
       paint+=dash(r,10.94,11.34)*step(.6,frac(angle*7.64));
       float mark=abs(p.x)+abs(p.y);
       paint+=dash(mark,1.65,1.92)+dash(mark,.0,.92);
       col=lerp(col,float3(1,.992,.833),saturate(paint)*.83);
       col=lerp(col,float3(.2,.70,.66),smoothstep(12,12.08,r));
       col=lerp(col,float3(1,.745,.205),smoothstep(12.64,12.68,r));
       col*=lerp(1,.76,smoothstep(11.8,13.16,r));
       return float4(col,1);
     }
     float3 n=normalize(i.n);
     float3 l=normalize(float3(-.49,.839,-.38));
     float light=dot(n,l);
     float3 base=i.color.rgb;
     float3 col=base*lerp(float3(.66,.641,.77),float3(1.085,1.048,1.0),smoothstep(-.33,.7,light));
     col+=float3(.045,.036,.09)*(1-saturate(light));
     col+=float3(.12,.073,.04)*max(0,-n.y)*base;
     float rim=1-saturate(dot(n,v));
     col+=float3(.21,.26,.23)*rim*rim*saturate(n.y+.67);
     col+=float3(.17,.145,.10)*pow(saturate(dot(n,normalize(l+v))),34);
     col=lerp(col,float3(1,1,.91),_Flash);
     col=lerp(col,_Haze.rgb,.8*smoothstep(19.,88.,distanceToView));
     return float4(col,1);
   }
   ENDCG
  }
 }
}
