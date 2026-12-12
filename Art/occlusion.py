"""Bake short-range occlusion into diffuse vertex colors. Runs during Blender export."""
from mathutils.bvhtree import BVHTree

def bake_occlusion(verts,indices,name):
    reach=.243 if name.startswith('mob') else .071 if name in ('left','right','gauntlet') else .517 if name=='bottleworks' else .101
    coords=[Vector(struct.unpack_from('<3f',v)) for v in verts]
    triangles=list(zip(*[iter(indices)]*3))
    tree=BVHTree.FromPolygons(coords,triangles,all_triangles=True)
    rays=16 if name.startswith('mob') else 8
    hemisphere=[]
    for j in range(rays):
        a=j*2.39996323;r=math.sqrt((j+.5)/rays)
        hemisphere.append((r*math.cos(a),r*math.sin(a),math.sqrt(1-r*r)))
    cache={}
    for i,packed in enumerate(verts):
        if packed[27]==8 or packed[25]>=242:continue
        key=packed[:24]
        if key not in cache:
            n=Vector(struct.unpack_from('<3f',packed,12))
            tangent=n.orthogonal().normalized();across=n.cross(tangent)
            start=coords[i]+n*reach*.018
            blocked=0
            for x,y,z in hemisphere:
                hit=tree.ray_cast(start,tangent*x+across*y+n*z,reach)[3]
                if hit is not None:blocked+=1-hit/reach
            cache[key]=1-.67*blocked/rays
        f=cache[key]
        verts[i]=key+bytes(round(v*f) for v in packed[24:27])+packed[27:]
