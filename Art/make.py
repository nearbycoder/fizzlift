"""Blender 5, blender -b -t 6 -P Art/make.py. Local coordinates: x, up, depth."""
import bpy, math, struct, random
from pathlib import Path
from math import sin,cos,pi,radians as rad
from mathutils import Vector, Euler, Quaternion
root=Path(__file__).resolve().parent
bpy.ops.wm.read_factory_settings(use_empty=True)
ink='202044'; navy='343460'; teal='11899B'; sea='16C2B9'; foam='86FFF1'; milk='FFF3D2'; white='FFFFFF'; red='F9484F'; dark='A92D47'; brass='FF9F2C'; gold='FFCF39'; lime='9BE43F'; leaf='109E6D'; brown='9E503D'; wood='DD8753'; blush='FF8061'
flavors=['FF7731','8DE742','4997FF','B668FE','FF4885','FFCA24']
shades=['E43B26','169C64','3D4BD2','7335A6','CB2161','F68319']
parts={}; mats={}; prefab=''
def start(name):
    global prefab
    prefab=name; parts[name]=[]
def finish(p,c,r=(0,0,0),bevel=0,smooth=False):
    a=bpy.context.object
    a.location=p[0],p[2],p[1]
    a.rotation_euler=Euler([rad(r[0]),rad(r[2]),rad(r[1])],'XYZ')
    if c not in mats:
        mat=mats[c]=bpy.data.materials.new(c)
        mat.diffuse_color=[(int(c[i:i+2],16)/255)**2.2 for i in (0,2,4)]+[1]
    a.data.materials.append(mats[c])
    if smooth:
        for f in a.data.polygons:f.use_smooth=True
    if bevel:
        b=a.modifiers.new('Sugar edge','BEVEL');b.width=bevel;b.segments=3;b.harden_normals=True
        w=a.modifiers.new('Weighted','WEIGHTED_NORMAL');w.keep_sharp=True
    parts[prefab].append((a,c));return a
def ball(x,y,z,w,h,d,c,rz=0,rx=0,n=16):
    bpy.ops.mesh.primitive_uv_sphere_add(segments=n,ring_count=max(5,n//2),radius=.5)
    a=finish((x,y,z),c,(rx,0,rz),smooth=True)
    a.scale=w,d,h;return a
def box(x,y,z,w,h,d,c,b=.0,rz=0,rx=0,ry=0):
    bpy.ops.mesh.primitive_cube_add(size=1)
    for v in bpy.context.object.data.vertices:v.co=[v.co[0]*w,v.co[1]*d,v.co[2]*h]
    return finish((x,y,z),c,(rx,ry,rz),b)
def cone(x,y,z,r,t,h,c,rx=0,rz=0,n=20,b=0):
    bpy.ops.mesh.primitive_cone_add(vertices=n,radius1=r,radius2=t,depth=h)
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
for k,c in enumerate(flavors):
    d=shades[k]
    start('mob'+str(k))
    h=[1.24,1.34,1.15,1.18,1.34,1.52][k]
    ball(0,.05,0,1.43,h,1.26,c,n=24)
    ball(0,-.29,-.04,1.18,.66,1.12,d)
    for j in [-1,1]:
        ball(.345*j,-.53,-.14,.51,.31,.64,d,j*14)
        ball(.35*j,-.48,-.21,.46,.21,.55,c,j*14)
        ball(.67*j,-.19,-.08,.26,.37,.31,d,j*29)
        ball(.67*j,-.12,-.10,.24,.3,.28,c,j*29)
        # rim, milk-white eyeball, pupil and a pair of highlights
        ball(.267*j,.09,-.556,.42,.48,.196,ink,16*j)
        ball(.267*j,.09,-.589,.378,.42,.175,white,16*j)
        ball(.235*j,.072,-.659,.221,.286,.091,ink)
        ball(.235*j-.037,.129,-.705,.076,.085,.025,white,n=10)
        ball(.235*j+.04,.028,-.707,.028,.035,.022,'94C8FB',n=8)
        ball(.48*j,-.124,-.48,.187,.084,.058,'FF6052' if k!=4 else 'FFAC61',j*22,n=12)
        ball(.274*j,.305,-.594,.523,.133,.159,ink,(21 if k==0 else -22)*j)
        ball(.5*j,.26,-.36,.105,.06,.07,milk,n=10)
    ball(0,-.203,-.606,.47,.267,.11,ink)
    ball(0,-.267,-.648,.246,.082,.052,'FF5776')
    for j in [-1,1]:cone(.129*j,-.169,-.673,.009,.066,.141,white,rz=-12*j,n=8)
    if k==0 or k==1:
        rod((0,.56,0),(-.055,.89,0),.069,brown,t=.047)
        ball(.199,.828,0,.64,.206,.32,leaf,25)
        ball(.22,.864,-.018,.62,.152,.32,lime,25)
        ball(-.183,.78,.04,.39,.14,.262,leaf,-26)
        if k==1:
            for j in (-1,1):cone(.515*j,.57,.05,.17,.008,.47,milk,rz=j*-36,n=10)
    if k==2:
        for j in (-1,1):
            for i in range(3):ball(j*(.74+i*.14),.14+i*.135,.1,.24,.52,.19,d,-50*j)
        for a in range(5):ball(.16*sin(a*1.257),.65,.16*cos(a*1.257),.22,.20,.25,d,n=10)
    if k==3:
        for j in (-1,1):cone(.442*j,.638,0,.222,.018,.55,ink,rz=-24*j,n=10)
        ball(0,.638,.03,.25,.48,.21,sea,30)
    if k==4 or k==5:
        for j in range(8):
            a=j*pi/4
            rod((.56*sin(a),.06,.49*cos(a)),(.91*sin(a),.33,.79*cos(a)),.125,lime if k==4 else d,n=6,t=.008)
        for j in range(-2,3):ball(.16*j,.893-abs(j)*.08,.07,.225,.72,.28,lime if j%2 else leaf,-23*j)
    ball(-.25,.487,-.304,.187,.091,.08,'FFF7B0',22)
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
    ball(0,.34,-.227,.234,.233,.03,d,n=10)
    box(0,.34,-.246,.091,.091,.016,gold,rz=45)
    start('splat'+str(k))
    ball(0,0,0,1.34,.018,1.02,d,n=13)
    for a in range(8):
        ball(.71*sin(a*2.4),.002,.55*cos(a*2.4),.21+(a%3)*.154,.013,.22+(a%4)*.108,d,n=8)
    start('bit'+str(k));ball(0,0,0,1,1,1,c,n=8)
start('crown')
cone(0,.04,0,.475,.506,.174,brass,n=16)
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
# Hopper, boiler, regulator and striped stack
box(0,.21,0,5.25,.42,3.51,ink,.17)
box(0,.52,0,5.11,.35,3.31,sea,.14)
box(0,1.95,.15,4.89,2.91,2.88,teal,.36)
box(0,2.71,.18,4.97,1.54,3,milk,.29)
box(0,2.16,0,4.83,.173,3.11,brass,.072)
box(0,1.43,-1.43,3.48,2.25,.62,brass,.23)
box(0,1.43,-1.62,3.23,2,.59,ink,.21)
box(0,1.49,-1.74,2.94,1.51,.44,'161834',.15)
box(0,.69,-1.934,3.51,.311,.409,sea,.10)
for j in range(7):box((j-3)*.44,.705,-2.155,.242,.226,.02,milk,.014,-24)
for j in (-1,1):
    for iy in range(4):box(1.962*j,.97+iy*.32,-1.39,.39,.133,.226,foam,.048)
    rod((j*2.23,.64,-1.48),(j*2.23,2.75,-1.48),.089,brass)
    pipe([(j*2.27,2.4,0),(j*2.67,2.4,0),(j*2.67,3.88,0),(j*2.53,4.12,0),(j*1.3,4.12,0)],.178,brass)
    for y in [2.78,3.03,3.28]:cone(j*2.67,y,0,.22,.22,.112,navy)
    for y in [.93,2.79]:ball(j*2.23,y,-1.48,.237,.237,.237,gold)
    cone(j*1.85,3.57,.56,.435,.364,.64,dark)
    for i in range(5):cone(j*1.85,3.97+i*.305,.56,.301,.301,.307,milk if i%2 else red)
    cone(j*1.85,5.419,.56,.39,.392,.187,ink,b=.043)
cone(0,3.47,0,1.71,1.71,.30,ink,b=.043)
cone(0,4.03,0,1.57,1.52,1.11,sea,b=.098)
ball(0,4.55,0,3.03,1.90,3.03,red,n=24)
ring(0,4.56,0,1.54,.116,milk)
cone(0,5.63,0,.509,.462,.37,brass,b=.061)
ball(0,5.84,0,.676,.61,.676,gold)
for r,z,c in [(.846,-1.5,ink),(.73,-1.61,brass),(.622,-1.7,milk)]:
    cone(0,4.12,z,r,r,.198,c,90,n=28,b=.031)
for j in range(-4,5):
    a=j*.356
    box(.498*sin(a),4.12+.498*cos(a),-1.81,.058,.142,.043,red if j>2 else ink,.011,-j*20.4)
box(.113,4.276,-1.86,.067,.537,.07,red,.018,-36)
ball(0,4.12,-1.903,.246,.248,.113,ink)
box(0,2.909,-1.55,3.43,.772,.348,ink,.166)
for i in range(3):badge(i*.952-.952,2.92,-1.764,.862,gold)
# Belt and shipping station
box(5.51,.74,0,6.67,.634,1.61,ink,.096)
for j in (-1,1):
    box(5.51,1.01,j*.759,6.67,.299,.161,sea,.064)
    for i in range(13):ball(2.61+.46*i,.965,j*.85,.118,.118,.052,milk,n=8)
for i in range(17):rod((2.53+i*.329,1.125,-.68),(2.53+i*.329,1.125,.68),.155,navy if i%2 else '555482')
for x in [3.15,5.9,8.15]: box(x,.375,0,.481,.75,1.361,brass,.074)
box(7.74,1.52,0,1.87,2.99,2.32,teal,.254)
box(7.74,2.82,0,1.96,.512,2.41,brass,.134)
for i in range(3):badge(7.74,1.214+i*.44,-1.19,-.001+1.02,milk)
cone(7.74,3.13,0,.966,1.13,.412,navy)
ring(7.74,3.38,0,1.108,.097,foam)
start('roller')
rod((-1.411,0,0),(1.411,0,0),.216,'665C87',n=16)
for i in range(11):rod((-1.365+.25*i,0,0),(-1.26+.25*i,0,0),.254,milk,n=12)
start('nozzle')
# first person siphon, looking along +depth
for z,r,l,c in [(0,.244,.38,teal),(-.19,.252,.068,navy),(-.27,.227,.11,brass),(.225,.252,.089,ink),(.31,.206,.18,milk),(.536,.152,.36,sea),(.477,.169,.043,foam),(.61,.17,.033,foam),(.774,.219,.13,navy),(.858,.252,.092,red),(.938,.259,.095,brass),(.99,.267,.051,milk)]:
    rod((0,0,z-l/2),(0,0,z+l/2),r,c,n=28,b=.014)
for j in (-1,1):
    box(.195*j,0,.1,.113,.254,.579,red,.054)
    pipe([(.189*j,.076,.172),(.234*j,.096,.256),(.234*j,.096,.637),(.139*j,.096,.799)],.031,brass)
    for i in range(3):box(.255*j,.04,-.023+i*.089,.021,.15,.041,ink,.009,rx=-25)
box(0,.216,.025,.238,.138,.39,ink,.044)
for i in range(4):box(0,.286,-.094+i*.077,.169,.019,.046,foam,.006)
for r,z,c in [(.183,-.323,ink),(.156,-.341,brass),(.132,-.354,milk)]:cone(0,0,z,r,r,.029,c,90,n=24,b=.009)
for k in range(-3,4):box(.096*sin(k*.45),.096*cos(k*.45),-.373,.015,.036,.009,ink,rz=-k*26)
box(.024,.035,-.38,.018,.113,.012,red,.004,rz=-34)
ball(0,0,-.389,.043,.043,.019,ink,n=8)
start('bee')
ball(0,0,0,.65,.61,.68,brass)
cone(0,.03,0,.348,.348,.153,ink)
box(0,.052,-.317,.367,.068,.071,foam,.026)
for j in (-1,1):ball(.343*j,.18,0,.393,.066,.23,milk,-j*20)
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
            rgb=bytes.fromhex(c)
            normals=mesh.corner_normals
            for tri in mesh.loop_triangles:
                for l in reversed(tri.loops):
                    idx=mesh.loops[l].vertex_index
                    no=normals[l].vector
                    key=(idx,*(round(v,4) for v in no))
                    if key not in lut:
                        p=M@mesh.vertices[idx].co;n=(N@no).normalized()
                        lut[key]=len(verts)
                        verts.append(struct.pack('<6f',p.x,p.z,p.y,n.x,n.z,n.y)+rgb)
                    indices.append(lut[key])
            ob.to_mesh_clear()
        print(name,len(verts),len(indices)//3)
        f.write(bytes([len(name)])+name.encode()+struct.pack('<ii',len(verts),len(indices)))
        f.write(b''.join(verts));f.write(struct.pack('<%di'%len(indices),*indices))
# Place sources in an exploded library for editing in Blender.
for idx,(name,objects) in enumerate(parts.items()):
    group=bpy.data.collections.new(name);bpy.context.scene.collection.children.link(group)
    for o,c in objects:
        for owner in list(o.users_collection):owner.objects.unlink(o)
        group.objects.link(o)
        o.location.x+=(idx%7)*16
        o.location.y+=(idx//7)*12
bpy.ops.wm.save_as_mainfile(filepath=str(root/'Fizzlift.blend'),compress=True)
