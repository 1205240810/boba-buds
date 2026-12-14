using System;
namespace Boba;

public sealed partial class Scene
{
    public bool OnBandstand { get; internal set; }
    static float ShakePose(Worker p, float beat)
    {
        float a = M.Sin(beat);
        if (p.Gesture is PoseKind.Left or PoseKind.Right)
        {
            float k = p.Gesture == PoseKind.Left ? -1 : 1;
            return .64f*a + k * M.Sin(p.PoseTime * 6.68f) * 1.18f;
        }
        return p.Gesture == PoseKind.Duet ? 1.38f * M.Sin(beat) : a;
    }
    void Flourish(Worker p, float x, float y, float z, float size, int slot)
    {
        if (p.PoseTime <= 0) return;
        bool splat = p.Gesture == PoseKind.Foam;
        bool duo = p.Gesture is PoseKind.Duet or PoseKind.Encore;
        int count = splat ? 11 : duo ? 6 : 3;
        float duration = splat ? 1.2f : p.Gesture == PoseKind.Encore ? 1.06f :
            p.Gesture == PoseKind.Somersault ? .63f : duo ? .69f : .47f;
        float u = 1 - M.Clamp(p.PoseTime / duration, 0, 1);
        for (int i = 0; i < count; i++)
        {
            float v = u * 1.15f - .14f * (i%3) / 2;
            if (v <= 0 || v >= 1) continue;
            float sign = (i%2 == 0 ? 1f : -1f) * (p.Gesture == PoseKind.Left ? -1 : 1);
            float dx = sign * (.41f + .594f*v + .105f * M.Sin(i*3.23f));
            float depth = .26f * M.Cos(i*2.758f) - .26f;
            float h = (splat ? 1.62f + (.28f + i*.066f) * 4*v*(1-v) - 1.73f*v*v
                : .94f + 1.19f*v + .29f * M.Sin(v*3.14159f + i) + .21f * (i/2));
            float r = M.Sin(v * MathF.PI) * size;
            if (splat)
                Add("puff",x+dx*size,y+depth*size,z+h*size,r*(.046f + .028f*(i%3)),
                    color:i%3 == 0 ? 0xFFC078 : 0xFFF6DA);
            else
                Add("quaver",x+dx*size,y+depth*size,z+h*size,.988f*r,tilt:sign*(v-.33f),
                    color:i%2 == 0 ? 0xFFCB32 : duo ? 0xFE5263 : Menu.PlayerColor[slot]);
        }
    }
    public static float MusicianX(Shift s, int slot)
    {
        int order = 0;
        for (int i = 0; i < slot; i++) if (InPhoto(s,i)) order++;
        int n=PhotoCount(s);
        return (order - .5f * (n - 1)) * (n == 4 ? 2.31f : 2.66f);
    }
    public static bool InPhoto(Shift s,int j) => s.Stage==Stage.Report ? s.Team[j].Participated : s.Team[j].Online;
    public static int PhotoCount(Shift s)
    {
        int n=0;
        for(int k=0;k<4;k++) if(InPhoto(s,k)) n++;
        return n;
    }
    public static int Neighbour(int zone, int side) => side switch
    {
        0 => (zone + 1) % 4,
        1 => zone,
        2 => 4,
        _ => 5
    };
    public void Bandstand(Shift s, int local)
    {
        t = c.T;
        area = s.Chapter;
        WeatherDay = s.CurrentDay;
        uniform = s.Shop.Outfit;
        Rain = PowerOff = false;
        Showcase = OnBandstand = true;
        var band = s.Street;
        Show = band.Live;
        crowd.Clear();
        float beat = band.Time * (MathF.PI * 4 / StreetSession.Measure);
        float bob = Show ? M.Sin(beat) : M.Sin(t * 2.56f);
        c.Cam.Set(0, -.91f, 2.02f, .346f, .024f*M.Sin(t*.341f), 84);
        for (int i = 0; i < 4; i++)
        {
            float x = (i - 1.5f) * 4.42f;
            Add("lane", x, 0);
            Add("boutique" + Neighbour(area,i), x, 2.505f, .011f);
        }
        Add("fanstring", 0, .473f, -.206f + .023f*M.Sin(t*2));
        Add("busk", 0, -1.266f);
        for (int side = -1; side <= 1; side += 2)
        {
            Add("streetlight", side * 8.292f, 1.408f);
            Add("garden", side * 7.65f, 1.346f, 0, 1.215f);
            Shadow(side*5.628f,-1.47f,.004f,.765f);
            Add("cabinet", side*5.628f, -1.47f, .013f, 1, -.38f*side, sz: Show ? 1+.054f*bob : 1);
            if (area is 3 or 1)
                for (int j = 0; j < 3; j++)
                    Add(area == 3 ? "goldlamp" : "quaver",side*(.49f+j*3.73f),1.273f,
                        3.73f+.09f*M.Sin(t*2+side*j),area==3?1.04f:1.23f,tilt:.21f*M.Sin(t+j));
            if (Show)
            {
                for (int j = 0; j < 3; j++)
                {
                    float v = (band.Time*.91f + j/3f)%1;
                    Add("quaver",side * (5.61f + .87f*v),-1.7f,1.697f + 1.403f*v,1.25f*M.Sin(v*MathF.PI),
                        tilt:side*(.29f-.65f*v),color:j%2 == 0 ? 0xFFDB45 : 0xFF6574);
                }
            }
            // Each place has a different pair of shopkeepers cheering the band.
            int mascot = side == -1 ? new[]{0,4,1,3}[area] : (area+5)%6;
            Doll(mascot,side*6.89f,-.79f,.025f,1.093f,-side*.816f,false,
                wave: bob*side > .06f, joy: Show ? .754f : 0, accessory: side == -1 ? new[]{1,10,11,4}[area] : area+5);
            Doll((area + (side > 0 ? 1 : 4))%6,side*7.79f,-2.235f,.025f,.871f,-side*1.523f,false,
                wave: Show,joy:Show ? .655f : 0,accessory:side>0 ? 2 : 13);
        }
        float walker = t * 1.09f % 27 - 12.67f;
        Doll((area+3)%6, walker, .756f, .018f, .897f, 1.412f, false, M.Sin(t*11),accessory:area == 2 ? 13 : 2);
        for (int j = 0; j < 4; j++)
        {
            Worker p = s.Team[j];
            if (!InPhoto(s,j)) continue;
            bool close = s.Stage==Stage.Report;
            bool active = !close && ((band.Members & (1 << j)) != 0 || j == local);
            bool wave = close ? p.Flips==0 && p.Hits==0 : p.Gesture==PoseKind.Wave;
            bool shaker = !wave && (active || close && p.Hits>0);
            float x = MusicianX(s,j);
            float y = -1.21f - .162f * M.Cos(x*.86f);
            if (j == local && !close) Add("target", x, y, .238f, .942f + .034f*M.Sin(t*4));
            float pulse = shaker ? ShakePose(p, Show ? beat*1.5f : t*2.46f+j) : 0;
            bool joy = close || p.Gesture is PoseKind.Duet or PoseKind.Encore;
            Cup drink = shaker ? new Cup{Mask=3} : close && p.Flips>0 ? new Cup{Mask=7,Progress=1} : default;
            Doll(j,x,y,.228f,1.328f,-x*.057f+.111f*M.Sin(2*t+j),true,
                Show && active ? .41f*bob : 0, drink,
                pulse * (Show || p.PoseTime > 0 ? 1 : .37f),wave:wave || !active && bob > .33f,
                joy:close ? .39f : joy ? 1.154f : active && Show ? .244f : 0, disappointed:!close && p.Gesture==PoseKind.Foam,
                seed:j*.654f,accessory:p.Record.Accessory,foam:close ? p.Foams>0 ? .42f : 0 : p.Gesture==PoseKind.Foam?p.PoseTime:0,
                mixer:shaker,stunt:!close && p.Gesture==PoseKind.Somersault?p.PoseTime:0);
            if (!close) Flourish(p,x,y,.228f,1.328f,j);
        }
        if (area == 3 && band.Total >= StreetSession.Target)
            Fireworks(6.013f,.971f,3.12f,.873f);
    }
}
