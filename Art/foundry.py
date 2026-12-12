"""Stamped copper, fittings and trim on the bottling works. Uses the original local pivots."""
limb(0)
for sign, prefab in [(-1,'left'),(1,'right')]:
    # Separate rolled leather around each armored finger, offset to follow the fist.
    for i in range(4):
        x=sign*(i-1.5)*.068
        z=.22-.015*abs(i-1)-.014*i
        tube([(x-.025,.126,z-.036),(x-.026,.135,z+.021),(x,.139,z+.037),
              (x+.026,.135,z+.021),(x+.025,.126,z-.036)],[.005,.004,.006,.004,.005],'AE7549',7)
        box(x,.137,z,.026,.004,.005,'FFC972')
    for s in (-1,1):
        tube([(s*.125,.085,.059),(s*.117,.126,.022),(s*.089,.138,-.056)],
             [.006,.008,.004],'B6844B')
        for j in range(3):
            x=s*(.08+.015*j)
            tube([(x,.113-.009*j,-.026),(x,.142-j*.011,.007),(x,.132-j*.012,.051)],
                 [.006,.008,.004],'86603E',7)
        for q in range(7):
            a=(q-3)*.312
            box(.133*sin(a),.133*cos(a),-.185+s*.013,.025,.009,.016,'C09764',rz=-a*57.296)
    # Raised tabs and setback stitching behind the badge.
    for i in range(5):
        box(-.078+.034*i,.146,.006,.021,.006,.009,'E0B581')
prefab='gauntlet'
for s in (-1,1):
    for i in range(5):
        box(s*.118,.122,.113-i*.019,.037,.017,.009,'DB8D39',rz=-s*42)
prefab='nozzle'
# Glazed gauge facing the camera, with double lips, dial ticks and a hot sector.
for r,z,c in [(.091,-.298,ink),(.08,-.307,brass),(.067,-.317,'233435'),(.058,-.322,milk)]:
    cone(0,.111,z,r,r,.019,c,90,n=21)
for j in range(9):
    a=(j-4)*.526
    box(.049*sin(a),.111+.049*cos(a),-.333,.004,.014,.004,red if j>=6 else ink,rz=-a*57.296)
rod((0,.111,-.336),(.027,.138,-.336),.004,red,n=6)
for s in (-1,1):
    tube([(s*.157,.144,-.201),(s*.171,.19,-.103),(s*.172,.186,.299),
          (s*.137,.163,.395)],[.012,.017,.014,.006],'EDB466')
    for j in range(5):
        z=.215+j*.046
        ring(s*.196,.128,z,.057,.007,'BC6D35',90,n=12)
    for j in range(3):
        x=s*(.064+.015*j)
        box(x,.281,-.202,.008,.008,.038,'DEAB65')
prefab='bee'
# Wing skirts, port and starboard lights, and curved retrieval tines.
for s in (-1,1):
    ring(.548*s,.19,0,.236,.009,'C0935E',n=20)
    for i in range(8):
        a=i*pi/4
        ball(s*.548+.257*sin(a),.153,.257*cos(a),.056,.061,.047,'F58450' if s<0 else foam,n=8)
    tube([(s*.201,-.286,-.007),(s*.195,-.427,-.105),(s*.106,-.463,-.107)],
         [.029,.021,.014],alloy,7)
prefab='freighter'
for j in (-1,1):
    for i in range(4):
        x=-5.111+i*3.172
        rod((x,-1.284,1.994*j),(.612*x,-3.261,.883*j),.038,'313334',n=6)
    for x in (-5.7,4.7):
        ball(x,-1.84,j*1.876,2.683,1.181,1.181,'8F4B29',n=14)
    wedge((-6.714,0,0),(-9.854,.144,j*3.824),(-8.882,.183,0),teal,.092)
prefab='pod'
for s in (-1,1):
    tube([(s*1.991,2.74,-.673),(s*2.149,3.496,-.577),(s*1.921,3.695,-.001),
          (s*1.572,3.051,.617)],[.062,.091,.069,.044],alloy,8)
    for j in range(3):
        box(s*1.916,2.78-j*.219,-1.113,.427,.128,.086,'F7AF36',.018,rz=-s*24)
prefab='basket'
for s in (-1,1):
    for j in (-1,1):
        for y in (.223,.47):
            box(s*.74,y,j*.633,.119,.106,.029,'D69C4A',.012,rz=45)
            cone(s*.74,y,j*.646,.026,.026,.041,navy,90,n=8)
        tube([(s*.931,.572,.29*j),(s*.953,.729,.234*j),(s*.953,.742,0)],
             [.029,.038,.033],brown,8)
for k,c in enumerate(flavors):
    prefab='soda'+str(k)
    # Individual neck badges, cap knurls and contrasting glass feet.
    ring(0,.741,0,.139,.015,shades[k],n=18)
    for j in (-1,1):
        box(0,.759,.138*j,.088,.141,.027,milk,.009)
        box(0,.767,.155*j,.047,.046,.014,c,rz=45)
        for s in (-1,1):
            for i in range(3):
                box(s*(.118-.009*i),.286+.042*i,.211*j,.056,.011,.021,shades[k],rz=-s*24)
    for i in range(12):
        a=i*pi/6
        box(.145*sin(a),.888,.145*cos(a),.011,.041,.012,'E2BC67',ry=a*57.296)
    ring(0,.048,0,.194,.016,'733F30',n=18)
prefab='pressTrim'
for s in (-1,1):
    # Cooler manifolds run outside the intake, clear of the belt.
    tube([(s*1.87,1.236,1.42),(s*2.176,1.37,1.92),(s*2.151,2.764,1.986),(s*1.971,3.193,1.595)],
         [.072,.093,.094,.063],copper)
    for q in range(5):
        cone(s*2.181,1.62+.247*q,1.957,.136,.138,.063,ink if q%2 else brass,n=12)
    for q in range(7):
        box(s*1.893,1.072+q*.196,1.697,.216,.065,.091,teal if q%2 else steel,.008)
    for z in [-1.11,.656]:
        tube([(s*1.932,4.047,z),(s*2.284,4.178,z),(s*2.342,4.658,z),(s*1.942,4.908,z)],
             [.051,.074,.074,.051],copper)
prefab='silo'
for s in (-1,1):
    for q in range(12):
        a=q*pi/6
        x=1.397*sin(a);z=1.397*cos(a)
        box(x,4+s*.575,z,.082,.109,.098,teal,ry=a*57.296)
    tube([(s*1.173,2.142,-.08),(s*1.681,2.241,-.093),(s*1.68,6.128,-.093),
          (s*.947,6.193,-.093)],[.078,.097,.091,.064],'B27738')
prefab='worklight'
ring(0,.183,0,.166,.011,brass,n=16)
prefab='shutter'
for s in (-1,1):
    for j in range(5):
        box(s*2.659,.398+.881*j,-.213,.272,.398,.113,ink,.011)
        box(s*2.659,.398+.881*j,-.284,.129,.18,.073,brass,.011,rz=45)
