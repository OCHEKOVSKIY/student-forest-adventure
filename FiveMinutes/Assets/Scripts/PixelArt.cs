using UnityEngine;
using System.Collections.Generic;

public static class PixelArt
{
    static readonly Dictionary<string,Texture2D> cache=new Dictionary<string,Texture2D>();
    static readonly string[] masks={
        ".............../.rr.........rr./.ror.......ror./.rooooooooorrr./..roooooooor.../..rwwrooowwr.../..rwkrorokwr.../..rwwwwwwwwr.../...rowwkkwwr..r./....rrrrrr..ro./..rrroooorrrr../.roorooooroor../.roorrrrrroor../.rrr......rrr../...............",
        ".......v......./......vvv....../.....vvwvv...../....vvvwvvv..../...vvvvvvvvv.../..vvvvvvvvvvv../....ksksksk..../....sssssss..../.....ssrss...../..w.vvvvvvv.w../..wvvvvyvvvvw../....vvyvyvv..../..yyyyyyyyyyy../.rvvvvvvvvvvvr./..y..y...y..y..",
        ".....yyyyy...../....yyyyyyy..../....yywwwwww.../....ksskkss..../....kssssss..../.....ksss....../....gggggg...../....gwgggg..yy./....gwgggsssy../.....gggg...k../.....kkkk...k../.....k..k...k../....ww..ww..k../..yyyyyyyyyyy../..kk.......kk..",
        ".vv..y.y.y..vv./.vpv.yyyyy.vpv./.vppvvvvvvvppv./..vvvvvvvvvvv../..vwwvvvvvwwv../..vwkkvvvkkwv../..vvwwwwwwwvv../...vwwwkwwwv.../....vvvvvvv..v./..vvprrrrrpvvv./.vvvpwwwwwpvv../.ppvpwwwwwvpp../...vvvvvvvvv.../..vvv.....vvv../..ppp.....ppp..",
        ".....rrrr....../....rwwwwr...../...rwwwwwwr..y../....ksssssk..y./....ksksksk..y./....ksssssk..y./.....srrrs...y./....ggwwwgg..y./...gggwwwgggsy./...s.gwwwg...y./.....gwwwg...y./....ggggggg..y./.....k...k..yyy/....kk..kk.wwww/...............",
        ".....ooooo...../....ooooooo..../....oosssso..../....owwkwwk..../....osssss...../....o.rrr....../...bbwwwwwb..../...bbwrrrwb..../...bbwwrwwbbb../...ssbbbbbyyy../....bbbbbywwy../....kkkkkywwy../....kk.kk.yyy../....kk.kk....../...kkk.kkk.....",
        "....gggggg...../...gggggggg..../...gggwwggg..../...gggggggggg../...kksssssk..../...ksskskss..../...ksssssss..../....kssss....../..yyyggggg...../..yyrggwggg..../..yyrggwgggs.../..yyyggggg...../....kk..kk...../....kk..kk...../...www..www...."
    };

    public static Color ColorOf(string value)
    {
        ColorUtility.TryParseHtmlString("#"+value,out var c);
        return c;
    }

    public static Texture2D Actor(int id)
    {
        string key="actor"+id;
        if(cache.TryGetValue(key,out var saved)) return saved;
        var tex=new Texture2D(17,17,TextureFormat.RGBA32,false);
        tex.filterMode=FilterMode.Point;
        tex.SetPixels(new Color[289]);
        string[] colors={"161F28","FDF1D2","E76549","C57146","F7BD52","4AE3BE","9676D4","FD89A0","ECB184","437EA2"};
        string[] rows=masks[id].Split('/');
        for(int pass=0;pass<2;pass++)
        for(int y=0;y<15;y++)
        for(int x=0;x<rows[y].Length;x++) {
            int n="kwroygvpsb".IndexOf(rows[y][x]);
            if(n<0) continue;
            if(pass==0) {
                for(int a=-1;a<=1;a++)
                for(int b=-1;b<=1;b++) tex.SetPixel(x+1+a,15-y+b,ColorOf(colors[0]));
            } else tex.SetPixel(x+1,15-y,ColorOf(colors[n]));
        }
        tex.Apply();
        cache[key]=tex;
        return tex;
    }

    public static Texture2D Hallway(int zone)
    {
        string key="wall"+zone;
        if(cache.TryGetValue(key,out var saved)) return saved;
        var tex=new Texture2D(264,50,TextureFormat.RGBA32,false);
        tex.filterMode=FilterMode.Point;
        var rng=new System.Random(54+zone);
        string paint=new[]{"46736B","496274","566B64","A75E43","685249","527071","607780","936F49","6C5367"}[zone];
        void R(int x,int y,int w,int h,string col) {
            var c=ColorOf(col);
            for(int j=y;j<y+h;j++) for(int i=x;i<x+w;i++) tex.SetPixel(i,49-j,c);
        }
        R(0,0,264,50,"D2C19C");
        R(0,23,264,27,paint);
        R(0,21,264,2,"473F39");
        for(int i=0;i<170;i++) R(rng.Next(259),rng.Next(47),rng.Next(1,5),1,i%2==0?"AD9D7B":"C1B18D");
        R(0,3,264,2,"756455");
        R(0,3,264,1,"9A7761");
        R(0,46,264,4,"352F31");
        foreach(int x in new[]{11,209}) {
            R(x,6,37,26,"453F3C");
            R(x+2,8,33,22,"9EB5AA");
            for(int i=0;i<31;i+=6) R(x+2+i,16+rng.Next(7),4,8,"718A88");
            R(x+18,7,2,24,"EADBBC"); R(x+1,14,35,2,"EADBBC");
            R(x-2,31,41,2,"F5E5C6"); R(x+2,35,33,9,"413F3A");
            for(int i=0;i<32;i+=3) R(x+2+i,35,2,8,"B6AB8B");
        }
        foreach(int x in new[]{56,179}) {
            R(x,11,26,26,"47362D"); R(x+1,12,24,24,"966D4D");
            for(int i=0;i<7;i++) {
                int a=x+2+rng.Next(15), b=14+rng.Next(13);
                R(a,b,7,9,i==2?"DA6446":"E9DBAE");
                R(a+1,b+2,5,1,"615149"); R(a+1,b+4,3,1,"615149");
            }
        }
        R(108,12,48,36,"372E2C");
        for(int x=110;x<=133;x+=23) {
            R(x,14,21,32,"84523B"); R(x+2,16,17,17,"573E33");
            R(x+3,17,15,15,"9B795D"); R(x+9,35,4,1,"FFDC82");
        }
        R(89,5,86,4,"656451"); R(91,6,82,2,"FFF8C6");
        if(zone==0 || zone==1) {
            for(int i=0;i<6;i++) {
                int x=56+i*5;
                R(x,13,4,25,"344440");
                R(x,15,3,2,"CBD2B6");
                R(x+1,24,1,4,"CDAE6E");
            }
        }
        if(zone==3 || zone==7) {
            R(173,13,35,30,"4F453F");
            R(175,15,31,18,"D8CEAC");
            for(int j=0;j<2;j++) for(int i=0;i<5;i++) {
                R(177+i*6,17+j*9,4,5,i%2==0?"BF6C32":"9E4527");
                R(176+i*6,22+j*9,6,1,"5C5844");
            }
            R(172,34,37,3,"E4AD5A");
        }
        if(zone==4 || zone==6) {
            string[] spines={"A6442B","AB8145","447769","C3B38B","615669"};
            foreach(int x in new[]{53,178}) {
                R(x,10,31,36,"453835");
                for(int j=0;j<3;j++) for(int i=0;i<9;i++) {
                    int h=rng.Next(6,11);
                    R(x+2+i*3,22+j*11-h,2,h,spines[rng.Next(5)]);
                    R(x+2+i*3,20+j*11,2,1,"F1DBAB");
                }
            }
        }
        if(zone==5) {
            for(int i=0;i<3;i++) {
                R(0,35+i*4,264,3,"624636");
                R(0,35+i*4,264,1,"BA8960");
            }
        }
        if(zone==8) {
            R(172,12,38,28,"603C2B"); R(174,14,34,24,"1D4940");
            for(int i=0;i<15;i++) R(177+rng.Next(22),17+rng.Next(15),rng.Next(2,6),1,"C8D7B6");
        }
        tex.Apply();
        cache[key]=tex;
        return tex;
    }
}
