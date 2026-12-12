"""Enamel finishes shared by the crew, the airborne works and freight packaging."""
limb(0)
# Raised ribbing, double stitch and a piped, lacquered maker's mark on each glove.
for prefab in ['left','right']:
    for j in [-1,1]:
        for q in range(5):
            box(j*(.056+.004*sin(q)),.151,.049+q*.021,.011,.005,.012,'DBA665',rz=-j*15)
        for q in range(3):
            box(j*(.061+.008*q),.157,.124-q*.018,.052-.011*q,.006,.008,brass,ry=-j*9)
        tube([(j*.133,.069,.2),(j*.144,.081,.088),(j*.136,.051,-.041)],
             [.005,.009,.005],'C69260')
        for i in range(3):
            box(j*.127,.038,-.179-.053*i,.008,.068,.028,'70412C',rz=-j*22)
        for z in [.003,.166]:
            podStud((j*.086,.143,z),(0,1,0),.0095,brass)
    for z in [-.229,-.202]:
        hoop(z,.127,.006,'9D6540')
    for q in range(6):
        box(-.074+.028*q,.135,-.158,.016,.013,.011,alloy)
# Visible late-game equipment tiers, with a live row of cells in the cuff.
start('pistonCuff')
band(-.202,.142,.057,gunmetal)
for j in (-1,1):
    tube([(j*.096,.084,-.253),(j*.126,.119,-.138),(j*.15,.101,.039),(j*.137,.126,.143)],
          [.018,.022,.014,.008],bronze)
    rod((j*.124,.116,-.146),(j*.141,.111,-.029),.024,alloy,n=10)
    for z in [-.149,-.028,.077]:
        rod((j*.134,.112,z),(j*.134,.112,z+.024),.031,ink,n=10)
    box(j*.102,.128,-.214,.049,.057,.099,copper,.008)
    podStud((j*.106,.159,-.215),(0,1,0),.012,ink)
box(0,.14,-.201,.166,.048,.088,steel,.011)
box(0,.163,-.201,.143,.008,.065,ink,.003)
for q in range(5):box((q-2)*.026,.168,-.202,.016,.007,.047,teal)
prefab='vortexCuff'
for j in [-1,1]:
    for i in range(5):
        a=j*(.833+i*.296)
        box(.154*sin(a),.154*cos(a),-.082,.032,.031,.063,bronze if i%2 else alloy,.006,rz=-a*57.296)
prefab='nozzle'
# Porcelain sight glass, copper bubble trap, inlaid scale and a pair of coiled lines.
for j in [-1,1]:
    for n in range(5):
        box(.147*j,.219,-.104+.047*n,.041,.013,.018,'E9AF5B',rz=-j*31)
    for q in range(8):
        x=j*.116
        box(x,.274,-.16+q*.038,.033 if q%2==0 else .019,.007,.006,'C19654',rz=-j*14)
    tube([(j*.233,-.117,.171),(j*.293,.023,.284),(j*.269,.087,.412),
          (j*.234,.059,.581),(j*.216,-.027,.826)],[.031,.027,.016,.019,.026],'99573A')
    for q in range(4):
        box(j*.211,.199,.026-q*.047,.051,.042,.024,brass,.006,rz=-j*42)
    # Inlaid rings are high enough to catch overhead light at run speed.
    for z in (-.23,.158):
        podStud((j*.122,.212,z),(0,1,0),.024,'D4BC86')
for r,y,c in [(.092,.192,ink),(.084,.207,brass),(.066,.219,'265563'),(.047,.228,'6DE8D9')]:
    cone(0,y,.53,r,r,.026,c,n=24)
for q in range(4):
    a=q*pi/2
    podStud((.074*sin(a),.219,.53+.074*cos(a)),(0,1,0),.007,steel)
prefab='popRotor'
for q in range(6):
    a=q*pi/3
    box(.237*sin(a),.237*cos(a),.842,.029,.055,.137,bronze,.006,rz=-60*q)
prefab='bee'
for j in [-1,1]:
    tube([(j*.172,.241,.106),(j*.252,.381,.179),(j*.212,.487,.149)],[.028,.011,.006],steel)
    ball(j*.212,.487,.149,.046,.052,.049,foam,n=8)
    for i in range(3):
        box(j*.258,.046-.05*i,-.316,.062,.018,.029,'FFD080')
    for a in range(4):
        t=a*pi*.5
        cone(j*.548+.236*sin(t),.149,.236*cos(t),.042,.029,.1,brass,n=8)
    tube([(j*.301,.126,.102),(j*.425,.23,.143),(j*.638,.226,.193)],
         [.018,.021,.011],copper)
ring(0,.014,-.414,.104,.014,'D5B579',90,n=18)
# Flavor-specific bottles. Change shoulder, crown color, flute spacing and label motif.
for k,c in enumerate(flavors):
    prefab='soda'+str(k)
    for z,r,tint in [(.086,.214,shades[k]),(.195,.23,brass),(.484,.226,brass),(.755,.118,milk)]:
        ring(0,z,0,r,.009,tint,n=16)
    for n in range(8):
        a=n*pi/4
        rod((.221*sin(a),.508,.221*cos(a)),(.222*sin(a),.595,.222*cos(a)),.012,high[k],n=5)
        box(.139*sin(a),.873,.139*cos(a),.037,.063,.021,shades[k],ry=a*57.296)
    cone(0,.918,0,.117,.115,.018,high[k],n=12)
    for j in (-1,1):
        if j==1:
            box(0,.341,j*.234,.182,.18,.024,shades[k],rz=45)
        for q in range(3+k):
            a=q*2*pi/(3+k)
            wedge((0,.342,j*.26),(.081*sin(a),.342+.081*cos(a),j*.26),
                  (.069*sin(a+.667),.342+.069*cos(a+.667),j*.26),milk,.003)
    prefab='core'+str(k)
    ring(0,.084,0,.301,.014,high[k],n=14)
    for q in range(3+k):
        a=q*2*pi/(3+k)
        wedge((0,.317,0),(.14*sin(a),.185,.14*cos(a)),(.292*sin(a),.286,.292*cos(a)),shades[k],.009)
prefab='basket'
for j in (-1,1):
    for x in (-.755,.755):
        box(x,.34,j*.619,.067,.559,.043,bronze,.009)
        for y in (.178,.454):podStud((x,y,j*.644),(0,0,j),.031,alloy)
    for n in range(3):
        for s in [-1,1]:
            box(s*(.457-.032*n),.433-.086*n,.629*j,.224-.063*n,.034,.018,milk)
    box(j*.965,.461,0,.061,.157,.529,ink,.013)
    rod((j*.99,.49,-.258),(j*.99,.49,.258),.041,bronze,n=10)
# The ramp, dock and press share the winged-bottle motif from the flight menus.
def seal(x,y,z,side,w):
    for j in [-1,1]:
        for q in range(3):
            box(x+j*(.548-.079*q)*w,y+(.202-.152*q)*w,z,(.611-.152*q)*w,.069*w,.042*w,gold)
    for dx,dy,b,h in [(0,-.024,.271,.491),(0,.252,.134,.211),(0,.387,.164,.044)]:
        box(x+dx*w,y+dy*w,z,b*w,h*w,.065*w,milk,.015)
    box(x,y-.058*w,z+side*.046*w,.285*w,.137*w,.046*w,teal)
prefab='pod'
seal(0,3.274,-1.034,-1,.668)
for j in [-1,1]:
    for n in range(4):
        box(j*(1.574+.133*n),3.275,-1.036,.109,.334,.059,ink,rz=28*j)
    for n in range(3):box(j*1.812,.849+n*.449,-1.37,.078,.272,.036,foam)
    for n in range(7):
        box(j*1.551,.222+n*.031,-2.529+.237*n,.203,.034,.069,steel,rx=-8)
prefab='basket' # shipping stops at both ends of the lower rails
for j in [-1,1]:
    for q in range(4):box(j*.683,.118,-.426+.28*q,.079,.101,.067,ink)
prefab='pressTrim'
seal(0,4.199,1.365,1,1.09)
for j in [-1,1]:
    for y in (3.817,4.692):
        tube([(j*.868,y,.982),(j*1.384,y,1.202),(j*1.59,y,1.221),(j*1.744,y-.184,1.024)],
             [.053,.074,.071,.038],copper)
    for q in range(5):
        box(j*2.438,1.008+.407*q,1.697,.137,.118,.219,brass,.016)
    tube([(j*1.828,5.766,-.331),(j*1.637,6.271,-.213),(j*1.029,6.471,.065),
          (j*.557,6.191,.046)],[.044,.069,.074,.058],bronze)
    for q in range(6):box(j*(.994+.129*q),3.226,1.748,.072,.224,.045,alloy,rz=23*j)
for r,z,c in [(.589,-1.504,bronze),(.474,-1.533,ink),(.432,-1.537,brass)]:
    ring(0,4.312,z,r,.026,c,90,n=32)
prefab='hatch'
for j in [-1,1]:
    for s in [-1,1]:
        cone(j*1.808,.413,s*1.11,.133,.127,.151,ink,n=10)
        cone(j*1.808,.49,s*1.11,.083,.091,.077,copper,n=10)
    for n in range(9):
        box(j*1.896,.376,-1.284+.321*n,.146,.031,.06,steel)
prefab='roller'
for j in [-1,1]:
    rod((j*1.299,0,0),(j*1.428,0,0),.245,bronze,n=16)
    for n in range(6):
        a=n*pi/3
        box(j*1.364,.232*sin(a),.232*cos(a),.153,.063,.059,steel,rx=n*60)

# Flight pennants hang from the upper walk, clear of all arrival and traversal lanes.
for route in range(6):
    start('standard'+str(route))
    rod((-.961,0,0),(.961,0,0),.048,bronze,n=12)
    for j in [-1,1]:
        ball(j*.962,0,0,.172,.179,.177,brass,n=9)
        rod((j*.66,0,.095),(j*.66,.428,.096),.048,ink,n=8)
        rod((j*.66,.428,.096),(j*.66,.428,.501),.048,ink,n=8)
    box(0,-1.374,0,1.557,2.724,.063,shades[route])
    box(0,-1.348,-.039,1.394,2.666,.016,flavors[route])
    box(0,-1.347,-.055,1.291,2.562,.017,'193337')
    for j in [-1,1]:
        wedge((0,-2.741,0),(j*.779,-2.72,0),(0,-3.071,0),shades[route])
        for q in range(2):
            box(j*.257,-2.112-.212*q,-.099,.607,.085,.032,flavors[route] if q else milk,rz=28*j)
    ring(0,-.998,-.093,.504,.043,flavors[route],90,n=24)
    for q in range(3+route):
        a=q*2*pi/(3+route)
        wedge((0,-.998,-.123),(.391*sin(a),-.998+.391*cos(a),-.123),
              (.383*sin(a+.523),-.998+.383*cos(a+.523),-.123),gold,.008)
    for j in range(5):
        box((j-2)*.247,-.188,-.042,.076,.277,.116,bronze,.008)
