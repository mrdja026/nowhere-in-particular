using UnityEngine;

// The screen is a 320 x 200 metre-calibrated raster. Bake the coast once.
// Roads, discovery marks and vehicle use a common transform, including rotation.
sealed class ChartMap
{
    const int Width=320, Height=200, Grid=384;
    const float Cell=8;
    readonly Color32[] image=new Color32[Width*Height];
    readonly Color32[] ground=new Color32[Grid*Grid];
    readonly Color32[] region=new Color32[Width*Height];
    public readonly Texture2D texture=new(Width,Height,TextureFormat.RGBA32,true,false){
        name="Survey chart",wrapMode=TextureWrapMode.Clamp,filterMode=FilterMode.Trilinear,anisoLevel=4
    };
    static readonly Color32 deep=new(18,47,66,255), shoal=new(34,91,113,255), sand=new(171,171,130,255),
        land=new(65,114,92,255), hill=new(49,85,72,255), ink=new(10,25,34,255),
        paper=new(255,241,205,255), trail=new(255,175,69,255), bridge=new(73,237,245,255),
        coral=new(255,74,38,255), found=new(238,206,89,255);
    Vector2 center, east=Vector2.right, north=Vector2.up;
    float metres=16;

    public ChartMap(Atlas atlas)
    {
        for(int j=0;j<Grid;j++)
        for(int i=0;i<Grid;i++){
            float d=atlas.Land((i+.5f-Grid/2)*Cell,(j+.5f-Grid/2)*Cell);
            ground[i+j*Grid]=d< -72?deep:d<0?shoal:d<14?sand:d<202?land:hill;
        }
        Background(atlas);
        // Reserve the margins of the north-up overview for island names.
        // No landmark coordinates or names enter this cached layer.
        for(int i=0;i<atlas.names.Length;i++){
            int x=i<2?9:246;
            int y=i==0||i==3?56:127;
            string name=atlas.names[i];
            int split=name.IndexOf(' ');
            if(split<0)Text(name,x,y,2,paper);
            else{
                Text(name.Substring(0,split),x,y,2,paper);
                Text(name.Substring(split+1),x,y-14,2,paper);
            }
        }
        System.Array.Copy(image,region,image.Length);
    }

    public Vector2 Pixel(Vector3 world)
    {
        var v=new Vector2(world.x-center.x,world.z-center.y);
        return new Vector2(Width/2+Vector2.Dot(east,v)/metres,Height/2+Vector2.Dot(north,v)/metres);
    }
    void Circle(int x,int y,int r,Color32 c)
    {
        for(int j=-r;j<=r;j++){
            if((uint)(y+j)>=Height)continue;
            for(int i=-r;i<=r;i++)
                if(i*i+j*j<=r*r&&(uint)(x+i)<Width)image[(y+j)*Width+x+i]=c;
        }
    }
    void Block(int x,int y,int w,int h,Color32 c)
    {
        int right=Mathf.Min(x+w,Width),top=Mathf.Min(y+h,Height);
        for(int j=Mathf.Max(y,0);j<top;j++)
        for(int i=Mathf.Max(x,0);i<right;i++)image[j*Width+i]=c;
    }
    void Stroke(Vector2 a,Vector2 b,int radius,Color32 c)
    {
        if(a.x< -5&&b.x< -5||a.y< -5&&b.y< -5||a.x>Width+5&&b.x>Width+5||a.y>Height+5&&b.y>Height+5)return;
        float dx=b.x-a.x,dy=b.y-a.y;
        int n=Mathf.Max(1,Mathf.CeilToInt(Mathf.Max(Mathf.Abs(dx),Mathf.Abs(dy))));
        for(int i=0;i<=n;i++)
            Circle(Mathf.RoundToInt(a.x+i*dx/n),Mathf.RoundToInt(a.y+i*dy/n),radius,c);
    }

    void Background(Atlas atlas)
    {
        Vector2 across=east*(metres/Cell),up=north*(metres/Cell);
        Vector2 start=Vector2.one*(Grid/2)+center/Cell-across*(Width/2)-up*(Height/2);
        for(int j=0;j<Height;j++){
            float x=start.x+j*up.x,y=start.y+j*up.y;
            for(int i=0;i<Width;i++,x+=across.x,y+=across.y)
                image[j*Width+i]=x<0||y<0||x>=Grid||y>=Grid?deep:ground[(int)x+Grid*(int)y];
        }
        for(int pass=0;pass<2;pass++)
        foreach(var road in atlas.roads){
            int r=road.branch?1:2;
            if(metres>10&&!road.branch)r=1;
            var a=Pixel(road.points[0]);
            for(int i=1;i<road.points.Length;i++){
                var b=Pixel(road.points[i]);
                if((a-b).sqrMagnitude<4&&i<road.points.Length-1)continue;
                var colour=road.branch?trail:road.Bridge(road.station[i])?bridge:paper;
                Stroke(a,b,pass==0?r+1:r,pass==0?ink:colour);
                a=b;
            }
        }
    }

    void Arrow(Vector2 pos,Vector2 dir)
    {
        Vector2 lateral=new(dir.y,-dir.x);
        var left=pos-dir*7-lateral*7;
        var right=pos-dir*7+lateral*7;
        var tip=pos+dir*10;
        for(int i=0;i<3;i++){
            int r=3-i;
            var c=i==0?ink:i==1?paper:coral;
            Stroke(left,tip,r,c);Stroke(right,tip,r,c);
            Stroke(left,pos-dir*4,r,c);Stroke(right,pos-dir*4,r,c);
        }
        for(int i=-6;i<=6;i++)Stroke(pos-dir*4+lateral*i,tip,1,coral);
    }
    public void Update(Atlas atlas,Vector3 car,Vector3 forward,int scale,bool heading,bool[] seen,int place)
    {
        Vector2 fwd=new Vector2(forward.x,forward.z).normalized;
        north=heading?fwd:Vector2.up;
        east=new Vector2(north.y,-north.x);
        center=scale==0?Vector2.zero:new Vector2(car.x,car.z);
        metres=scale==0?(heading?22:16):scale==1?6:2;
        if(place>=0){
            if(scale==0)metres=heading?31:23;
            center-=north*(33*metres);
        }
        if(place<0&&scale==0&&!heading)System.Array.Copy(region,image,image.Length);
        else Background(atlas);
        for(int i=0;i<seen.Length;i++){
            if(!seen[i])continue;
            Vector2 dot=Pixel(atlas.marks[i].position);
            int x=Mathf.RoundToInt(dot.x),y=Mathf.RoundToInt(dot.y);
            Circle(x,y,7,ink);Circle(x,y,5,found);Circle(x,y,2,ink);
        }
        Arrow(Pixel(car),heading?Vector2.up:fwd);
        Circle(25,174,21,ink);
        var compass=new Vector2(east.y,north.y);
        Stroke(new Vector2(25,174)-compass*13,new Vector2(25,174)+compass*3,2,coral);
        Text("N",22+Mathf.RoundToInt(compass.x*12),169+Mathf.RoundToInt(compass.y*12),2,paper);
        int length=scale==0?500:scale==1?250:100;
        int pixels=Mathf.RoundToInt(length/metres);
        Block(6,5,Mathf.Max(49,pixels+12),29,ink);
        Block(12,11,pixels,3,paper);Block(12,11,2,6,paper);Block(10+pixels,11,2,6,paper);
        Text(scale==0?"500 M":scale==1?"250 M":"100 M",12,20,2,paper);
        Block(240,175,74,19,ink);
        Text(heading?"TRACK UP":"NORTH UP",246,180,2,paper);
        if(place>=0){
            var mark=atlas.marks[place];
            Block(0,0,Width,66,ink);Block(0,63,Width,3,found);
            Text(mark.name,8,42,3,found);
            Text(mark.description,8,25,2,paper,true);
        }
        texture.SetPixels32(image);
        texture.Apply(true,false);
    }

    // Original 3 x 5 dot legends. No runtime font or third-party texture.
    const string alphabet="ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-.,'";
    static readonly ushort[] glyph={
        0b010_101_111_101_101,0b110_101_110_101_110,0b011_100_100_100_011,0b110_101_101_101_110,
        0b111_100_110_100_111,0b111_100_110_100_100,0b011_100_101_101_011,0b101_101_111_101_101,
        0b111_010_010_010_111,0b001_001_001_101_010,0b101_101_110_101_101,0b100_100_100_100_111,
        0b101_111_111_101_101,0b101_111_111_111_101,0b010_101_101_101_010,0b110_101_110_100_100,
        0b010_101_101_111_011,0b110_101_110_101_101,0b011_100_010_001_110,0b111_010_010_010_010,
        0b101_101_101_101_111,0b101_101_101_101_010,0b101_101_111_111_101,0b101_101_010_101_101,
        0b101_101_010_010_010,0b111_001_010_100_111,
        0b111_101_101_101_111,0b010_110_010_010_111,0b110_001_010_100_111,0b110_001_010_001_110,
        0b101_101_111_001_001,0b111_100_110_001_110,0b011_100_111_101_111,0b111_001_010_010_010,
        0b111_101_111_101_111,0b111_101_111_001_110,
        0b000_000_111_000_000,0b000_000_000_000_010,0b000_000_000_010_100,0b010_010_000_000_000
    };
    void Text(string text,int x,int y,int size,Color32 c,bool wrap=false)
    {
        int left=x;
        for(int i=0;i<text.Length;i++){
            if(wrap&&text[i]==' '){
                int end=text.IndexOf(' ',i+1);
                if(end<0)end=text.Length;
                if(x+4*size*(end-i)>Width-4){x=left;y-=size*8;continue;}
            }
            int g=alphabet.IndexOf(char.ToUpperInvariant(text[i]));
            if(g==13&&size>=2){
                Block(x,y,size-1,size*5,c);Block(x+size*2+1,y,size-1,size*5,c);
                for(int k=0;k<5*size;k++)Block(x+1+k*2/5,y+size*5-1-k,size-1,1,c);
            }else if(g>=0)for(int j=0;j<15;j++)
                if((glyph[g]&(1<<(14-j)))!=0)Block(x+size*(j%3),y+size*(4-j/3),size,size,c);
            x+=4*size;
        }
    }
}
