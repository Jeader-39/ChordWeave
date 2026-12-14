import subprocess,json,pathlib,zipfile,sys
from docx import Document
from pptx import Presentation
from openpyxl import load_workbook
cwd=pathlib.Path("功能验证 070");cwd.mkdir(exist_ok=True)
def call(server,tools,exe='release/ChordWeave.exe'):
 p=subprocess.Popen([str(pathlib.Path(exe).resolve()),'--local-service',server],stdin=subprocess.PIPE,stdout=subprocess.PIPE,stderr=subprocess.PIPE,cwd=cwd,creationflags=subprocess.CREATE_NO_WINDOW)
 def req(i,m,a):return json.dumps(dict(jsonrpc='2.0',id=i,method=m,params=a),ensure_ascii=False)+'\n'
 buf=req(1,'initialize',dict(protocolVersion='2025-11-25',capabilities={},clientInfo=dict(name="offline",version="1")))+ '{"jsonrpc":"2.0","method":"notifications/initialized"}\n'+req(2,'tools/list',{})
 for i,(name,args) in enumerate(tools):buf+=req(i+3,'tools/call',dict(name=name,arguments=args))
 try:out,err=p.communicate(buf.encode(),timeout=50)
 except: p.kill();raise
 rows=[json.loads(x)['result'] for x in out.splitlines()]
 print(server,len(rows),out.decode()[-850:],err[:200])
 assert len(rows)==2+len(tools)
 assert all(not x.get('isError') for x in rows)
 return [x['content'][0]['text'] for x in rows[2:]]
if 'office' in sys.argv:
 f=call('office',[('word_create',dict(title="室内乐排练记录",sections=[dict(heading='本周进展',text='钢琴与提琴完成首次合练。\n合奏 45 分钟。'),dict(heading='下周计划',text='同步节拍。')])),('excel_create',dict(rows=[['乐器','分钟'],['钢琴',120],['小提琴',90],['=1+2',3]])),('ppt_create',dict(slides=[dict(title='每周练习',text='钢琴与提琴'),dict(title='排练安排',text='周三下午三点合练。')]))])
 d=Document(cwd/f[0]);assert d.paragraphs[-1].text=='同步节拍。'
 w=load_workbook(cwd/f[1]);assert w.active['A4'].data_type=='s' and w.active['B2'].value==120
 s=Presentation(cwd/f[2]);assert len(s.slides)==2 and s.slides[1].shapes[2].text=='排练安排'
 print('Office 3 formats roundtrip PASS')
 pathlib.Path('examples.json').write_text(json.dumps(f))
if 'browser' in sys.argv:
 results=call('browser',[('web_open',dict(url='https://fixture.invalid/')),('web_read',{}),('web_fill',dict(id=0,text='和弦验收')),('web_click',dict(id=1))],'check/Check.exe')
 assert '和弦验收' in results[-1]
 print('Browser offline PASS')

