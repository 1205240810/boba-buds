using System;
using Boba;

static class PredictionCheck
{
    static void RunDelay(int lag)
    {
        var s = new Shift(new Shop());
        s.Attach(1,Guid.NewGuid(),1);
        s.Team[0].X = -7.8f; s.Team[0].Y=-2.55f;
        var client=new Shift(new Shop());
        var walker=new LocalWalk();
        var input=new Keys[4];
        var poses=new Worker[541];
        const float dt=1f/60;
        poses[0]=s.Team[1].Pose();
        float max=0, ahead=0;
        client.Sweep=(k,p,d)=>throw new Exception("prediction called Jolt");
        client.Play=cue=>throw new Exception("prediction called audio");
        for(int i=0;i<540;i+=2)
        {
            Keys k = i switch
            {
                < 46 => new Keys{X=1},
                < 99 => new Keys{Y=1,Dash=i==54},
                < 146 => new Keys{X=1, Y=-1},
                < 202 => new Keys{X=-1},
                222 => new Keys{Walk=true, Station=Plaza.Vendor},
                382 => new Keys{Walk=true, Station=Plaza.Dock},
                _ => default
            };
            walker.Sent(client,i*dt,ref k);
            input[1].Merge(k);
            s.Tick(dt,input); s.Tick(dt,input);
            poses[i+2]=s.Team[1].Pose();
            client.Team[1] = poses[Math.Max(i+2-lag,0)];
            var a=client.Team[1];
            int before=a.VisitSerial;
            walker.Accept(client,1,(i+2)*dt);
            var model=walker.Predict(client,1,(i+2)*dt);
            max=Math.Max(max,M.Len(model.X-s.Team[1].X,model.Y-s.Team[1].Y));
            ahead=Math.Max(ahead,M.Len(model.X-a.X,model.Y-a.Y));
            if(before!=a.VisitSerial || model.VisitSerial!=a.VisitSerial || client.Shop.Cash!=135 ||
                Math.Abs(model.X)>Layout.Town.Half+.001f || Math.Abs(model.Y)>Layout.Town.Depth+.001f)
                throw new Exception("prediction must only change pose");
        }
        if (max>.019 || ahead<.1 || s.Team[1].Visit!=Plaza.Dock || s.Team[1].VisitSerial!=2)
            throw new Exception($"lag {lag}, max={max}, ahead={ahead}, visit {s.Team[1].Visit}/{s.Team[1].VisitSerial}");
        Console.WriteLine($"Predicted pose at {lag/60f*1000:0} ms delayed snapshots. max gap {max:0.0000}, max response lead {ahead:0.00}");
    }
    public static void Run()
    {
        foreach(int lag in new[]{4,10,24,48,74}) RunDelay(lag);
    }
}
