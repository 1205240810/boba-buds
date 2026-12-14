#if TOOLS
using Godot;
using System;
using static Boba.Canvas;

namespace Boba;

// Editor movie mode. Only isolated demonstration shops are used. Hands and stations
// are controlled by the game's ordinary move/interact/throw inputs at 30 frames/sec.
public partial class Island
{
    record Take(int Frames, string Options, string Text="");
    static readonly Take[] Storyboard={
        new(100,"--day 1"),
        new(191,"--plan --four --day 3","买一箱草莓，抱回收货仓"),
        new(217,"--play --four --compact --day 1","红茶 + 鲜奶   ·   接住啦！"),
        new(102,"--play --four --day 5","赶着出杯？小心脚下的珍珠！"),
        new(165,"--play --four --visit --day 5"),
        new(111,"--play --four --treat --day 5","这一杯，送给来收保护费的阿炭"),
        new(144,"--play --four --day 6"),
        new(97,"--gate --plan --four --day 12"),
        new(117,"--letter --day 13"),
        new(126,"--play --four --compact --day 19"),
        new(93,"--day 18 --growth"),
        new(94,"--day 18 --works"),
        new(133,"--play --four --day 25","从后厨到月台，接力送出一杯茶"),
        new(127,"--play --four --visit --day 28"),
        new(169,"--day 29 --plan --reunion --four --built"),
        new(94,"--route --day 35"),
        new(112,"--day 37 --stores"),
        new(102,"--look --day 42"),
        new(115,"--play --four --compact --day 41 --reunion"),
        new(141,"--day 48 --play --late --four --reunion","最后一杯，赶上巡游的花车！"),
        new(129,"--letter --day 49"),
        new(302,"--day 1 --stage --four"),
        new(148,"--day 25 --postcard --four"),
        new(164,"--play --four --day 6","两拍封杯，下一棒转身接住！"),
        new(103,"--day 41 --report --four --portrait --show --proof")
    };
    static readonly int[] Sequence={0,21,1,2,23,3,4,5,6,7,8,9,10,11,22,12,13,14,15,16,17,18,19,24,20};
    int shot=-1, local;
    float u;
    bool film;
    partial void Direct(ref Frame f)
    {
        if(ticks==0)film=qa&&photo==""&&Array.IndexOf(args,"--reel")>=0;
        if(!film)return;
        local=ticks;
        int part=0;
        while(part<Sequence.Length && local>=Storyboard[Sequence[part]].Frames) local-=Storyboard[Sequence[part++]].Frames;
        if(part==Sequence.Length){film=false;app.Quit=true;return;}
        int next=Sequence[part];
        var take=Storyboard[next];
        if(next!=shot){
            if(shot>=0)GD.Print("END_TAKE ",shot," delivered=",app.Game.Served," coop=",app.Game.Coop," belt=",app.Game.BeltCount ," fix=",app.Game.FastRepair," stock=",app.Game.Deliveries," guest=",app.Game.Gift," cash=",app.Game.Shop.Cash," phase=",app.Game.BossStep," music=",app.Game.Street.Total," tricks=",app.Game.ShowTips," spin=",app.Game.FlipServed);
            shot=next;
            var sound=app.Sfx;
            app.Dispose();
            foreach(var (ball,_) in loose)ball.QueueFree();loose.Clear();
            app=new WorldApp(canvas,("--bot --reel "+take.Options).Split(' ')){Sfx=sound};
            app.Scene.NativePhysics=true;app.Scene.Burst=Scatter;
            GD.Print("TAKE ",shot," frame ",ticks," scene ",take.Options);
            SetupTake();
        }
        u=local/(float)take.Frames;
        f=new Frame{MouseX=-500,MouseY=-500};
        var action=f;
        var s=app.Game;
        void Go(int when,int i,int station)
        {
            if(local==when)app.Net.Inputs[i]=new Keys{Station=station,Walk=true};
        }
        void Walk(int when,int i,float x,float y,bool dash=false)
        {
            if(local==when)app.Net.Inputs[i]=new Keys{Walk=true,Station=-1,Tx=x,Ty=y,Dash=dash};
        }
        void Tap(int when,int x,int y)
        {
            if(local>=when-7&&local<=when+3){action.MouseX=x;action.MouseY=y;action.Click=local==when;}
        }
        switch(shot)
        {
            case 21:
                var band=s.Street;
                if(local==18)action.Beat=true;
                for(int j=0;j<4;j++)
                {
                    Keys cue=new(){OnStage=true};
                    if(band.Playing)
                    {
                        int bar=band.Bar, pattern=band.Pattern(bar);
                        float at=band.Progress-bar;
                        int side=Tempo.Nearest(pattern,at);
                        bool early=j==1 && bar==1 && side==0 || j==3 && bar==2 && side==0;
                        if((band.Spent[j] & (1<<(bar*2+side)))==0 && (early || at>=Tempo.At(pattern,side)-.055f+.027f*j))
                        {
                            if(j==0)action.Beat=true;
                            else cue.Play(TapKind.Rehearse,band.Serial,band.Time);
                        }
                    }
                    if(j!=0)app.Net.Inputs[j]=cue;
                }
                break;
            case 22:
                Tap(75,1035,687);
                break;
            case 23:
                Go(12,0,10); Go(23,3,11);
                Worker mixer=s.Team[0];
                if(mixer.Shaking && !mixer.Cup.Sealed)
                {
                    float at=mixer.Cup.Progress;
                    int side=Tempo.Nearest(mixer.Cup.Pattern,at);
                    if(at>=Tempo.At(mixer.Cup.Pattern,side)-.019f && (mixer.Cup.Tried&(1<<side))==0)
                    {
                        action.Beat=true;
                        if(side==0)app.Net.Inputs[1].Play(TapKind.Support,mixer.MixId,at,0);
                    }
                }
                if(s.Team[3].Shaking && s.Team[3].Cup.Tried==0)
                    app.Net.Inputs[3].Play(TapKind.Mix,s.Team[3].MixId,s.Team[3].Cup.Progress);
                Tap(78,103,311);
                int from=s.ToCatch(2);
                if(from>=0)
                {
                    ref Toss toss=ref s.Throws[from];
                    float reach=1-toss.Remaining/toss.Duration;
                    if(reach>.465f)app.Net.Inputs[2].Play(TapKind.Catch,toss.Serial,reach);
                }
                Go(122,2,8);
                break;
            case 1:
                Go(7,0,Plaza.Vendor);Go(9,2,Plaza.Price);Go(17,3,Plaza.Club);
                Tap(70,391,519);Go(83,0,Plaza.Dock);Go(131,0,Plaza.Gate);Go(126,1,Plaza.Vendor);break;
            case 2:
                Go(2,0,6);Go(8,1,0);Go(28,1,1);
                if(local==54)app.Net.Inputs[1].Toss=true;
                Go(80,3,10);Go(84,1,0);Go(107,0,6);
                if(local==151)app.Net.Inputs[3].Toss=true;
                Go(177,2,8);Go(156,1,1);Walk(188,3,4.9f,.8f);break;
            case 3:
                Walk(7,0,3.2f,-1.75f);Walk(5,1,-3.1f,1.81f);
                Walk(23,2,-3.2f,-1.75f,true);Walk(10,3,3.81f,1.83f);
                Walk(60,1,4,1.9f,true);break;
            case 4:
                if(local==27)app.Net.Inputs[1].Response=2;
                if(local==46)app.Net.Inputs[2].Response=3;
                if(local==62)app.Net.Inputs[3].Response=1;
                Tap(78,903,326);Tap(151,1132,691);break;
            case 5: Go(23,0,Shift.ServiceBox);Go(5,2,8);Go(45,3,1);break;
            case 6:
                Go(3,0,9);Go(6,1,6);Go(24,2,1);Tap(52,388,368);
                Go(65,0,0);Go(68,3,3);Go(97,1,6);Go(105,2,3);break;
            case 8: Tap(76,462,529);break;
            case 9:
                Go(2,0,6);if(local==1){app.Net.Inputs[1].Claim=1;app.Net.Inputs[3].Claim=2;}Go(4,1,Shift.Charger);Go(7,3,Shift.Window);
                if(local==32)action.Rally=true;
                Go(38,1,8);Go(8,2,5);Go(87,3,1);break;
            case 11: Tap(68,1107,425);break;
            case 12:
                Go(8,1,Shift.LoadBelt);Go(21,3,1);Go(32,0,6);Go(59,3,5);
                Go(78,2,Shift.TakeBelt);Go(97,2,8);Go(101,1,2);break;
            case 13: Tap(73,896,431);break;
            case 14:
                Go(7,0,Plaza.Gifts);Go(11,1,Plaza.Map);Go(24,2,Plaza.Price);Go(16,3,Plaza.Gate);
                Tap(105,1166,701);Walk(126,0,-1.33f,.355f);break;
            case 15: Tap(35,220,555);break;
            case 16: Tap(31,1233,226);Tap(74,1125,295);break;
            case 17: Tap(16,1223,295);Tap(39,1232,448);Tap(57,418,635);Tap(73,1281,576);break;
            case 18:
                Go(8,0,6);Go(5,1,Shift.Charger);Go(2,3,2);
                Go(50,2,Shift.ServiceBox);Go(84,3,0);break;
            case 19:
                Go(7,3,Shift.Window);Go(12,0,6);Go(11,1,3);Go(18,2,5);Go(55,1,4);Go(73,3,1);
                if(local==80)action.Rally=true;
                break;
        }
        if(shot==20&&local>100)app.Muted=true;
    }
    void SetupTake()
    {
        var s=app.Game;
        var b=s.Shop;
        if(shot==11)b.Cash=1790;
        if(shot==17)b.Outfit=0;
        if(s.Stage!=Stage.Open){if(shot is 7 or 8 or 10 or 15)app.Sfx?.Invoke(shot==8?Sound.Horn:Sound.Chime);return;}
        if(shot is 4 or 5 or 13){
            if(shot==4)Array.Clear(s.Votes);
            if(shot==5){
                s.Team[0].Cup=new Cup{Mask=10,Progress=1,Hands=1};
                s.Team[0].X=1.35f;s.Team[0].Y=-1.5f;
            }
            if(shot==13)b.Tales=1;
            return;
        }
        s.Stage=Stage.Plan;
        s.Start(88);
        var w=s.Team;
        void At(int p,float x,float y,float angle=0)
        {
            w[p].X=x;w[p].Y=y;w[p].Angle=angle;
            s.ClampBody(w[p]);
        }
        void Drink(int p,int t)
        {
            w[p].Cup=new Cup{Mask=Menu.Drinks[s.Tickets[t].Recipe].Mask,Progress=1,Hands=1<<p};
        }
        if(shot==23){
            At(0,-.85f,1.79f); At(1,-2.53f,1.373f,.59f); At(2,2.675f,1.09f,-.68f); At(3,1.11f,1.274f);
            w[0].Cup=new Cup{Mask=3,Hands=1};w[3].Cup=new Cup{Mask=7,Hands=8};
            s.Queue=4;
            for(int i=0;i<3;i++)s.Interact(1,6,.016f,true);
            s.Tickets[0].Recipe=0;s.Tickets[1].Recipe=1;
            return;
        }
        if(shot==2){
            At(1,-4.3f,1.8f);At(3,-2.17f,.83f);At(2,2.1f,-1.4f);return;
        }
        if(shot==6){
            At(0,-1.68f,-1.2f);b.Stock[0]=1;b.Reserve[0]=6;return;
        }
        if(shot==3){
            At(0,-3.77f,-1.73f,1.57f);At(1,.51f,1.82f,0);
            At(2,3.33f,-1.74f,-1.57f);At(3,-2.47f,1.79f);
            s.Spill=6;s.SpillX=-1.54f;s.SpillY=-1.74f;
            return;
        }
        s.Time=shot==19?41:shot==9?s.Duration-17:93;
        s.Served=shot==19?17:5;s.Gross=shot==19?740:103;s.Combo=4;s.ComboTime=12;s.Charge=2;
        s.Queue=4;s.Trip=7;
        if(shot==19){s.BossStep=2;s.BossGauge=5;s.Fire=8;}
        for(int j=0;j<3;j++)s.Interact(0,6,.017f,true);
        if(shot==9){
            At(1,-3.75f,2.29f);At(2,1.67f,-2.09f);At(3,2.89f,1.93f);
            Drink(1,0);Drink(3,1);
        }else if(shot==12){
            At(1,-2.12f,2.24f);At(2,1.86f,-2.58f);At(3,5.61f,1.64f);
            Drink(1,0);
        }else if(shot==18){
            s.Fault=1.00f;At(1,-3.54f,2.76f);At(3,3.14f,2.57f);At(2,4.49f,-2.86f);
            Drink(1,0);
        }else if(shot==19){
            b.Interior=3;s.Trip=4;
            At(1,-4.42f,2.69f);At(3,4.04f,2.17f);Drink(3,0);w[3].Cup.Pressed=true;
        }
    }
    partial void Compose()
    {
        if(!film)return;
        var take=Storyboard[shot];var c=canvas;
        if(shot==0||shot==20){
            c.Quads.Clear();
            float a=shot==0?.31f:.33f;
            if(shot==0)c.Cam.Set(-3.24f+.16f*u,-2.03f,2.18f,.475f-u*.014f,a+.037f*u,83.25f+4*u);
            else c.Cam.Set(-3.88f,-.524f,1.669f,.345f,a-.133f*u,90.9f+2.76f*u);
            float y=211+3.6f*M.Sin(local*.083f);
            c.Sprite(-100,19,y,648,238);
            c.Panel(100,y+267,457,61,30,Paper,Ink,3,4);
            c.Icon(shot==0?27:2,140,y+297,42);
            c.Text(shot==0?"1 - 4 人合作   ·   一起开家奶茶店":"四家店的灯，一起亮了",343,y+297,24,Deep);
        }else if(shot is 3 or 5 or 12 or 19 || shot==23 && local>=71 || shot==1&&local is >=76 and <114 || shot==2&&local is >=29 and <115){
            c.Quads.Clear();
            if(shot==23){
                float at=(local-71)/93f;
                c.Cam.Set(.212f+3.957f*at,1.303f-Math.Max(0,at-.559f)*7.07f,.973f,.482f,.092f-.226f*at,149.6f-18*at);
            }
            if(shot==1)c.Cam.Set(-6.55f+4.15f*(local-76)/38f,2.49f,.89f,.55f,.05f,125);
            if(shot==2){
                float path=(local-29)/86f;
                c.Cam.Set(-5.1f+path*4f,1.95f-1.3f*path,.888f,.585f+.09f*path,.14f-.23f*path,142f+12*path);
            }
            if(shot==3)c.Cam.Set(-1.35f+1.93f*u,-1.341f,.648f,.486f,.219f-.141f*u,147.8f-8.76f*u);
            if(shot==5)c.Cam.Set(.18f+1.46f*u,-3.73f,.872f,.511f,-.12f+.24f*u,127f+9*u);
            if(shot==12)c.Cam.Set(.269f+u,-.154f-u,.715f,.697f,.13f+.093f*u,92.67f+18*u);
            if(shot==19)c.Cam.Set(-1.3f+1.98f*u,1.55f,2.36f,.54f-.105f*u,-.242f+.267f*u,53.8f-7.71f*u);
            float width=c.Width(take.Text,26)+111;
            c.Panel(720-width/2,694,width,67,31);
            c.Icon(shot switch{1=>5,2=>27,3=>22,5=>40,12=>36,23=>27,_=>43},720-width/2+42,727,47);
            c.Text(take.Text,745,727,26);
        }
        int left=take.Frames-local;
        int fade=Math.Max(0,(int)(255*(1f-Math.Min(local/6f,left/(shot==20?24f:6f)))));
        if(fade>0)c.Box(0,0,1440,810,shot==20&&left<=24?0x153740:0xFFF1CD,fade);
    }
}
#endif
