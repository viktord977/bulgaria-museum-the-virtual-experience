import json, copy, sys
sys.stdout.reconfigure(encoding='utf8')
T=json.load(open('C:/Users/vikto/.claude/skills/brand-identity/templates/sets.example.json',encoding='utf8'))
base_sym=T['sets'][0]
def arch(cx,r,bot,cy): return f"M{cx-r} {bot}V{cy}A{r} {r} 0 0 1 {cx+r} {cy}V{bot}Z"
SVG='<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 100 100">%s</svg>\n'

# A: three nested arches (the hub and its halls)
A_sym=SVG%(
 f'<g id="outer-hall" data-color="primary"><path fill-rule="evenodd" d="{arch(50,44,94,50)}{arch(50,36,94,50)}"/></g>'
 f'<g id="middle-hall" data-color="primary"><path fill-rule="evenodd" d="{arch(50,28,94,50)}{arch(50,20,94,50)}"/></g>'
 f'<g id="inner-hall" data-color="accent"><path d="{arch(50,12,94,50)}"/></g>')
A_small=SVG%(
 f'<g id="outer-hall" data-color="primary"><path fill-rule="evenodd" d="{arch(50,46,96,50)}{arch(50,32,96,50)}"/></g>'
 f'<g id="inner-hall" data-color="accent"><path d="{arch(50,18,96,50)}"/></g>')

# B: amphora (Panagyurishte vessel family) with two loop handles and a gold band
def ring(cx,cy,ro,ri,sy=1.0):
    return (f"M{cx-ro} {cy}a{ro} {ro*sy} 0 1 0 {2*ro} 0a{ro} {ro*sy} 0 1 0 {-2*ro} 0Z"
            f"M{cx-ri} {cy}a{ri} {ri*sy} 0 1 0 {2*ri} 0a{ri} {ri*sy} 0 1 0 {-2*ri} 0Z")
VES="M34 6H66L61 13C57 18 56 27 62 36C78 44 80 66 70 80C66 86 63 88 61 90L65 95H35L39 90C37 88 34 86 30 80C20 66 22 44 38 36C44 27 43 18 39 13Z"
def hnd(x0,a,b,c,d,e,f,g,h): pass
HR="M55 14C82 5 92 31 72 47L64 40C75 30 71 21 54 23Z"
HL="M45 14C18 5 8 31 28 47L36 40C25 30 29 21 46 23Z"
HRS="M55 13C86 3 96 33 73 50L63 41C75 31 72 22 54 24Z"
HLS="M45 13C14 3 4 33 27 50L37 41C25 31 28 22 46 24Z"
B_sym=SVG%(
 f'<g id="vessel" data-color="primary"><path id="body" d="{VES}"/><path id="handle-right" d="{HR}"/><path id="handle-left" d="{HL}"/></g>'
 f'<g id="gold-band" data-color="accent"><path d="{VES}"/><rect data-op="intersect" x="18" y="56" width="64" height="9"/></g>')
B_small=SVG%(
 f'<g id="vessel" data-color="primary"><path d="{VES}"/><path d="{HRS}"/><path d="{HLS}"/></g>'
 f'<g data-color="accent"><path d="{VES}"/><rect data-op="intersect" x="18" y="55" width="64" height="11"/></g>')

# C: accession tag with a lit eyelet and three bars (hall list)
C_sym=SVG%(
 '<g id="tag" data-color="primary">'
 '<path d="M36 5H64L82 23V88A6 6 0 0 1 76 94H24A6 6 0 0 1 18 88V23Z"/>'
 '<circle data-op="subtract" cx="50" cy="28" r="10"/>'
 '<rect data-op="subtract" x="30" y="50" width="40" height="8"/>'
 '<rect data-op="subtract" x="30" y="64" width="40" height="8"/>'
 '<rect data-op="subtract" x="30" y="78" width="26" height="8"/>'
 '</g>'
 '<g id="eyelet" data-color="accent"><circle cx="50" cy="28" r="5"/></g>')
C_small=SVG%(
 '<g data-color="primary"><path d="M34 4H66L86 24V88A8 8 0 0 1 78 96H22A8 8 0 0 1 14 88V24Z"/>'
 '<circle data-op="subtract" cx="50" cy="28" r="13"/><rect data-op="subtract" x="28" y="56" width="44" height="12"/>'
 '<rect data-op="subtract" x="28" y="76" width="30" height="12"/></g>'
 '<g data-color="accent"><circle cx="50" cy="28" r="6"/></g>')

def font(fam,w,loc,case,track,feat=None):
    return {"family":fam,"source":"google","license":"OFL-1.1","weights":w,"location":loc,"features":feat or [],"case":case,"tracking":track,"fallback":"serif","file":None}
def pal(name,direction,cols,feels):
    return {"schema":"brand-identity/palette@1","name":name,"direction":direction,
      "brand":[{"id":f"brand-{i+1}","name":n,"hex":h,"source":"chosen","locked":True,"usage":u,
                "print":{"lab_d50":None,"cmyk":None,"pantone_ref":None}} for i,(n,h,u) in enumerate(cols)],"feels":feels}

DEF={'B':[{'id':'gold-brass-accent','why':'The Panagyurishte treasure the hall is about is made of gold; the gold is the subject matter, not decoration, and is darkened to #a77a14 to reach 3:1 on light grounds.'}]}
MIS={'misuse-1':SVG%('<g data-color="primary"><path d="%s"/><path d="%s"/><path d="%s"/></g><g data-color="accent"><path d="M43.6 14.5H56.4L55.4 21.5H44.6Z"/></g>'%(VES,HR,HL)),'misuse-2':SVG%('<g data-color="primary"><path d="%s"/></g><g data-color="accent"><path d="M20 56H80V65H20Z"/></g>'%VES)}
def mk(id,name,rec,mech,move,diff,axes,disp,text,logo,pb,sym,small,palette,rationale,detail=None):
    s=copy.deepcopy(base_sym)
    s['identity']['set']={"id":id,"name":name,"recommended":rec,"mechanism":mech,"expression_move":move,"differs_by":diff}
    s['identity']['axes']=axes
    s['identity']['type']={"pairing_mode":disp[0],"display":disp[1],"text":text,"mono":None}
    s['identity']['logo']=logo
    s['identity']['palette_build']=pb
    s['identity']['defaults_used']=DEF.get(id,[])
    s['identity']['rationale']=rationale
    if id=='B': s['misuse_svgs']=MIS; s['identity']['logo']['misuse']=[{'do':'stretch'},{'do':'rotate'},{'do':'recolour'},{'do':'effects'},{'svg':'logo/misuse-1.svg','label':'Do not move the gold band'},{'svg':'logo/misuse-2.svg','label':'Do not drop the handles'}]
    s['palette']=palette; s['symbol_svg']=sym; s['symbol_small_svg']=small; s['wordmark_detail_svg']=detail
    return s
def logo(concept,text,case,track,colors,tags):
    return {"type":"symbol+wordmark","concept":concept,"symbol":"logo/symbol.svg",
      "wordmark":{"text":text,"role":"display","location":None,"tracking":track,"case":case},
      "monogram":None,"lockups":["horizontal","stacked"],"colors":colors,"tags":tags,
      "clear_space":{"unit":"cap-height","multiple":1,"inferred":True},"min_size":{"px":24,"mm":8}}
def pbd(light=None,dark=None): return {"strategy":None,"accent":None,"light_bg":light,"dark_bg":dark,"neutral_tint":None,"neutral_chroma":None,"extra":[]}
def rat(*items): return [{"claim":c,"evidence":e,"source":s} for c,e,s in items]

A=mk("A","Threshold",True,
 "A museum is a sequence of doorways: three nested arches stand for the hub and its halls, and the innermost opening is the only red, the place you step into.",
 "One vermilion opening is the only saturated colour anywhere.",
 "Other Bulgarian-history and heritage brands lean on flags, lions and folk ornament; this uses architecture and a condensed civic grotesk, so it reads as an institution that is also digital.",
 {"warm_cool":2,"friend_authority":2,"quiet_loud":-1},
 ("contrast",font("Sofia Sans Condensed",[600,800],{"wght":700},"upper",60)),
 font("Source Serif 4",[400,600],{"wght":400,"opsz":16},"as-is",0),
 logo("Three concentric arches: hub, hall, artefact. A doorway you walk through.","Виртуален музей България","upper",60,{"outer-hall":"primary","middle-hall":"primary","inner-hall":"accent","wordmark":"text"},["abstract-geometric"]),
 pbd("#eef0f1"),A_sym,A_small,
 pal("Threshold","Cool slate stone with one vermilion opening.",[("Hall Slate","#25323b","logo, wordmark, headings"),("Doorway Vermilion","#d4452a","the innermost arch; calls to action")],["civic","architectural","clear"]),
 rat(("Concept built from the project's own structure: Main Hub with three hall doorways, README + project document.","judgement","marketing/research/product-understanding.md"),
     ("Sofia Sans Condensed and Source Serif 4 both pass 100% Bulgarian (bg_Cyrl) and English coverage; OFL-1.1.","measured","brand.py fonts audit")))

B=mk("B","Vessel",False,
 "The Panagyurishte golden vessel is the museum's one object everyone can hold: its silhouette is the mark, its gold is the only warm colour, and the type is calligraphic like an inscription.",
 "A single gold band round the vessel's belly.",
 "Most museum and digital-heritage marks are generic columns or buildings; an object silhouette from the actual collection is specific to this museum.",
 {"warm_cool":-2,"friend_authority":-1,"quiet_loud":0},
 ("superfamily",font("Alegreya SC",[700],{},"as-is",20)),
 font("Alegreya",[400,700],{"wght":400},"as-is",0),
 logo("A two-handled vessel with one gold band: the golden vessel visitors can pick up in the Panagyurishte hall.","Виртуален музей България","as-is",20,{"vessel":"primary","gold-band":"accent","wordmark":"text"},["pictorial"]),
 pbd("#eef2ef","#0d221d"),B_sym,B_small,
 pal("Treasure","Deep green-black with Thracian gold.",[("Vault Green","#12302a","logo, wordmark, grounds"),("Thracian Gold","#a77a14","the band; accents")],["precious","warm","crafted"]),
 rat(("The interactive vessel is the project's signature object (doc + README). Exact archaeological form of the in-game vessel is NOT confirmed, so the mark is an abstracted amphora, not a copy of the treasure.","limited","product-understanding.md"),
     ("Alegreya SC covers bg_Cyrl and en_Latn; OFL-1.1.","measured","brand.py fonts audit")))

C=mk("C","Accession",False,
 "Every museum object gets a number and a tag: the mark is that tag, the type is a catalogue, and the identity is bright and digital like a screen label.",
 "Electric ultramarine as the dominant surface, with a magenta eyelet.",
 "Heritage brands are muted and ornamental; this is deliberately loud and contemporary to speak to students and headset users.",
 {"warm_cool":1,"friend_authority":-2,"quiet_loud":2},
 ("data-face",font("Unbounded",[700],{"wght":700},"upper",0)),
 font("IBM Plex Mono",[400,600],{},"as-is",0),
 logo("A catalogue tag with a lit eyelet and three bars for the three halls.","ВМБ","upper",0,{"tag":"primary","eyelet":"accent","wordmark":"text"},["abstract-geometric"]),
 pbd("#f3f4f6","#080a14"),C_sym,C_small,
 pal("Accession","Ultramarine ink on cool white with a magenta signal.",[("Accession Blue","#1b27c9","logo, surfaces"),("Signal Magenta","#d6177f","eyelet; highlights")],["bold","digital","youthful"]),
 rat(("Short monogram wordmark VMB / ВМБ chosen because the full name is too long for a wide display face at small sizes; full name set as descriptor.","judgement","this file"),
     ("Unbounded and IBM Plex Mono cover bg_Cyrl and en_Latn; OFL-1.1.","measured","brand.py fonts audit")))
json.dump({"schema":"brand-identity/sets@1","sets":[A,B,C]},open('C:/Sticker/marketing/brand/src/bgw/sets.json','w',encoding='utf8'),ensure_ascii=False,indent=1)
print("ok")
