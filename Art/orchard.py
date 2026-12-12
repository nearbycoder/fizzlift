"""Orchard models, evaluated in make.py with the shared Blender geometry functions.
Motion IDs are packed in vertex alpha. Values 1/2 are opposing feet, 3 is a wing,
4/5 are pincers, 6 is a crest, 7 a jaw, 8 an eye and 9 a ridge on the carapace.
"""
bone='E3D8BA'; coal='120E0F'; steel='728084'; rubber='222927'
amber='FFC54B'; peat='382A25'; moss='79973E'
def limb(group):
    global motion
    motion=group

def wedge(a,b,c,material,thickness=.019):
    # Two-sided triangular leaf with a small thickness and a hard leading edge.
    points=[Vector((x,z,y)) for x,y,z in [a,b,c]]
    n=(points[1]-points[0]).cross(points[2]-points[0]).normalized()*thickness
    obj=bpy.data.meshes.new('blade')
    obj.from_pydata([v+n for v in points]+[v-n for v in points],[],
                    [(0,1,2),(5,4,3),(0,3,4,1),(1,4,5,2),(2,5,3,0)])
    obj.update()
    item=bpy.data.objects.new('Blade',obj)
    bpy.context.collection.objects.link(item)
    bpy.context.view_layer.objects.active=item
    finish((0,0,0),material)

def spike(a,b,r,c,tip=.003):
    rod(a,b,r,c,n=7,t=tip)

def spear(a,tip,w,c,underside,curve=.04):
    frond(a,tip,w,c,underside,curve)

def lens(x,y,z,r,col=amber,cat=False):
    if lite:
        ball(x,y,z,1.91*r,1.56*r,1.18*r,coal,n=7)
        ball(x,y,z-.501*r,1.02*r,.971*r,.419*r,col,n=7)
        return
    # Deep socket, curved brow, limbal ring and a tiny second catchlight.
    ball(x,y,z+r*.136,2.32*r,1.71*r,1.126*r,'2A221E',n=14)
    limb(8)
    ball(x,y,z,1.885*r,1.412*r,1.075*r,'080D0F',n=16)
    ball(x,y,z-.398*r,1.052*r,1.091*r,.486*r,col,n=16)
    ball(x,y,z-.524*r,.805*r,.901*r,.302*r,'C26125' if col==amber else col,n=12)
    ball(x,y,z-.653*r,(.206 if cat else .583)*r,.794*r,.103*r,coal,n=10)
    ball(x-r*.249,y+r*.23,z-.691*r,.209*r,.167*r,.073*r,'FFFEE2',n=8)
    ball(x+r*.121,y-r*.229,z-.682*r,.086*r,.081*r,.059*r,'AFDED3',n=8)
    if r>.075:
        for i in range(12):
            a=pi*i/6
            spike((x+sin(a)*r*.306,y+cos(a)*r*.389,z-r*.654),
                  (x+sin(a)*r*.437,y+cos(a)*r*.466,z-r*.598),r*.019,'F5DD9B' if col==amber else 'EDF4B6')
        ball(x-.193*r,y+.234*r,z-.72*r,.228*r,.191*r,.099*r,'FFFEE2',n=8)
    limb(0)

def tang(c,d):
    # Split mandarin shell, hooked asymmetrical chelae and six jointed walking legs.
    ball(0,.02,.049,1.213,1.058,1.224,d,n=20)
    limb(9)
    for i in range(10):
        a=i*pi/5
        o=ball(.408*sin(a),.061,.409*cos(a)+.068,.384,1.035,.483,c if i%3 else high[0],n=24)
        o.rotation_euler[2]=-a
    limb(0)
    ball(0,-.062,-.454,.869,.606,.423,'6D311F',n=16)
    ball(0,-.169,-.577,.532,.242,.236,coal,n=18)
    limb(7)
    tube([(-.187,-.241,-.667),(0,-.293,-.682),(.187,-.241,-.667)],[.016,.043,.016],d)
    for i in range(5):
        x=(i-2)*.062
        spike((x,-.277,-.692),(x*.86,-.223,-.712),.021,'CBB18B')
    limb(0)
    for j in (-1,1):
        lens(j*.219,.037,-.671,.116,amber,True)
        for q in range(5):
            ball(j*(.302+.029*q),-.083+.024*q,-.612+.015*q,.039,.044,.027,'FCC86C',n=8)
        tube([(j*.309,.13,-.401),(j*.37,.332,-.493),(j*.462,.519,-.473),
              (j*.691,.571,-.628)],[.034,.022,.013,.004],d,7)
        ball(j*.691,.571,-.628,.056,.068,.064,amber,n=8)
        for i in range(3):
            a=(j*.405,-.165,i*.288-.22)
            b=(j*(.718+.15*(i%2)),-.231,i*.434-.31)
            v=(b[0]*1.138,-.518,b[2]+.047)
            limb(1+(i+(j==1))%2)
            spike(a,b,.111,d,.079);spike(b,v,.093,'4F3321',.051)
            spike(v,(b[0]*1.13,-.665,b[2]-.076),.052,bone)
            ball(*b,.162,.173,.17,c,n=9)
        limb(0)
        spike((j*.349,-.129,-.563),(j*.237,-.371,-.69),.094,d,.053)
        spike((j*.237,-.37,-.69),(j*.079,-.274,-.778),.053,bone)
        for i in range(3):
            spike((j*(.04+.055*i),-.099,-.673),(j*(.03+.051*i),-.206,-.72),.029,bone)
        # One crusher and one slender, forked claw.
        limb(4 if j<0 else 5)
        spike((j*.412,-.153,-.232),(j*.826,-.278,-.59),.134,d,.088)
        ball(j*.833,-.21,-.684,.396,.449 if j==1 else .315,.489,c,rz=29*j,n=14)
        for side in (-1,1):
            spike((j*.81,-.23+side*.134,-.771),(j*.665,-.23+side*.199,-1.061),.131,d,.067)
            tube([(j*.677,-.23+side*.195,-1.019),(j*.594,-.23+side*.151,-1.139),(j*.486,-.221+side*.044,-1.219)],[.082,.056,.004],'EED0A1')
            for q in range(3):
                spike((j*(.696+.042*q),-.234+side*.119,-1.031+q*.073),(j*(.65+.037*q),-.228+side*.049,-1.083+q*.068),.029,bone)
        limb(0)
    limb(6)
    spike((0,.49,.023),(-.047,.77,.101),.064,peat,.032)
    spear((0,.622,.06),(.609,.849,.218),.171,leaf,moss,.121)
    spear((0,.58,.08),(-.428,.679,-.116),.113,moss,leaf,.063)
    limb(0)
    for j in (-1,1):
        tube([(0,.09,-.686),(j*.171,.153,-.698),(j*.353,.169,-.61),(j*.481,.302,-.373)],[.018,.048,.068,.006],c)
        tube([(0,.137,-.633),(j*.112,.282,-.54),(j*.213,.4,-.373)],[.041,.029,.012],high[0])

def limeling(c,d):
    # A long-bodied spring frog with a cut-lime throat, exposed segments and folded haunches.
    ball(0,.056,.147,.991,1.088,1.48,c,rx=-21,n=20)
    ball(0,-.081,-.383,1.102,.815,.733,high[1],n=18)
    for r,z,col in [(.391,-.645,'537A2E'),(.339,-.689,'DADD8B'),(.304,-.711,'9DAE39')]:
        cone(0,-.103,z,r,r,.072,col,90,n=24)
    for i in range(9):
        a=i*pi*2/9
        spike((.043*sin(a),-.103+.043*cos(a),-.754),(.303*sin(a),-.103+.303*cos(a),-.754),.018,'E6E6A6',.005)
    limb(7)
    ball(0,-.165,-.766,.387,.167,.119,'37181B',n=12)
    for i in [-1,1]:
        tube([(i*.02,-.154,-.788),(i*.016,-.12,-.892),(i*.041,-.184,-.977)],[.032,.03,.022],'B74B41')
        spike((i*.041,-.184,-.977),(i*.126,-.217,-1.039),.022,'DE7466')
    limb(0)
    for j in (-1,1):
        ball(j*.414,.222,-.435,.338,.376,.379,d,n=14)
        lens(j*.421,.234,-.605,.162,'DAD969',True)
        tube([(j*.266,.249,-.648),(j*.381,.363,-.638),(j*.509,.346,-.554),
              (j*.565,.272,-.436)],[.033,.047,.061,.023],moss)
        for i in range(4):
            tube([(j*.437,.268,-.233+i*.143),(j*.514,.143,-.175+i*.143),(j*.514,.024,-.111+i*.143)],[.028,.044,.017],'5D792B',7,2)
        for a in range(3):
            t=a*.193
            tube([(j*.068,.347+t*.34,-.146),(j*.218,.569-t*.17,.24),(j*.215,.453,.552)],[.022,.048,.011],'CAD964',8,2)
        spike((j*.407,.304,-.359),(j*.636,.733,.193),.113,d)
        for i in range(4):
            ball(j*.428,.168+.062*i,-.131+.166*i,.141,.118,.139,'CED956',n=8)
        limb(1+(j==1))
        ball(.498*j,-.112,.281,.457,.789,.615,d,rx=-43,n=12)
        spike((.599*j,.011,.392),(.822*j,-.514,.632),.154,c,.081)
        spike((.822*j,-.514,.632),(.71*j,-.629,.143),.094,moss,.037)
        spike((.387*j,-.169,-.261),(.531*j,-.593,-.524),.097,d,.047)
        for i in [-1,0,1]:
            toe=(j*.582+i*.116,-.647,-.719+.059*abs(i))
            spike((.531*j,-.593,-.524),toe,.036,moss,.016)
            ball(*toe,.084,.049,.103,high[1],n=8)
    limb(6)
    for i in range(3):
        spear((0,.433,.215+i*.111),((i-1)*.273,.68,1.218+.124*(i%2)),.109,d,moss,.183)
    limb(0)

def bluebat(c,d):
    # Low blueberry crown and two membranous wings. The spar and membrane flap together.
    ball(0,.062,0,.964,.921,1.029,c,n=24)
    ball(0,-.109,-.235,.827,.659,.622,d,n=18)
    ball(0,-.167,-.498,.376,.144,.113,'10111D',n=12)
    tube([(-.191,-.196,-.531),(0,-.252,-.536),(.191,-.196,-.531)],[.014,.036,.014],'27324D')
    ring(0,.473,0,.188,.045,d,n=16)
    cone(0,.482,0,.162,.159,.048,'252D46',n=12)
    for i in range(5):
        a=i*pi*.4
        wedge((.119*sin(a-.611),.496,.119*cos(a-.611)),(.359*sin(a),.704,.359*cos(a)),
              (.119*sin(a+.611),.496,.119*cos(a+.611)),d)
    for j in (-1,1):
        lens(.139*j,-.011,-.529,.106,'D6EFF9')
        lens(.294*j,.066,-.45,.062,'A3EBEF')
        spike((j*.321,.18,-.106),(j*.526,.66,-.254),.121,d)
        tube([(j*.124,-.163,-.528),(j*.143,-.251,-.576),(j*.122,-.356,-.615),(j*.086,-.421,-.58)],[.058,.047,.025,.003],bone)
        tube([(j*.052,.111,-.49),(j*.197,.161,-.482),(j*.304,.261,-.347),(j*.362,.357,-.18)],[.036,.066,.061,.013],'304672')
        spear((j*.273,.188,-.14),(j*.554,.719,-.261),.113,'264D6E','5A749E')
        for q in range(4):
            ball(j*(.188+.066*q),-.116+.044*q,-.496+.039*q,.048,.031,.057,'8FD3CE',n=8)
        limb(3)
        root=(j*.341,.072,.093);elbow=(j*.706,.428,-.021)
        wrist=(j*1.073,.541,-.095);tip=(j*1.731,.167,.094)
        spike(root,elbow,.101,d,.078);spike(elbow,wrist,.083,c,.056)
        spike(wrist,tip,.063,d);spike(wrist,(j*1.162,.749,-.117),.068,bone)
        targets=[tip,(j*1.38,-.187,.287),(j*.946,-.378,.386),(j*.683,-.431,.411),root]
        for i,(a,b) in enumerate(zip(targets,targets[1:])):
            mid=tuple((x+y)*.5 for x,y in zip(a,b))
            notch=(mid[0],mid[1]+.136,mid[2])
            wedge(wrist,a,notch,'3F6189',.009)
            wedge(wrist,notch,b,'315373',.009)
            spike(wrist,b,.042,d,.011)
            for q in (.39,.73):
                v=tuple(w*(1-q)+q*t for w,t in zip(wrist,b))
                w=tuple(o*(1-q*.42)+q*.42*t for o,t in zip(v,a))
                spike(v,w,.014,'7293B5',.006)
        wedge(elbow,root,wrist,c)
        limb(1+(j==1))
        spike((j*.131,-.261,.102),(j*.188,-.538,.183),.049,d,.027)
        spike((j*.188,-.538,.183),(j*.176,-.578,.061),.032,bone)
    limb(0)

def plumkin(c,d):
    # Armoured charging boar. The crease along its back follows the natural seam of a plum.
    ball(0,.097,.118,1.236,1.163,1.744,c,n=20)
    ball(0,.028,-.456,1.014,.948,.991,d,n=16)
    for j in (-1,1):
        limb(9)
        ball(j*.222,.403,.064,.607,.638,1.426,high[3],11*j,8,n=14)
        for q in range(4):
            z=q*.287-.156
            ball(j*.512,.183,z,.346,.681,.396,d,rz=-j*11,rx=16,n=11)
            spike((j*.481,.151,z),(j*.681,.374,z+.144),.092,'39283A')
        limb(0)
        lens(j*.304,.119,-.853,.088,'FF8B3B')
        tube([(j*.029,.196,-.94),(j*.207,.219,-.913),(j*.364,.253,-.822),(j*.513,.357,-.587)],[.024,.076,.074,.017],'603466')
        tube([(j*.086,.251,-.871),(j*.267,.359,-.681),(j*.369,.517,-.241)],[.068,.113,.051],'734284')
        for q in range(4):
            ball(j*(.344+.037*q),.004+.021*q,-.824+.061*q,.055,.038,.036,'BD7A9B',n=8)
        tube([(j*.318,.351,-.401),(j*.574,.579,-.341),(j*.712,.723,-.037),(j*.606,.835,.294)],[.166,.129,.074,.007],'AC907A',14,4)
        for q in range(4):
            t=q*.139
            tube([(j*(.44+.25*t),.443+.271*t,-.404+.13*t),(j*(.568+.185*t),.508+.28*t,-.39+.224*t)],[.113-q*.013,.086-q*.011],'544154',10,1)
        limb(7)
        tube([(j*.253,-.218,-.803),(j*.401,-.259,-.957),(j*.517,-.189,-1.094),
              (j*.548,-.029,-1.153),(j*.458,.166,-1.143)],[.116,.104,.077,.043,.003],bone,15,4)
        tube([(j*.239,-.218,-.829),(j*.328,-.249,-.889)],[.13,.117],'805447',12,1)
        for i in range(2):
            limb(1+((j==1)+i)%2)
            x=j*.417;z=i*.961-.416
            ball(x,-.215,z,.394,.617,.428,d,n=12)
            spike((x,-.249,z),(x,-.571,z-.011),.147,'372636',.111)
            cone(x,-.579,z-.067,.166,.127,.163,coal,n=7)
    limb(7)
    ball(0,-.129,-.859,.609,.411,.508,'633747',n=14)
    for j in (-1,1):
        ball(.111*j,-.098,-1.082,.155,.193,.068,'884E54',n=16)
        ball(.111*j,-.097,-1.105,.084,.125,.057,coal,n=12)
        tube([(0,-.281,-.991),(.161*j,-.268,-.941),(.269*j,-.206,-.87)],[.016,.023,.008],coal)
        for q in range(3):
            spike((j*.211,-.123+q*.052,-1.036),(j*(.436+.041*q),-.177+q*.039,-1.013),.013,'DCC185')

    limb(6)
    spike((0,.59,.449),(0,.893,.627),.066,brown,.041)
    spear((0,.738,.533),(.358,.862,.973),.168,leaf,moss,.076)
    limb(0)

def pitaya(c,d):
    # The bright outer bracts unfold around a speckled, pale fruit and two sickle arms.
    ball(0,.107,.028,.878,1.339,.832,c,n=18)
    ball(0,.253,-.274,.554,.938,.407,'DED3B8',n=16)
    for i in range(16):
        x=.188*sin(i*2.39)
        y=.234+.339*cos(i*.972)
        ball(x,y,-.48+.076*(x*x/.034+(y-.234)**2/.116),.038,.057,.034,coal,i*43,n=8)
    lens(0,.307,-.496,.145,'F17C38',True)
    for j in (-1,1):
        tube([(0,.487,-.422),(j*.154,.433,-.492),(j*.207,.293,-.437),(j*.13,.164,-.463),(0,.128,-.461)],[.013,.036,.044,.033,.013],'82233B')
        tube([(j*.111,.107,-.469),(j*.129,-.052,-.498),(j*.078,-.189,-.439)],[.038,.027,.005],'783345')
    limb(6)
    for i in range(7):
        a=i*2*pi/7
        x=sin(a);z=cos(a)
        spear((x*.12,.552,z*.121),(x*.559,.964+.379*(i%2),z*.514),.165,c,high[4],.023)
        spike((x*.438,.867+.257*(i%2),z*.39),(x*.602,1.037+.376*(i%2),z*.581),.083,moss)
    limb(0)
    for j in (-1,1):
        limb(9)
        for i in range(4):
            y=-.414+i*.233
            spear((j*.099,y,-.206),(j*(.624+.096*(i%2)),y+.523,.11),.204,c,d,-.056)
            spike((j*.49,y+.383,.026),(j*(.688+.098*(i%2)),y+.61,.177),.083,moss)
        limb(4+(j==1))
        spike((j*.383,.228,-.036),(j*.68,.024,-.214),.118,d,.074)
        spike((j*.68,.024,-.214),(j*.933,.628,-.44),.089,'762634',.067)
        ball(j*.933,.628,-.44,.187,.178,.195,c,n=10)
        tube([(j*.932,.629,-.453),(j*.963,.339,-.562),(j*.817,.081,-.757),
              (j*.573,-.039,-.942),(j*.318,-.013,-1.053)],[.089,.079,.061,.032,.002],moss,10)
        tube([(j*.893,.61,-.498),(j*.881,.346,-.621),(j*.746,.122,-.795),
              (j*.535,.007,-.977),(j*.323,-.013,-1.059)],[.051,.069,.052,.033,.002],'E3D9AD')
        for q in range(4):spike((j*(.846-.053*q),.328-.077*q,-.659-.078*q),(j*(.779-.072*q),.322-.066*q,-.719-.08*q),.036,bone)
        for i in range(2):
            limb(1+(i+(j==1))%2)
            spike((j*.249,-.218,.11),(j*.594,-.391,.476-i*.752),.082,d,.057)
            spike((j*.594,-.391,.476-i*.752),(j*.691,-.671,.541-i*.925),.064,'483933')
    limb(0)

def pineking(c,d):
    # An interlocked diamond rind with a heavy pair of fruit-club arms.
    cone(0,.131,.017,.516,.486,1.082,d,n=14)
    limb(9)
    for j in range(5):
        for i in range(10):
            a=(i+.5*(j%2))*pi*.2
            y=-.295+j*.226
            radius=.568-.026*abs(2-j)
            x=radius*sin(a);z=radius*cos(a)
            if z<-.415 and (j==2 or j==3):continue
            front=(x*1.135,y,z*1.135)
            if z<0:
                spike(front,(x*1.254,y+.072,z*1.254),.048,'73532B')
                ball(x*1.152,y-.039,z*1.152,.066,.061,.068,'E7AB4E',n=8)
            top=(x,y+.157,z);bottom=(x,y-.157,z)
            for side in (-1,1):
                edge=(x+.165*side*cos(a),y,z-.165*side*sin(a))
                wedge(top,front,edge,high[5] if side==1 else c,.009)
                wedge(bottom,front,edge,'B66D24',.009)
    limb(0)
    ball(0,.214,-.472,.781,.456,.421,'362718',n=14)
    for j in (-1,1):
        for i in range(3):lens(j*(.071+i*.099),.262-.037*i,-.691+i*.041,.059,'FFCA47')
        tube([(j*.024,.389,-.684),(j*.237,.408,-.636),(j*.431,.46,-.452),(j*.527,.537,-.186)],[.046,.081,.129,.077],d)
        tube([(j*.089,.018,-.677),(j*.253,-.016,-.639),(j*.418,.014,-.443)],[.029,.064,.025],'6B4523')
        for i in range(3):
            spike((j*(.053+.072*i),.051,-.682+i*.028),(j*(.059+.086*i),-.063,-.713+i*.03),.044,bone)
        limb(4+(j==1))
        ball(.655*j,.253,.014,.568,.547,.608,d,n=12)
        spike((.632*j,.22,0),(.846*j,-.174,-.273),.169,'45371D',.11)
        ball(.861*j,-.215,-.342,.519,.619,.58,c,n=18)
        for q in range(6):
            a=q*pi/3
            ball(j*(.866+.194*sin(a)),-.247+.194*cos(a),-.457,.187,.219,.211,d,n=10)
        for q in range(3):
            tube([(j*.602,.457,.08),(j*(.715+.112*q),.572-.141*q,-.095),(j*.926,.313-.085*q,-.25)],[.028,.084,.017],high[5],8)
        for z in (-.064,.177):
            for x in range(3):
                spike((j*(.671+x*.168),-.18+z,-.52),(j*(.696+x*.186),-.16+z,-.818),.088,bone)
        for q in range(3):
            spike((j*.718,.368,.098*q),(j*(1.14-q*.124),.521+.117*q,.139*q),.103,leaf)
        limb(1+(j==1))
        cone(j*.321,-.439,.046,.179,.211,.431,'564220',n=9)
        ball(j*.33,-.546,-.049,.469,.241,.62,d,n=10)
    limb(6)
    for i in range(13):
        a=i*2.4
        x=sin(a);z=cos(a)
        size=.394+.16*(i%3)
        spear((x*.076,.469,z*.103),(x*size,1.697-size+.23*(i%2),z*size),.156,
              moss if i%3 else 'B6C456',leaf,-.043)
    limb(0)

exec(compile((root/'finishing.py').read_text(),str(root/'finishing.py'),'exec'))
for k,c in enumerate(flavors):
    for lite in [True,False]:
        start(('distant' if lite else 'mob')+str(k))
        limb(0)
        (tang,limeling,bluebat,plumkin,pitaya,pineking)[k](c,shades[k])
        if not lite:relief(k)
        limb(0)

# Two hereditary traits per species. They use the host rig, so the thin membrane
# of a dusk bat and the knuckles of a thornback move with the correct appendage.
for k in range(6):
    c=flavors[k];d=shades[k]
    for trait in [1,2]:
        start('trait%d%d'%(k,trait))
        limb(0)
        for j in (-1,1):
            if k==0:
                if trait==1:
                    # Candied peel curls into an open collar behind the mandibles.
                    for q in range(4):
                        y=-.278+.208*q
                        a=(j*.36,y,-.217)
                        b=(j*(.741+.081*(q%2)),y+.22,-.164)
                        t=(j*(.86-.058*q),y+.469,-.033)
                        spike(a,b,.146,'E5B765',.086)
                        spike(b,t,.091,'F89828')
                else:
                    limb(4+(j==1))
                    for q in range(4):
                        x=j*(.727+.087*q)
                        spike((x,-.115,-.681),(x*1.166,.17-.053*q,-.758),.069,'E4D9A8')
                    limb(6)
                    spear((0,.488,.128),(j*.409,1.201,-.123),.158,leaf,moss)
            if k==1:
                if trait==1:
                    # Wide leaflike tympanic frills.
                    for q in range(5):
                        y=.503-.226*q
                        spear((j*.372,.132,-.123),(j*(1.061+.178*sin(q*.84)),y,-.014),.167,
                              'B4BE3B',moss,.064)
                else:
                    for q in range(4):
                        z=.112+.217*q
                        spike((.151*j,.403,z),(.223*j,.946-.08*q,z+.169),.092,'365E39')
                    limb(6)
                    spike((.364*j,.267,-.34),(.53*j,.711,-.394),.056,'698B44',.024)
                    ball(.531*j,.731,-.397,.211,.223,.187,'467B53',n=10)
                    ball(.531*j,.73,-.446,.184,.191,.162,'F7E768',n=12)
                    ring(j*.531,.731,-.437,.101,.012,'91EEAB',90,n=12)
                    limb(0)
            if k==2:
                if trait==1:
                    limb(3)
                    for q in range(3):
                        x=.734+q*.271
                        wedge((j*x,.204,-.049),(j*(x+.182),.302,-.029),
                              (j*(x+.282),-.674+q*.088,.062),'506A97')
                        spike((j*x,.206,-.088),(j*(x+.282),-.673+q*.088,.062),.026,'B5D6DB')
                else:
                    limb(6)
                    spike((j*.249,.273,-.041),(j*.349,.893,-.013),.123,'6B78A8')
                    for i in range(3):ball(j*(.461+.061*i),.197-i*.059,.021,.221,.219,.237,'253761',n=9)
                    limb(3)
                    for i in range(3):
                        ball(j*(.811+.208*i),.199+i*.012,.019,.127,.177,.077,'99C9CF',n=9)
            if k==3:
                if trait==1:
                    # A pale pair of curled ram horns.
                    path=[(.348,.43,-.317),(.768,.611,-.399),(.984,.396,-.461),
                          (.849,.066,-.629),(.616,.111,-.72),(.621,.249,-.737)]
                    tube([(j*x,y,z) for x,y,z in path],[.163,.142,.103,.077,.047,.004],'C5A482',14,4)
                else:
                    for q in range(4):
                        z=-.344+q*.318
                        spike((j*.211,.492,z),(j*(.323+.108*(q%2)),1.06-.072*q,z+.296),.158,'4C214B')
                        spike((j*.533,.197,z),(j*.983,.489,z+.197),.125,'C38BA4')
            if k==4:
                if trait==1:
                    # Lateral bloom with pale pollen tips.
                    for q in range(4):
                        x=.646+.117*q
                        y=1.317-.238*q
                        spear((j*.147,.344,.07),(j*x,y,.143),.209,'DD4D53','AD3047')
                        ball(j*x,y,.143,.118,.129,.115,'FFCD81',n=8)
                else:
                    limb(4+(j==1))
                    spike((j*.611,.041,-.267),(j*1.167,.115,-.349),.087,'7B2438',.046)
                    spike((j*1.167,.115,-.349),(j*.963,-.429,-.745),.089,'B3CE63')
                    limb(0)
                    lens(j*.148,.472,-.443,.072,'F09848')
            if k==5:
                if trait==1:
                    limb(4+(j==1))
                    for q in range(4):
                        x=.961+.076*q
                        spike((j*.729,.276,-.089*q),(j*x,1.118-q*.126,-.18*q),.117,'AE762A',.029)
                        spike((j*x,1.118-q*.126,-.18*q),(j*(x+.052),1.263-q*.126,-.18*q),.031,bone)
                else:
                    limb(6)
                    for q in range(3):
                        spear((j*.212,.659,.128*q),(j*(.844+.144*q),1.438-.243*q,.12*q),.161,
                              'C69634','90883A',.204)
                    limb(0)
                    spike((j*.266,.028,-.514),(j*.307,-.247,-.78),.104,'C48130',.054)
                    spike((j*.307,-.247,-.78),(j*.131,-.136,-.899),.061,'EBCC73')
        limb(0)

# Mature forms grow a second silhouette above the crowd. The articulated pieces
# share the motion groups of the host rather than hovering beside it.
for k in range(6):
    start('boss'+str(k))
    for j in [-1,1]:maturity(k,j)
    c,d=flavors[k],shades[k]
    for j in (-1,1):
        limb(0)
        if k==0:
            # Big Zest has an outer shelf of sun-bleached peel over a dark shell.
            for q in range(5):
                x=.488+.094*q
                y=.778-.136*q
                tube([(j*.284,.163,.021),(j*x,y-.176,.068),(j*(x+.184),y,.212),
                      (j*(x+.222),y+.171,.321)],[.194,.149,.071,.004],
                     'A24323' if q%2 else 'D9742B',10,3)
                tube([(j*(x-.064),y-.181,-.059),(j*(x+.086),y-.115,-.056),
                      (j*(x+.174),y,.134)],[.048,.061,.009],'FFBA62',8,3)
            limb(4+(j==1))
            ball(j*.902,-.179,-.622,.458,.507,.611,'A14823',n=16)
            for n in range(3):
                z=-.429-.156*n
                tube([(j*.971,-.253,z),(j*1.121,-.089,z-.065),
                      (j*1.136,.116,z-.156)],[.112,.079,.002],'EEBA69')
        elif k==1:
            # The Sour Baron flares a fluted freshwater ruff with luminous eye-spots.
            for q in range(8):
                a=-.546+q*.309
                tip=(j*(.291+.856*cos(a)),.204+.824*sin(a),.146)
                base=(j*.263,.162,-.029)
                spear(base,tip,.137,'2F7770' if q%2 else '87B434','92BE43',.051)
                tube([base,(tip[0]*.68,tip[1]*.79,.021),tip],[.041,.017,.004],'EACB56')
                ball(tip[0],tip[1],.128,.123,.136,.081,'293E34',n=10)
                ball(tip[0],tip[1],.083,.082,.084,.048,'FAED74',n=10)
            ball(j*.555,-.077,-.321,.466,.536,.531,'A1B037',n=16)
            for i in range(3):
                tube([(j*.437,-.255,-.445),(j*(.503+.072*i),-.032,-.603+.034*i),
                      (j*.53,.165,-.453)],[.015,.029,.009],'D4CE57')
        elif k==2:
            # Admiral Blue trails a pair of swallowtail hindwings, each with an azure ocellus.
            limb(3)
            arm=(j*.376,.039,.107)
            ends=[(j*1.636,-.2,.406),(j*1.404,-.435,.487),(j*1.281,-.956,.502),
                  (j*1.023,-.603,.463),(j*.779,-.674,.353),(j*.414,-.342,.261)]
            for i,(a,b) in enumerate(zip(ends,ends[1:])):
                wedge(arm,a,b,'234479' if i%2 else '426A95',.014)
                spike(arm,a,.043,'1C2C3E',.009)
                spike(a,b,.029,'86C9D3',.011)
            for width,s,tint in [(.359,.29,'1F243F'),(.266,.227,'8AE3D7'),(.144,.163,'30558B')]:
                ball(j*1.083,-.376,.163+width*.137,width,s,.072,tint,n=14)
            limb(0)
            for q in range(3):
                tube([(j*.163,.237,-.18),(j*(.31+.077*q),.46,-.253),
                      (j*(.61+.119*q),1.166-.124*q,.11)],[.093,.069,.005],
                     '658CC0' if q!=1 else 'B8E3E9')
        elif k==3:
            # Count Pulp's older tusks sweep outside the younger pair.
            limb(7)
            path=[(.278,-.261,-.743),(.563,-.33,-.824),(.836,-.192,-.875),
                  (.945,.097,-.872),(.904,.379,-.926),(.791,.548,-1.004)]
            tube([(j*x,y,z) for x,y,z in path],[.155,.133,.123,.085,.052,.002],'E4BA8B',16,5)
            for q in range(3):
                t=q*.063
                tube([(j*(.482+t),-.32,-.811),(j*(.524+t),-.312,-.821)],
                     [.148-q*.006,.146-q*.006],'694549',14,1)
            limb(0)
            for q in range(5):
                z=q*.117-.366
                spear((j*.389,.173,z),(j*(.829+.033*q),.779+.052*q,z+.471),
                      .163,'6D3057' if q%2 else '973E65','401F44')
                spike((j*.62,.432,z+.14),(j*(.822+.032*q),.781+.052*q,z+.468),.041,'CE768B')
            tube([(j*.237,.217,-.789),(j*.146,.448,-.607),(j*.094,.831,-.481),
                  (j*.144,1.149,-.281)],[.058,.109,.075,.003],'965273')
        elif k==4:
            # Madame Thorn wears a starburst of ribbed petals and hanging stamens.
            for q in range(7):
                a=-.881+q*.366
                x=.293+cos(a)*(1.009+.127*(q%2))
                y=.435+sin(a)*.964
                base=(j*.146,.211,.17)
                tip=(j*x,y,.389)
                spear(base,tip,.213,'AC2637' if q%2 else 'ED7059','832643',.034)
                spike(base,(j*x*.943,y*.969,.318),.047,'F29566')
                spike((j*x*.916,y*.922,.371),(j*x*1.061,y*1.058,.409),.058,'EDBB5A')
            for q in range(3):
                x=.177+q*.097
                tube([(j*x,.102,-.257),(j*x*1.236,-.218,-.424),
                      (j*x*1.174,-.445+.059*q,-.531)],[.029,.017,.011],'B74258')
                ball(j*x*1.174,-.445+.059*q,-.531,.086,.113,.082,'FFCF68',n=11)
        else:
            # King Bristle's shoulder armour fans out like a stack of gilded scales.
            limb(4+(j==1))
            for q in range(4):
                x=.691+.094*q;y=.837-.166*q
                base=(j*.477,.213,-.043)
                end=(j*(x+.423),y+.148,-.076)
                tip=(j*x,y,-.376)
                for dx in (-1,1):
                    edge=(j*(x+.072*dx),y-.213*dx,-.132)
                    wedge(base,edge,tip,'B2752B',.024)
                    wedge(tip,edge,end,'E3AC4F' if dx>0 else '956122',.022)
                spike(tip,end,.061,'FFE593',.009)
                spike(end,(j*(x+.473),y+.329,-.055),.061,'F2CB74')
                ball(*tip,.099,.111,.098,'4B6141',n=10)
            limb(0)
            for q in range(3):
                a=(j*(.022+.113*q),.473,-.587+.079*q)
                b=(j*(.125+.217*q),.942-.077*q,-.396)
                spear(a,b,.141,'D79C31','614222')
                spike(a,b,.044,'F2D880')
            for q in range(3):
                x=.041+.09*q
                spear((j*x,.039,-.541),(j*(x+.058),-.513+.048*q,-.647),.077,'B06D26','EFC25B')
    limb(0)
