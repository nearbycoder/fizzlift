"""Six broken husks and the parts that separate at impact. Y is up, -Z faces the player."""
blood='8C061B';heart='BB1423';clot='4A0717';pale='F39379'
pith=['F5B95C','E0DD78','AD6485','C02146','F5B8AA','F2B331']
centres=['F4501D','ABC444','7E2058','BB0D34','F17282','F59118']

def torn_bowl(k):
    # A single ragged lip shared by the outer skin, pith and torn face.
    rng=random.Random(97+k)
    n=36
    rx=[.514,.496,.472,.528,.429,.522][k]
    rz=[.473,.578,.432,.651,.399,.474][k]
    rim=[]
    for i in range(n):
        a=i*2*pi/n
        s=1+rng.uniform(-.054,.063)
        ribs=(.061,.022,.021,.028,.119,.074)[k]
        s+=ribs*sin((9,8,5,2,7,11)[k]*a)
        h=.106+.128*sin(3*a+k)+.052*cos(a*7)+rng.uniform(-.085,.096)
        if k==3:h+=.18*sin(a+.11)
        if k==4:h+=.089*cos(7*a)
        rim.append((rx*sin(a)*s,max(-.09,h+cos(a)*.137),rz*cos(a)*s))
    def ring_of(f,bias,jag):
        return [(x*f,z*f,bias+y*jag) for x,y,z in rim]
    previous=ring_of(.06,-.284,0)
    for width,y,jag,col in [(.681,-.213,.08,shades[k]),(.958,-.06,.298,flavors[k]),
                             (1,0,1,flavors[k]),(.88,0,.986,pith[k]),(.814,-.019,.928,heart),
                             (.681,-.046,.71,centres[k]),(.49,-.046,.366,blood),(.287,-.087,.177,clot),
                             (0,-.104,0,'2B0714')]:
        this=ring_of(width,y,jag)
        faces=[(i+n,(i+1)%n+n,(i+1)%n,i) for i in range(n)]
        skin('Rupture',previous+this,faces,col)
        previous=this
    # A wet cavity with exposed septa, split cells and snapping threads.
    for i in range(9):
        a=i*2*pi/9
        x,y,z=rim[i*4]
        tube([(.15*x,-.067,.15*z),(.432*x,.018+y*.29,.43*z),(.82*x,.946*y,.817*z)],
             [.014,.031,.007],pith[k] if i%3 else 'F47360',6,2)
        ball(x*.58,.017+y*.512,z*.58,.174,.149,.171,centres[k] if i%2 else 'B20D2A',i*39,n=9)
        ball(x*.51,.067+y*.554,z*.49,.079,.087,.066,'EF3743',n=7)
    for q in range((3,2,4,5,3,6)[k]):
        x,y,z=rim[(11+q*5+k*3)%n]
        tube([(x*.46,-.042,z*.421),(x*.792,y+.008,z*.788),(x,y+.009,z),
              (x*1.064,-.126,z*1.054),(x*1.413,-.263,z*1.411)],
             [.014,.034,.044,.026,.006],heart if q%2 else blood,7,2)
    for i in range((3,2,3,2,1,4)[k]):
        f=rng.uniform(-.17,.168)
        h=rng.uniform(.029,.161)
        tube([(f,0,.092),(.091+f,h,-.04),(f+.119,h-.017,-.16),
              (f-.012,-.041,-.22)],[.071,.043,.037,.011],'CD2339' if i%2 else blood,7,2)
    # Radial translucent flesh, tiny clots and glossy seeds at the open edge.
    for j in range((11,7,17,8,27,11)[k]):
        a=j*2.399+1.5*k
        x,y,z=rim[(j*11)%n]
        t=rng.uniform(.464,.741)
        col=('FFBE6A','F2EDA3','490B2B','DD5857','1C1419','F8CF53')[k]
        ball(x*t,.067+y*.539,z*t,.039,.061,.049,col,rz=j*41,n=7)
    for q in range(2):
        x,y,z=rim[(q*9+k*7+17)%n]
        tube([(x*.43,.014,z*.41),(.826*x,.09+y*.811,.82*z),
              (1.071*x,y+.059,z*1.091),(x*1.354,-.229,z*1.389)],
             [.031,.021,.016,.004],'F58366',6,2)
    if k in (0,1):
        for q in range(6):
            a=q*pi/3
            x=.31*sin(a);z=.31*cos(a)
            ball(x,.048+.066*cos(a),z,.123,.113,.132,centres[k],n=8)
            spike((0,.05,0),(x,.139+.08*cos(a),z),.026,pith[k],.007)
    if k==2:
        for q in range(7):
            a=q*pi*2/7
            spike((.244*sin(a),.029,.244*cos(a)),(.38*sin(a),.341+.139*(q%2),.38*cos(a)),.081,'4D3355')
    if k==3:
        for i in range(5):
            a=i*pi*.4
            tube([(.196*cos(a),.008,.181*sin(a)),(.094*cos(a),.193,.112*sin(a)),
                  (.016,.231,.025)],[.032,.021,.009],'C1603C',7,3)
    if k==4:
        for q in range(8):
            a=q*pi*.25
            ball(.192*sin(a),.071,.177*cos(a),.138,.131,.186,'F6BEA7',n=9)
    if k==5:
        for q in range(11):
            a=q*pi*2/11
            spike((.198*sin(a),-.043,.179*cos(a)),(.216*sin(a),rng.uniform(.124,.324),.202*cos(a)),.043,'F6BD4B')

def broken(k):
    c,d=flavors[k],shades[k]
    start('husk'+str(k))
    torn_bowl(k)
    if k==0:
        for j in (-1,1):
            for i in range(3):
                a=(j*.313,-.09,.171*i-.185)
                b=(j*(.597+.028*i),-.087+.019*i,.298*i-.351)
                spike(a,b,.086,c,.042)
                spike(b,(j*.711,-.263,.318*i-.183),.051,d)
            ball(.236*j,-.116,-.429,.142,.159,.19,d,n=10)
            for q in range(3):
                x=j*(.044+.063*q)
                spike((x,-.084,-.491),(x*1.132,-.174,-.539),.035,bone)
        tube([(.359,-.132,-.28),(.562,-.167,-.435),(.463,-.192,-.664)],[.093,.109,.013],c)
        spike((.544,-.18,-.52),(.373,-.183,-.673),.07,bone)
        ball(-.218,-.09,-.51,.098,.052,.062,'BC8027',n=7)
    if k==1:
        for j in (-1,1):
            ball(j*.422,-.15,.133,.324,.256,.54,d,rx=-19,n=11)
            spike((j*.447,-.099,.421),(j*.737,-.17,.294),.109,c,.056)
            for i in range(3):
                toe=(j*(.726+i*.094),-.251,.084+.047*i)
                spike((j*.736,-.17,.299),toe,.043,c,.017)
                ball(*toe,.084,.041,.072,high[1],n=7)
        tube([(0,-.097,-.317),(-.126,-.126,-.627),(-.038,-.274,-.774),
              (.162,-.257,-.673)],[.062,.059,.036,.006],'E45268')
    if k==2:
        for j in (-1,1):
            spike((j*.124,-.126,-.389),(j*.142,-.224,-.596),.063,bone)
            spike((j*.298,-.126,.183),(j*.678,-.223,.263),.089,d,.027)
        for i in range(4):
            a=(.509,-.059,.042)
            b=(.584+.13*i,-.251,-.372+i*.161)
            wedge(a,b,(b[0]+.133,-.222,b[2]+.167),'446E9C',.012)
            spike(a,b,.026,d)
    if k==3:
        ball(0,-.136,-.593,.464,.276,.342,'8D4550',n=12)
        for j in (-1,1):
            ball(j*.081,-.092,-.742,.067,.087,.041,coal,n=8)
            tube([(j*.217,-.151,-.542),(j*.398,-.211,-.681),(j*.536,-.092,-.768),
                  (j*.558,.044 if j==1 else -.063,-.752)],[.105,.073,.039,.003 if j==1 else .033],bone)
            for i in range(3):
                spike((j*.412,-.138,.14*i),(j*.643,.083-.052*i,.084+.196*i),.097,d)
        ball(.016,.066,.069,.248,.296,.312,'874324',n=9)
    if k==4:
        for i in range(9):
            a=i*2*pi/9
            x,z=sin(a),cos(a)
            spear((.261*x,-.154,.261*z),(.764*x,.073-.221*(i%2),.764*z),.14,c,d,.057)
            spike((x*.597,-.024-.161*(i%2),z*.597),(x*.834,.144-.244*(i%2),z*.834),.065,moss)
        for i in range(16):
            a=2.4*i
            ball(.318*sin(a),.135+.067*sin(a*3),.233*cos(a),.034,.061,.043,coal,rz=i*19,n=7)
    if k==5:
        for i in range(12):
            a=pi*i/6
            x,z=sin(a),cos(a)
            tip=(x*.609,-.049,z*.561)
            for j in (-1,1):
                wedge((x*.477,.099,z*.446),tip,(x*.52+j*.148*z,-.169,z*.478-j*.148*x),
                      high[5] if j==1 else 'BF6E20')
            spike(tip,(x*.733,-.019,z*.646),.059,d)
        for i in range(5):
            spear((0,-.157,.28),(-.633+.231*i,.131+.23*(i%2),.83),.122,leaf,moss)
    start('remnant'+str(k))
    # Recognisable heavy debris distinct from the recoverable fruit.
    if k==0:
        ball(0,0,0,.379,.343,.388,c,n=10)
        for j in (-1,1):
            tube([(0,.098*j,-.023),(-.095,.194*j,-.18),(-.152,.176*j,-.302)],
                 [.108,.084,.051],d,8,2)
            spike((-.152,.176*j,-.302),(-.2,.027*j,-.359),.067,bone)
    elif k==1:
        for r,z,tint in [(.264,0,d),(.236,-.041,pith[1]),(.207,-.053,c)]:
            cone(0,0,z,r,r,.071,tint,90,n=14)
        for j in range(8):
            a=j*pi/4
            spike((0,0,-.093),(.209*sin(a),.209*cos(a),-.093),.013,'F0EB93')
    elif k==2:
        for i in range(4):
            a=(.061,.136,0)
            b=(i*.152-.25,-.247+.067*i,.013)
            wedge(a,b,(b[0]+.177,b[1]+.091,-.038),'456794')
            spike(a,b,.027,'1D3141')
        spike((-.132,.092,0),(.482,.045,0),.064,d)
        spike((.091,.132,0),(.162,.243,0),.037,bone)
    elif k==3:
        tube([(-.181,.132,0),(-.209,-.087,.04),(.079,-.197,0),(.232,-.069,0),
              (.271,.191,0)],[.126,.119,.097,.057,.006],bone,11)
        ball(-.178,.161,0,.29,.152,.261,d,n=9)
    elif k==4:
        tube([(-.133,.211,0),(.139,.097,0),(.195,-.102,0),(.028,-.331,0)],
             [.118,.078,.054,.004],moss)
        spear((-.134,.211,0),(-.169,-.314,0),.167,c,d)
    else:
        for i in range(6):
            a=i*2.4
            spear((0,-.12,0),(.317*sin(a),.221+.254*(i%2),.217*cos(a)),.112,moss,leaf)
        cone(0,-.12,0,.083,.168,.249,c,n=9)
    ball(0,0,.086,.192,.173,.227,blood,n=7)
    spike((0,0,.153),(.044,-.076,.332),.058,heart)
    start('rind'+str(k))
    for i in range(3):
        t=i*.119-.142
        a=(t-.048,-.088,.742*t*t);b=(t+.084,-.063,.389*t*t)
        e=(t+.034,.117-.029*i,.051)
        wedge(a,b,e,c,.038)
        ball(t,.009,.061,.158,.159,.097,pith[k],n=7)
    tube([(-.103,.029,.033),(.011,-.016,.149),(.151,-.047,.098),(.179,-.108,.117)],
         [.024,.046,.017,.002],blood,6,2)
for k in range(6):broken(k)
start('pulp')
for i in range(5):
    a=i*2.4
    ball(.061*cos(a),.053*sin(a),i*.048-.103,.166,.14,.205,heart if i%2 else blood,n=7)
start('pit')
ball(0,0,0,.073,.104,.136,coal,n=7)
ball(.011,.02,.041,.048,.059,.071,'D39554',n=6)
