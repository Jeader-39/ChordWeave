from pptx import Presentation
from pptx.util import Inches,Pt
from pptx.dml.color import RGBColor
from pptx.enum.shapes import MSO_SHAPE
from zipfile import ZipFile,ZIP_DEFLATED
import io
p=Presentation()
p.slide_width=Inches(13.333)
p.slide_height=Inches(7.5)
p.core_properties.author="ChordWeave"
p.core_properties.last_modified_by="ChordWeave"
p.core_properties.comments=""
s=p.slides.add_slide(p.slide_layouts[6])
def box(x,y,w,h,content,size,color,bold):
 t=s.shapes.add_textbox(*map(Inches,(x,y,w,h))).text_frame
 t.word_wrap=True
 t.auto_size=None
 t.margin_top=0
 a=t.paragraphs[0]
 r=a.add_run();r.text=content
 r.font.size=Pt(size);r.font.bold=bold;r.font.name='Microsoft YaHei'
 r.font.color.rgb=RGBColor.from_string(color)
def rect(x,y,w,h,color):
 a=s.shapes.add_shape(MSO_SHAPE.RECTANGLE,*map(Inches,(x,y,w,h)))
 a.line.fill.background();a.fill.solid();a.fill.fore_color.rgb=RGBColor.from_string(color)
rect(0,0,.15,7.5,'106456')
rect(.8,1.65,11.7,.02,'CAE0DB')
box(.72,.53,11.85,1.1,"CW_TITLE",30,'106456',True)
box(.75,2.0,11.6,4.7,"CW_BODY",21,'192F35',False)
box(11.7,6.85,1,.4,"CW_NUM",13,'106456',True)
f=io.BytesIO();p.save(f)
with ZipFile(f) as z,ZipFile("slides.bin","w",ZIP_DEFLATED) as w:
 for name in z.namelist():
  if name=='docProps/thumbnail.jpeg':continue
  data=z.read(name)
  if name=='_rels/.rels':
   import re
   data=re.sub(b'<Relationship [^>]*thumbnail[^>]*/>',b'',data)
  w.writestr(name,data)
from docx import Document
from docx.shared import Pt,RGBColor
from openpyxl import Workbook
from openpyxl.styles import Font,PatternFill
d=Document()
d.core_properties.author='ChordWeave'
d.core_properties.comments=''
for name,size,color in [('Title',26,'106456'),('Heading 1',16,'106456'),('Normal',11,'192F35')]:
 font=d.styles[name].font;font.name='Microsoft YaHei';font.size=Pt(size);font.color.rgb=RGBColor.from_string(color)
d.add_heading("CW_TITLE",0);d.add_heading("CW_SECTION",1);d.add_paragraph('CW_BODY')
d.save('word.bin')
w=Workbook();w.properties.creator="ChordWeave"
ws=w.active;ws.title='Data';ws.freeze_panes='A2'
ws['A1']='CW_COL';ws['A1'].font=Font(bold=True,color='FFFFFF');ws['A1'].fill=PatternFill('solid',fgColor='106456')
ws.sheet_format.defaultColWidth=21
w.save('sheet.bin')
import re
for file in ['word.bin','slides.bin']:
 with ZipFile(file) as z:items=[(n,z.read(n)) for n in z.namelist()]
 with ZipFile(file,'w',ZIP_DEFLATED) as z:
  for n,data in items:
   if 'thumbnail' in n or 'printerSettings' in n:continue
   if n.endswith('.rels'):data=re.sub(b'<Relationship [^>]*(?:thumbnail|printerSettings)[^>]*/>',b'',data)
   if n=='ppt/presentation.xml':data=data.replace(b'screen4x3',b'screen16x9')
   z.writestr(n,data)

