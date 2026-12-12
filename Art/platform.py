"""Utility castings for the flight deck, freight doors and crew."""
start('duct')
# A manifold running left to right along each bay of the upper wall.
for q in range(3):
    y=q*.354;col=[bronze,'406365','778382'][q];r=.143-q*.017
    rod((-4.026,y,0),(4.026,y,0),r,col,12)
    for x in [-3.741,-1.66,1.66,3.741]:
        rod((x-.105,y,0),(x+.105,y,0),r+.035,ink,12)
        rod((x-.078,y,0),(x+.078,y,0),r+.052,steel,12)
for x in [-3.072,3.072]:
    box(x,.363,-.166,.115,1.168,.103,ink)
    box(x,-.169,.114,.103,.089,.571,ink)
    box(x,.887,.114,.103,.089,.571,ink)
box(0,.386,-.204,2.173,.169,.117,ink,.028)
box(0,.386,-.278,1.937,.082,.074,'FEFFEB',.026)

start('sidePipe')
for j,col in enumerate([copper,navy,bronze]):
    x=.367*j
    tube([(x,0,0),(x,.689,0),(x,1.117,-.247),(x,1.486,-.431),(x,3.779,-.431),
          (x,4.373,-.119),(x,4.787,0),(x,5.477,0)],[.123]*8,col,12,3)
    for y in (1.776,2.142,3.502):
        cone(x,y,-.43,.158,.158,.124,steel,n=14)
for y in (1.988,3.292):
    box(.367,y,-.443,1.239,.133,.37,ink,.034)
    for j in range(3):podStud((.367*j,y,-.631),(0,0,-1),.044,alloy)

start('wheel')
ring(0,0,0,.371,.052,'A9492E',90,22)
for j in range(5):
    a=2*pi*j/5
    rod((0,0,0),(.371*sin(a),.371*cos(a),0),.029,red,n=8)
cone(0,0,0,.097,.097,.133,steel,90,n=8)
podStud((0,0,-.063),(0,0,-1),.066,ink)

start('pressTrim')
for side in (-1,1):
    for i in range(2):
        x=(1.596+i*.327)*side
        tube([(x,1.011,1.636),(x,1.23,1.859),(x,2.748,1.856),(x,2.974,1.63)],
             [.062,.062,.062,.062],copper if i else steel,9,2)
        for y in (1.484,2.544):cone(x,y,1.864,.088,.088,.093,ink,n=10)
    x=side*1.92
    rod((x,3.728,-.99),(x,5.272,-.991),.148,alloy,n=14)
    for i in range(5):
        cone(x,3.73+i*.138,-.982,.243,.243,.041,ink,n=14)
    for i in range(4):
        rod((side*2.489,1.031+i*.251,-1.121),(side*2.489,1.031+i*.251,1.122),.058,steel)
    box(side*2.281,2.157,-1.739,.088,1.54,.143,'1B272B',.022)
    for j in range(5):
        podStud((side*2.274,1.637+j*.241,-1.812),(0,0,-1),.032,alloy)
    tube([(side*1.953,3.937,-1.12),(side*1.636,4.47,-1.129),(side*1.402,4.613,-1.154),
          (side*.989,4.652,-.821)],[.071,.083,.083,.071],bronze,10)
    box(side*1.394,2.975,1.672,.792,.299,.133,navy,.029)
    box(side*1.394,2.982,1.761,.63,.091,.066,'FEFBD9',.022)
for i in range(15):
    box(-2.038+i*.29,5.492,-1.687,.135,.236,.054,brass,.007,-27)
for i in range(9):
    x=(i-4)*.312
    box(x,.986,1.714,.163,.457,.052,ink,.019)
start('ram')
box(0,0,0,2.593,.404,.331,'61706D',.067)
box(0,-.183,-.082,2.479,.118,.251,'A1AC9D',.024)
for j in range(10):podStud((j*.244-1.098,.064,-.173),(0,0,-1),.044,ink)
start('worklight')
box(0,0,0,2.727,.361,.349,ink,.064)
box(0,-.049,-.122,2.508,.203,.251,'FAFCE6',.068)
for j in range(7):box(-1.111+j*.37,-.064,-.247,.024,.283,.023,steel)
start('gantry')
for j in (-1,1):
    box(0,j*.551,0,8.033,.149,.202,'334247')
    box(0,j*.601,-.012,8.09,.077,.249,steel)
for q in range(7):
    box((q-3)*1.142,0,0,.103,1.563,.124,'485C60',rz=46*(-1)**q)
    box((q-3)*1.142,-.039,.073,.097,1.132,.099,navy)
start('dockLight')
cone(0,0,0,.189,.184,.156,ink,n=18)
cone(0,.164,0,.141,.131,.219,'ECB740',n=16)
ball(0,.272,0,.26,.153,.26,'FFFDD1',n=14)
for j in range(4):
    a=j*pi*.5
    cone(.147*sin(a),.184,.147*cos(a),.016,.016,.241,ink,n=7)
ring(0,.297,0,.133,.019,navy,n=12)
start('bee')
# A small survey drone. Charged propeller housings and a movable lens replace the old floating sphere.
box(0,.036,0,.598,.481,.641,ink,.128)
box(0,.14,0,.632,.221,.671,brass,.094)
box(0,.257,0,.412,.112,.464,teal,.052)
box(0,-.171,0,.44,.133,.462,steel,.048)
for r,z,c in [(.185,-.305,ink),(.152,-.353,alloy),(.117,-.386,'183238'),(.076,-.404,foam)]:
    cone(0,.014,z,r,r,.058,c,90,n=18)
for j in (-1,1):
    rod((j*.197,.09,0),(j*.579,.119,0),.062,navy)
    ring(j*.548,.147,0,.236,.042,teal,n=16)
    cone(j*.548,.143,0,.066,.066,.123,ink,n=9)
    for i in range(4):
        a=i*pi*.5
        rod((j*.548,.123,0),(j*.548+.223*sin(a),.146,.223*cos(a)),.016,steel,n=7)
    tube([(j*.163,-.143,.061),(j*.249,-.312,.037),(j*.192,-.421,-.094)],[.039,.023,.016],bronze,7,2)
cone(0,-.229,0,.136,.136,.079,ink,n=14)
ring(0,-.273,0,.096,.017,foam,n=14)
start('beeRotor')
for i in range(3):
    a=i*pi*2/3
    rod((0,0,0),(.203*sin(a),0,.203*cos(a)),.026,alloy,n=7,t=.015)
start('freighter')
# Moored hulls, suspended cabins and fins, silhouetted beyond the windows.
ball(0,0,0,17.93,5.063,5.156,'667E83',n=24)
for i in range(5):
    x=(i-2)*3.016
    radius=2.531*math.sqrt(1-(x/8.946)**2)
    rod((x-.129,0,0),(x+.129,0,0),radius+.028,'31434B',n=24)
for j in (-1,1):
    wedge((-6.799,0,0),(-9.953,j*3.646,0),(-8.753,0,0),red,.112)
box(.89,-2.58,0,7.11,1.021,1.911,ink,.124)
for i in range(10):box(-1.83+i*.586,-2.571,-.969,.429,.298,.046,'FDEDC6')

# The three ace roles carry a second layer, chosen by the job and not the species.
for i,key in enumerate(['dashFins','shellFins','sparkFins']):
    start(key)
    for j in (-1,1):
        if i==0:
            for q in range(3):
                a=(.348*j,.151+q*.091,-.187)
                b=((1.193-q*.071)*j,.443+q*.183,.639)
                spear(a,b,.119,'BE532A','F5BB65',-.091)
                tube([a,(j*.716,.184+q*.142,.06),b],[.042,.033,.005],'FFB038')
        elif i==1:
            for q in range(3):
                z=.348-q*.287
                ball(.573*j,.168,z,.529,.823,.426,'254952',rz=-j*29,n=12)
                tube([(j*.423,.529,z),(j*.681,.444,z-.144),(j*.804,.24,z-.147),
                      (j*.718,-.069,z-.159)],[.032,.047,.049,.021],'D79445',9,2)
                ball(j*.647,.254,z-.197,.122,.111,.094,brass,n=9)
        else:
            for q in range(2):
                z=q*.252
                path=[(j*.33,.157,z),(j*.852,.47,z),(j*.749,.592,z),
                      (j*1.106,.944-q*.203,z-.132)]
                for a,b in zip(path,path[1:]):
                    rod(a,b,.061,'488275',8)
                    rod((a[0],a[1],a[2]-.049),(b[0],b[1],b[2]-.049),.029,'A6FFF3',8)
                ball(*path[-1],.126,.122,.127,'A5FFF8',n=9)

# Low-relief botanical portraits in the loading hall, each on its own enamel backboard.
for i,label in enumerate(['TANGERINE PIER','LIME LAGOON','BLUEBELL BLUFFS','PLUM HOLLOW','PITAYA PEAKS','SOLAR SUMMIT']):
    start('placard'+str(i))
    box(0,0,0,6.29,2.89,.177,ink,.063)
    box(0,0,-.089,6.151,2.763,.103,flavors[i],.032)
    box(0,0,-.154,5.963,2.58,.079,'24373C',.032)
    for s in (-1,1):
        for h in (-1,1):podStud((s*2.845,h*1.161,-.221),(0,0,-1),.059,steel)
    for j in range(6):
        box(-.431+.457*j,-.743,-.202,.328,.119,.047,'FFCC68' if j<=i else '4A5357',.011)
    for j in range(3):
        box(-.679+1.465*j,.943,-.209,1.33,.039,.032,'6F8783')
    ring(-1.949,0,-.223,.819,.046,flavors[i],90,28)
    cone(-1.949,0,-.219,.747,.747,.043,shades[i],90,n=24)
    for q in range(3+i):
        a=q*2*pi/(3+i)
        wedge((-1.949,.061,-.264),(-1.949+.617*cos(a),.617*sin(a),-.274),
              (-1.949+.487*cos(a+.451),.487*sin(a+.451),-.272),'EEC083',.013)
    bpy.ops.object.text_add()
    d=bpy.context.object.data
    d.body=label;d.font=font;d.size=.73;d.align_x='CENTER';d.align_y='CENTER'
    d.extrude=.017;d.resolution_u=4
    bpy.ops.object.convert(target='MESH')
    ob=finish((.735,.188,-.238),'E0DFCE',(90,0,0))
    xmin,xmax=[f(v.co.x for v in ob.data.vertices) for f in (min,max)]
    ob.scale.x=3.725/(xmax-xmin)
    ob.scale.y=1.731
