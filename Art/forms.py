"""Procedural curves, folded leaves and polished plates in local X/up/depth."""
def skin(name,points,faces,c,smooth=True):
    mesh=bpy.data.meshes.new(name)
    mesh.from_pydata(points,[],faces)
    mesh.update()
    ob=bpy.data.objects.new(name,mesh)
    bpy.context.collection.objects.link(ob)
    bpy.context.view_layer.objects.active=ob
    return finish((0,0,0),c,smooth=smooth)

def tube(path,radii,c,sides=10,steps=3):
    # Smooth the centreline, then parallel-transport a radial frame down the path.
    if lite:sides=5;steps=1
    samples=[Vector((x,z,y)) for x,y,z in path]
    centers=[]; widths=[]
    for j in range(len(samples)-1):
        b,d=samples[j:j+2];a=samples[max(0,j-1)];e=samples[min(j+2,len(samples)-1)]
        for k in range(steps):
            f=k/steps
            centers.append(.5*((2*b)+(d-a)*f+(2*a-5*b+4*d-e)*f*f+(3*(b-d)+e-a)*f*f*f))
            widths.append(radii[j]*(1-f)+radii[j+1]*f)
    centers.append(samples[-1]);widths.append(radii[-1])
    points=[];faces=[];u=None
    for i,p in enumerate(centers):
        axis=(centers[min(len(centers)-1,i+1)]-centers[max(0,i-1)]).normalized()
        u=axis.orthogonal().normalized() if u is None else (u-axis*axis.dot(u)).normalized()
        v=axis.cross(u)
        for j in range(sides):
            angle=2*pi*j/sides
            points.append(p+(u*cos(angle)+v*sin(angle))*widths[i])
            if i:
                h=i*sides+j;l=i*sides+(j+1)%sides
                faces.append((h-sides,l-sides,l,h))
    faces.extend([tuple(reversed(range(sides))),tuple(range(len(points)-sides,len(points)))])
    return skin('Taper',points,faces,c)

def frond(a,tip,width,c,under,curve=.04):
    p0=Vector(a);p1=Vector(tip)
    axis=p1-p0
    side=Vector((axis.z,0,-axis.x)).normalized()
    if side.length<.01:side=Vector((1,0,0))
    fold=axis.cross(side).normalized()
    if fold.y<0:fold=-fold
    pts=[];faces=[]
    segments=3 if lite else 7
    for i in range(segments+1):
        t=i/segments
        bend=sin(t*pi)
        p=p0+axis*t+Vector((0,curve*bend,0))
        w=width*(.017+.987*bend**.82)
        for j in [-1,0,1]:
            q=p+side*(w*j)+fold*(w*(.32 if j==0 else -.06))
            pts.append((q.x,q.z,q.y))
        if i:
            for j in range(2):
                n=i*3+j
                faces.append((n-3,n-2,n+1,n))
    obj=skin('Folded leaf',pts,faces,c)
    mod=obj.modifiers.new('Leaf thickness','SOLIDIFY');mod.thickness=.012
    if under not in mats:
        mats[under]=bpy.data.materials.new(under)
        mats[under].diffuse_color=[(int(under[i:i+2],16)/255)**2.2 for i in (0,2,4)]+[1]
    obj.data.materials.append(mats[under])
    for i,polygon in enumerate(obj.data.polygons):polygon.material_index=i%2

def podStud(p,axis,scale,metal):
    end=Vector(p)+Vector(axis)*scale*.36
    rod(p,end,scale,metal,n=6)
    rod(end,end+Vector(axis)*scale*.11,scale*.46,ink,n=6)
