"""Close-range anatomy. Coordinates match orchard.py. Share each host's motion groups."""
def relief(k):
    for side in [-1,1]:
        def sidepath(path,radii,col,sides=7):
            tube([(side*x,y,z) for x,y,z in path],radii,col,sides,3)
        j=side
        limb(0)
        if k==0:
            # Calcium-lined eye ridge and jointed feelers in front of the jaw.
            sidepath([(.023,.132,-.706),(.211,.196,-.711),(.38,.214,-.59),(.522,.394,-.352)],
                     [.006,.019,.029,.002],'FFAD51')
            for q in range(3):
                base=(j*(.345+.061*q),.182-.044*q,-.516+.056*q)
                tip=(j*(.581+.101*q),.293-.083*q,-.454+.038*q)
                spike(base,tip,.052,'DE6928')
                spike(tuple(t*.76+b*.24 for t,b in zip(tip,base)),tip,.018,'FFCB7B')
            limb(7)
            sidepath([(.208,-.31,-.713),(.201,-.35,-.782),(.092,-.406,-.857),(.048,-.358,-.894)],
                     [.031,.023,.015,.002],'E07533')
            # Bands along the outer claw and a serrated upper edge.
            limb(4+(j==1))
            for n in range(3):
                b=-.522-.107*n
                sidepath([(.741,-.065,b),(.925,-.039-.027*n,b-.039),(1.016,-.202,b-.065),
                          (.98,-.307,b-.076)],[.011,.029,.024,.004],['AF4422','EF9441','FFBD60'][n])
                spike((j*.919,-.063,b),(j*(1.008+.024*n),.102-.051*n,b-.05),.044,'B45629')
        elif k==1:
            # Flesh inside the lime is made of separate wedge-shaped vesicles.
            for q in range(4):
                a=(q+.5)*2*pi/9
                for t in (-.114,.105):
                    x=sin(a+t);y=cos(a+t)
                    sidepath([(.116*x,-.103+.116*y,-.75),(.195*x,-.103+.195*y,-.764),
                              (.281*x,-.103+.281*y,-.752)],[.005,.022,.005],
                              'E7EB84' if t<0 else 'C0D34A')
                if q<2:ball(.219*j*sin(a),-.103+.219*cos(a),-.781,.028,.057,.021,'FEF3BF',rz=j*a*57,n=9)
            # Recurved eyebrow horns and the small throat fans.
            sidepath([(.385,.312,-.483),(.453,.469,-.361),(.56,.562,-.187),(.584,.683,-.13)],
                     [.107,.074,.046,.004],'699235')
            for q in range(3):
                y=.084-.114*q
                wedge((j*.385,y,-.555),(j*(.707-.031*q),y+.131,-.291),
                      (j*.47,y-.159,-.496),'86BC55' if q%2==0 else '537A35')
                spike((j*.411,y,-.54),(j*(.707-.031*q),y+.135,-.297),.017,'D9E573')
            limb(1+(j==1))
            for q in [-1,1]:
                wedge((j*.531,-.583,-.524),(j*.582,-.647,-.719),
                      (j*.582+q*.116,-.647,-.66),'82AE46',.006)
        elif k==2:
            # Deep pinnae, a powdery bloom across the temples and lower incisors.
            wedge((j*.215,.16,-.276),(j*.51,.744,-.297),(j*.47,.292,-.118),'253055')
            wedge((j*.281,.223,-.304),(j*.483,.656,-.328),(j*.424,.303,-.236),'996A89')
            for q in range(3):
                sidepath([(.108,.17+.041*q,-.445+.04*q),(.293,.246+.056*q,-.338+.032*q),
                          (.461,.252+.081*q,-.175+.046*q)],[.005,.016,.002],'78A2C0')
                spike((j*(.021+.03*q),-.213,-.564),(j*(.018+.027*q),-.157,-.59),.014,'BDD7DF')
            limb(3)
            # Crossveins converge at the carpal joint and join the moving spars.
            for q in [0,1]:
                h=q*.059
                sidepath([(.469,.094+h,.011),(.691,.239+h,.017),(.889,.302+h,-.049),
                          (1.074,.409+h,-.103),(1.321,.324+h,-.046),(1.647,.176+h,.062)],
                         [.007,.021,.024,.022,.018,.002],'5193AE' if q==0 else '81C6CC')
            for q in range(4):
                ball(j*(.744+.19*q),.165+.077*cos(q*1.7),-.013,.044,.073,.043,'95C8CC',n=8)
        elif k==3:
            # Layered cheek ruff, split hoof faces and growth bands on the ivory.
            for q in range(4):
                a=.029+.068*q
                sidepath([(.281,a,-.768),(.429,a+.018,-.712),(.598,a+.051,-.602),
                          (.717,a+.174,-.446)],[.032,.062,.048,.002],['5B304D','874466','A96681','DA96A2'][q])
                sidepath([(.014,.251+a,-.847+a*.693),(.042,.391+a,-.596+a*.68),
                          (.097,.483+a,-.426+a*1.19)],[.012,.047,.004],'502B43')
            limb(7)
            sidepath([(.042,-.055,-1.081),(.076,.004,-1.064),(.139,.006,-1.061),(.193,-.063,-1.033)],
                     [.009,.021,.017,.009],'AD6875')
            for i in range(3):
                sidepath([(.13+.032*i,-.249,-.938),(.173+.055*i,-.36,-.951),(.236+.074*i,-.525+.041*i,-.884)],
                        [.042,.041,.002],'593141' if i%2==0 else 'A16577')
            for q in range(3):
                x=.359+q*.038
                y=-.255+.012*q
                z=-.923-.046*q
                rod((j*x,y,z),(j*(x+.012),y+.002,z-.014),.11-q*.007,'9F795F',n=12)
            for i in range(2):
                limb(1+((j==1)+i)%2)
                for t in [-1,1]:box(j*.417+t*.064,-.604,i*.961-.594,.113,.106,.173,'483339',.021,ry=t*9)
        elif k==4:
            # Nectar antennae, pale cheek vanes and secondary folding hooks.
            limb(6)
            sidepath([(.084,.546,-.327),(.126,.802,-.35),(.257,.926,-.434),(.431,1.021,-.531)],
                     [.026,.018,.011,.006],'AF2F48')
            ball(j*.431,1.021,-.531,.054,.074,.056,'FFCD6D',n=10)
            limb(0)
            for q in range(4):
                y=-.124+.168*q
                sidepath([(.108,y,-.404),(.248,y+.074,-.419),(.331,y+.18,-.32),
                          (.459,y+.378,-.269)],[.009,.046,.031,.001],'FA988A' if q%2 else 'DB5363')
            limb(7)
            sidepath([(.097,.137,-.46),(.182,.062,-.535),(.126,-.062,-.627),(.012,-.101,-.592)],
                     [.043,.044,.019,.002],'E7BC8B')
            limb(4+(j==1))
            sidepath([(.783,.051,-.749),(.687,.034,-.835),(.589,.099,-.936),(.573,.205,-.961)],
                     [.048,.032,.018,.002],'B4C56B')
            for q in range(3):
                ball(j*(.933-.047*q),.39-.107*q,-.593-.075*q,.039,.047,.035,'B43442',n=8)
        elif k==5:
            # Split brow with ochre growth lines, broken scales and outer gauntlet.
            for q in range(3):
                sidepath([(.044,.356+.039*q,-.708),(.253,.393+.043*q,-.707),
                          (.444,.448+.06*q,-.561),(.655,.602+.083*q,-.25)],
                         [.009,.022,.042,.002],['C46C19','E4A638','FFE48A'][q])
            limb(4+(j==1))
            for q in range(4):
                y=-.424+.147*q
                wedge((j*.974,y-.074,-.481),(j*1.151,y+.04,-.344),(j*.898,y+.142,-.427),'C88223')
                wedge((j*1.151,y+.04,-.344),(j*1.201,y+.153,-.182),(j*.898,y+.142,-.427),'F5C14A')
            for q in range(3):
                x=j*(.67+.168*q)
                for h in [-.24,-.003]:
                    rod((x,h,-.544),(x,h,-.585),.097,'835325',n=8,t=.083)
            limb(6)
            for q in range(3):
                x=.13+.17*q
                sidepath([(.074,.476,-.125),(.66*x,.913,-.229),(x,1.225-.14*q,-.152),
                          (x*1.35,1.303-.117*q,.001)],[.054,.067,.032,.002],'88A246' if q%2 else '49683A')
        limb(0)

def maturity(k,j):
    # Secondary mature anatomy is visible head-on, even with the crest in silhouette.
    limb(0)
    if k==0:
        # Split naval rostrum and scallops along the mandarin's upper lip.
        for q in range(3):
            x=.034+.094*q
            tube([(j*x,.154,-.693),(j*(x+.037),.38,-.589),
                  (j*(x+.139),.714-q*.09,-.467),(j*(x+.29),.911-q*.091,-.406)],
                 [.036,.084,.054,.002],['B94B24','D77425','F39E3C'][q])
            spike((j*(x+.073),.461,-.666),(j*(x+.139),.74-q*.09,-.502),.026,'FFCE85')
        limb(7)
        for q in range(3):
            tube([(j*(.101+.031*q),-.304,-.667),(j*(.185+.078*q),-.411,-.808),
                  (j*(.19+.121*q),-.641+.039*q,-.934)],[.044,.028,.003],'E7B473',8)
    elif k==1:
        # Looping, luminous whiskers and an upright ridge of translucent fins.
        limb(7)
        for q in range(2):
            tube([(j*.321,-.209,-.556),(j*.496,-.307,-.741),(j*(.722+.13*q),-.213+.139*q,-.921),
                  (j*(.786+.156*q),.015+.14*q,-1.008)],[.036,.028,.016,.004],'6F9B43')
            ball(j*(.786+.156*q),.015+.14*q,-1.008,.061,.07,.054,'FFDA68',n=8)
        limb(6)
        for q in range(3):
            x=.036+.092*q
            spear((j*x,.347,-.283),(j*(x+.021),1.039-.082*q,.197),.119,'5A9846','BFD95F')
    elif k==2:
        # A turquoise keel and pairs of bioluminescent, trailing barbels.
        limb(7)
        for q in range(3):
            spear((j*(.077+.049*q),-.23,-.453),(j*(.071+.109*q),-.74+.072*q,-.266),
                  .113,'477699' if q%2 else '2F4486','64C6DC')
        limb(3)
        tube([(j*1.068,.426,-.108),(j*1.248,.547,-.136),(j*1.517,.641,-.274),
              (j*1.676,.917,-.146)],[.058,.071,.031,.003],'88D6DB')
        for q in range(3):
            x=j*(1.185+.125*q)
            spike((x,.376-.065*q,-.097),(x*1.082,.627-.141*q,-.163),.063,'C9EAED')
    elif k==3:
        # A corkscrew ridge on the larger tusk and the white split down the forehead.
        limb(7)
        # Follow the same spline and local radii as Count Pulp's swept ivory.
        a,b,c,d=[Vector((j*x,y,z)) for x,y,z in [(.563,-.33,-.824),(.836,-.192,-.875),
                                                (.945,.097,-.872),(.904,.379,-.926)]]
        def arc(t):
            return .5*((2*b)+(c-a)*t+(2*a-5*b+4*c-d)*t*t+(3*(b-c)+d-a)*t*t*t)
        for q in range(4):
            t=.097+.209*q
            r=.128-.039*t
            rod(arc(t),arc(t+.077),r,'945942' if q%2 else 'C39057',n=16,t=r-.003)
        limb(0)
        tube([(0,.251,-.956),(j*.062,.386,-.813),(j*.041,.561,-.681),
              (j*.078,.821,-.519),(j*.134,1.137,-.298)],[.021,.041,.031,.029,.002],'D78D88')
    elif k==4:
        # Two tiers of split, pale petals cupping the seed mask.
        limb(0)
        for q in range(3):
            x=.181+.071*q
            tube([(j*.116,.47,-.472),(j*x,.684,-.491),(j*(x+.228),.921-.132*q,-.585),
                  (j*(x+.421),1.151-.166*q,-.706)],[.032,.068,.049,.002],
                 ['F4DB9B','E59B65','EE6649'][q])
            for t in range(2):
                ball(j*(x+.061*t),.662+.079*t,-.549-.026*t,.036,.049,.022,'572434',n=8)
        limb(7)
        spike((j*.113,.049,-.498),(j*.172,-.318,-.637),.055,'F3D898')
    elif k==5:
        # Hardened green diadem with an amber inset and a flared lower jaw.
        for q in range(4):
            x=.036+.118*q
            tube([(j*x,.429,-.626+.062*q),(j*(x+.114),.617,-.671+.03*q),
                  (j*(x+.315),.833+.063*q,-.457)],[.061,.084,.002],'946024' if q%2 else '506440')
            ball(j*(x+.109),.614,-.728+.033*q,.062,.093,.031,'F7C055',n=8)
        limb(7)
        tube([(j*.176,-.013,-.63),(j*.427,-.168,-.745),(j*.493,.091,-.864)],
              [.095,.079,.003],'F7CE80')
    limb(0)
