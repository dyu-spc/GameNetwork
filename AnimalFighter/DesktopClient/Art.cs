using System.Drawing.Drawing2D;
using System.Drawing.Text;

namespace AnimalFighter;

sealed class Art
{
    public const int W = 960, H = 744;
    public const int Ink = 0x102336, Paper = 0xfff8df, Mint = 0x7af5cc, Gold = 0xffd469, Pale = 0xabcfda;
    public readonly Graphics G;
    public static Color C(int hex, int alpha = 255) => Color.FromArgb(alpha, hex >> 16, (hex >> 8) & 255, hex & 255);
    public Art(Graphics g)
    {
        G = g;
        G.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
        G.SmoothingMode = SmoothingMode.None;
    }

    public void Box(int x, int y, int w, int h, int hex, int opacity = 255)
    {
        using var b = new SolidBrush(C(hex,opacity));
        G.FillRectangle(b,x,y,w,h);
    }

    public void Oval(int x, int y, int w, int h, int hex, int opacity = 255)
    {
        using var b = new SolidBrush(C(hex,opacity));
        G.FillEllipse(b,x,y,w,h);
    }

    public void Plate(int x, int y, int w, int h, int hex, int corner = 6)
    {
        Box(x+corner,y,w-2*corner,h,hex);
        Box(x,y+corner,corner,h-2*corner,hex);
        Box(x+w-corner,y+corner,corner,h-2*corner,hex);
    }

    public void Text(string s,int x,int y,int w,int h,int size,int hex,bool center=true,bool heavy=true,string face="Malgun Gothic")
    {
        using var f = new Font(face,size,heavy ? FontStyle.Bold : FontStyle.Regular,GraphicsUnit.Pixel);
        using var brush = new SolidBrush(C(hex));
        using var fmt = new StringFormat { Alignment=center ? StringAlignment.Center : StringAlignment.Near,
            LineAlignment=StringAlignment.Center,FormatFlags=StringFormatFlags.NoWrap,Trimming=StringTrimming.EllipsisCharacter };
        G.DrawString(s,f,brush,new RectangleF(x,y,w,h),fmt);
    }

    public void Star(int x,int y,int r,int color)
    {
        Box(x-1,y-r,3,r*2+1,color);
        Box(x-r,y-1,r*2+1,3,color);
    }

    static readonly string[][] Faces = {
        new[]{".##........##.",".#a#......#a#.",".#eb######be#.","#eaaabbbbaaae#","#abbbaaaabbba#",
              "#abaaabbbaaab#","#aaabbbbbbaaa#","#aa#aaaaaa#aa#","#aw#waaaaw#wa#","#wwwwwbbwwwww#",
              ".#wwww##wwww#.",".##wwwwwwww##.","..##rrrrrr##..","..#abrrrrba#..","..#bb#..#bb#..","..####..####.."},
        new[]{".####....####.","#aaaa#..#aaaa#","#aa########aa#","#a#wwwwwwww#a#",".#wwwwwwwwww#.",
              "#wwwawwwwawww#","#wwaaawwaaaww#","#waaaawwaaaaw#","#wa#wawwa#waw#","#wwaawwwwaaww#",
              ".#ewww##wwwe#.",".##wwwwwwww##.","..##rrrrrr##..","..#aawrrwaa#..","..#aa#..#aa#..","..####..####.."},
        new[]{"......##......","..##.#aa#.##..","..#a#aaaa#a#..",".#aabaababaa#.","##abbbaabbba##",
              "#abbbwwwwbbba#",".#bwwwwwwwwb#.","#awwwwwwwwwwa#","#bw#wwwwww#wb#",".#wewwwwweww#.",
              "#aawww##wwwaa#",".##wwwwwwww##.","..##rrrrrr##..","..#abwrrwba#..","..#aa#..#aa#..","..####..####.."},
        new[]{"..##......##..",".#aa#....#aa#.",".#ee#....#ee#.",".#ea######ae#.",".#aaabbbbaaa#.",
              "#abaaawwaaaba#","#aabbaaaabbaa#","#aaaawwwwaaaa#","#aa#wwwwww#aa#","#ba#wwwwww#ab#",
              "#ewwww##wwwwe#",".#wwwbwwbwww#.","..##rrrrrr##..","..#aawrrwaa#..","..#ab#..#ba#..","..####..####.."}
    };
    static readonly int[] Fur = {0x769cc9,0x273247,0x924754,0xe77c36};
    static readonly int[] Tuft = {0xb9dcf0,0x424662,0xd27a52,0xffb744};
    static readonly int[] Scarf = {0x37e1d2,0xff697e,0xffc94b,0xb29aff};
    public static readonly string[] Names={"늑대","판다","고슴도치","다람쥐"};
    public static int Index(string name)=>Math.Max(0,Array.IndexOf(Names,name));
    public static int Accent(string name)=>Scarf[Index(name)];
    public void Animal(int n,int x,int y,int k,bool lit=false)
    {
        int left=x-k*7,top=y-k*8;
        if (n==3)
        {
            Plate(left+11*k,top+7*k,k*7,k*8,Ink,k);
            Plate(left+12*k,top+8*k,k*5,k*6,Fur[n],k);
            Box(left+14*k,top+9*k,k,k*3,Tuft[n]);
        }
        for (int j=0;j<Faces[n].Length;j++)
        {
            var row=Faces[n][j];
            for (int i=0;i<row.Length;i++)
            {
                char ch=row[i];
                if (ch=='.') continue;
                int shade=ch switch { '#' => 0x0e1c32, 'w'=>0xfff2d5, 'a'=>Fur[n], 'b'=>Tuft[n], 'e'=>0xff9c8c, _=>Scarf[n] };
                Box(left+i*k,top+j*k,k,k,lit && ch!='#' ? 0xffcccc:shade);
            }
        }
    }

    public static Bitmap Forest()
    {
        var bmp=new Bitmap(W,H);
        using var g=Graphics.FromImage(bmp);
        var a=new Art(g);
        using var sky=new LinearGradientBrush(new Rectangle(0,0,W,H),C(0x10223b),C(0x2a7490),90f);
        g.FillRectangle(sky,0,0,W,H);
        var r=new Random(414);
        for(int i=0;i<98;i++) a.Box(r.Next(W),r.Next(450),3,3,Paper,r.Next(60,210));
        for(int j=0;j<3;j++)
        {
            int hue=new[]{0x204663,0x15394d,0x102b40}[j];
            for(int x=-35;x<W+60;x+=42+j*17)
            {
                int y=210+j*83+r.Next(130)-(int)(90*Math.Cos(x*0.00655));
                int k=3+j;
                for(int i=0;i<29;i++)
                {
                    int half=k*(i/3+1+i%8/2);
                    a.Box(x-half,y+i*k,half*2,k,hue);
                }
                a.Box(x-60,y+29*k,120,H-y,hue);
            }
        }
        a.Box(0,520,W,224,0x102b40);
        for(int i=0;i<180;i++) a.Box(r.Next(W),r.Next(524,H),r.Next(5,22),3,0x19445a);
        for(int i=0;i<85;i++)
        {
            int x=r.Next(W),y=r.Next(380,H);
            if (Math.Abs(x-480)<265) continue;
            a.Box(x,y,4,8,0x27736b); a.Box(x+5,y-4,4,10,0x399688);
            if (i%5==0) a.Box(x+4,y-9,6,5,Gold);
        }
        return bmp;
    }

    public static Bitmap Meadow()
    {
        var bmp=new Bitmap(W,H);
        using var g=Graphics.FromImage(bmp);
        var a=new Art(g);
        var r=new Random(8);
        g.Clear(C(0x0b1b2b));
        a.Plate(17,93,926,574,0x18424b,12);
        a.Plate(24,100,912,560,0x356e67,10);
        a.Plate(33,109,894,542,0x102c32,7);
        for(int j=0;j<12;j++) for(int i=0;i<20;i++)
        {
            int x=40+i*44,y=116+j*44;
            int color=(i+j)%2==0 ? 0x2e7864 : 0x337e68;
            if(i==0||j==0||i==19||j==11) color=(i+j)%2==0 ? 0x286858 : 0x296d5d;
            a.Box(x,y,44,44,color);
            a.Box(x,y,44,1,0x133e42,48);
            a.Box(x,y,1,44,0x133e42,48);
            int tx=x+r.Next(7,31),ty=y+r.Next(7,33);
            if(r.Next(3)==0)
            {
                a.Box(tx,ty,4,5,0x25634f); a.Box(tx+5,ty-3,3,8,0x479573);
                a.Box(tx+9,ty,3,4,0x529b77);
            }
            if(r.Next(16)==0) a.Box(tx+6,ty,4,4,0xa9cc7a);
        }
        foreach(int x in new[]{26,934}) foreach(int y in new[]{104,656})
        {
            a.Plate(x-12,y-12,24,24,0x0d2937,5);
            a.Box(x-7,y-7,14,14,0xe48d45);
            a.Box(x-5,y-6,10,9,Gold);
            a.Box(x-3,y-5,5,5,Paper);
        }
        return bmp;
    }
}
