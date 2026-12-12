Shader "Fizzlift/Enamel" {
 Properties { _Tint("Tint",Color)=(1,1,1,1) _Flash("Flash",float)=0 _Wound("Stain",float)=0 _Species("Species",float)=0 _Mode("Kind",float)=0 }
 SubShader {
  Pass {
   CGPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #pragma target 3.0
   #include "UnityCG.cginc"
   // Keep the packed motion ID and its comparisons at full precision across GLES, Metal and Vulkan.
   struct app {float4 vertex:POSITION; float3 normal:NORMAL; float4 color:COLOR;};
   struct v2f {float4 pos:SV_POSITION; float3 world:TEXCOORD0; float3 n:TEXCOORD1; float4 color:COLOR; float3 local:TEXCOORD2;};
   sampler2D _Wear;
   // Per-instance walk cycle, wing beat, strain and inherited crest size.
   float4 _Pose;
   float2 rotatePair(float2 p,float radians){
     float sn,cs;sincos(radians,sn,cs);
     return float2(p.x*cs-p.y*sn,p.x*sn+p.y*cs);
   }
   float4 _Tint; float _Flash,_Mode,_Night,_Wound,_Species;
   float4 _Sky,_Haze,_Deck,_Route; float _PressCount;
   v2f vert(app v){
     if(_Mode==4){
       int limb=(int)round(v.color.a*255);
       float side=sign(v.vertex.x);
       float3 pos=v.vertex.xyz;
       if(limb==1||limb==2){
         float turn=(limb==1?_Pose.x:-_Pose.x)*.37;
         pos.zy=rotatePair(pos.zy+float2(0,.14),turn)-float2(0,.14);
         pos.y+=max(0,turn)*.265;
         v.normal.zy=rotatePair(v.normal.zy,turn);
       }
       if(limb==3){
         float sweep=side*_Pose.y*.534;
         pos.xy=rotatePair(pos.xy-float2(.326*side,.072),sweep)+float2(.326*side,.072);
         v.normal.xy=rotatePair(v.normal.xy,sweep);
       }
       if(limb==4||limb==5){
         float pull=_Pose.x*.153*side+_Pose.z*.487;
         pos.yz=rotatePair(pos.yz,pull);
         pos.x*=1+.093*_Pose.w;
         v.normal.yz=rotatePair(v.normal.yz,pull);
       }
       if(limb==6){
         pos.x+=max(0.,pos.y-.49)*_Pose.y*.071;
         pos.y+=max(0.,pos.y-.49)*.39*_Pose.w;
         pos.xz*=1+_Pose.w*.203;
       }
       if(limb==7)pos.z-=_Pose.z*.139;
       if(limb==8)v.color.rgb*=1+_Pose.z*.431;
       if(limb==9)pos.xz*=1+_Pose.w*.047;
       if(limb==10) {
         float depth=saturate(-pos.y);
         pos.xz+=depth*depth*float2(_Pose.x*.226,_Pose.y*.103);
       }
       v.vertex.xyz=pos;
     }
     v2f o;o.local=v.vertex.xyz;o.pos=UnityObjectToClipPos(v.vertex);o.world=mul(unity_ObjectToWorld,v.vertex).xyz;
     if(_Mode==3){
       // Reserve the nearest depth slice for the hands on platforms with either Z convention.
       #if defined(UNITY_REVERSED_Z)
          o.pos.z=lerp(o.pos.w,o.pos.z,.038);
       #else
          o.pos.z=lerp(o.pos.w*UNITY_NEAR_CLIP_VALUE,o.pos.z,.038);
       #endif
     }
     o.n=UnityObjectToWorldNormal(v.normal);o.color=v.color*_Tint;return o;
   }
   float dash(float v,float start,float end){return smoothstep(start-.02,start+.01,v)*(1-smoothstep(end-.01,end+.02,v));}
   sampler2D _CasterAtlas;
   float _ShadowStep;
   float ShadeAt(float2 loc,float y){
     float height=tex2D(_CasterAtlas,loc).r*16;
     return smoothstep(.069,.174,height-y);
   }
   float Shade(float3 p){
     float2 uv=.5+(p.xz+float2(.42,-.27)*p.y)/72.;
     float2 d=float2(_ShadowStep,.0);
     float a=ShadeAt(uv,p.y)*2.;
     a+=ShadeAt(uv+d.xy,p.y)+ShadeAt(uv-d.xy,p.y)+ShadeAt(uv+d.yx,p.y)+ShadeAt(uv-d.yx,p.y);
     a+=ShadeAt(uv+d.xx,p.y)+ShadeAt(uv-d.xx,p.y)+ShadeAt(uv+float2(d.x,-d.x),p.y)+ShadeAt(uv+float2(-d.x,d.x),p.y);
     return a*.1*(1.-_Night*.77);
   }
   float3 Lamps(float3 p) {
     float2 delta=(frac(p.xz/float2(13.9,8)+.5)-.5)*float2(13.9,8);
     float pool=exp2(-.055*dot(delta,delta));
     float2 roof=p.xz+float2(-.42,.27)*(22-p.y);
     float2 framing=abs(frac(roof/float2(3.75,8)+.5)-.5)*float2(3.75,8);
     float glass=(1-smoothstep(8.6,9.31,abs(roof.x)))
        *(.28+.72*smoothstep(.07,.44,framing.x)*smoothstep(.15,.79,framing.y));
     float side=exp2(-.19*max(0.,min(30-abs(p.x),24-abs(p.z))));
     float occlusion=Shade(p);
     float3 day=float3(.677,.767,.83)+float3(.574,.49,.353)*glass+pool*float3(.281,.179,.081)+side*.154;
     day*=1-occlusion*float3(.383,.34,.29);
     return lerp(day,float3(.246,.394,.572)+pool*float3(.657,.469,.251),_Night);
   }
   float3 Air(float3 col,float d){
     float3 smoke=lerp(float3(.537,.639,.672),float3(.18,.305,.421),_Night);
     return lerp(col,smoke,1-exp2(-max(d-3.,0.)*.014));
   }
   float4 frag(v2f i):SV_Target {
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
       float nearest=abs(p.x);
       if(_PressCount>1.5)nearest=min(nearest,abs(p.x+13.9));
       if(_PressCount>2.5)nearest=min(nearest,abs(p.x-13.9));
       // The cutout and the paired walls beneath it share the exact same intake coordinates.
       clip(max(nearest-1.575,abs(p.y-.9)-1.347));
       float2 q=p/2.4;
       float2 cell=abs(frac(q)-.5);
       float2 aa=min(fwidth(q),.5);
       float2 groove=1-smoothstep(.0005,.005+aa*.67,.5-cell);
       float joint=max(groove.x,groove.y);
       float arena=smoothstep(2.68,2.74,p.y);
       float3 col=lerp(float3(.315,.362,.381),lerp(_Deck.rgb,float3(.696,.667,.581),.88),arena);
       float tile=frac(sin(dot(floor(q),float2(11.71,7.156)))*49.034);
       float4 wear=tex2D(_Wear,p*.1666);
       float4 grit=tex2D(_Wear,p*.872);
       float scuff=(wear.x-.5)*.33+(grit.x-.5)*.19+(wear.y-.5)*.09+(grit.y-.5)*.24;
       col*=.901+.113*tile+scuff;
       float2 dotpos=(cell-.464)*2.4;
       float bolt=1-smoothstep(.018,.032+min(.16,aa.x),length(dotpos));
       col*=1-(.31-.19*arena)*joint-.26*bolt*saturate(1-aa.x*22);
       float2 ridges=frac(p*float2(8,7))-.5;
       col+=.039*(1-smoothstep(.141,.259,length(ridges)))*saturate(1-aa.x*43)*(1-arena);
       float edge=min(30-abs(p.x),24-abs(p.y));
       float strip=dash(abs(p.x),24.45,24.62)+dash(abs(p.y),18.36,18.51);
       float2 lane=float2(abs(p.x),p.y);
       float pitch=frac((p.y+abs(p.x)*.615)*1.38);
       float hazard=dash(p.y,2.08,2.48)*smoothstep(.41,.51,pitch);
       strip+=dash(p.y,1.844,1.961)+dash(p.y,3.19,3.31);
       strip+=dash(lane.x,4.39,4.55)*step(p.y,-1.92)*step(.38,frac(p.y*.51));
       // Worn yellow stops below the shutters and recessed guide rails to the docks.
       float dock=min(lane.x,abs(lane.x-13.9));
       float zone=dash(p.y,17.67,23.1);
       strip+=dash(dock,3.31,3.42)*zone;
       hazard+=dash(p.y,17.7,18.15)*step(dock,3.4)*smoothstep(.46,.53,pitch);
       float track=zone*dash(dock,2.12,2.29);
       col=lerp(col,float3(.18,.207,.212),track*.8);
       col+=float3(.22,.208,.184)*track*dash(dock,2.18,2.24);
       float apron=length(p-float2(0,-21.5));
       strip+=dash(apron,3.44,3.61);
       col=lerp(col,float3(1,.904,.616),saturate(strip)*.79);
       col=lerp(col,float3(1,.676,.13),hazard);
       float shadow=smoothstep(23.2,25.4,lane.x)*smoothstep(-11.,-4.,p.y);
       shadow=max(shadow,smoothstep(17.,20.,p.y));
       float2 reflected=p+v.xz*(13.2/max(.125,v.y));
       float2 lampDist=(frac(reflected/float2(13.9,8)+.5)-.5)*float2(13.9,8);
       float spec=exp2(-.223*dot(lampDist,lampDist))*smoothstep(.015,.295,v.y);
       float glazing=1-smoothstep(5.81,11.,abs(p.x-v.x*4));
       float fresnel=pow(1-saturate(v.y),4);
       col+=.082*spec+(.10+glazing*.078)*fresnel*(1+scuff*3);
       col*=1-.122*joint;
       float ao=(1-smoothstep(1.58,2.72,max(nearest,abs(p.y-.9))))*.38;
       ao+=.3*(1-smoothstep(2.48,4.12,max(nearest,abs(p.y+5.55)*1.33)));
       col*=Lamps(i.world)*(.966-.226*shadow-.381*(1-smoothstep(.1,3.16,edge))-ao);
       return float4(Air(col,distanceToView),1);
     }
     float3 n=normalize(i.n);
     float3 l=normalize(float3(-.5,.862,.276));
     float3 base=i.color.rgb;
     float3 p=(_Mode==3||_Mode==4)?i.local:i.world;
     float3 an=abs(n);
     float2 uv=an.y>.71?p.xz:(an.x>an.z?p.zy:p.xy);
     float4 grit=tex2D(_Wear,uv*(_Mode==3?4:1.134));
     float4 patina=tex2D(_Wear,uv*.244);
     float roughness=clamp(.45+(grit.x-.5)*.25+(patina.x-.5)*.544,.19,.82);
     float sun=saturate(dot(n,l));
     float rim=pow(1-saturate(dot(n,v)),3);
     float lambert=saturate(n.y*.5+.5);
     float y=i.world.y;
     float ao=.65+.35*smoothstep(.0,1.28,y);
     if(_Mode==3||_Mode==4)ao=1;
     float3 incident=(_Mode==3)?float3(1.04,1,.964):Lamps(i.world);
     float3 bounced=lerp(float3(.398,.371,.323),float3(.813,.911,1.),lambert);
     float3 albedo=base;
     float scratches=(grit.g-.5)*.139+(patina.x-.5)*.273+(grit.r-.5)*.214;
     if(_Mode==5){
        float2 panel=abs(frac((uv+.016)/float2(2.28,1.331))-.5);
        float2 width=min(.15,fwidth(uv)*.307);
        float2 seam=smoothstep(.49-width,.501+width,panel);
        float plate=max(seam.x,seam.y);
        float wall=step(.63,abs(n.x)+abs(n.z))*step(23.36,max(abs(p.x)-5.8,abs(p.z)));
        scratches-=plate*wall*.168;
        scratches+=wall*(patina.z-.48)*.173;
        if(y>12.5 && base.r>.53 && base.b<.39 && base.g<.52)albedo=lerp(base,_Route.rgb,.144);
        ao*=.77+.23*smoothstep(.21,2.9,abs(y-6.453));
     }
     albedo*=1+scratches;
     if(_Mode==4){
        float ridges=sin(uv.y*86+2.5*sin(uv.x*17)+grit.y*3);
        float specks=smoothstep(.615,.72,grit.a);
        float pith=step(.12,base.r+base.g+base.b);
        albedo*=1+pith*(.121*specks+.022*ridges+.166*(grit.g-.5));
        albedo+=.047*float3(1,.73,.46)*pith*specks*sun;
        // Vary pore size and wax by species. Fade the small detail beyond the near group.
        float nearDetail=1-smoothstep(3.,10.,distanceToView);
        if(nearDetail>0. && pith>0.){
          float2 peel=uv*float2(2.83,2.5);
          float4 grain=tex2D(_Wear,peel+patina.rr*.031);
          float wax=smoothstep(.48,.67,grain.a);
          float pore=smoothstep(.64,.87,grain.g);
          float valley=sin(uv.x*19.+grit.r*3.+sin(uv.y*24.));
          float3 finish=1;
          if(_Species<1.5)finish+=.121*wax-.194*pore+.039*valley;
          else if(_Species<3.5)finish+=float3(.061,.094,.156)*(1.-wax)-.062*pore;
          else if(_Species<4.5)finish+=.093*valley*grit.a+.054*wax;
          else finish+=.131*(grain.r-.5)-.093*pore+.062*valley;
          albedo*=lerp(float3(1,1,1),finish,nearDetail);
        }
        incident=lerp(incident,float3(1.013,1.002,.967),.38);
     }
     if(_Mode==3){
        float r=sin(uv.y*354)*sin(uv.x*351);
        albedo*=1+.04*r+.177*(patina.g-.5);
     }
     float3 col=albedo*(bounced+sun*float3(.499,.388,.25))*incident*ao;
     float3 h=normalize(v+l);
     float light=pow(saturate(dot(n,h)),54)*(.32-roughness*.24);
     float3 reflection=reflect(-v,n);
     float strip=smoothstep(.747,.961,reflection.y);
     float edge=rim*max(.23,n.y*.5+.62);
     col+=(light+strip*.079+edge*.192)*incident*ao;
     float hot=step(.971,base.r)*step(.974,base.g)*step(.768,base.b);
     float cold=step(.944,base.g)*step(.818,base.b)*step(base.r,.82);
     col=lerp(col,float3(1,.96,.796),hot);
     col=lerp(col,float3(.584,1,.962),cold);
     if(_Mode==4){
        float lens=saturate(1.-abs(i.color.a*255.-8.));
        col+=float3(.171,.134,.083)*rim*sun+float3(.085,.089,.039)*pow(saturate(dot(n,h)),79);
        col+=lens*(float3(.37,.46,.51)*pow(saturate(dot(n,normalize(v+float3(.53,.32,-.84)))),42)+strip*.206);
        col+=float3(.081,.164,.191)*rim*max(0.,dot(n,float3(.62,.39,-.26)));
     }
     if(_Mode==3)col+=float3(.107,.125,.129)*rim+float3(.075,.071,.06)*pow(saturate(dot(n,h)),51);
     if(_Wound>0.){
        float2 pos=(i.local.xz+float2(.32,.77)*i.local.y)*(_Mode==3?3.2:.879);
        float2 runs=tex2D(_Wear,pos*float2(.822,.414)).ra;
        float2 beads=tex2D(_Wear,pos*float2(1.493,1.363)).ra;
        float wet=runs.r*.64+beads.g*.36;
        float coverage=_Wound*(_Mode==3?.26:.208);
        float mask=smoothstep(.756-coverage,.795-coverage,wet);
        float spray=smoothstep(.798-.124*_Wound,.838-.102*_Wound,beads.g);
        float pits=saturate(mask+.84*spray);
        float3 red=lerp(float3(.181,.003,.021),float3(.73,.034,.076),saturate(3*wet-1.32));
        red=red*(.67+.474*lambert)+light*.721+strip*.107;
        col=lerp(col,red,pits*.941);
     }
     col=lerp(col,float3(1,.909,.692),_Flash);
     return float4(Air(col,distanceToView),1);
   }
   ENDCG
  }
 }
}
