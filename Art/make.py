"""Blender 5, blender -b -t 6 -P Art/make.py. Local coordinates: x, up, depth."""
import bpy, bmesh, math, struct, random
from pathlib import Path
from math import sin,cos,pi,radians as rad
from mathutils import Vector, Euler, Quaternion
root=Path(__file__).resolve().parent
bpy.ops.wm.read_factory_settings(use_empty=True)
ink='172023'; navy='344144'; teal='346460'; sea='589185'; foam='ABF5E5'; milk='D3D3BF'; white='FFFFFF'; red='9F3E27'; dark='54291E'; brass='C67627'; gold='E7A532'; lime='76943F'; leaf='395933'; brown='68432B'; wood='9E6843'; blush='BF6842'
flavors=['D7601E','9DB941','4284B6','845397','BB3E58','D59225']
high=['E57623','B3C456','518EC4','9556A8','D95261','EBA62B']
shades=['8B3317','4C712F','304761','4F3359','742C42','875124']
lite=False;parts={}; mats={}; prefab=''; motion=0
def start(name):
    global prefab
    prefab=name; parts[name]=[]
def finish(p,c,r=(0,0,0),bevel=0,smooth=False):
    a=bpy.context.object
    a["motion"]=motion
    a.location=p[0],p[2],p[1]
    a.rotation_euler=Euler([rad(r[0]),rad(r[2]),rad(r[1])],'XYZ')
    if c not in mats:
        mat=mats[c]=bpy.data.materials.new(c)
        mat.diffuse_color=[(int(c[i:i+2],16)/255)**2.2 for i in (0,2,4)]+[1]
    a.data.materials.append(mats[c])
    if smooth:
        for f in a.data.polygons:f.use_smooth=True
    if bevel:
        b=a.modifiers.new('Edge radius','BEVEL');b.width=bevel;b.segments=3;b.harden_normals=True
        w=a.modifiers.new('Weighted','WEIGHTED_NORMAL');w.keep_sharp=True
    parts[prefab].append((a,c));return a
def primitive(name,create,**args):
    mesh=bpy.data.meshes.new(name)
    data=bmesh.new()
    create(data,**args)
    data.to_mesh(mesh)
    data.free()
    ob=bpy.data.objects.new(name,mesh)
    bpy.context.collection.objects.link(ob)
    bpy.context.view_layer.objects.active=ob
    return ob

def ball(x,y,z,w,h,d,c,rz=0,rx=0,n=16):
    if lite:n=7
    primitive('Ellipsoid',bmesh.ops.create_uvsphere,u_segments=n,v_segments=max(5,n//2),radius=.5)
    a=finish((x,y,z),c,(rx,0,rz),smooth=True)
    a.scale=w,d,h;return a
def box(x,y,z,w,h,d,c,b=.0,rz=0,rx=0,ry=0):
    primitive('Panel',bmesh.ops.create_cube,size=1)
    for v in bpy.context.object.data.vertices:v.co=[v.co[0]*w,v.co[1]*d,v.co[2]*h]
    return finish((x,y,z),c,(rx,ry,rz),b)
def cone(x,y,z,r,t,h,c,rx=0,rz=0,n=20,b=0):
    if lite:n=5
    primitive('Shaft',bmesh.ops.create_cone,segments=n,radius1=r,radius2=t,depth=h,cap_ends=True,cap_tris=False)
    return finish((x,y,z),c,(rx,0,rz),b)
def rod(A,B,r,c,n=12,t=None,b=0):
    a=Vector((A[0],A[2],A[1]));v=Vector((B[0],B[2],B[1]))-a
    o=cone(*[(x+y)/2 for x,y in zip(A,B)],r,r if t==None else t,v.length,c,n=n,b=b)
    o.rotation_euler=v.to_track_quat('Z','Y').to_euler();return o
def ring(x,y,z,r,u,c,rx=0,n=28):
    bpy.ops.mesh.primitive_torus_add(major_radius=r,minor_radius=u,major_segments=n,minor_segments=8)
    return finish((x,y,z),c,(rx,0,0),smooth=True)
def pipe(points,r,c):
    for a,b in zip(points,points[1:]):rod(a,b,r,c)
    for a in points[1:-1]:ball(*a,r*2,r*2,r*2,c,n=12)
def badge(x,y,z,w,c):
    for j in (-1,1):box(x+j*.23*w,y,z,.61*w,.21*w,.06*w,c,.03*w,rz=-j*34)
exec(compile((root/'forms.py').read_text(),str(root/'forms.py'),'exec'))
exec(compile((root/'anatomy.py').read_text(),str(root/'anatomy.py'),'exec'))
# Each of the six species has a distinct rig and silhouette.
exec(compile((root/'orchard.py').read_text(),str(root/'orchard.py'),'exec'))
orchard_anatomy()
exec(compile((root/'pulp.py').read_text(),str(root/'pulp.py'),'exec'))
exec(compile((root/'wild.py').read_text(),str(root/'wild.py'),'exec'))
for k,c in enumerate(flavors):
    d=shades[k]
    start('core'+str(k))
    ball(0,0,0,.615,.57,.61,c,n=12)
    ring(0,-.045,0,.28,.037,milk,n=12)
    ball(-.105,.128,-.208,.111,.123,.076,white,n=8)
    cone(0,.29,0,.148,.014,.19,c,n=10)
    start('soda'+str(k))
    cone(0,.32,0,.22,.23,.57,c,n=16,b=.04)
    cone(0,.666,0,.23,.117,.172,c,n=16)
    cone(0,.785,0,.117,.117,.15,c,n=16)
    cone(0,.872,0,.142,.142,.08,brass,n=16,b=.012)
    cone(0,.34,0,.23,.237,.271,milk,n=16)
    box(0,.34,-.234,.184,.182,.036,d,.016)
    box(0,.34,-.246,.091,.091,.016,gold,rz=45)
    start('splat'+str(k))
    ball(0,0,0,1.34,.018,1.02,d,n=13)
    for a in range(8):
        ball(.71*sin(a*2.4),.002,.55*cos(a*2.4),.21+(a%3)*.154,.013,.22+(a%4)*.108,d,n=8)
    start('bit'+str(k));ball(0,0,0,1,1,1,c,n=8)
start('crown')
cone(0,.04,0,.475,.506,.174,steel,n=16)
ring(0,.119,0,.482,.052,gold)
for i in range(8):
    a=i*pi*.25;x=.49*sin(a);z=.49*cos(a)
    cone(x,.254,z,.185,.016,.343,gold,n=6)
    ball(x,.42,z,.096,.096,.096,milk,n=8)
    ball(x*1.08,.064,z*1.08,.089,.084,.089,red,n=8)
start('halo');ring(0,0,0,.45,.047,gold);ring(0,-.088,0,.37,.023,milk)
start('star')
for a in [0,90]:ball(0,0,0,.26,1,.23,'FFED72',a,n=8)
start('bottleworks')
# Hydraulic press, a single pressure vessel and bolted casings
for j in (-1,1):
    for k in (-1,1):
        box(j*2.08,.19,k*1.329,.583,.367,.691,rubber,.039)
        box(j*2.08,.416,k*1.329,.633,.21,.709,steel,.023)
box(0,.554,0,5.088,.542,3.455,ink,.078)
box(0,1.892,.048,4.918,2.535,3.307,teal,.113)
box(0,3.233,0,5.181,.331,3.483,'34474A',.046)
box(0,3.458,0,4.947,.149,3.229,steel,.021)
box(0,1.466,-1.676,3.167,1.936,.483,navy,.084)
box(0,1.466,-1.853,2.92,1.692,.339,'0B1518',.039)
box(0,.778,-2.074,3.219,.228,.371,steel,.031)
box(0,2.564,-1.818,3.283,.308,.394,ink,.024)
for j in range(13):box((j-6)*.244,2.568,-2.033,.127,.264,.023,gold,.006,-26)
for j in (-1,1):
    for k in range(2):
        box(2.46*j,1.777,-.725+k*1.54,.132,1.77,1.403,'2B4244',.051)
        for i in range(6):box(2.563*j,1.334+i*.176,-.735+k*1.54,.083,.087,1.116,ink,.017)
    box(1.98*j,1.965,-1.666,.721,2.201,.131,brass,.021)
    box(1.98*j,1.978,-1.739,.633,2.108,.065,navy,.019)
    for i in range(7):
        box(1.98*j,1.146+i*.149,-1.791,.551,.061,.069,ink)
    for i in range(3):
        cone(1.987*j,2.379+i*.227,-1.831,.067,.067,.144,[red,foam,brass][i],90,n=12)
    for k in range(2):
        x=1.936*j
        z=-.926+k*1.755
        cone(x,4.235,z,.215,.215,1.401,navy,n=18,b=.024)
        cone(x,5.088,z,.141,.141,.535,steel,n=16)
        for y in [3.599,4.857,5.263]:cone(x,y,z,.261,.261,.119,brass,n=16,b=.016)
    for k in range(2):
        z=.221+k*.578
        pipe([(j*2.46,2.48,z),(j*2.729,2.48,z),(j*2.729,3.922,z),(j*2.558,4.084,z),(j*1.19,4.084,z)],.099,brass if k else steel)
        for y in (2.835,3.616):cone(j*2.728,y,z,.139,.139,.132,ink,n=12)
    for y in (.557,3.221,5.362):
        for i in range(4):cone(j*(.446+.526*i),y,-1.756,.064,.064,.071,steel,90,n=6)
cone(0,4.366,0,1.296,1.296,1.846,'547477',n=32,b=.087)
for y in (3.719,4.843):cone(0,y,0,1.344,1.344,.211,steel,n=32,b=.02)
box(0,5.453,0,4.922,.411,3.324,navy,.062)
box(0,5.686,0,4.936,.124,3.351,brass,.026)
for j in (-1,1):
    cone(j*1.85,5.922,.56,.266,.266,.453,steel,n=16)
    cone(j*1.85,6.108,.56,.296,.296,.132,ink,n=16)
cone(0,5.963,0,.716,.669,.453,teal,n=24,b=.055)
cone(0,6.217,0,.652,.652,.092,steel,n=24,b=.014)
box(0,2.935,-1.729,2.641,.322,.244,ink,.038)
for i in range(16):box(-1.14+i*.15,2.936,-1.857,.109,.149,.017,foam if i<11 else steel)
for r,z,c in [(.549,-1.294,ink),(.502,-1.388,steel),(.442,-1.451,milk)]:
    cone(0,4.312,z,r,r,.142,c,90,n=32,b=.017)
for i in range(-6,7):
    a=i*.299
    box(.364*sin(a),4.312+.364*cos(a),-1.532,.026,.073,.018,red if i>3 else ink,.002,-i*17)
start('dial')
box(.0,.118,0,.043,.473,.026,red,.008)
cone(0,0,-.022,.059,.059,.042,ink,90,n=12)
start('roller')
rod((-1.411,0,0),(1.411,0,0),.216,'665C87',n=16)
for i in range(11):rod((-1.365+.25*i,0,0),(-1.26+.25*i,0,0),.254,milk,n=12)
# Oilskin sleeves, layered cuff, thumb gusset and articulated knuckle guards
for j,side in [(-1,'left'),(1,'right')]:
    start(side)
    for z,r,t,h,c in [(-.257,.127,.108,.321,'354747'),(-.154,.135,.139,.064,'0E171A'),(-.12,.141,.143,.014,brass),(-.084,.143,.127,.054,'283235'),(-.029,.118,.129,.089,'1E292E')]:
        rod((0,0,z-h/2),(0,0,z+h/2),r,c,24,t,.006)
    ball(0,-.011,.116,.304,.268,.325,'342E24',n=24)
    box(0,.049,.104,.276,.166,.243,'635340',.062)
    box(0,.124,.094,.224,.038,.146,'322E29',.017)
    for i in range(5):box(0,.144,.048+.022*i,.191,.011,.012,'534839',.004)
    for k in (-1,1):
        for i in range(8):box(k*.101,.14,.032+i*.016,.003,.004,.009,'D6B981')
    ball(-j*.122,-.035,.128,.123,.191,.249,'483924',26*j,17,n=16)
    ball(-j*.129,.015,.089,.103,.102,.167,'6C553A',23*j,20,n=14)
    for i in range(4):
        x=j*(i-1.5)*.068
        z=.231-.015*abs(i-1)-.014*i
        box(x,.026,z,.068,.165,.102,'322C25',.029,rz=3*i)
        box(x,.095,z-.01,.061,.059,.094,'776049',.021,rx=11)
        box(x,.121,z-.01,.047,.027,.067,'222729',.012,rx=11)
        ball(x,-.069,z-.046,.073,.104,.119,'594532',rx=48,n=12)
    box(j*.064,.139,-.091,.121,.016,.051,ink,.007)
    for i in range(3):box(j*(.036+i*.022),.15,-.091,.01,.004,.034,brass)
start('basket')
box(0,.073,0,1.93,.146,1.21,navy,.052)
for j in (-1,1):
    for i in range(2):
        box(0,.213+i*.238,.565*j,1.88,.172,.113,teal,.027)
        box(.915*j,.213+i*.238,0,.104,.172,1.11,teal,.024)
    for k in (-1,1):box(.887*j,.339,k*.534,.185,.634,.182,steel,.027)
    box(0,.586,.555*j,1.946,.099,.165,brass,.019)
    box(.911*j,.586,0,.136,.099,1.12,gold,.021)
    box(0,.34,j*.635,.582,.394,.041,steel,.018)
    badge(0,.335,j*.674,.368,milk)
start('hatch')
for j in (-1,1):
    box(j*1.76,.082,0,.432,.164,3.56,ink,.044)
    box(0,.082,j*1.537,3.194,.164,.486,ink,.044)
for j in (-1,1):
    box(j*1.792,.221,0,.323,.331,3.547,teal,.069)
    box(j*1.702,.375,0,.103,.061,3.36,foam,.02)
    box(0,.206,j*1.538,3.437,.274,.418,navy,.064)
    for k in range(11):
        box(-1.48+.296*k,.347,j*1.54,.156,.036,.373,gold,ry=20)
        box(-1.48+.296*k,.227,j*1.751,.15,.161,.021,gold,rz=22)
    pipe([(1.811*j,.163,-1),(1.811*j,.65,-1.11),(1.811*j,.835,-.856),(1.811*j,.835,.856),(1.811*j,.65,1.11),(1.811*j,.163,1)],.073,brass)
    for k in (-1,1):ball(j*1.79,.386,k*1.55,.22,.128,.22,milk)
start('vane')
for j in range(5):
    a=j*2*pi/5
    box(.55*sin(a),.55*cos(a),0,.372,.784,.144,'558899',.063,-j*72+18)
cone(0,0,-.063,.218,.218,.266,navy,90)
cone(0,0,-.188,.143,.143,.112,gold,90)
start('vent')
for r,z,c in [(1.27,.015,ink),(1.163,-.07,brass),(1.037,-.114,'153353')]:
    cone(0,0,z,r,r,.174,c,90,n=32,b=.032)
start('pod')
# A little mail dirigible with a pull-down ramp and running lights.
box(0,1.673,.628,5.079,3.175,2.439,ink,.119)
box(0,1.785,-.36,4.92,2.912,1.385,milk,.391)
box(0,1.553,-.711,4.432,2.422,.968,teal,.284)
box(0,1.481,-.973,3.994,2.22,.643,ink,.168)
box(0,1.352,-1.207,3.696,1.995,.29,'111831',.091)
box(0,3.274,-.248,4.623,.547,1.537,brass,.136)
box(0,3.614,-.486,2.88,.384,1.018,ink,.166)
for j in (-1,1):
    for x in (.473,1.041):
        ball(j*x,3.655,-.979,.471,.197,.148,foam)
    box(j*2.343,1.47,-.858,.514,2.498,.647,red,.146)
    for y in (.618,1.151,1.678,2.214):
        cone(j*2.337,y,-1.19,.153,.153,.094,navy,90)
        cone(j*2.337,y,-1.23,.115,.115,.115,gold,90)
    pipe([(j*2.499,.72,-.61),(j*2.704,.72,-.662),(j*2.704,2.723,-.662),(j*2.498,2.723,-.609)],.077,brass)
box(0,.179,-1.885,3.749,.18,1.644,navy,.073,rx=-8)
for i in range(6):box(0,.177+i*.031,-2.487+i*.237,3.662,.101,.176,brass if i%2 else gold,rx=-8)
start('relay')
cone(0,.136,0,1.218,1.062,.272,ink,b=.058)
ring(0,.27,0,1.034,.043,foam)
for j in range(8):
    a=j*pi/4
    cone(.814*sin(a),.314,.814*cos(a),.112,.083,.154,gold,n=8)
start('chute')
for j in (-1,1):
    box(j*3.21,2.414,0,.77,4.936,1.076,ink,.16)
    box(j*3.21,2.414,-.278,.649,4.786,.917,teal,.113)
    for i in range(7):box(j*3.205,.488+i*.6,-.747,.476,.285,.082,gold,.021,rz=j*22)
    box(j*2.957,2.322,-.732,.094,4.437,.066,foam,.015)
box(0,4.874,0,7.286,.867,1.217,ink,.196)
box(0,4.905,-.481,7.109,.584,.614,sea,.144)
for i in range(3):box(-1.989+i*1.989,4.91,-.791,1.756,.187,.124,milk,.051)
box(0,2.212,.531,6.135,4.51,.118,'121532')
start('shutter')
for i in range(9):
    box(0,.248+.493*i,0,5.744,.491,.23,'425876',.042)
    box(0,.091+.493*i,-.113,5.689,.104,.083,'273B5C',.018)
for i in range(3):badge(0,1.34+.685*i,-.166,1.42,gold)
start('silo')
for y,r,t,h,c in [(0.41,1.54,1.54,.82,navy),(1,1.44,1.44,.62,brass),(4.1,1.312,1.312,6,sea),(4,1.329,1.329,1.9,milk),(7.14,1.446,1.446,.39,brass),(7.54,1.313,.57,.476,red),(8,.522,.426,.664,navy)]:
    cone(0,y,0,r,t,h,c,b=.063)
for y in [1.38,2.8,5.26,6.61]:ring(0,y,0,1.314,.094,teal)
for j in [-1,1]:pipe([(j*.444,1.38,-1.194),(j*.444,1.38,-1.593),(j*.444,6.4,-1.593),(j*.444,6.4,-1.197)],.119,brass)
start('pendant')
cone(0,.27,0,.191,.191,.411,navy)
cone(0,0,0,.948,.295,.544,navy)
ring(0,-.268,0,.912,.083,gold)
ball(0,-.263,0,1.787,.175,1.787,'FFFCC8')
start('fern')
box(0,.11,0,1.241,.481,.771,navy,.059)
box(0,.35,0,1.274,.069,.813,steel,.014)
for i in range(8):
    x=.443*sin(i*2.4);z=-.467+.162*cos(i*2.4)
    end=-.33-(i*7%8)*.237
    rod((x,.44,-.167),(x*1.23,end,z),.017,leaf,n=6)
    for k in range(3+(i*7)%8):
        y=.48+(end-.48)*k/(3+(i*7)%8)
        ball(x*1.236+.127*sin(k*2.4),y,z,.135,.386,.094,lime if (k+i)%4==0 else leaf,54*sin(k*2.4),21,n=8)
# Extruded enamel type. All source fonts are distributed with the game.
font=bpy.data.fonts.load(str(root.parent/'Game/Assets/Resources/Type/Display.ttf'))
for key,words in [('arrive','ARRIVALS'),('supply','FRUIT FREIGHT'),('dispatch','DISPATCH'),('skyworks','FIZZLIFT'),('number1','01'),('number2','02'),('number3','03'),('milltype','PRESS'),('upstairs','SKY DECK'),('keepClear','KEEP CLEAR'),('cargo','CARGO  07'),('line','INFEED'),('exit','EXIT'),('level','UPPER LEVEL')]:
    start(key)
    bpy.ops.object.text_add()
    d=bpy.context.object.data
    d.body=words;d.font=font;d.size=1.058;d.align_x='CENTER';d.align_y='CENTER'
    d.extrude=.019;d.resolution_u=5;d.space_character=1.075
    bpy.ops.object.convert(target='MESH')
    finish((0,0,0),'EEE9D6',(90,0,0))
exec(compile((root/'equipment.py').read_text(),str(root/'equipment.py'),'exec'))
exec(compile((root/'platform.py').read_text(),str(root/'platform.py'),'exec'))
exec(compile((root/'works.py').read_text(),str(root/'works.py'),'exec'))
start('balloon')
for i in range(12):
    a=i*pi/6;ball(1.47*sin(a),.07,1.47*cos(a),1.57,4.66,1.57,milk if i%2 else red)
ball(0,0,0,3.78,5.41,3.78,brass)
cone(0,-2.57,0,.62,1.435,1.44,red)
cone(0,-3.218,0,.59,.662,.183,brass)
for i in (-.46,.46):
    for j in (-.46,.46):rod((i,-3.22,j),(i,-4.52,j),.046,brown)
box(0,-4.58,0,1.22,.878,1.22,wood,.116)
box(0,-4.21,0,1.287,.213,1.287,brass,.047)
start('isle')
cone(0,-1.1,0,1.31,3.79,3.89,'AD7782',n=9)
cone(0,.71,0,3.6,4.15,.77,'F5A578',n=9)
cone(0,1.17,0,4.21,4.04,.67,'6CC775',n=9)
for i in range(7):
    a=i*2.4;x=2.632*sin(a);z=2.632*cos(a)
    cone(x,-.69,z,.673,1.18,2.99+i*.098,'CD8875',n=7)
    rod((x,1,z),(x,2.9,z),.144,brown)
    ball(x,2.91,z,1.85,2.31+i%3,1.85,leaf if i%2 else lime,n=10)
box(0,2.91,0,2.22,3.11,2.109,milk,.11)
cone(0,5.25,0,2.07,.124,2.14,red,n=5)
for j in (-1,1):box(j*.467,3.224,-1.062,.435,.64,.062,teal)
start('cloud')
for i in range(6):ball(i*1.895-4.65,.49*sin(i*4),.51*cos(i*2),4.76,2.62+(i%3)*1.37,4.2,'FFFDF4',n=12)
start('palm')
for j in range(7):cone(.128*j,.37+.726*j,0,.348-.019*j,.318-.021*j,.764,wood if j%2 else brown,rz=-10)
for i in range(9):
    a=i*2.4
    v=Vector((cos(a),sin(a),.36 if i%2 else -.13))
    o=ball(.78+1.21*cos(a),5.14+v.z*1.26,1.21*sin(a),1.11,.355,3.97,leaf if i%2 else lime,n=12)
    o.rotation_euler=v.to_track_quat('Y','Z').to_euler()
for j in range(3):ball(.78+.42*cos(j*2.1),4.89,.42*sin(j*2.1),.68,.71,.68,brass)
start('mill')
cone(0,2.4,0,1.52,1.05,4.8,milk,n=12)
cone(0,5.34,0,1.46,.103,1.74,red,n=12)
for j in range(3):ring(0,.53+j*1.62,0,1.473-j*.153,.066,teal,n=12)
box(0,1,-1.483,.886,2.1,.197,teal,.08)
start('fan')
for j in range(4):
    a=j*pi/2
    box(1.7*sin(a),1.7*cos(a),0,.17,3.55,.187,brown,rz=j*90)
    box(2.38*sin(a)+.23*cos(a),2.38*cos(a)-.23*sin(a),.062,.66,2.25,.096,milk,.043,rz=j*90)
ball(0,0,0,.82,.82,.68,brass)
start('limeTree')
cone(0,2,0,.492,.315,5.41,brown,n=9)
for i in range(12):
    a=i*2.4
    y=4.18+i*.208
    x=(2.15-i*.126)*sin(a);z=(2.15-i*.126)*cos(a)
    ball(x,y,z,2.93,2.718,2.721,leaf if i%2 else lime,n=12)
    ball(x*1.66,y-.54,z*1.66,.789,1,.848,gold,n=10)
start('cap')
cone(0,1.9,0,.73,.369,4.2,milk,n=12)
ball(0,4.49,0,4.681,2.622,4.763,'9858DA',n=20)
ring(0,4.31,0,2.245,.16,'FDA9FC')
for j in range(8):
    a=j*pi/4
    ball(1.835*sin(a),5.21,1.835*cos(a),.697,.473,.635,milk,n=10)
start('shard')
for i in range(-1,2):
    h=4 if i else 7
    rod((0,-.2,0),(i*2.088,h,0),1.073,foam if i else '368AFA',n=6,t=.841)
    rod((i*2.088,h,0),(i*2.58,h+1.32,0),.843,white if i else sea,n=6,t=.031)
start('cactus')
for i in range(-1,2):
    h=5.761 if i==0 else 3.459+i*.511
    x=i*1.386
    rod((x,h*.43,0),(x,h,0),.63,leaf)
    rod((0,0,0),(x,h*.43,0),.63,leaf)
    ball(x,h,0,1.26,1.26,1.26,leaf)
    for j in range(5):
        a=j*1.257
        ball(x+.388*sin(a),h+.593,.388*cos(a),.571,.709,.55,red if i else gold,n=10)
    for j in range(4):cone(x,h*(.5+.114*j),-.685,.131,.01,.348,milk,90,n=6)
start('solar')
for j in range(2):cone(0,3.54*j+1.2,0,1.25 if j else 1.693,1.17 if j else 1.311,3.568,milk,n=12)
for j in range(5):cone(0,1.5*j,0,1.853-.131*j,1.792-.131*j,.488,brass,n=12)
cone(0,7.316,0,2.07,.076,2.5,teal,n=8)
ball(0,8.862,0,1.149,1.149,1.149,gold,n=12)
ring(0,8.86,0,1.56,.158,brass,90)
start('box');box(0,0,0,1,1,1,white)
start('sky');ball(0,0,0,1,1,1,white,n=32)
start('pad');cone(0,0,0,.5,.5,2,white,n=64)
exec(compile((root/'foundry.py').read_text(),str(root/'foundry.py'),'exec'))
exec(compile((root/'color.py').read_text(),str(root/'color.py'),'exec'))
exec(compile((root/'occlusion.py').read_text(),str(root/'occlusion.py'),'exec'))
# Single draw per prop. Preserve split normals and vertex colors.
bpy.context.view_layer.update()
dep=bpy.context.evaluated_depsgraph_get()
path=root.parent/'Game/Assets/Resources/Fizz.bytes'
with path.open('wb') as f:
    for name,objects in parts.items():
        verts=[];indices=[]
        for o,c in objects:
            ob=o.evaluated_get(dep);mesh=ob.to_mesh();mesh.calc_loop_triangles()
            M=ob.matrix_world;N=M.to_3x3().inverted().transposed();lut={}
            materials=[bytes.fromhex(mat.name[:6])+bytes([o.get("motion",0)]) for mat in mesh.materials]
            normals=mesh.corner_normals
            for tri in mesh.loop_triangles:
                rgb=materials[tri.material_index]
                for l in reversed(tri.loops):
                    idx=mesh.loops[l].vertex_index
                    no=normals[l].vector
                    key=(idx,tri.material_index,*(round(v,4) for v in no))
                    if key not in lut:
                        p=M@mesh.vertices[idx].co;n=(N@no).normalized()
                        lut[key]=len(verts)
                        verts.append(struct.pack('<6f',p.x,p.z,p.y,n.x,n.z,n.y)+rgb)
                    indices.append(lut[key])
            ob.to_mesh_clear()
        pigment(verts,name)
        if name.startswith(('mob','boss','trait','husk','remnant')) or name in ['right','left','bottleworks','nozzle','bee','gauntlet','pressTrim']:
            bake_occlusion(verts,indices,name)
        assert len(verts)<65536,name
        print(name,len(verts),len(indices)//3)
        f.write(bytes([len(name)])+name.encode()+struct.pack('<ii',len(verts),len(indices)))
        f.write(b''.join(verts));f.write(struct.pack('<%di'%len(indices),*indices))
bpy.ops.file.pack_all()
# Place sources in an exploded library for editing in Blender.
for idx,(name,objects) in enumerate(parts.items()):
    group=bpy.data.collections.new(name);bpy.context.scene.collection.children.link(group)
    for o,c in objects:
        for owner in list(o.users_collection):owner.objects.unlink(o)
        group.objects.link(o)
        o.location.x+=(idx%7)*16
        o.location.y+=(idx//7)*12
bpy.ops.wm.save_as_mainfile(filepath=str(root/'Fizzlift.blend'),compress=True)
