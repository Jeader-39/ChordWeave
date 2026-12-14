from smoke import call,cwd
from pathlib import Path
from shutil import copyfile
from pptx import Presentation
from PIL import Image
def shape(k,x,y,w,h,c):
 return dict(kind=k,x=x,y=y,width=w,height=h,color='#'+c)
def tx(s,x,y,w,h,sz,c,bold=False,font='Microsoft YaHei',align='left'):
 return dict(shape('text',x,y,w,h,c),text=s,font=font,size=sz,bold=bold,align=align)
ink='211e1b';paper='fff3da';red='e54323';blue='2c46b4'
a=[shape('ellipse',46,7,49,39.2,red),shape('rect',5,6,35,1,ink),tx('音乐会   /   VOL. 01',5,9,42,5,23,ink,True),tx('节奏',4,18,70,12,103,ink,True),tx('的形状',4,30,81,13,103,ink,True),shape('rect',5,51,90,1,ink)]
for i in range(6):
 a+=[shape('ellipse',5+i*11,56,31,24.8,blue),shape('ellipse',8+i*11,58.4,25,20,paper)]
a+=[shape('rect',5,68.4,90,12.4,paper),tx('RHYTHM',4,70,90,14,110,ink,True,'Arial'),shape('rect',5,86,90,.5,ink),tx('声场实验室  /  现场演奏',5,89,55,5,24,ink),tx('20:00',72,88,23,7,35,red,True,'Arial','right')]
dark='0e1428';light='deeafa';gold='efc495'
b=[tx('NIGHT STUDIES     /     02',6,5,70,5,19,light,False,'Georgia'),shape('ellipse',18,19,64,51.2,'243860'),shape('ellipse',25,24.6,50,40,'41557e'),shape('ellipse',32,30.2,36,28.8,gold),shape('ellipse',36,28.2,33,26.4,dark),shape('ellipse',70,20,3,2.4,light),shape('ellipse',20,60,2,1.6,light),tx('夜  航',5,72,90,10,65,light,False,'SimSun','center'),tx('A  N O C T U R N E',5,82,90,6,22,gold,False,'Georgia','center'),tx('弦乐四重奏    ·    冬季特别场',5,91,90,5,20,light,False,'SimSun','center')]
slides=[
 dict(background='#fff3da',elements=[shape('ellipse',63,8,32,56.9,red),shape('rect',5,10,30,1,ink),tx('声场实验室  /  01',5,14,54,8,22,ink),tx('节奏的形状',4,31,67,24,82,ink,True),tx('Shape of Rhythm',5,57,60,12,34,blue,True,'Arial')]+[shape('rect',5+i*9,87-i%4*4,6,7+i%4*4,blue) for i in range(10)]),
 dict(background='#0e1428',elements=[shape('ellipse',7,14,40,71.1,'243860'),shape('ellipse',12,22.9,30,53.3,gold),shape('ellipse',16,20,28,49.8,dark),tx('02   /   NOCTURNE',52,22,44,8,21,gold,False,'Georgia'),tx('夜  航',51,35,44,22,78,light,False,'SimSun'),tx('弦乐四重奏   ·   冬季特别场',52,64,43,9,22,light)])]
files=call('office',[('poster_create',dict(format='portrait',background='#'+bg,elements=parts)) for bg,parts in [(paper,a),(dark,b)]]+[('ppt_create',dict(slides=slides))])
out=Path('demo');out.mkdir(exist_ok=True)
for f,dst in zip(files,['Rhythm.png','Nocturne.png','Concert.pptx']):copyfile(cwd/f,out/dst)
p=Presentation(out/'Concert.pptx')
assert len(p.slides)==2 and len(p.slides[0].shapes)==len(slides[0]['elements']) and p.slides[1].shapes[4].text=='夜  航'
for f in files[:2]:
 im=Image.open(cwd/f);assert im.size==(1600,2000)
print('2 posters + editable PPTX roundtrip PASS')
