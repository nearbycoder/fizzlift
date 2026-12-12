"""Pigment changes in object space, independent of camera and animation."""
def pigment(vertices, name):
    # Use a continuous field for split normals and all LODs. No additional texture fetches.
    animal=name.startswith(('mob','distant','trait','boss','farWild'))
    ruin=name.startswith(('husk','rind','remnant'))
    if name in ('sky','cloud','pad','box'):return
    if animal or ruin:frequency=6.43
    elif name in ('left','right','gauntlet','nozzle','pistonCuff','vortexCuff'):frequency=21.
    else:frequency=1.627
    for i,raw in enumerate(vertices):
        r,g,b,m=raw[24:]
        if m==8 or max(r,g,b)>239 or min(r,g,b)>203:continue
        x,y,z=struct.unpack_from('<3f',raw)
        noise=sin((x-.421*z)*frequency+sin(frequency*y))*cos((y+.217*z)*frequency)
        detail=sin((x+y-1.121*z)*frequency*3.513)*sin((y*.718+x)*frequency*2.111)
        if animal:
            ripeness=min(1,max(0,y*.651+.438))
            shadow=.765+.281*ripeness+.115*noise+.059*detail
            gold=max(0,ripeness-.515)
            rgb=(r*(shadow+.228*gold),g*shadow,b*(shadow-.129*gold+.146*(1-ripeness)))
        elif ruin:
            wet=.913+.19*noise+.166*detail
            rgb=(r*wet,g*wet*.902,b*wet*.924)
        else:
            grain=.981+.057*noise+.052*detail
            rgb=(r*grain,g*grain,b*grain)
        vertices[i]=raw[:24]+bytes(min(255,max(0,round(v))) for v in rgb)+raw[27:]
