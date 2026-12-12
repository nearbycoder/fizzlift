"""Secondary shapes on the orchard rigs. Coordinates are x, height, depth."""
def vein(a,b,width,color,shade,bend=.053):
    frond(a,b,width,color,shade,bend)
    if lite:return
    mid=tuple((v+w)*.5 for v,w in zip(a,b))
    tube([a,(mid[0],mid[1]+bend+.031,mid[2]),b],[.017,.012,.002],'D0B363',6,2)

def orchard_anatomy():
    global prefab
    for k in range(6):
        for s in (-1,1):
            limb(0)
            prefab='mob'+str(k)
            if k==0:
                # Fine citrus ridges converge above the eyes.
                for q in range(3):
                    x=s*(.072+.11*q)
                    tube([(x,.137,-.611+q*.033),(x*1.32,.316,-.528+.052*q),(x*.806,.549,-.184+.035*q)],
                         [.013,.031,.002],'FCA83D',7)
                tube([(s*.276,-.138,-.631),(s*.342,-.253,-.715),(s*.22,-.377,-.802)],[.053,.037,.006],'D8B986')
            elif k==1:
                # Raised tympanum with a ring of golden warts behind each eye.
                ball(s*.518,.102,-.115,.141,.31,.347,'446B28',n=14)
                for q in range(8):
                    a=q*pi/4
                    ball(s*.571,.113+.129*cos(a),-.108+.139*sin(a),.047,.059,.061,'D0CA5B',n=8)
                limb(6)
                vein((s*.201,.328,.255),(s*.482,.648,.942),.116,'80A542','486027')
            elif k==2:
                limb(3)
                for q in range(4):
                    t=.542+.214*q
                    tube([(s*t,.214+.051*q,-.035),(s*(t+.084),.032,.077),(s*(t+.141),-.188+.049*q,.175)],
                         [.011,.014,.003],'759CAF',6,2)
                limb(0)
                tube([(s*.255,.082,-.472),(s*.391,.206,-.362),(s*.491,.47,-.25)],[.023,.044,.005],'587FBC')
            elif k==3:
                # Cheek bristle fans and a staggered ridge of dark plum mane.
                for q in range(6):
                    t=q*.047
                    tube([(s*(.341+t*.3),.02+t,-.535+t*.23),(s*(.526+t*.226),.031+t,-.356),
                          (s*(.774-.291*t),.121+t,-.067)],[.035,.061,.004],'4B2754' if q%2 else 'A75180',7)
                for q in range(5):
                    a=(s*.102,.461,.093*q)
                    spike(a,(s*.177,.839-.043*q,.336+.093*q),.113,'592C54')
            elif k==4:
                limb(9)
                for q in range(4):
                    a=(s*.244,.168+.123*q,-.229)
                    b=(s*(.539-.031*q),.346+.169*q,-.303+.057*q)
                    vein(a,b,.079,'E46975','A42252',-.041)
                    spike(b,(b[0]+s*.055,b[1]+.093,b[2]-.028),.032,'A7BB53')
            elif k==5:
                limb(6)
                for q in range(4):
                    vein((s*.08,.522,.013+.055*q),(s*(.317+.114*q),1.41-.175*q,-.266+.211*q),
                         .092,'80943C','354924',.113)
            # Both inherited strains carry an additional structure, anchored to the body.
            for v in (1,2):
                prefab='trait'+str(k)+str(v)
                limb(6)
                if k==0:
                    if v==1:
                        for q in range(3):
                            vein((s*.197,.272,.102),(s*(.431+.154*q),.964-.085*q,.753),.161,'EBAB4F','90472B')
                    else:
                        tube([(s*.241,.236,.128),(s*.418,.68,.045),(s*.369,1.056,-.18)],
                             [.127,.074,.003],'91432B')
                elif k==1:
                    for q in range(3):
                        x=s*(.506+.168*q)
                        vein((s*.228,.204,.162),(x,.875-.165*q,.471),.119,
                             'CFBD4C' if v==1 else '599354','396137',.1 if v==1 else -.13)
                elif k==2:
                    limb(3)
                    for q in range(3):
                        a=(s*(.795+q*.213),.342,-.021)
                        b=(s*(1.151+q*.172),.92-.141*q,.324)
                        if v==1:spike(a,b,.061,'B58F60')
                        else:vein(a,b,.107,'6097D4','285395')
                elif k==3:
                    for q in range(3):
                        a=(s*.216,.438,.027+q*.136)
                        b=(s*(.425+.121*q),.937-.086*q,.25+q*.183)
                        if v==1:vein(a,b,.128,'AF5A6D','602E47')
                        else:spike(a,b,.144,'914F98')
                elif k==4:
                    for q in range(3):
                        a=(s*.177,.124,-.143+.129*q)
                        b=(s*(.826+.13*q),.458-.212*q,.581+.117*q)
                        vein(a,b,.179 if v==2 else .117,'A13052' if v==1 else '79304F','F08873')
                elif k==5:
                    for q in range(2):
                        a=(s*.24,.415,.235+q*.168)
                        b=(s*(1.104-.163*q),1.117+q*.139,.702)
                        if v==1:spike(a,b,.167,'CF7928')
                        else:vein(a,b,.244,'9F9233','DFB548')
            prefab='boss'+str(k)
            limb(6)
            if k==0:
                tube([(s*.126,.478,.118),(s*.252,.872,.171),(s*.182,1.113,-.155)],[.14,.118,.009],'D98B36')
                for q in range(4):
                    a=(s*.41,.309,.031)
                    b=(s*(.471+.22*q),1.096-q*.096,.253+q*.101)
                    vein(a,b,.164,'CE5F24','9B321B',.19)
            elif k==1:
                for q in range(5):
                    a=(s*.339,.112,.151)
                    b=(s*(.898+.056*q),.258-.131*q,.277+.13*q)
                    vein(a,b,.123,'8CB447','5C812E',-.06)
                    ball(*b,.085,.086,.086,'FFE376',n=9)
            elif k==2:
                for q in range(3):
                    vein((s*.104,.371,0),(s*(.235+.102*q),.981-q*.107,.17),.101,'567AC3','202D67',.026)
            elif k==3:
                tube([(s*.279,.47,.016),(s*.457,.878,.196),(s*.829,.97,.35),(s*1.083,.786,.326)],
                     [.176,.16,.091,.004],'956149')
                for q in range(4):
                    vein((s*.176,.451,.181),(s*(.247+.098*q),1.18-.097*q,.43+.099*q),.113,'9A4772','522248')
            elif k==4:
                for q in range(4):
                    vein((s*.161,.357,.124),(s*(.432+.208*q),1.574-.201*q,.674+.12*q),
                         .159,'EC5772' if q%2==0 else '91304E','602544',.177)
            elif k==5:
                for q in range(3):
                    a=(s*.192,.507,.063+q*.113)
                    b=(s*(.541+.275*q),1.8-q*.202,.48+q*.235)
                    vein(a,b,.143,'CA9228','82952D',.081)
                    spike(b,(b[0]+s*.058,b[1]+.113,b[2]+.02),.063,'FFE095')
    limb(0)

def wild_anatomy(n):
    """Use the parent animal's motion channels for all moving attachments."""
    for s in (-1,1):
        limb(0)
        if n==1: # wing veins, hairy pollen ruffs
            limb(3)
            for j in range(3):
                tube([(s*.327,.232,.024),(s*.72,.505,.066+j*.035),(s*(1.15-j*.135),.74-j*.098,.136+j*.09)],
                     [.016,.012,.003],'B87733',6)
            limb(0)
            for q in range(7):
                t=q*.402
                spike((s*.315,.313*cos(t),-.117),(s*.541,.433*cos(t),.053),.073,'CD862C' if q%2 else 'EDAE39')
        elif n==2: # scalloped bands
            for i in range(5):
                z=(i-2)*.227
                w=1.34-.057*(i-2)**2
                tube([(s*.498*w,.032,z),(s*.46*w,.236*w,z),(s*.273*w,.421*w,z),(0,.066+.429*w,z)],
                     [.011,.027,.022,.006],'FFB244',7)
        elif n==3: # stripes on the nautilus, dripping sucker pads
            for i in range(9):
                t=.27*i+.36
                tube([(0,.244+.664*sin(t),.165+.687*cos(t)),(s*.273,.243+.614*sin(t),.165+.607*cos(t)),
                      (s*.411,.243+.491*sin(t),.165+.483*cos(t))],[.017,.032,.006],'EB9B43',7)
            limb(1+int(s==1))
            for i in range(4):ball(s*(.618+.087*i),-.502-.029*i,-.073,.092,.085,.065,'FBC18D',n=9)
        elif n==4: # swept plumage
            limb(4+(s==1))
            for j in range(4):
                vein((s*.294,.459,.002+j*.106),(s*(.712-.094*j),.178+.062*j,.85+j*.111),.108,'A28B44','65532C')
        elif n==5: # segmented serrated jaws
            limb(4+(s==1))
            for j in range(4):
                t=j*.081
                tube([(s*.386,-.123,-.666),(s*.597,.053,-.996),(s*(.633-t*.584),.21+t,-1.012)],
                     [.025,.016,.006],'B6843A',7)
            limb(0)
            for j in range(3):
                vein((s*.111,.544,.151),(s*(.556+j*.13),.761-.139*j,.547),.125,'A8BC4B','6E7935')
        elif n==6:
            for j in range(6):
                z=j*.191-.38
                tube([(s*.544,.122,z),(s*.394,.286,z+.038),(s*.147,.361,z+.054)],
                     [.018,.043,.006],'537E33',7)
                spike((s*.369,.156,-.229+j*.17),(s*.421,.471,-.09+j*.188),.091,'ADC34B')
        elif n==7: # coral barbs
            limb(3)
            for q in range(4):
                a=(s*(.578+.183*q),.205,-.146+.062*q)
                spike(a,(a[0]+s*.08,a[1]+.166,a[2]-.216),.065,'7FBAE7')
        elif n==8:
            for i in range(3):
                tube([(s*.096,.72,.031),(s*(.24+i*.113),.635,-.274),(s*(.391+i*.097),.396,-.48+.067*i)],
                     [.023,.034,.007],'889DE0',7)
            limb(10)
            for i in range(5):
                t=i*.101
                ball(s*(.431+.034*cos(i)),-.137-t,.01-s*t*.341,.096,.13,.093,'8ABBDD',n=9)
        elif n==9:
            limb(3)
            for j in range(2):
                for i in range(3):
                    a=(s*(.514+i*.218),.263+i*.041,.042+j*(.213+i*.17))
                    b=(s*(.74+i*.206),.335+i*.031,.164+j*(.339+i*.155))
                    spike(a,b,.017,'4A759F',.009)
            limb(0)
            for j in range(4):
                ball(.181*s,.209+.041*j,.321+.222*j,.159,.144,.158,'939AD4',n=11)
        elif n==10:
            for j in range(4):
                limb(1+(j+(s==1))%2)
                z=(-.42+j*.268)*1.69
                spike((s*.89,.213,z),(s*1.045,.38,z+.032),.074,'D16986')
                tube([(s*.946,.217,z),(s*.994,.018,z*1.097),(s*1.104,-.096,z*1.128)],[.054,.023,.006],'A76D99',7)
        elif n==11: # drooping damson beard
            for j in range(5):
                t=j*.038
                tube([(s*t,-.13,-.834),(s*(t+.068),-.361,-.803),(s*t,-.643+t,-.684)],
                     [.069,.075,.002],'56244A' if j%2 else '7B355C',7)
        elif n==12:
            for i in range(4):
                a=i*.53+.376
                x,z=sin(a)*s,cos(a)
                tube([(.811*x,.065,.117+.82*z),(.732*x,.343,.12+.72*z),(.239*x,.574,.129+.211*z)],
                     [.051,.059,.014],'9F608D',9)
        elif n==13:
            for i in range(5):
                t=i*.127
                spike((s*.098,.251,.002),(s*(.746-.068*i),.638-t,.028),.06,'F4AE62')
            limb(7)
            tube([(0,.18,-.825),(0,.044,-1.037),(s*.123,.137,-1.18)],[.03,.021,.005],'B52348',7)
        elif n==14:
            for q in (-1,1):
                x=.411*s+.181*q;y=.066+.106*s
                tube([(x-.097*q,y+.131,-.448),(x,y+.184,-.422),(x+.126*q,y+.161,-.33)],
                     [.019,.038,.005],'6D1834',7)
                tube([(x,y+.004,-.427),(x+.104*q,y-.018,-.366),(x+.177*q,y+.029,-.301)],
                     [.011,.025,.003],'F49578',7)
        elif n==15:
            for j in range(3):
                vein((s*.146,.461,.181),(s*(.74-.112*j),.71+.088*j,.503+j*.141),.155,'7D9833','477136',.066)
            for j in range(3):
                a=(s*.543,.066+j*.08,-.247)
                tube([a,(s*.648,.111+j*.065,-.06),(s*.677,.15+j*.084,.206)],[.039,.049,.007],'E47968',7)
        elif n==16:
            for q in range(6):
                x=s*(.274+.069*q)
                tube([(x*.7,.123,-.396),(x,.344,-.266),(x*1.229,.634-.036*q,-.046)],
                     [.047,.042,.003],'E07343' if q%2 else 'F6AD6C',7)
        elif n==17:
            for j in range(5):
                a=j*2*pi/5
                for i in range(4):
                    t=.38+i*.106
                    x=sin(a)*t+.063*s*cos(a)
                    y=.195+cos(a)*t-.063*s*sin(a)
                    ball(x,y,-.539+.482*t,.066,.08,.069,'FFE5AC' if i%2 else 'B47123',n=8)
        elif n==18:
            limb(4+(s==1))
            for j in range(4):
                spike((s*.763,-.097,-.655+j*.057),(s*1.114,.241,-.846+j*.105),.073,'EBAB43')
            limb(0)
            for i in range(5):
                t=i*.6
                tube([(s*.184,.41*sin(t),-.474),(s*.489,.317*sin(t),-.164),(s*.59,.21*sin(t),.272)],
                     [.015,.028,.005],'BE8D56',6,2)
        elif n==19:
            for j in range(4):
                vein((s*.11,-.042,.117),(s*(.382-.058*j),.071+j*.061,1.32+j*.188),.126,'E4A022','9D592D',-.247)
            vein((s*.121,.493,-.313),(s*.256,.884,.409),.093,'D7BC42','91812A')
        elif n==20:
            for j in range(4):
                t=.169*j
                spike((s*.411,.215,.122+t),(s*(.87-.077*j),.536,.228+t),.151,'DFB939')
                spike((s*.386,.017,.185+t),(s*(.723-.054*j),.217,.277+t),.116,'998328')
            tube([(s*.21,.387,-1.168),(s*.423,.384,-1.002),(s*.511,.251,-.78)],
                 [.011,.048,.009],'9E6325',9)
    limb(0)
