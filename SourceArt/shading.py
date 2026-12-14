"""Shared local ambient occlusion pass for generated and hand-edited models."""
from mathutils.bvhtree import BVHTree
from mathutils import Vector
from math import sqrt,cos,sin
def ao(name,verts,faces,normals,colors):
    # Bake a local ambient term in object space. No GPU or material dependencies in a build.
    if name in ('coast','islet','shade','floor','aqua','mark','target','wing','bubble','spark','arrow'):return colors
    tree=BVHTree.FromPolygons(verts,faces,all_triangles=True)
    result=[]
    radius=.35 if name.startswith(('crew','guest','tea','raw')) else .82
    pattern=[]
    for i in range(12):
        y=(i+.5)/12;phi=i*2.39996
        pattern.append(Vector((sqrt(y)*cos(phi),sqrt(y)*sin(phi),sqrt(1-y))))
    for point,normal,color in zip(verts,normals,colors):
        p=Vector(point);w=Vector(normal)
        if w.length<.88:
            result.append(color);continue
        q=w.to_track_quat('Z','Y')
        origin=p+.005*w
        hits=0
        for d in pattern:
            ip,no,idx,dist=tree.ray_cast(origin,q@d,radius)
            if dist is not None and no.dot(q@d)<0:hits+=max(0,1-dist/radius)
        occlusion=1-min(.34,.036*hits)
        result.append(tuple(min(255,round(a*occlusion)) for a in color))
    return result
