"""Workshop skins and animated attachments. Local forward is positive depth."""
copper='C2794A';bronze='8C5734';gunmetal='364249';glass='69BCBC'
alloy='9AABAA'; lining='262824';maroon='813D28'
def band(z,r,w,c):
    rod((0,0,z-w*.5),(0,0,z+w*.5),r,c,32,b=min(w*.2,.009))
def hoop(z,r,u,c):
    ring(0,0,z,r,u,c,rx=90,n=32)
def studs(z,r,count,col):
    for j in range(count):
        a=2*pi*j/count
        podStud((r*sin(a),r*cos(a),z),(0,0,-1),.017,col)

# Always visible seams, finger guards, stitched thumb gussets and the enamel works mark
for j,side in [(-1,'left'),(1,'right')]:
    prefab=side
    for i in (-1,1):
        tube([(.113*i,.098,.211),(.128*i,.098,.149),(.123*i,.096,.056),(.112*i,.092,-.006)],
              [.004,.006,.006,.005],'9D774B',7)
        for l in range(3):ball(i*.11,.139,.064+.051*l,.008,.007,.009,'C79E70',n=8)
    for i in range(4):
        x=j*(i-1.5)*.068
        z=.221-.015*abs(i-1)-.014*i
        for v in [-1,1]:
            box(x,.137,z+.016*v,.032,.006,.006,'625A4B',.002)
    box(0,.156,.094,.088,.014,.092,ink,.007)
    for x,z,w,h in [(-.02,.092,.012,.056),(.002,.114,.044,.012),(-.002,.095,.033,.01)]:
        box(x,.164,z,w,.003,h,gold)
    for x in [-.032,.032]:
        podStud((x,.141,-.091),(0,1,0),.0095,steel)
    for i in range(4):
        z=-.174-.032*i
        hoop(z,.118+.002*i,.005,'233332')

start('gauntlet')
for j in [-1,1]:
    box(j*.118,.116,.094,.039,.049,.161,bronze,.01,rz=-18*j)
    for k in [-1,1]:podStud((j*.121,.14,.094+k*.053),(0,1,0),.011,steel)
for i in range(4):
    x=(i-1.5)*.066
    z=.211-.013*abs(i-1.5)
    box(x,.136,z,.064,.041,.093,gunmetal,.016,rx=-9)
    box(x,.153,z,.052,.021,.079,copper,.008,rx=-9)
    box(x,.163,z,.038,.007,.036,lining,.003)
    for k in [-1,1]:box(x,.168,z+k*.009,.026,.004,.006,brass)
start('vortexCuff')
band(-.078,.149,.106,gunmetal)
for z in (-.124,-.036):hoop(z,.144,.012,copper)
box(0,.139,-.078,.195,.061,.09,lining,.019)
for i in range(7):
    box((i-3)*.024,.172,-.078,.016,.012,.057,foam if i%3 else glass,.003)
start('vortexHalo')
for i in range(6):
    a=i*pi/3
    box(.158*sin(a),.158*cos(a),-.042,.058,.013,.078,foam,.004,-i*60)

# The popper is built like a portable soda counter with translucent syrup, an old
# enamel gauge, a spinning brass cage and a separate row of indicators for charge.
start('nozzle')
for z,r,w,c in [(-.195,.218,.319,ink),(-.205,.238,.192,'3B504E'),(-.119,.249,.056,bronze),
                (.039,.243,.281,teal),(.211,.231,.084,navy),(.26,.195,.104,alloy),
                (.508,.162,.433,'286169'),(.755,.186,.113,bronze),(.821,.22,.097,ink),
                (.895,.238,.072,maroon),(.953,.248,.061,copper),(.999,.256,.038,steel)]:
    band(z,r,w,c)
for z,r,v,col in [(-.321,.211,.012,copper),(-.237,.235,.008,alloy),(-.157,.235,.009,ink),
                  (-.062,.239,.017,ink),(.126,.243,.008,alloy),(.164,.236,.013,bronze),
                  (.316,.172,.015,glass),(.702,.17,.016,alloy),(.867,.234,.007,steel),
                  (.975,.252,.006,bronze),(.995,.256,.01,brass)]:
    hoop(z,r,v,col)
for j in (-1,1):
    box(j*.207,.006,-.007,.107,.234,.456,navy,.027)
    box(j*.246,.01,-.01,.047,.182,.397,'4D7572',.018)
    for i in range(7):
        box(j*.272,.012,-.128+i*.041,.017,.098,.017,lining,.005,rx=-19)
    tube([(j*.187,.119,.134),(j*.231,.138,.246),(j*.202,.119,.396),
          (j*.182,.096,.691),(j*.158,.062,.83)],[.036,.032,.024,.025,.029],copper)
    for z in (.246,.64):
        rod((j*(.228 if z<.3 else .184),.112,z-.027),(j*(.228 if z<.3 else .184),.112,z+.024),.047,gunmetal,n=8)
    tube([(j*.132,.165,-.215),(j*.183,.207,-.141),(j*.175,.197,.202),(j*.132,.118,.297)],
          [.019,.019,.019,.015],bronze)
    for z in [-.112,.068]:
        podStud((j*.211,.174,z),(0,1,0),.016,alloy)
for z in [.381,.655]:hoop(z,.164,.01,foam)
box(0,.234,-.033,.218,.091,.376,ink,.028)
box(0,.279,-.034,.195,.024,.352,alloy,.008)
box(0,.293,-.034,.173,.014,.332,lining,.006)
for i in range(8):
    box(0,.301,-.168+.038*i,.137,.007,.023,'45585C',.002)
for j in (-1,1):
    for z in [-.184,.122]:podStud((j*.09,.292,z),(0,1,0),.009,brass)
for r,z,c in [(.181,-.357,ink),(.168,-.377,copper),(.144,-.391,'C1CAB4')]:
    cone(0,0,z,r,r,.027,c,90,n=32,b=.006)
for i in range(-6,7):
    a=i*.245
    box(.113*sin(a),.113*cos(a),-.408,.007,.026 if i%2==0 else .014,.006,red if i>3 else ink,rz=-i*14.03)
box(.021,.033,-.413,.011,.153,.008,red,.003,rz=-29)
ball(0,0,-.42,.043,.043,.019,ink,n=10)
studs(.923,.225,14,alloy)
start('syrup')
for j in range(3):
    points=[]
    for k in range(14):
        a=j*pi*2/3+k*.312
        points.append((.164*sin(a),.164*cos(a),.33+.0261*k))
    tube(points,[.012]*len(points),foam,8,1)
start('popRotor')
for i in range(12):
    a=i*pi/6
    box(.246*sin(a),.246*cos(a),.897,.058,.014,.065,brass if i%2 else ink,.005,rz=-30*i)
    box(.222*sin(a),.222*cos(a),.812,.025,.013,.04,foam,.004,rz=-30*i)
start('carousel')
for j in (-1,1):
    for i in range(3):
        x=j*(.169+i*.045)
        tube([(j*.154,.117,.279),(x,.2,.38),(x,.201,.645),(j*.154,.125,.769)],
              [.022,.027,.025,.018],['935F35','CA8850','7C4729'][i])
        for z in [.411,.639]:
            rod((x,.198,z-.016),(x,.198,z+.016),.034,navy,n=8)
    box(j*.226,.202,.497,.149,.069,.063,ink,.011)
    box(j*.226,.239,.497,.113,.011,.024,foam,.004)
    for i in range(3):
        box(.295*j,.031,.379+i*.091,.036,.149,.056,bronze,.01,rx=21)
start('popCrest')
for q in range(8):
    a=q*pi/4
    box(.238*sin(a),.238*cos(a),.943,.148,.096,.181,'87502E',.017,rz=-45*q)
    box(.289*sin(a),.289*cos(a),.939,.074,.015,.126,brass,.006,rz=-45*q)
    box(.294*sin(a),.294*cos(a),.96,.034,.018,.071,foam,.004,rz=-45*q)
