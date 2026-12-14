using System;
using System.IO;
using System.Linq;
using static Boba.Canvas;
namespace Boba
{
    public sealed partial class WorldApp : IDisposable
    {
        public bool Quit, Muted;
        public Action<Sound> Sfx;
        public Func<string, bool> CopyInvite;
        Canvas c; Scene scene; Shift s; Room room;
        int page, tab, overlay, field, book, confirm, journal, selected, letter, wear, style;
        float cut;
        public int JournalPage => journal;
        float t, acc, toastLife, opening;
        string toast = "", address = "", pin = "";
        bool relay, preview, demo, started, recoverable;
        int demoAlias;
        Stage last;
        public Scene Scene => scene;
        public Shift Game => s;
        public Room Net => room;
        public int Screen => page;
        public bool ClosingShift => overlay == 3;
        Frame f => c.F;
        Shop shop => s.Shop;
        int me => room.Me;
        bool Owner => !room.Client;
        bool Multi => room.Client || room.Host;
        public WorldApp(Canvas canvas, string[] args)
        {
            c = canvas;
            scene = new Scene(c);
            c.Play = Play;
            demo = Array.IndexOf(args, "--shot") >= 0 || Array.IndexOf(args, "--bot") >= 0;
            int arg = Array.IndexOf(args,"--bot");
            if (arg >= 0 && arg + 1 < args.Length && int.TryParse(args[arg+1],out int alias)) demoAlias = M.Limit(alias,0,3);
            if (!demo)
            {
                Storage.LoadChoice();
                started = Storage.Exists;
                Muted = File.Exists(Path.Combine(Storage.Folder, "muted"));
            }
            Fresh();
            if (demo)
                Example(args);
        }
        void Example(string[] args)
        {
            bool Has(string flag) => Array.IndexOf(args, "--" + flag) >= 0;
            if (Has("late"))
            {
                shop.Day = 36;
                shop.Owned = shop.Active = 63;
                shop.Cash = 762;
                shop.XP = new[] { 36, 105, 56, 22 };
                shop.Stock = new[] { 14, 9, 5, 9, 11, 18 };
            }
            int ix = Array.IndexOf(args, "--day");
            if (ix >= 0 && ix + 1 < args.Length && int.TryParse(args[ix + 1], out int n))
            {
                shop.Day = M.Limit(n, 1, 256);
                shop.Peak = shop.Day;
                shop.Cash = 802;
                shop.Stock = new[] { 19, 15, 12, 10, 8, 7 };
                shop.Stamps = (1UL << Math.Min(Voyage.Total, shop.Day - 1)) - 1;
                for (int j = 0; j < 6; j++) { shop.Stock[j] = Math.Min(shop.Tank, shop.Stock[j]); shop.Reserve[j] = 6 + j; }
                shop.Outfit = Math.Min(3, shop.Day / 5);
                for (int d = 0; d < Math.Min(Voyage.Total, shop.Day - 1); d++)
                {
                    shop.Records[d] = Voyage.Get(d + 1).Quota + 50;
                    shop.Medals[d] = 2 + d % 2;
                }
            }
            if (Has("four"))
            for (int i = 0; i < 4; i++)
            {
                s.Spawn(i, true);
                s.Team[i].Duty = i + 1;
                s.Team[i].Record.Name = i;
            }
            if (Has("play") || Has("report"))
            {
                page = 2;
                s.Start(88);
                s.Queue = 4;
                int count = Has("four") ? 4 : 1;
                for (int i = 0; i < count; i++)
                    s.Interact(i, 6, .016f, true);
                if (count == 4)
                {
                    if (s.Tickets.Count >= 2)
                    {
                        s.Tickets[0].Assigned = 1;
                        s.Tickets[1].Assigned = 3;
                    }
                    s.Team[1].X = -2.91f;
                    s.Team[1].Y = s.Map.Depth - .22f;
                    s.Team[1].Cup = new Cup { Mask = 3 };
                    s.Team[2].X = 1.43f;
                    s.Team[2].Y = -s.Map.Depth + .26f;
                    s.Team[2].Cup = new Cup { Mask = 7, Progress = 1 };
                    s.Team[3].X = 2.33f;
                    s.Team[3].Y = s.Map.Depth - .572f;
                    s.Spill = 10;
                    s.SpillX = -2.95f;
                    s.SpillY = -.88f;
                    s.Gross = 127;
                    s.Tips = 25;
                    s.Served = 7;
                    s.Combo = 4;
                    s.ComboTime = 10;
                    s.Time = 81;
                    s.Trip = 5;
                    s.Charge = 2;
                }
                if (Has("rhythm") || Has("catch"))
                {
                    var actor = s.Team[0];
                    s.SpillX = 4.42f; s.SpillY = -1.87f;
                    actor.X = s.Map.X[10]; actor.Y = s.Map.Y[10] + 1.31f;
                    s.Target(actor,new Keys{ Walk=true,Station=10 });
                    actor.X=actor.Tx; actor.Y=actor.Ty;
                    actor.Walking=false;
                    actor.Cup = new Cup{ Mask=3, Hands=1, Notes=1, Tried=1, Progress=.38f };
                    if (Has("catch") && s.Count > 1)
                    {
                        actor.X = -2.07f; actor.Y = 1.68f;
                        s.Team[1].X=actor.X+4.17f; s.Team[1].Y=actor.Y;
                        s.Team[1].Cup = actor.Cup;
                        s.Team[1].Cup.Progress=1;
                        actor.Cup = default;
                        s.Tick(1f/60,new Keys[]{default,new Keys{ Toss=true, To=1 },default,default});
                    }
                    else
                    {
                        actor.Walking=true; actor.Auto=10;
                        actor.Tx=actor.X; actor.Ty=actor.Y;
                        s.Interact(0,10,.016f,true);
                    }
                    if (s.Count == 4) s.Team[3].Show(PoseKind.Foam,1.17f);
                }
                if (Has("visit") || Has("treat"))
                {
                    s.InviteVisitor();
                    if (Has("treat") && s.Talking)
                    {
                        room.Inputs[0].Response = 5;
                        s.Tick(1f/60,room.Inputs);
                        s.NewsTime = 0;
                    }
                    else if (s.Talking)
                    {
                        s.Votes[0] = 1; s.Votes[1] = 1; s.Votes[2] = 2;
                        storyAt = -2; wasTalking = true;
                    }
                }
                if (Has("resume"))
                {
                    s.Awaiting = 15;
                    s.Team[1].Online = false;
                }
                if (Has("pause")) overlay = 2;
                if (Has("rack")) supplyMenu = true;
                if (Has("carry")) { s.Team[0].Crate = 3; s.Team[0].Units = 5; }
                if (Has("show"))
                {
                    s.Fire = 8;
                    s.FinishedCount = 6;
                }
                if (Has("report"))
                {
                    s.Gross = s.Goal + 49;
                    s.Tips = 18;
                    if (Has("show"))
                    {
                        s.ShowTips=20; s.FlipServed=5; s.PerfectServed=3; s.DuetServed=4;
                        s.Team[0].Foams=3; s.Together=8; s.Coop=32; s.Tips=62;
                    }
                    s.Served = 8;
                    s.Longest = 5;
                    shop.XP[0] += 8;
                    shop.XP[1] += 8;
                    shop.XP[2] += 8;
                    s.Finish();
                }
                last = s.Stage;
            }
            else if (Has("plan"))
            {
                page = 2;
                tab = Has("stock") ? 1 : Has("price") ? 2 : Has("deco") ? 3 : Has("xp") ? 4 : Has("gate") ? 0 : -1;
                if (Has("vendor")) supplyMenu = true;
                if (Has("carry")) { s.Team[0].Crate = 4; s.Team[0].Units = 6; }
                if (Has("roster")) journal = 7;
                if (Has("jamready")) s.Street.Gift = true;
            }
            else if (Has("profile")) Profiles();
            else if (Has("join"))
                page = 1;
            if (Has("works") || Has("built"))
            {
                page = 2;
                for (int i = 0; i < Project.Catalog.Length; i++)
                    if (shop.Day > Project.Catalog[i].Day) shop.Projects |= 1UL << i;
                district = s.Chapter;
                if (Has("works")) journal = 8;
            }
            if (Has("ledger"))
            {
                page = 2;
                Launch(6);
            }
            if (Has("growth")) { page = 2; OpenCalendar(); }
            if (Has("guests"))
            {
                page = 2;
                shop.Tales = 1 | 2UL << 3 | 3UL << 6 | 1UL << 9;
                BrowseVisitors();
            }
            if (Has("gifts") || Has("reunion"))
            {
                page = 2;
                for (int j = 0; j < Visitor.Book.Length; j++)
                    if (Visitor.Book[j].Day < shop.Day) shop.Tales |= (ulong)(j%3+1) << (j*3);
                for (int k = 0; k < 4; k++)
                    if (shop.HasGift(k + 1)) s.Team[k].Record.Hat = k+1;
                if (Has("gifts")) OpenGifts(0, shop.ThankYou);
            }
            if (Has("route"))
            {
                page = 2;
                Launch(1);
            }
            if (Has("stores"))
            {
                page = 2;
                Launch(2);
            }
            if (Has("tools"))
            {
                page = 2;
                Launch(3);
            }
            if (Has("look"))
            {
                page = 2;
                Launch(4);
                if (Has("theme"))
                    style = 2;
            }
            if (Has("letter"))
            {
                page = 2;
                Launch(5);
                if (!Has("reel"))
                    cut = t - 4;
            }
            if (Has("preview"))
            {
                page = 2;
                preview = true;
            }
            if (Has("stage") || Has("postcard") || Has("ensemble"))
            {
                page = 2;
                StreetEnter(Has("postcard"));
                var band = s.Street;
                band.Area = s.Chapter;
                if (Has("postcard") || Has("ensemble"))
                    for (int zone = 0; zone <= s.Chapter; ++zone)
                    {
                        shop.RecordConcert(zone,8,false);
                        if (s.Count>1) shop.RecordConcert(zone,5,true);
                    }
                if (Has("ensemble"))
                {
                    band.Begin(s.Chapter,1);
                    band.Time = StreetSession.Lead + 2.15f * StreetSession.Measure;
                    for (int j=0; j<s.Count; ++j)
                    {
                        room.Inputs[j] = new Keys{ OnStage=true };
                        band.Scores[j] = band.Spent[j] = (byte)(j==1 ? 7 : 15);
                        s.Team[j].Show(j==1 ? PoseKind.Foam : PoseKind.Duet,j==1 ? 1.17f : .665f);
                    }
                }
            }
            if (Has("portrait") && (AtStreet || s.Stage==Stage.Report))
            {
                InPortrait = true;
                proof = Has("proof");
                if (s.Stage==Stage.Report && Has("show") && s.Count>1)
                {
                    s.Team[1].Doubles=4;
                    s.Team[1].Made=4;
                    s.Team[2].Hits=8;
                    s.Team[2].Made=4;
                    s.Team[3].Served=8;
                    s.Team[3].Flips=5;
                }
            }
            if (Has("compact"))
                compact = true;
            if (Has("help"))
            {
                overlay = 1;
                lesson = Has("beats") ? 6 : Has("events") ? 2 : Has("notes") ? 4 : Has("saving") ? 5 : 0;
            }
        }
        void Fresh()
        {
            ReleaseShop();
            room?.Dispose();
            s = new Shift(demo ? new Shop() : Storage.Load());
            BadgeKey id;
            try { id = new BadgeKey(demo ? null : Storage.CardName); }
            catch { id = new BadgeKey(); Storage.Warning = "工牌无法读取，本次使用临时工牌"; }
            room = new Room(s, id, demo ? demoAlias : Storage.Alias);
            recoverable = !demo && Storage.HasSession;
            s.Attach(0, id.Id, room.Alias);
            room.MyDuty = s.Team[0].Duty;
            s.Play = Broadcast;
            room.Audio = Play;
            s.Persist = Save;
            last = Stage.Plan;
            greeted = false;
            StreetReset();
            tab = autoStop = -1;
            visitSerial = overlay = book = journal = confirm = 0;
            supplyMenu = false;
            preview = false;
            acc = 0;
            opening = 0;
        }
        void Save()
        {
            if (demo || !Owner)
                return;
            if (s.Stage == Stage.Open)
            {
                if (!Storage.Checkpoint(s)) Toast(Storage.Warning);
                return;
            }
            if (Storage.Save(shop))
            {
                started = true;
                if (lease != null && Storage.HasSession) Storage.RetireSession();
                recoverable = false;
            }
            else
                Toast(Storage.Warning);
        }
        void ToggleSound()
        {
            Muted = !Muted;
            if (!demo)
                try
                {
                    Directory.CreateDirectory(Storage.Folder);
                    string path = Path.Combine(Storage.Folder, "muted");
                    if (Muted)
                        File.WriteAllText(path, "1");
                    else if (File.Exists(path))
                        File.Delete(path);
                }
                catch { }
            if (!Muted)
                Play(Sound.Pop);
        }
        void Broadcast(Sound e)
        {
            room.Event(e);
            Play(e);
        }
        void Play(Sound e)
        {
            if (!Muted)
                Sfx?.Invoke(e);
            if (s.Stage == Stage.Open)
            {
                if (e == Sound.Coin)
                    scene.Splash(s.FloatX, s.FloatY, 1.1f, 1);
            }
        }
        void Toast(string msg)
        {
            toast = msg;
            toastLife = 2.45f;
        }
        void Home()
        {
            if (page == 2 && Owner && s.Stage != Stage.Open)
                Save();
            Fresh();
            page = 0;
            toastLife = 0;
        }
        public void Update(Frame input, float dt)
        {
            t += dt;
            PrintRequested = false;
            toastLife -= dt;
            opening -= dt;
            room.Pump(dt);
            if (room.Host && room.CloudFailed && room.Error.Length > 0)
            {
                Toast(room.Error + (s.Stage == Stage.Open ? "，按 Esc 重新开房" : "，可在广场重新开房"));
                room.Error = "";
            }
            if (room.Client && room.Error != "")
            {
                string msg = room.Error;
                Fresh();
                page = 1;
                Toast(msg);
            }
            if (room.Client && room.Connected)
                page = 2;
            if (s.Stage != last)
            {
                StreetReset();
                visitSerial = 0;
                supplyMenu = false;
                autoStop = tab = -1;
                if (s.Stage == Stage.Open)
                {
                    journal = 0;
                    opening = 4.25f;
                    nextCheckpoint = t;
                    overlay = 0;
                    preview = false;
                    Play(Sound.Bell);
                }
                if (s.Stage == Stage.Report)
                {
                    journal = overlay = 0;
                    room.ClientReady = false;
                }
                if (s.Stage == Stage.Plan)
                {
                    book = 0;
                    preview = false;
                    if (s.FirstClear && Voyage.Milestone(s.StartDay) != "" && !demo)
                        Launch(5);
                }
                last = s.Stage;
            }
            bool discussing = page == 2 && !s.Suspended && s.Talking;
            if (discussing != wasTalking)
            {
                wasTalking = discussing;
                storyAt = t;
                nextCheckpoint = t;
                if (discussing) { overlay = 0; toastLife = 0; }
            }
            if (input.Mute && page != 1 && page != 3)
                ToggleSound();
            if (input.Next && overlay == 0)
            {
                overlay = 1;
                input.Next = false;
            }
            var disabled = new Frame { MouseX = -500, MouseY = -500 };
            scene.OnBandstand = false;
            c.Begin(overlay != 0 ? disabled : input, t);
            int original = overlay;
            if (page == 0 || page == 1 || page == 3 || page == 4)
            {
                scene.Title(shop);
                if (page == 0)
                    Title();
                else if (page == 4) ChooseCard();
                else
                    Connect();
            }
            else
            {
                scene.LocalPose = room.MyPose();
                bool plan = s.Stage == Stage.Plan;
                Keys keys = default;
                if (Multi && !greeted)
                {
                    greeted = true;
                    if (plan && !s.Team[me].Loaded) StreetEnter();
                }
                if (!AtStreet) CheckVisit();
                else visitSerial = s.Team[me].VisitSerial;
                if (discussing) keys = Conversation();
                else if (plan && journal > 0)
                    Journal();
                else if (InPortrait && (s.Stage == Stage.Report || plan && AtStreet)) keys = Portrait();
                else if (plan && AtStreet)
                    keys = Busk();
                else if (plan && tab < 0 && !preview)
                {
                    scene.Market(s, me, dt);
                    keys = supplyMenu ? PickBox(true) : Market();
                }
                else
                {
                    if (plan && s.Boss && tab == 0 && !preview) scene.StoryStage(shop, s.Chapter);
                    else scene.Room(s, me, dt, plan, plan && !preview);
                    if (plan) Plan();
                    else if (s.Suspended) ResumeDesk();
                    else if (s.Stage == Stage.Open)
                        keys = supplyMenu ? PickBox(false) : Service();
                    else Report();
                }
                room.Send(keys);
                if (Owner && s.Stage != Stage.Report && (overlay == 0 || Multi))
                {
                    acc += Math.Min(.12f, dt);
                    while (acc >= 1f / 60)
                    {
                        s.Tick(1f / 60, room.Inputs);
                        acc -= 1f / 60;
                    }
                }
            }
            Autosave();
            if (overlay != 0)
            {
                if (overlay == original)
                    c.F = input;
                else
                    c.F = disabled;
                Overlay();
            }
            if (toastLife > 0 && !PrintRequested && !proof)
            {
                float width = c.Width(toast, 19) + 50;
                c.Round(720 - width / 2, 700, width, 52, 26, Ink, 232);
                c.Text(toast, 720, 726, 19, White);
            }
        }
        void Title()
        {
            c.Sprite(-100, 25, 100, 583, 214);
            if (c.Button(recoverable ? "接着营业" : started ? "继续经营" : "开始经营", 119, 351, 334, 69, Gold, 30, 6) || f.Enter)
            {
                if (!TakeShop()) return;
                page = 2;
                tab = -1;
                if (!demo && !s.Suspended && shop.OpenLetter)
                    Launch(5);
                if (Storage.Warning != "")
                    Toast(Storage.Warning);
            }
            if (c.Button("腾讯云开房", 119, 441, 334, 64, Teal, 27, 26))
                CreateCloud();
            if (c.Button("加入小店", 119, 526, 334, 64, Paper, 27, 7))
            {
                page = 1;
                field = 1;
                cloud = true;
                relay = false;
            }
            if (c.Button("玩法指南", 119, 611, 161, 48, Paper, 20, 8) || f.Cancel)
                overlay = 1;
            if (c.Button("更多联机", 292, 611, 161, 48, Cream, 20, 7))
            {
                page = 3;
                cloud = false;
                relay = true;
                field = 0;
            }
            if (c.Circle(Muted ? 12 : 11, 1321, 53, 54))
                ToggleSound();
            if (c.Circle(9, 1390, 53, 54))
                overlay = 4;
            if (c.Button("店铺 " + Storage.Slot + "   /   工牌 " + Storage.Card + "   " + Career.Names[room.Alias], 119, 679, 334, 46, Paper, 19, 29))
                Profiles();
            c.Round(31, 748, started ? 296 : 246, 40, 20, Ink, 200);
            c.Icon(2, 55, 764, 25);
            c.Text(started ? "店铺存档   第 " + shop.Day + " 天  ·  " + shop.Stars + " 星" : "海风岛   ·   1 - 4 人合作", 77, 764, 17, Paper, -1);
            c.Round(1158, 749, 255, 37, 19, Ink, 155);
            c.Text("F11 全屏    ·    M 声音    v3.1", 1285, 767, 15, White);
        }
        void StartHost(bool viaRelay)
        {
            if (!TakeShop()) return;
            if (viaRelay ? room.Relay(address) : room.Listen())
            {
                page = 2;
                tab = -1;
                if (!demo && !s.Suspended && shop.OpenLetter)
                    Launch(5);
                if (Storage.Warning != "")
                    Toast(Storage.Warning);
            }
            else
            {
                ReleaseShop();
                Toast(room.Error);
            }
        }
        bool editLatch;
        void Edit(float y, string label, int id, ref string value)
        {
            c.Text(label, 445, y + 30, 21, Ink, -1);
            c.Round(595, y, 405, 58, 16, field == id ? Teal : 0xD6C2A4);
            c.Round(598, y + 3, 399, 52, 13, White);

            if (field == id && !room.Connecting)
            {
                if (f.Backspace && value.Length > 0)
                    value = value.Substring(0, value.Length - 1);
                foreach (char ch in f.Type ?? "")
                if (value.Length < (id == 0 ? 64 : cloud ? 8 : 12) && (char.IsLetterOrDigit(ch) || (id == 0 && (ch == '.' || ch == ':' || ch == '-'))))
                    value += ch;
                if (id == 1)
                    value = value.ToUpperInvariant();
            }
            string text = value + (field == id && (int)(t * 2) % 2 == 0 ? "|" : "");
            c.Text(text, 614, y + 29, 23, Ink, -1, 255, 370);
        }
        void Connect()
        {
            c.Box(-2000, -2000, 5440, 4810, Ink, 142);
            c.Panel(365, 100, 710, 607, 32);
            bool create = page == 3;
            c.Icon(7, 432, 163, 60);
            c.Text(create ? "更多开房方式" : "加入小店", 484, 163, 33, Ink, -1);
            c.Text("工牌 " + Storage.Card + "   " + Career.Names[room.Alias], 932, 163, 18, Subtle, 1);
            if (c.Circle(9, 1010, 161, 48) || f.Cancel) { Home(); return; }
            if (create)
            {
                if (c.Button("创建局域网房间", 435, 239, 570, 62, Gold, 22, 26)) { StartHost(false); return; }
                c.Text("同一网络直连，也可以通过自建中继开房。", 720, 344, 18, Subtle);
                if (c.Tap(595, 392, 405, 58)) field = 0;
                Edit(392, "中继地址", 0, ref address);
                c.Text("仅自建中继需要填写地址，默认端口 27529", 720, 499, 18, Subtle);
                if (c.Button("自建中继开房", 435, 573, 570, 66, Teal, 24, 7) || f.Enter) StartHost(true);
                return;
            }
            string[] modes = { "腾讯云", "局域网 / 直连", "自建中继" };
            for (int j = 0; j < modes.Length; j++)
            {
                if (c.Button(modes[j], 421 + j * 203, 223, 191, 50, j == (cloud ? 0 : relay ? 2 : 1) ? Gold : Cream, 19, 0, !room.Connecting))
                {
                    cloud = j == 0;
                    relay = j == 2;
                    field = cloud ? 1 : 0;
                    pin = "";
                }
            }
            if (!room.Connecting)
            {
                if (Room.ParseInvite(f.Type, out string host, out string code, out bool via))
                {
                    address = host;
                    pin = code;
                    cloud = false;
                    relay = via;
                    f.Type = "";
                    field = 1;
                    Toast("已填写邀请信息，确认后加入");
                }
                else if ((cloud || f.Type?.StartsWith("BOBA3 CLOUD ") == true) && Room.CloudInvite(f.Type, out string cloudCode))
                {
                    field = 1;
                    cloud = true;
                    pin = cloudCode;
                    f.Type = "";
                }
            }
            if (!cloud)
            {
                if (f.Tab && !editLatch) field = 1 - field;
                editLatch = f.Tab;
                if (c.Tap(595, 318, 405, 58)) field = 0;
                if (c.Tap(595, 396, 405, 58)) field = 1;
                Edit(318, relay ? "中继地址" : "店长地址", 0, ref address);
                Edit(396, "房间码", 1, ref pin);
            }
            else
            {
                field = 1;
                c.Text("向店长要八位房间码", 720, 331, 22, Deep);
                Edit(375, "房间码", 1, ref pin);
            }
            c.Text(cloud ? "腾讯云中转   ·   进度由店长保存在本机" : relay ? "填写中继 IP 或域名，默认端口 27529" : "同一网络填写店长的局域网 IP，也支持 IP:端口", 720, 493, 18, Subtle);
            c.Text("Ctrl + V 粘贴邀请，营业中仅限原班伙伴重连", 720, 530, 18, Subtle);
            if (c.Button(room.Connecting ? "正在连接…" : "加入房间", 503, 580, 434, 66, Teal, 26, 0, !room.Connecting) || (f.Enter && !room.Connecting))
            {
                if (!(cloud ? room.CloudJoin(pin) : room.Join(address, pin, relay)))
                {
                    Toast(room.Error);
                    room.Error = "";
                }
            }
        }
        void Overlay()
        {
            c.Box(-2000, -2000, 5440, 4810, Ink, 161);
            if (overlay == 6 || overlay == 7) PendingCard();
            else if (overlay == 1)
            {
                Handbook();
            }
            else if (overlay == 2)
            {
                bool server = Owner && room.Cloud;
                c.Panel(465, 131, 510, server ? 658 : Owner ? 574 : 521, 32);
                c.Text(Multi ? "营业菜单" : "休息一下", 720, 215, 36);
                c.Text(s.Talking ? "来客商量中，全队计时已暂停" : Multi ? "联机继续计时，队友还在忙哦" : "单人计时已暂停", 720, 262, 19, Subtle);
                if (c.Button("继续营业", 527, 309, 386, 60, Gold, 24, 13) || f.Cancel || f.Toggle)
                    overlay = 0;
                if (c.Button("查看指南", 527, 390, 386, 56, Paper, 22, 8))
                    overlay = 1;
                if (c.Button(Muted ? "打开声音" : "关闭声音", 527, 467, 386, 56, Paper, 22, Muted ? 12 : 11))
                    ToggleSound();
                if (c.Button(Owner ? "提前打烊" : "退出房间", 527, 545, 386, 56, Coral, 22, 9))
                    overlay = 3;
                if (Owner && c.Button("暂存本局并离开", 527, 620, 386, 56, Cream, 21, 29))
                {
                    LeaveAndKeep();
                    return;
                }
                if (server)
                {
                    c.Text(room.CloudFailed ? "腾讯云已断开" : room.Pin.Length == 0 ? "正在开房" : "房间  " + room.Pin, 529, 726, 19, Ink, -1);
                    InviteButton(746, 702, 168);
                }
            }
            else
            {
                bool quit = overlay == 4, stop = overlay == 3;
                c.Panel(424, 251, 592, 306, 30);
                c.Text(quit ? "退出游戏？" : stop && Owner ? "今天提前打烊？" : room.Host ? "解散房间？" : "离开小店？", 720, 325, 32);
                c.Text(quit ? "已结算的进度会保留。" : stop && Owner ? "按当前营业额结算，未完成订单将取消。" : room.Host ? "店铺会保存，其他店员将断开连接。" : "店铺进度由店长保存。", 720, 389, 20, Subtle);
                if (c.Button("取消", 471, 447, 236, 59, Cream, 23) || f.Cancel)
                    overlay = 0;
                if (c.Button("确认", 733, 447, 236, 59, Coral, 23) || f.Enter)
                {
                    overlay = 0;
                    if (quit)
                        Quit = true;
                    else if (stop && Owner)
                        s.Finish(true);
                    else
                        Home();
                }
            }
        }
        public void Dispose()
        {
            if (!demo && page == 2 && Owner)
            {
                Save();
            }
            room?.Dispose();
            ReleaseShop();
        }
    }
}
