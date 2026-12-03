#!/usr/bin/env python3
# SPDX-License-Identifier: GPL-3.0-or-later
"""Generates the original media of the museum: the two background music loops,
three Bulgarian narrations and the dark wood texture.

Needs macOS (voice "Daria"), numpy, Pillow, lame and ffmpeg.
Running it overwrites those files in Assets/.
"""
import numpy as np, subprocess, wave, os, tempfile
from PIL import Image
ROOT=os.path.dirname(os.path.dirname(os.path.abspath(__file__))); O=ROOT; SR=44100
TMP=tempfile.mkdtemp()
def note(m): return 440*2**((m-69)/12)
def tone(f,d,a,r,harm):
    t=np.arange(int(d*SR))/SR
    y=sum(h*np.sin(2*np.pi*f*k*t) for k,h in harm)
    e=np.minimum(1,t/a)*np.minimum(1,np.maximum(0,(d-t)/r))
    return y*e
def track(path,chords,bar,seed,loops):
    rng=np.random.default_rng(seed); n=int(len(chords)*loops*bar*SR); L=np.zeros(n); R=np.zeros(n)
    def add(y,at,gl,gr):
        i=int(at*SR); idx=(np.arange(len(y))+i)%n   # wraps, so the loop is seamless
        np.add.at(L,idx,y*gl); np.add.at(R,idx,y*gr)
    for j in range(len(chords)*loops):
        c=chords[j%len(chords)]; t0=j*bar
        for k,m in enumerate(c):
            for det,pan in ((-0.0017,0.3),(0.0017,0.7)):
                add(tone(note(m)*(1+det),bar+2.0,1.8,2.2,[(1,1),(2,.18),(3,.06)])*0.05,t0,1-pan,pan)
        add(tone(note(c[0]-12),bar+1,0.8,1.2,[(1,1),(2,.1)])*0.07,t0,.5,.5)
        steps=8
        for s in range(steps):
            if rng.random()<0.45: continue
            m=int(rng.choice(c))+12
            d=2.2; t=np.arange(int(d*SR))/SR
            y=np.sin(2*np.pi*note(m)*t+0.6*np.exp(-t*6)*np.sin(2*np.pi*note(m)*2*t))*np.exp(-t*2.4)*np.minimum(1,t/0.008)*np.minimum(1,(d-t)/0.2)
            p=rng.uniform(.2,.8); at=t0+s*bar/steps
            for rep,g in ((0,1),(0.375,.4),(0.75,.18)): add(y*0.06*g,at+rep,1-p,p)
    x=np.stack([L,R],1); x*=0.5/np.abs(x).max()
    os.makedirs(os.path.dirname(path),exist_ok=True); w=os.path.join(TMP,'tmp.wav')
    with wave.open(w,'wb') as f:
        f.setnchannels(2);f.setsampwidth(2);f.setframerate(SR);f.writeframes((x*32767).astype('<i2').tobytes())
    subprocess.run(['lame','--silent','-b','160',w,path],check=True)
D,Am,Bb,F,Gm,C,Dm,A=[50,57,62,66],[45,52,57,60],[46,53,58,62],[41,48,53,57],[43,50,55,58],[48,55,60,64],[50,57,62,65],[45,52,57,61]
track(O+'/Assets/Music/museum_theme_menu.mp3',[Dm,Bb,F,C,Dm,Gm,A,Dm],6.0,7,2)
track(O+'/Assets/Music/museum_theme_hub.mp3',[F,C,Dm,Bb,F,Gm,C,F],6.5,21,3)
# narration (macOS Bulgarian system voice)
T={'shipk Exno3.mp3':"Тази въздушна фотография показва пейзажа на Шипченския проход отгоре. Паметникът на свободата се издига гордо на върха и гледа към долините под него. Построен в чест на защитниците от хиляда осемстотин седемдесет и седма година, паметникът напомня за жертвите, дадени за независимостта на България. От тази височина може наистина да се разбере защо този планински проход е имал такова стратегическо и символично значение.",
'shipka exno4.mp3':"Паметникът на свободата на Шипка се издига като силен национален символ. Завършен през хиляда деветстотин тридесет и четвърта година, той увековечава паметта на българските опълченци и руските войници, защитили прохода. Днес посетителите изкачват същите планински пътеки, някога изпълнени с битки. Паметникът свързва миналото с настоящето и напомня на всяко поколение за проявената тук смелост и за цената на свободата.",
'hub_welcome_bg.mp3':"Добре дошли! Мястото, на което се намирате, се нарича централна зала. Тук можете да изберете кое ниво да разгледате."}
for name,text in T.items():
    sub='' if name.startswith('hub') else 'bulgarian/'
    p=O+'/Assets/Ai sounds/'+(sub or 'bulgarian/')+name; os.makedirs(os.path.dirname(p),exist_ok=True)
    subprocess.run(['say','-v','Daria','-r','165','-o',os.path.join(TMP,'tmp.aiff'),text],check=True)
    subprocess.run(['ffmpeg','-v','error','-y','-i',os.path.join(TMP,'tmp.aiff'),'-af','loudnorm=I=-18:TP=-1.5','-ar','44100','-ac','1','-b:a','128k',p],check=True)
# tileable dark wood, generated from noise
rng=np.random.default_rng(3); W,H=1024,576
def noise(sx,sy):
    g=rng.random((sy,sx)); y=np.linspace(0,sy,H,endpoint=False); x=np.linspace(0,sx,W,endpoint=False)
    yi=y.astype(int); xi=x.astype(int); fy=(y-yi)[:,None]; fx=(x-xi)[None,:]; fy=fy*fy*(3-2*fy); fx=fx*fx*(3-2*fx)
    a=g[np.ix_(yi%sy,xi%sx)]; b=g[np.ix_(yi%sy,(xi+1)%sx)]; c=g[np.ix_((yi+1)%sy,xi%sx)]; d=g[np.ix_((yi+1)%sy,(xi+1)%sx)]
    return (a*(1-fx)+b*fx)*(1-fy)+(c*(1-fx)+d*fx)*fy
yy=np.linspace(0,1,H,endpoint=False)[:,None]
warp=noise(4,6)*2.2+noise(9,14)*0.5
rings=0.5+0.5*np.sin(2*np.pi*(yy*17+warp))
v=0.45*rings**2+0.3*noise(6,90)+0.25*noise(40,288)
v=(v-v.min())/(v.max()-v.min())
lo=np.array([62,24,12.]); hi=np.array([138,66,30.])
os.makedirs(O+'/Assets/Materials',exist_ok=True)
Image.fromarray((lo+(hi-lo)*v[...,None]+(noise(512,576)[...,None]-.5)*14).clip(0,255).astype('uint8')).save(O+'/Assets/Materials/wood_dark.jpg',quality=92)
