# Daire ve Kare kategorilerinden oluşan sentetik görüntü veri setini üretir.
# Kullanım: python veri_seti_olustur.py <cikis_klasoru> <kategori_basina_resim_sayisi> [tohum]
import random, os, sys
from PIL import Image, ImageDraw, ImageFilter
def make(shape, path, size=128):
    bg=tuple(random.randint(200,255) for _ in range(3))
    img=Image.new('RGB',(size,size),bg); d=ImageDraw.Draw(img)
    # light noise dots
    for _ in range(40):
        x,y=random.randint(0,size-1),random.randint(0,size-1); c=tuple(random.randint(150,255) for _ in range(3)); d.point((x,y),fill=c)
    col=tuple(random.randint(0,170) for _ in range(3))
    s=random.randint(50,90); cx=random.randint(s//2+6,size-s//2-6); cy=random.randint(s//2+6,size-s//2-6)
    box=[cx-s//2,cy-s//2,cx+s//2,cy+s//2]
    if shape=='Daire': d.ellipse(box,fill=col)
    else:
        sq=Image.new('RGBA',(s,s),col+(255,)); sq=sq.rotate(random.uniform(-20,20),expand=True)
        img.paste(sq,(cx-sq.width//2,cy-sq.height//2),sq)
    img.save(path)
out=sys.argv[1]; n=int(sys.argv[2])
random.seed(int(sys.argv[3]) if len(sys.argv)>3 else 219)
for shape in ['Daire','Kare']:
    os.makedirs(f'{out}/{shape}',exist_ok=True)
    for i in range(1,n+1): make(shape,f'{out}/{shape}/{shape.lower()}_{i:03d}.png')
