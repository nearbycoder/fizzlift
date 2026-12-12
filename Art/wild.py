"""The second shipment. Each animal has a close rig and a simplified distance rig.
The fruit determines its color, structure, and the juice it yields at the local press.
"""
def feelers(x,y,z,w,h,c):
    limb(6)
    for s in (-1,1):
        end=(s*w,y+h,z-.05)
        tube([(x*s,y,z),(s*w*.66,y+h*.83,z+.07),end],[.043,.026,.008],c,7)
        ball(*end,.075,.13,.081,amber,n=10)
    limb(0)

def eyes(x,y,z,r,c=amber,slit=True):
    for s in (-1,1):
        lens(x*s,y,z,r,c,slit)
        if not lite:
            tube([(s*(x-r*.9),y+r*.49,z-r*.33),(s*x,y+r*.89,z-r*.15),
                  (s*(x+r*1.24),y+r*.77,z+r*.82)],[r*.19,r*.35,.008],peat,8)

def stalk(p,h,w=.35):
    x,y,z=p
    limb(6)
    q=(x+.073,y+h,z+.08)
    tube([p,(x-.02,y+.59*h,z+.057),q],[.067,.04,.035],brown,7)
    for s in (-1,1):
        frond((x,y+h*.7,z+.08),(x+w*s,y+h+.076*s,z+.12*s),.119,leaf,moss,.105)
    limb(0)

def feet(k,x,y,z,w,c,shoe=peat,step=.29,knee=-.34,r=.103):
    for s in (-1,1):
        for j in range(k):
            a=(j-(k-1)*.5)*step+z
            limb(1+(j+(s==1))%2)
            foot=((w-.05)*s,-.612,a-.071)
            tube([(s*x,y,a),(s*w,knee,a+.103),foot],[r,r*.82,r*.47],c,9,2)
            ball(*foot,r*1.7,.119,r*2.66,shoe,n=10)
            if not lite:
                for dx in (-.032,.032):
                    spike((foot[0]+dx,-.59,a-.129),(foot[0]+dx*1.48,-.653,a-.286),.034,bone)
    limb(0)

def grin(x,y,z,w,h,teeth=7):
    limb(7)
    # Sink the back of each mouth into a fleshy lip. Narrowed roots meet the head.
    ball(x,y,z+.086,w*1.073,h*1.226,.299,'683029',n=18)
    ball(x,y,z,w,h,.155,'290E19',n=18)
    # Curved, staggered enamel with a dark gum line. Leave a central opening.
    for sign in (-1,1):
        path=[]
        for j in range(teeth):
            t=j/(teeth-1)-.5
            dy=h*sign*(.388-.817*t*t)
            a=(x+w*(t*.854+.026*sign),y+dy,z-.067+.11*t*t)
            path.append(a)
            size=min(.046,.354*w/teeth)
            d=dy*(.719 if (j+(sign==1))%2 else 1.28)
            tube([a,(a[0]-.009*sign,a[1]-d*.48,a[2]-.036),(a[0]-.021*sign,a[1]-d,a[2]-.021)],
                 [size,size*.65,.002],'E4CE96' if j%3 else 'F0E2C6',7,2)
        if not lite:tube(path,[min(.027,h*.067)]*teeth,'8D3540',7,2)
    limb(0)

def striped(x,y,z,w,h,d,c,bands,n=24):
    o=ball(x,y,z,w,h,d,c,n=n)
    for col in bands[1:]:
        if col not in mats:
            mat=mats[col]=bpy.data.materials.new(col)
            mat.diffuse_color=[(int(col[i:i+2],16)/255)**2.2 for i in (0,2,4)]+[1]
        o.data.materials.append(mats[col])
    for f in o.data.polygons:
        a=f.center
        f.material_index=int((math.atan2(a.z,a.x)+pi)*len(bands)*3/pi)%len(bands)
    return o

def zestwing():
    # A honeybee with a segmented citrus abdomen, pollen baskets and veined wings.
    for i in range(7):
        w=1.01-abs(i-2)*.149
        ball(0,.015+i*.032,.033+i*.137,w,w*.89,.501,['F28721','7D391B','FFC241'][i%3],n=20)
    spike((0,.226,.847),(0,.4,1.37),.122,peat)
    ball(0,.04,-.408,.872,.831,.723,'C95517',n=24)
    eyes(.247,.087,-.681,.205,'F3BD3F',False)
    feelers(.116,.32,-.5,.42,.537,peat)
    feet(3,.254,-.128,.111,.531,peat,knee=-.29,r=.057)
    for s in (-1,1):
        limb(3)
        for i in range(2):
            a=(s*.241,.179,.02+i*.149)
            b=(s*(1.277-i*.312),.799-.4*i,.109+i*.684)
            frond(a,b,.236,'F8DC98','AD7356',.08)
            tube([a,(s*.78,.621-.238*i,.19+.346*i),b],[.047,.028,.003],bone,7)
        limb(0)
        ball(s*.446,-.349,.38,.288,.298,.284,'EBA227',n=12)
        tube([(s*.141,-.135,-.654),(s*.138,-.271,-.79),(0,-.325,-.848)],[.075,.066,.004],peat)

def rollquat():
    ball(0,-.031,.033,1.184,1.071,1.398,'6A2E21')
    for j in range(6):
        t=j-2
        w=1.34-.057*t*t
        ball(0,.066,.227*t,w,w*.874,.419,'E07521' if j%2 else 'F49A31',n=22)
        if not lite:
            for s in (-1,1):
                spike((s*.38*w,.307*w,.227*t),(s*.432*w,.387*w,.227*t+.15),.073,'FFCB58')
    tube([(0,0,.5),(0,-.29,1),(.365,-.33,1.3),(.644,-.228,1.175)],[.199,.122,.078,.004],brass)
    feet(2,.306,-.24,0,.502,'A54D24',step=.646)
    ball(0,-.107,-.557,.877,.746,.671,'B24A1F')
    eyes(.271,-.02,-.789,.112)
    tube([(0,-.114,-.656),(0,-.233,-.915),(0,-.278,-1.16)],[.278,.197,.097],'F8AD57')
    ball(0,-.26,-1.175,.202,.14,.122,ink)
    for s in (-1,1):
        frond((s*.248,.065,-.518),(s*.585,.466,-.515),.151,'ED8D3B','994527')

def pomelshell():
    # A coiled shell perched on a beard of eight curling feet.
    ball(0,.243,.165,1.196,1.338,1.371,'E27C28',n=26)
    stalk((0,.843,.15),.188)
    for s in (-1,1):
        path=[]
        for i in range(24):
            t=i*.427; r=.061+.022*i
            path.append((s*(.606-.0121*i),.24+r*sin(t),.164+r*cos(t)))
        tube(path,[.039+i*.003 for i in range(24)],'FFCE7C',8,2)
        for j in range(4):
            limb(1+(j+(s==1))%2)
            t=j*.77
            x=.86*cos(t)*s;z=-.86*sin(t)
            tube([(s*.14,-.218,0),(.62*x,-.468,z*.64),(x,-.589,z),(x*1.15,-.465,z*1.14),(x*1.13,-.31,z*1.08)],
                 [.159,.11,.072,.039,.003],'DF6539' if j%2 else 'FF9D51',9)
    limb(0)
    ball(0,-.09,-.487,.9,.679,.741,'DF5431')
    eyes(.266,-.025,-.747,.149,'99E0CA')
    grin(0,-.225,-.807,.381,.165,5)

def kiwi():
    # Exposed kiwi cross section ringed with seeds.
    ball(0,.131,.153,1.16,1.205,1.357,'755039',n=26)
    ball(0,.136,-.321,.981,.991,.386,'A8BD46',n=24)
    ball(0,.106,-.466,.557,.472,.154,'D5DB7E')
    for j in range(18):
        a=2*pi*j/18
        ball(.329*sin(a),.118+.302*cos(a),-.468,.049,.117,.037,peat,rz=-20*j,n=8)
    if not lite:
        for i in range(92):
            t=i*2.4
            y=.554*(i/46-1)
            x=.568*math.sqrt(1-(y/.558)**2)*sin(t)
            z=.61*math.sqrt(1-(y/.558)**2)*cos(t)
            if z>-.347:
                spike((x,y+.13,z+.153),(x*1.106,y*1.16+.127,z*1.11+.22),.026,'A16B37')
    feet(1,.195,-.195,.113,.248,brass,r=.081)
    eyes(.247,.356,-.407,.129)
    tube([(0,.152,-.473),(0,.044,-.836),(0,-.43,-1.311)],[.133,.084,.013],'D69951')
    for s in (-1,1):
        limb(4+(s==1))
        for j in range(4):
            frond((s*.412,.339,.129),(s*(.93-j*.072),.298-j*.161,.879),.163,'778534','4B5824')
    stalk((0,.634,.119),.269)

def pearsaw():
    ball(0,.565,.327,.636,.927,.721,'ABBA51',rx=-15,n=18)
    ball(0,.033,.18,1.331,1.287,1.274,'899B39',n=26)
    stalk((0,.971,.371),.184)
    feet(3,.32,-.1,.05,.805,'3A4721',knee=-.021,r=.081)
    ball(0,-.049,-.422,.961,.729,.73,'3D5D30')
    eyes(.299,.001,-.672,.132,'FFC256')
    for s in (-1,1):
        limb(4+(s==1))
        tube([(s*.247,-.21,-.53),(s*.588,-.07,-.876),(s*.606,.249,-1.02),(s*.369,.61,-1.04)],
             [.139,.124,.084,.006],'7A572C')
        for j in range(3):
            spike((s*.548,-.06+j*.128,-.94),(s*(.361+.014*j),.062+j*.149,-1.009),.071,'E2B967')
    limb(0)

def melonjaw():
    striped(0,-.093,.052,1.338,.979,1.774,'3B652D',['3B652D','82A535','ADC746'])
    tube([(0,-.116,.569),(.04,-.19,1.04),(.29,-.236,1.402),(.69,-.263,1.553)],[.307,.203,.128,.006],leaf)
    for j in range(8):
        z=.16*j-.126
        a=.407-z*z*.329
        spike((0,a-.113,z),(0,a+.222,z+.073),.118,'B6C657')
    for s in (-1,1):
        ball(s*.362,.132,-.511,.353,.336,.455,leaf)
    eyes(.362,.178,-.674,.127)
    ball(0,-.145,-.792,.999,.386,.996,'86AA3F')
    ball(0,-.383,-.811,.901,.224,.877,'BAC85D')
    grin(0,-.287,-1.21,.751,.209,8)
    for s in (-1,1):
        ball(s*.147,-.092,-1.211,.129,.094,.117,peat)
    feet(2,.419,-.177,.064,.738,leaf,step=.751,r=.126)

def brambleray():
    ball(0,.024,-.064,1.477,.693,1.75,'273755',n=20)
    for s in (-1,1):
        limb(3)
        for j in range(5):
            a=(s*.258,.098,-.572+j*.237)
            b=(s*(1.51-.126*j),.162+.059*j,.039+.219*j)
            frond(a,b,.266,'33719B' if j%2 else '4B9BBC','243954',.124)
            spike(a,b,.059,'86CBC6')
        limb(0)
        for j in range(4):
            ball(s*(.503-j*.045),.278,-.114+j*.172,.253,.24,.234,'485F99')
    for s in (-1,1):
        limb(3)
        for j in range(4):
            frond((s*.38,.115,-.254+j*.122),(s*(1.375-.139*j),.281,.069+j*.243),.081,'609FC5','375B91')
        limb(0)
    eyes(.344,.104,-.766,.129,foam)
    grin(0,-.089,-.853,.491,.163)
    tube([(0,0,.43),(0,.063,1.034),(.42,.413,1.53),(.496,.718,1.971)],[.176,.094,.043,.003],'51AAD6')

def currantcoil():
    ball(0,.267,0,1.323,.951,1.333,'37568B',n=24)
    for j in range(12):
        a=j*pi/6; x=sin(a); z=cos(a)
        ball(x*.484,.201,z*.484,.37,.593,.377,'457DAD' if j%2 else '6A97B9',n=14)
        limb(10)
        tube([(.451*x,.109,.45*z),(.467*x,-.305,.476*z),(.348*x+.23*z,-.583,.341*z-.14*x),
              (.367*x+.41*z,-.883-.18*(j%3),.411*z-.34*x)],[.105,.068,.045,.009],foam if j%3==0 else '52509E',7)
        limb(0)
    if not lite:
        for i in range(20):
            a=i*pi/10
            ball(.624*sin(a),.17,.624*cos(a),.093,.132,.099,'8CC3DA',n=9)
    lens(0,.214,-.623,.244,'A4F8EB',True)
    stalk((0,.631,0),.29)

def frostgrape():
    for i in range(7):
        w=.576-.055*i
        ball(0,.077+.057*i,i*.228,w,w,w,'4F669F' if i%2 else '324676')
    ball(0,.067,-.315,.754,.681,.727,'344875')
    eyes(.268,.13,-.538,.207,'8FDACF',False)
    feelers(.136,.298,-.321,.265,.274,'6896AE')
    for s in (-1,1):
        limb(3)
        for j in range(2):
            a=(s*.147,.174,.02+.134*j); b=(s*(1.52-.34*j),.431,.008+.843*j)
            frond(a,b,.201,'83CED4','42669E',.049)
            tube([a,(s*.877,.332,.048+.52*j),b],[.045,.029,.009],'344875',8)
            ball(s*(1.225-.27*j),.413,.011+.731*j,.142,.05,.14,'FFDD83',n=8)
        limb(0)
    feet(3,.136,-.044,.018,.374,'283E63',step=.185,r=.051)

def figwidow():
    ball(0,.184,.241,1.246,1.32,1.284,'693666',n=26)
    for j in range(10):
        a=j*pi/5
        tube([(.567*sin(a),.116,.24+.568*cos(a)),(.426*sin(a),.63,.241+.436*cos(a)),(.083*sin(a),.968,.263+.08*cos(a))],
             [.074,.108,.034],'965389',8)
    ball(0,-.023,-.398,.855,.668,.793,'422643')
    for s in (-1,1):
        for j in range(4):
            a=-.42+j*.268
            limb(1+(j+(s==1))%2)
            tube([(s*.31,-.091,a),(s*.779,.217,a+.22*a),(s*.932,.242,a*1.69),(s*(1.112-.099*(j%2)),-.664,a*2.18)],
                 [.102,.071,.054,.009],'56365B',8)
            ball(s*.911,.211,a*1.66,.163,.161,.157,'C96992',n=10)
        limb(0)
        for i in range(2):
            lens(s*(.221+.103*i),.152-.087*i,-.676+.057*i,.073,'FF9B58')
        tube([(s*.16,-.098,-.659),(s*.241,-.237,-.826),(s*.126,-.441,-.819)],[.1,.065,.01],bone)
    eyes(.117,-.042,-.772,.096,'FF9B58',False)

def damsonram():
    ball(0,.12,.227,1.233,1.177,1.472,'70417F',n=22)
    feet(2,.379,-.153,.204,.421,'663859',step=.732,r=.147)
    ball(0,.157,-.455,.965,.962,.941,'9D5997',n=24)
    for s in (-1,1):
        frond((s*.19,.311,-.44),(s*.697,.581,-.801),.122,'B06290','663654')
        for i in range(3):
            tube([(s*(.052+.06*i),.533,-.194),(s*(.122+.06*i),.57,-.638),(s*(.115+.069*i),.391,-.811)],[.052,.073,.023],'75406E')
    eyes(.289,.198,-.786,.114)
    ball(0,-.111,-.853,.526,.427,.54,'533250')
    for s in (-1,1):
        ball(s*.123,-.169,-1.062,.126,.083,.113,coal)
        path=[(s*.237,.371,-.427)]
        for j in range(21):
            t=j*.314;r=.459-j*.014
            p=(s*(.68+r*cos(t+1.97)),.348+r*sin(t+1.97),-.371-j*.022)
            path.append(p)
            if j%2==1 and j<16 and not lite:
                w=.369-j*.015
                ball(*p,w,w,w,'C39158',n=10)
        tube(path,[.189]+[.175-j*.0076 for j in range(21)],'EABC7D',11)
    stalk((0,.586,-.371),.274)

def mirecap():
    # A mangosteen tortoise under a scalloped crown, with exposed white segments.
    ball(0,.037,.123,1.633,1.152,1.629,'45274B',n=26)
    for j in range(10):
        a=j*pi/5
        ball(.626*sin(a),.03,.12+.627*cos(a),.512,.964,.512,'68366D' if j%2 else '815085')
        frond((0,.647,.138),(.84*sin(a),.24,.127+.84*cos(a)),.221,'688336','3F5823',.201)
    stalk((0,.56,.121),.25)
    feet(2,.393,-.228,.058,.721,'957091',step=.779,r=.219)
    ball(0,-.202,-.716,.795,.609,.777,'D6B990')
    eyes(.236,-.141,-.987,.109,'F28758')
    spike((0,-.193,-1.027),(0,-.432,-1.311),.166,'865438')

def lycheefang():
    for j in range(2):
        ring(0,-.493+.247*j,.124,.58-.127*j,.181,'A6354E' if j==0 else 'D9505A')
        for i in range(17):
            t=i*2*pi/17+j*.3
            radius=.737-.127*j
            ball(sin(t)*radius,-.46+.256*j,.124+cos(t)*radius,.128,.117,.12,'F9886E',n=8)
    tube([(-.42,-.348,.112),(-.119,-.067,.318),(.109,.28,.015),(0,.363,-.429)],[.219,.212,.168,.226],'D24C59')
    for s in (-1,1):
        for i in range(6):
            frond((s*.03,.303,-.1),(s*(.682-.051*i),.721-i*.151,.082),.166,'AF354E','F09883')
    ball(0,.412,-.448,.876,.718,.904,'DC5369',n=21)
    for j in range(22):
        a=j*2.4
        r=.41*math.sqrt(1-(j/23)**2)
        ball(r*sin(a),.438+j*.014,r*cos(a)-.45,.126,.115,.131,'E08879',n=8)
    eyes(.262,.451,-.744,.107)
    grin(0,.242,-.838,.546,.228,5)
    for s in (-1,1):
        spike((s*.189,.353,-.902),(s*.162,.061,-.996),.073,bone)

def cherrypair():
    for s in (-1,1):
        x=.411*s; y=.066+s*.106
        ball(x,y,0,.936,.891,.977,'B02142' if s<0 else 'DF454F',n=24)
        tube([(x-s*.28,y+.299,-.247),(x-s*.063,y+.399,-.181),(x,y+.409,-.019)],[.02,.049,.071],'81122D')
        frond((x,y+.421,.052),(s*.813,y+.528,.121),.096,'7A9738','2D4827')
        tube([(x,y+.398,0),(s*.326,.74,.109),(s*.022,1.05,.142)],[.066,.047,.036],'6C7536')
        frond((0,1.039,.159),(s*.593,1.096,-.024),.154,moss,leaf,.144)
        for v in (-1,1):
            lens(x+.181*v,y+.077,-.423,.101,'FFD38C')
        grin(x,y-.136,-.433,.452,.206,5)
        limb(1+(s==1))
        tube([(x,y-.216,0),(x+s*.134,-.417,.123),(x,-.617,-.08)],[.133,.094,.051],peat)
        ball(x,-.607,-.116,.311,.136,.416,'802036')
        limb(0)

def rosefin():
    ball(0,.062,.044,1.349,1.241,1.505,'CC2F49',n=24)
    for j in range(50):
        a=j*2.4;t=(j-25)/27;r=math.sqrt(1-t*t)
        ball(r*.664*sin(a),.061+t*.604,.041+r*.741*cos(a),.054,.102,.059,'FFBA69',n=8)
    for s in (-1,1):
        limb(3)
        for j in range(3):
            frond((s*.436,-.018,.078),(s*(1.017-j*.094),-.566,.487-.293*j),.176,'F78B75','A02E58')
        limb(0)
        frond((0,.09,.561),(s*.508,.531,1.292),.248,moss,leaf)
        lens(s*.395,.268,-.477,.156,'A1F6CE')
    grin(0,-.085,-.671,1.007,.59,10)
    tube([(0,.541,0),(0,1.014,-.171),(0,1.098,-.66),(0,.809,-.898)],[.058,.033,.025,.012],leaf)
    ball(0,.768,-.915,.226,.282,.265,'FFF4A1')

def rambutan():
    ball(0,.054,.207,1.249,1.172,1.394,'B0263F',n=24)
    for j in range(82 if not lite else 34):
        t=(j/(82 if not lite else 34))*1.45-.46
        a=j*2.4;r=math.sqrt(1-t*t)
        x=r*sin(a); z=r*cos(a)
        if z<-.453 and t<.536:continue
        tube([(.521*x,t*.524,.235+.608*z),(.728*x,.051+t*.751,.298+.762*z),
              (.902*x+.164*z,.146+t*.828,.411+.986*z),(.951*x+.207*z,.061+t*.931,.458+.97*z)],
             [.073,.051,.029,.006],'F88253' if j%3 else 'FFC862',7,2)
    feet(2,.284,-.312,.086,.394,'85323B',step=.614,r=.146)
    tube([(0,-.019,-.165),(0,-.035,-.554),(0,-.204,-.983)],[.447,.382,.091],'E59674',14)
    ball(0,-.201,-.974,.19,.18,.16,peat)
    eyes(.209,.072,-.762,.112)

def starskip():
    # A sliced carambola with five folded golden ribs.
    for j in range(5):
        a=2*pi*j/5
        p=(.996*sin(a),.21+.986*cos(a),-.074)
        for s in (-1,1):
            wedge((0,.17,-.566),(.471*sin(a+s*.694),.192+.471*cos(a+s*.694),-.064),p,
                  'FBC448' if s==1 else 'C07523',.064)
            wedge((0,.17,.462),(.471*sin(a+s*.694),.192+.471*cos(a+s*.694),-.064),p,'968B34',.058)
        spike((.091*sin(a),.181+.154*cos(a),-.483),p,.065,'FFE989')
        ball(*p,.154,.175,.16,'B1AE42',n=10)
    ball(0,.17,-.232,.924,.829,.854,'E8A827')
    lens(0,.214,-.614,.232,'8EEBD1',True)
    grin(0,-.024,-.546,.319,.137,5)
    for s in (-1,1):
        limb(1+(s==1))
        ball(s*.546,-.592,-.084,.298,.132,.48,leaf)
    limb(0)

def cococlaw():
    # A chipped coconut carapace with a tail of articulated kernels.
    ball(0,-.055,.015,1.312,1.097,1.398,'80502D',n=26)
    ball(0,-.008,-.449,1.151,.908,.54,'EED3A6',n=20)
    for j in range(9):
        a=j*2*pi/9
        tube([(.527*sin(a),.432*cos(a),-.469),(.638*sin(a),.545*cos(a),0),(.489*sin(a),.412*cos(a),.502)],
             [.066,.054,.026],'9D663A',7)
    feet(3,.384,-.166,0,.782,'9A5225',step=.374,r=.074)
    for i in range(8):
        t=i*.317
        w=.344-.012*i
        ball(.193*sin(t),-.064+.561*(1-cos(t)),.407+.653*sin(t),w,w,w,'CCA16B' if i%2 else '74482D',n=13)
    tube([(.161,.839,.924),(.125,1.069,.653),(.032,1.124,.27),(0,.764,-.06)],[.145,.141,.083,.004],'D58626')
    for s in (-1,1):
        tube([(s*.098,-.08,-.649),(s*.175,-.222,-.748),(s*.036,-.259,-.786)],[.081,.078,.011],brown)
        ball(s*.201,.237,-.599,.142,.093,.131,'6A3623',n=10)
    eyes(.22,.062,-.672,.142,'F9A543')
    for s in (-1,1):
        limb(4+(s==1))
        ball(s*.811,-.162,-.576,.541,.427,.766,'A45223')
        tube([(s*.97,-.104,-.636),(s*1.054,.02,-.961),(s*.824,.159,-1.189)],[.162,.118,.004],'E8972E')
        spike((s*.709,-.165,-.773),(s*.709,.034,-1.167),.113,'F9CA6C')
    limb(0)

def bananaroc():
    tube([(0,.016,1.127),(0,-.159,.492),(0,-.107,-.105),(0,.311,-.412),(0,.552,-.369)],
         [.044,.313,.397,.29,.156],'DE9824',15)
    ball(0,.397,-.431,.641,.589,.691,'F6C548')
    eyes(.202,.461,-.664,.101)
    tube([(0,.352,-.582),(0,.314,-.901),(0,.062,-1.228)],[.217,.147,.009],peat)
    for s in (-1,1):
        limb(3)
        for j in range(5):
            a=(s*.182,.079,.003+.142*j)
            b=(s*(1.568-.149*j),.707-.144*j,.079+.267*j)
            tube([a,(s*.799,.109-.057*j,-.17+.239*j),b],[.079,.177,.009],'FFE282' if j%2 else 'E2A22A',9)
            ball(*b,.084,.069,.084,peat,n=8)
        limb(0)
        frond((0,.51,-.367),(s*.157,.817,.093),.094,leaf,moss)
    for s in (-1,1):
        limb(3)
        for i in range(5):
            tube([(.335*s,-.064,.16*i),(.78*s,-.026-.066*i,.229*i),((1.367-i*.133)*s,.441-.122*i,.077+.255*i)],[.016,.046,.023],'995120')
        limb(0)
    feet(1,.154,-.201,.218,.218,brass,r=.059)

def durianrex():
    ball(0,.203,.229,1.142,1.303,1.47,'758035',n=22)
    tube([(0,.16,.419),(0,-.049,1.094),(.17,.083,1.544),(.524,.306,1.708)],
         [.367,.236,.126,.002],moss)
    for j in range(73 if not lite else 29):
        a=j*2.4
        t=j/(73 if not lite else 29)*1.46-.469
        x=math.sqrt(1-t*t)*sin(a);z=math.sqrt(1-t*t)*cos(a)
        spike((.486*x,.219+.57*t,.256+.571*z),(.81*x,.22+.972*t,.386+1.034*z),.156,'C7BC49' if j%2 else 'A9A139')
    for s in (-1,1):
        limb(1+(s==1))
        ball(s*.448,-.141,.293,.44,.742,.51,'97A244',rx=-26)
        tube([(s*.42,-.14,.169),(s*.465,-.41,.273),(s*.47,-.561,.053)],[.161,.113,.124],leaf)
        for j in (-1,0,1):
            tube([(s*.476,-.542,.132),(s*.475+.119*j,-.587,-.14),(s*.47+.18*j,-.669,-.393)],
                 [.092,.088,.009],bone,8)
        limb(4+(s==1))
        tube([(s*.277,.163,-.199),(s*.594,.057,-.402),(s*.57,.13,-.657)],[.115,.064,.018],'CFAB36')
        limb(0)
    ball(0,.416,-.476,1.166,.843,1.079,'AC982F',n=22)
    ball(0,.284,-.892,.942,.654,.666,'DEA62C')
    eyes(.421,.509,-.812,.129,'FD773F')
    for s in (-1,1):
        tube([(s*.193,.669,-.759),(s*.398,.692,-.704),(s*.523,.561,-.521)],[.041,.09,.061],'86662B')
    grin(0,.15,-1.129,.883,.377,9)
    for s in (-1,1):
        ball(s*.196,.384,-1.145,.138,.086,.09,peat)
        for j in range(4):
            spike((s*.413,.536,-.784+j*.206),(s*.604,.888+j*.061,-.644+j*.232),.158,'F2C347')

# Stable shipment order, shared with the numbered entries in Core/Wild.cs.
wildlife=[zestwing,rollquat,pomelshell,kiwi,pearsaw,melonjaw,brambleray,currantcoil,frostgrape,figwidow,
          damsonram,mirecap,lycheefang,cherrypair,rosefin,rambutan,starskip,cococlaw,bananaroc,durianrex]
for lite in (True,False):
    for number,build in enumerate(wildlife,1):
        limb(0)
        start(('farWild' if lite else 'mobWild')+str(number))
        build()
        wild_anatomy(number)
limb(0)

# Keep the characteristic extremities on a collapsed skin around the split fruit.
# Bake the second rig down to one mesh to keep a yard of pickups inexpensive.
bpy.context.view_layer.update()
graph=bpy.context.evaluated_depsgraph_get()
def ruptured(n,k):
    global lite
    start('huskWild'+str(n))
    lite=True
    torn_bowl(k)
    pts=[];faces=[];cols=[]
    for obj,color in parts['farWild'+str(n)]:
        src=obj.evaluated_get(graph)
        mesh=src.to_mesh()
        scale=len(pts)
        for vert in mesh.vertices:
            x,z,y=src.matrix_world@vert.co
            # Press flat, tearing away the top at the central cavity.
            height=max(-.273,min(.116,y*.228-.127))
            if x*x+z*z < .361:
                height=min(-.14,height)
            pts.append((.741*x,.677*z,height))
        for poly in mesh.polygons:
            faces.append(tuple(scale+v for v in poly.vertices))
            cols.append(mesh.materials[poly.material_index].name)
        src.to_mesh_clear()
    ob=skin('Crushed skin',pts,faces,cols[0])
    for color in dict.fromkeys(cols[1:]):
        if color!=cols[0]:ob.data.materials.append(mats[color])
    ids={mat.name:i for i,mat in enumerate(ob.data.materials)}
    for poly,color in zip(ob.data.polygons,cols):
        poly.material_index=ids[color]
    # A torn fragment of the animal's actual hide follows the initial spray.
    start('remnantWild'+str(n))
    for i in range(4):
        a=i*1.3
        q=(.227*sin(a),.219*cos(a),.039-i*.019)
        if n in (1,7,9,19):
            frond((0,0,0),(q[0]*1.65,q[1]*1.044,q[2]+.142),.089,cols[0],pith[k])
        elif n in (5,10,11,13,16,18,20):
            tube([(0,0,0),q,(q[0]*1.49,q[1]*1.09,q[2]-.132)],[.075,.053,.003],bone if i%2 else cols[0],6)
        else:
            ball(*q,.166,.191,.164,cols[0],n=7)
            tube([(0,0,.056),q],[.08,.073],centres[k],6)
    ball(0,0,0,.273,.282,.23,blood,n=7)
    lite=False
for n in range(1,21):
    ruptured(n,sum(n>=v for v in (4,7,10,13,17)))
