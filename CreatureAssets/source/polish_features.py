from pathlib import Path
p=Path(r'G:\Desktop\桌宠 鱼缸\CreatureAssets\source\creatures.py');s=p.read_text(encoding='utf-8-sig')
def rep(a,b):
 global s
 assert a in s,a[:70];s=s.replace(a,b)
# More substantial fantasy and distinctive silhouettes.
rep("if shape=='rock':","if shape=='rock':") if "if shape=='rock':" in s else None
rep("if shape=='rabbit':\n",'''if shape=='rock':
  for j in range(16):
   q=j*2.39996;xx=.46*L*cos(q);yy=W*.73*sin(q);zz=H*.60*cos(q+1.1)+.18
   if xx>.55*L:continue
   a=.16+.08*(.5+.5*sin(j*4.7));c=['AE9170','D6B38B','8D775E','C3A382'][j%4]
   sphere('RockChunk',(xx,yy,zz),(a*1.2,a*.88,a*.80),colpaint(c,'796352'),'Body',nu=12,nv=9)
 if shape=='disk':
  # Distinct flattened pancake edges rather than a vertical round fish.
  sphere('PancakeRim',(-.02,0,-.09),(L*.79,W*.92,H*.29),colpaint('D8AD78','B28B64'),'Body',nu=26,nv=12)
 if shape=='rabbit':
''')
rep("if shape in ('dragon','leafdragon'):\n  for sg",'''if shape in ('dragon','leafdragon'):
  if shape=='leafdragon':
   for a in range(5):
    x=.44*L-a*.28*L; z=H*(.91-a*.095)
    fan2('LeafSail'+str(a),[(x+.10,0,z),(x-.10,0,z-.03)],[(x-.08,0,z+.22),(x-.34,0,z+.33),(x-.39,0,z+.13)],(0,1,0),'Body',.035,6)
  else:
   for sg in (-1,1):
    c=V((.53*L,sg*W*.82,H*.20))
    for j in range(6):
     a=2*pi*j/6;p=c+V((.115*cos(a),sg*.035,.115*sin(a)))
     sphere('Blossom',p,(.10,.047,.10),colpaint('FFD9E0','EC889E'),'Head',nu=12,nv=8)
    sphere('BlossomCore',c+V((0,sg*.068,0)),(.065,.042,.065),colpaint('FFE4AB','DA8C8D'),'Head',nu=10,nv=8)
  for sg''')
rep("if shape=='twins':",'''if shape=='twins':
  # The two fish occupy separate spaces and can move relative to each other.
''')
rep("p=(.10,.79,0);sphere('TwinBody',p,(.75,.36,.44)","p=(.10,1.12,0);sphere('TwinBody',p,(.75,.36,.44)")
rep("(.53,.79+side*.31,.15)","(.53,1.12+side*.31,.15)")
rep("[(-.53,.79,.12),(-.53,.79,-.12)],[(-.85,.79,.38),(-1.11,.79,.24),(-.97,.79,0),(-1.11,.79,-.24),(-.85,.79,-.38)]","[(-.53,1.12,.12),(-.53,1.12,-.12)],[(-.85,1.12,.38),(-1.11,1.12,.24),(-.97,1.12,0),(-1.11,1.12,-.24),(-.85,1.12,-.38)]")
# The fairy-mermaid and long-neck dinosaur need their own anatomy, not decorations on an ordinary fish.
special='''def fantasy_creature(kind):
 def cp(a,b=None):return smoothpaint(a,b if b is not None else a)
 if kind=='mermaid':
  # Chibi mermaid: head, matched arms, pink hair and a curled green tail.
  bones['Head']=(V((.25,0,.66)),V((.55,0,.82)),'Body')
  sphere('MermaidTorso',(.14,0,.19),(.31,.30,.41),cp('F9C7B0','D98F89'),'Body',nu=22,nv=16)
  sphere('MermaidHead',(.38,0,.79),(.48,.42,.46),cp('F9D0BB','E6A3A7'),'Head',nu=24,nv=18)
  sphere('HairCrown',(.13,0,.91),(.47,.45,.44),cp('E68DCB','9F5098'),'Head',nu=26,nv=18)
  for sg in (-1,1):
   path=[(.14,sg*.33,1.12),(-.13,sg*.40,.91),(-.33,sg*.44,.45),(-.42,sg*.48,.08),(-.64,sg*.43,-.12)]
   tube2('Hair'+str(sg),path,[.16,.20,.18,.14,0],cp('DE82C3','A94B97'),'Head',3,12)
   a=[(.27,sg*.25,.35),(.47,sg*.38,.22),(.62,sg*.16,.32)]
   tube2('Arm'+str(sg),a,[.12,.10,.03],cp('F9C7B0','E0A18C'),'Body',2,12)
  add_eyes(.71,.23,.86,.125);add_mouth((.82,0,.65),.075)
  p=[(.05,0,-.10),(-.12,0,-.40),(-.47,0,-.69),(-.84,0,-.68),(-1.12,0,-.43)]
  tube2('MerTail',p,[.32,.28,.23,.16,.09],cp('8CCFC1','4C9D99'),'Body',3,16)
  for sg in (-1,1):
   fan2('MerFin'+str(sg),[(-1.10,0,-.43),(-1.12,0,-.55)],[(-1.36,sg*.19,-.39),(-1.53,sg*.48,-.18),(-1.39,sg*.47,-.49),(-1.23,sg*.22,-.65)],(0,0,1),'MerTail.2',.065,8)
  sphere('Tear',(.78,.23,.64),(.055,.045,.10),cp('C9F5F7','77BBDB'),'Head',True,14,10)
 else:
  # Cuddly long-neck aquatic reptile with a single face, four flippers and tapered tail.
  sphere('NessieBody',(-.10,0,-.23),(.91,.48,.46),cp('87C583','4F9961'),'Body',nu=26,nv=18)
  neck=[(.31,0,-.05),(.55,0,.22),(.60,0,.63),(.71,0,.94),(.91,0,1.04)]
  tube2('Neck',neck,[.26,.25,.21,.19,.12],cp('9DD39A','4E9B67'),'Body',3,14)
  bones['Head']=(V((.82,0,1.01)),V((1.13,0,1.04)),'Neck.2')
  sphere('NessieHead',(1.05,0,1.06),(.37,.29,.27),cp('9FD39A','62AC70'),'Head',nu=24,nv=16)
  sphere('CreamChin',(1.20,0,.94),(.24,.21,.13),cp('E5EFBB','B6D69C'),'Head',nu=20,nv=12)
  add_eyes(1.19,.23,1.16,.12);add_mouth((1.39,0,1.01),.08)
  tail=[(-.78,0,-.20),(-1.14,0,-.25),(-1.48,.05,-.08),(-1.60,.08,.22)]
  tube2('Caudal',tail,[.24,.18,.10,0],cp('7BBF77','4E9560'),'Body',3,14)
  for sg in (-1,1):
   for j in range(2):
    x=.25-j*.69;y=sg*.32;z=-.35
    fan2('Wing'+str(sg)+'_'+str(j),[(x+.13,y,z),(x-.15,y,z)],[ (x+.03,sg*.81,z-.13),(x-.24,sg*.90,z-.24),(x-.42,sg*.57,z-.12)],(0,0,1),'Body',.11,8)
  for j in range(3):
   x=-.55+j*.25;sphere('BackSpot',(x,0,.11),(.11,.16,.055),cp('5EAD70','78B77B'),'Body',nu=12,nv=8)
'''
rep("def finish():",special+"\ndef finish():")
rep("else:factory_fish(kind,L,W,H)","elif kind in ('mermaid','nessie'):fantasy_creature(kind)\n else:factory_fish(kind,L,W,H)")
# Correct the companion details, while keeping the same unit scale and animation contract.
rep("sphere('LowerShell',(0,0,-.20),(.90,.70,.20),smoothpaint(pal[0],pal[1]),'Root',False,28,14)","sphere('LowerShell',(0,0,-.20),(.90,.70,.20),lambda u,v:mix(pal[0],pal[1],.26+.32*S(u*16*pi)**2),'Root',False,32,16)")
rep("sphere('UpperShell',(0,0,.10),(.88,.68,.25),smoothpaint(pal[2],pal[1]),'ShellTop',False,28,14)","sphere('UpperShell',(0,0,.10),(.88,.68,.25),lambda u,v:mix(pal[2],pal[1],.22+.42*S(u*16*pi)**2),'ShellTop',False,32,16)")
rep("sphere('Shell',(0,0,.13),(.83,.57,.38),lambda u,v:mix(pal[1],pal[0],.65+.25*S(u*7*pi)*S(v*5*pi))","sphere('Shell',(0,0,.13),(.83,.57,.38),lambda u,v:mix(pal[1],pal[0],.80-.55*np.exp(-((S(u*6*pi+S(v*6*pi)*.5))/.22)**2))")
rep("sphere('Bell',(0,0,.22),(.79,.79,.56),smoothpaint(pal[2],pal[1]),'Body',True,28,18)","sphere('Bell',(0,0,.22),(.79,.79,.56),lambda u,v:mix(pal[2],pal[1],.4+.2*S(u*8*pi)**2+.25*sm(.65,.92,v)),'Body',True,28,18)")
# allow selecting a single set of models when doing iterative reviews
rep("if 'test' in args and j!=0:continue","if 'test' in args and j!=0:continue\n if any(a.startswith('only=') for a in args) and row[0] not in next(a[5:] for a in args if a.startswith('only=')).split(','):continue")
rep("if 'test' in args:break\n k=f'P","if 'test' in args or any(a.startswith('only=') for a in args):break\n k=f'P")
p.write_text(s,encoding='utf8')
print('Feature-led polish pass ready')

