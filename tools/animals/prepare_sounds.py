"""Cut approved, locally saved Sound effects, never their continuation files.
The private source manifest is not needed for normal builds or playback.
"""
import json
import sys
from pathlib import Path
from fractions import Fraction

import numpy as np
from scipy.io import wavfile
from scipy.signal import butter, sosfiltfilt, resample_poly

RATE = 24000
# input, in time, out time, playback ratio, high pass, relative loudness
CUTS = {
    'mouse':('mousecall',.774,1.43,.855,320,.81),
    'winter':('wintercall',.032,.394,1.02,370,.73),
    'campbell':('campbellcall',.119,.781,1.075,375,1.01),
    'robo':('robopeep',.265,.994,1.085,387,.78),
    'chinese':('chinesecall',.227,1.123,.93,490,.97),
    'dart':('darttrill',.218,.724,.87,378,.61),
    'pond':('pondcall',.165,.57,.783,99,.93),
    'wall':('wallcall',.058,1.079,1.04,454,.84),
    'corn':('cornhiss',.04,.812,.968,399,.85),
    'king':('kinghiss',.25,1.523,1.17,518,.83),
    'ferret':('ferret',.16,1.032,.965,252,1.03),
    'weasel':('weasel',.092,.783,.866,336,.74),
    'duck':('duck',.001,.479,1.046,218,.78),
    'parrot':('parrotcall',.1,.886,.972,585,.74),
    'sparrow':('sparrow',.049,.997,.944,840,.69),
    'crow':('crow',.025,1.01,.983,220,.84),
    'seed':('hamster',.389,1.086,1,148,.84),
    'dog':('dog',.071,.546,1.07,285,.90),
    'fox':('fox',.397,.799,.96,203,.96),
    'rabbit':('rabbit',.394,1.136,1.02,527,.97),
    'panda':('panda',.601,1.088,.802,288,.76),
    'raccoon':('raccoon',.083,.57,.955,280,.95),
    'chick':('chick',.59,1.644,.937,550,.68),
    'penguin':('penguin',.296,.575,.969,167,.87),
    'frog':('frog',.078,.58,.905,103,.98),
    'gecko':('gecko',.092,.64,.83,463,.76),
    'snake':('snake',.46,1.19,.88,309,.82),
    'bee':('bee',.41,1.61,1.12,119,.83),
    'butterfly':('wings',.083,1.18,1.13,201,.84),
    'ladybird':('ladybird',1.323,1.64,1.04,228,.81),
    'milk':('milk',.176,1.627,1.037,52,1.12),
    'hmm':('milk',.174,.727,1.013,47,1.12),
    'laugh':('milklaugh',.51,1.389,.923,67,.96),
}

def prepare(index,folder):
    raw=json.loads(index.read_text(encoding='utf-8-sig'))
    folder.mkdir(exist_ok=True)
    seconds = 0
    for key,(source,start,end,speed,hp,level) in CUTS.items():
        rate,wav=wavfile.read(raw[source])
        assert wav.dtype==np.int16
        x=wav[int(start*rate):int(end*rate)].astype(float)/32768
        if x.ndim==2: x=x.mean(axis=1)
        x=sosfiltfilt(butter(3,[hp,8800],btype='bandpass',fs=rate,output='sos'),x)
        ratio=Fraction(RATE/(rate*speed)).limit_denominator(240)
        x=resample_poly(x,ratio.numerator,ratio.denominator)
        # Compress only the peaks. Set the loudest short window to a
        # consistent conversational level without amplifying the silent tail.
        win=RATE//40
        chunks=x[:len(x)//win*win].reshape(-1,win)
        rms=np.sqrt(np.mean(chunks*chunks,axis=1)).max()
        assert rms>0
        x=.691*np.tanh(x*(.232*level/rms))
        atk=int(RATE*(.033 if key in ['snake','rabbit','bee','laugh','corn','king','dart'] else .008))
        rel=int(RATE*(.078 if key in ['snake','rabbit','bee','hmm','butterfly','corn','king','dart'] else .032))
        x[:atk]*=np.sin(np.linspace(0,np.pi/2,atk))**2
        x[-rel:]*=np.cos(np.linspace(0,np.pi/2,rel))**2
        wavfile.write(folder/f'pal-{key}.wav',RATE,np.rint(x*32767).astype('<i2'))
        seconds+=len(x)/RATE
    print(len(CUTS),'isolated effects,',round(seconds,2),'s')

if __name__=='__main__':
    prepare(Path(sys.argv[1]),Path(__file__).resolve().parent/'sounds')
