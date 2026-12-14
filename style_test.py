from smoke import call,cwd
from pathlib import Path
from zipfile import ZipFile
from docx import Document
from openpyxl import load_workbook
from pptx import Presentation
from PIL import Image
from shutil import copyfile
for label,colors,font,layout in [('Bookish',['893B2D','34291D','FFF8EB'],'SimSun','center'),('Orbit',['92E4FF','FAFAFF','111933'],'Microsoft YaHei','split')]:
 design=dict(zip(['accent','ink','paper'],['#'+c for c in colors]),font=font,layout=layout,flexible=False)
 title='四季声景'
 items=[('春 · 清晨','湿润的路面，第一辆自行车从桥下驶过。车铃声在石墙间回响。'),('夏 · 午后','树荫下，蝉鸣暂时盖过远处的汽笛。录音在第一场雨落下时结束。'),('秋 · 傍晚','梧桐叶擦过琴盒。街角的小提琴手拉完了最后一个长音。'),('冬 · 入夜','末班车离站。站台的风穿过空荡的长椅，留下一段低音。')]
 labs=list('春夏秋冬')
 vals=[12,19,15,9]
 names=call('office',[('word_create',dict(design=design,title=title+' · 城市音乐档案',sections=[dict(heading=k,text=t) for k,t in items])),('excel_create',dict(design=design,rows=[['季节','录音时段','录音片段数']]+[[k,v[0].split(' · ')[1],n] for k,v,n in zip(labs,items,vals)])),('ppt_create',dict(design=design,slides=[dict(title=k,text=t) for k,t in items]))])
 names+=call('chart',[('bar_chart',dict(design=design,title=title+' · 各季录音片段数',labels=labs,values=vals))])
 out=Path('examples')/label;out.mkdir(parents=True,exist_ok=True)
 for n in names:
  file=cwd/n
  copyfile(file,out/('Soundscapes'+file.suffix))
  if n.endswith('.png'):
   im=Image.open(file)
   assert im.convert("RGB").getpixel((45,4))==tuple(bytes.fromhex(colors[-1]))
  else:
   with ZipFile(file) as z:
    data=b''.join(z.read(part) for part in z.namelist() if part.endswith('.xml'))
    assert all(c.encode() in data for c in colors+[font]),n
 assert Document(cwd/names[0]).paragraphs[1].text==items[0][0]
 assert load_workbook(cwd/names[1]).active['C4'].value==15
 assert len(Presentation(cwd/names[2]).slides)==4
 print(label,'style roundtrip PASS')

