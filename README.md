# 摇摇茶社 · 海风合伙人

**3.1.0 街角合奏　·　1–4 人合作经营　·　Windows x64　·　Godot 4.8 .NET / C# / Blender 4.5.9**

[下载 Windows 游戏](https://github.com/1205240810/boba-buds/releases/download/v3.1.0/BobaBuds-3.1.0-Windows-x64.zip)　·　[实机预览 1 分 53 秒](https://github.com/1205240810/boba-buds/releases/download/v3.1.0/BobaBuds-3.1.0.mp4)　·　[源码与 Blender 工程](https://github.com/1205240810/boba-buds/releases/download/v3.1.0/BobaBuds-3.1.0-source.zip)　·　[更新记录](CHANGELOG.md)　·　[构建](#构建)　·　[测试记录](Docs/验收记录.md)

![开店前，四位伙伴在商店街上拿摇壶合奏，有人顶上了奶盖](Docs/Gallery/street.png)

船笛已经响了。码头还差一杯冰茶，收银台又来了两张急单，奶缸里只剩最后一份鲜奶。有人抱走整箱奶，有人把摇好的茶抛过柜台。你敢在接杯时转一圈吗？

从外婆留下的小店出发，用 48 个营业日走过四座岛。进货、调价、带新人、搬家开分店，听街坊讲完那封迟到十二年的信。四个岗位随时换手，独自一人也能走完全程。

| 开场读一封街坊来信 | 在金色区摇中两拍 |
|:---:|:---:|
| ![云雀唱片行的明信片](Docs/Gallery/postcard.png) | ![第一拍已命中，第二拍就要来了](Docs/Gallery/rhythm.png) |
| **隔着柜台接杯** | **打烊看今天的名场面** |
| ![队友抛来的茶正飞向你](Docs/Gallery/catch.png) | ![四人联网实测的打烊合影](Docs/Gallery/portrait.png) |

## 街角合奏

- **等人也能玩。** 联机时在街角见，单人从经营广场空手按 **R** 上台。按 **R** 开演，白线进入金色区时各按一次，或点节拍条。四小节共八拍，队友可以互相补拍。合计命中六拍就能给街区盖邮戳，下次开门茶气加 1，重复演奏不叠加。点「逛广场」随时离开，不消耗原料。
- **快出杯，还是秀一手？** 点摇茶机或靠近后按住 **E** 会照常封杯。想加速就跟着调茶节奏按 **R**，每中一拍多 1 元小费，两拍全中提前封杯。队友空手靠近帮拍，或两人同时摇中，还能多拿 1 元。失手会顶上奶盖，茶还在。
- **把接力玩出花。** 点左侧亮金色的队友工牌定向抛杯，**Q** 快速抛给附近的空手队友。留空手能自动接住，杯子飞来时踩中金色区再赚 2 元。每杯表演小费最多 5 元，只在卖出时结算一次，小费和营业目标分开计算。
- **留个纪念。** 舞台按 **B** 翻四张[街坊明信片](Docs/街景插画.md)，休息时按 **1–4** 摆姿势。舞台休息时或打烊后按 **P** 合影，按 **F8** 将不含房间码的照片保存到本机 `%LOCALAPPDATA%\BobaBuds\Photos`。

## 三分钟开店

1. 在 [发布页](https://github.com/1205240810/boba-buds/releases/latest) 下载文件名含 `Windows-x64` 的压缩包，完整解压。双击 `BobaIslands.exe`，保留同目录的 `.pck` 和 `data_BobaIslands_windows_x86_64`。显卡不兼容时可试 `兼容模式启动.cmd`。
2. 选一个店铺和一张工牌。独自玩点「开始经营」。联机由店长选「腾讯云开房」并复制邀请，朋友打开同一版本的「加入小店」，按 Ctrl + V 粘贴。每人一个客户端，无需注册游戏账号。
3. 读完第一封来信，由店长在舞台点「去店门」，或在广场点「进店营业」，到店门前看计划。开门后等客人上门，按 **收银 → 红茶 → 鲜奶 → 摇茶 → 出餐** 做第一杯原味奶茶。每步等店员走到再点下一步。
4. 局外在果蔬集市买每箱 6 份的原料，抱到收货仓。营业时去货架领箱，亲手送到同名料机。可以急购每箱 3 份的原料。主岗随时能换，任何人都可以帮忙。
5. 打烊后到合伙人摊位翻成长日历、查看精通和伙伴履历。街坊建设需要签约并送一箱指定原料。到邮船码头可重温关卡和手记。

游戏中按 F1 打开指南。用浏览器打开压缩包中的 `游玩指南.html`，可以离线练习四种双拍节奏，查 20 款配方，查看 48 个营业日和按人数换算的目标。

| 操作 | 键鼠 |
|---|---|
| 移动、走到指定摊位或工位 | WASD 或鼠标点击 |
| 互动、冲刺 | E、空格 |
| 舞台开演、摇茶踩拍、帮拍、旋转接杯 | R 或点节拍条 |
| 读来信、联机队员准备、合影、存照片 | B、T、P、F8 |
| 抛杯、倒杯或退箱 | Q、X |
| 发动全队茶气、向队友喊话 | F、数字 1–6 |
| 查配方、切换精简界面 | Tab、H |
| 指南、全屏、菜单 | F1、F11、Esc |

## 主线

| 采购建店 | 港湾送茶 |
|:---:|:---:|
| ![经营广场与市场](Docs/Gallery/reunion.png) | ![营业与配送](Docs/Gallery/harbor.png) |
| **突然造访的街坊** | **灯市的关底挑战** |
| ![全员表态，店长决定](Docs/Gallery/vote.png) | ![灯市验收](Docs/Gallery/boss.png) |

| 地点 | 天数 | 新工作 | 关底的三轮验收 |
|---|---|---|---|
| 花信街角 | 1–12 | 成对订单、交接、扫珍珠、房东金签 | 蓝姨要看金签、趁热、交接送餐 |
| 柠檬港湾 | 13–24 | 搬家、原店托管、冰槽、船窗、停电与音乐时段 | 潮汐号船长依次检查冰饮、船窗、冰饮上船 |
| 云雀车站 | 25–36 | 开分店、传送带、月台快送、货车卸货与杯套 | 总站长依次检查传送、杯套、传送加杯套送月台 |
| 流萤灯市 | 37–48 | 旗舰店、花印、烟花、雷雨和三幕巡游 | 总导演依次检查冰饮、花印、盖印送花车 |

每关有独立的委托、营业额、可选印章和星级。关底还要完成三轮，每轮按 1、2、3、4 人分别需要 2、3、5、6 杯。中途人数变化只影响剩余时间对应的目标，并保留已完成的验收比例。通关后可以继续环岛周游。

6 次来访穿插在主线中。全队停表商量，店员可以改选，店长确认。准备一杯客人喜欢的饮料、一起做事、花钱处理或婉拒都会在打烊留下记录。部分后续来访会记住前面的决定。完成请求可解锁一件回礼，婉拒或未完成时可以重温当天拿三星补领。个人帽子和团队制服分开。

## 存档和联机

**从 [3.0.0](https://github.com/1205240810/boba-buds/releases/tag/v3.0.0) 升级**　退出游戏，先备份存档目录。解压新版到新文件夹，选择原店铺与原工牌即可继续营业。3.1 能读取 3.0 店铺和营业暂存。全队请一起更新，跨版本连接会在入座前被拒绝。

- 目录为 `%LOCALAPPDATA%\BobaBuds`。每台电脑可选 3 个店铺存档和 4 张个人工牌。店长在 `Partners-1.boba` 等存档中保存每位来过的伙伴的工牌标识、昵称、主岗、个人回礼、四类精通、出勤、送杯、搬箱和通关记录。只有四个当前席位参与实时同步。
- 用同一份店铺和各自原来的工牌续玩。重命名不改变工牌身份。主机保管全店进度，房间关闭后需要重新开房、分享新邀请。营业中只有原班伙伴能重连。普通菜单在联机时继续计时。
- 店长约每 7 秒暂存，并可用 Esc → 暂存本局并离开。恢复后先等人，开始计时后缺席店员的箱子会退回，订单解除认领。暂存与上次提交的店铺摘要绑定，结算后旧暂存不会重复入账。突发中断可能回到最近一次成功写盘的进度。
- `.bak` 是上一次存档，`.shift` 是营业暂存，`Partners.cfg` 记住选择。换机前请在关闭游戏后私下备份整个目录。每人保留本机的 `Crew-*.key` 工牌文件。请勿把这些文件发给其他人。
- 1 号店没有新版主存档和备份时尝试继承 `Islands-v2.boba` 或 `Shop01.boba`，保留原文件。旧版每章 4 关，按章序与章内进度映射到新版每章前 4 关，原有通关后周游进度往后移 32 天。
- 腾讯云提供加密的房间转发。奶茶店独立分配八位房间码和房间表，最多 6 间，每间 1 位店长和 3 位伙伴。公共入口不托管存档，不支持主机迁移。也支持 TCP 27527 局域网直连和 [可选自建中继](Relay/说明.txt)。

## 构建

仓库包含 Blender 母版、烘焙资产、两款字体、匹配的 GodotSharp NuGet 包和源码。引擎、SDK、导出模板、Blender 应用、运行缓存、服务器凭据和个人存档需自行准备或由游戏生成。

安装 .NET 10 SDK 和 Godot 4.8 .NET，设置 `GODOT_MONO` 指向 Godot 控制台可执行文件。导出需要同版本 .NET 的 Windows 模板。完整测试还需 Node.js。配置好环境后也可以双击 [编辑工程.cmd](编辑工程.cmd) 打开编辑器，或用 [开始营业.cmd](开始营业.cmd) 启动。PowerShell 从工程根目录运行以下命令。

```powershell
.\Build.ps1 -Check
.\Build.ps1 -Run
.\Build.ps1 -Export
.\Checks\RunParty.ps1 -Day 5 -VisibleClients 4
dotnet run --project Checks -- rhythm
dotnet run --project Checks -- tour 391
.\Package.ps1 -Archive '摇摇茶社-街角合奏-Windows-x64.zip' -Unpack
.\Package.ps1 -Source -Archive '摇摇茶社-街角合奏-Godot与Blender工程.zip' -Unpack
```

`-Check` 会编译、导入并运行逻辑与 Jolt 测试。`RunParty.ps1` 默认使用本机直连，启动四个隔离的游戏客户端。加 `-Cloud` 才会建立真实的腾讯云房间。`rhythm` 检查开场合奏、摇茶、接杯、结算和同步。`tour` 用独立的队员输入连续经营 48 天，可换数字种子重复试验。在包含 `v3.0.0` 标签的 Git 克隆中运行 [`.\Checks\Upgrade.ps1`](Checks/Upgrade.ps1)，可用旧版代码生成存档并复核升级和跨版本联机。测试与截图模式不读写日常店铺。

## 工程结构和扩展

| 路径 | 用途 |
|---|---|
| [Game/project.godot](Game/project.godot) | 编辑器入口。场景入口是 Island.tscn。 |
| [Game/Core/Islands.cs](Game/Core/Islands.cs) | 关卡的名字、营业额、时长、剧情、任务、机制编号和四章来信。 |
| [Game/Core/Events.cs](Game/Core/Events.cs)、[Finales.cs](Game/Core/Finales.cs) | 按签加工、时段事件、三轮验收和结算。 |
| [Game/Core/Visitors.cs](Game/Core/Visitors.cs)、[Keepsakes.cs](Game/Core/Keepsakes.cs) | 特别来访、对话、分支、回礼与工牌穿戴。 |
| [Game/Core/District.cs](Game/Core/District.cs)、[Growth.cs](Game/Core/Growth.cs) | 建设目录、解锁条件、成长日历。 |
| [Game/Core/Supply.cs](Game/Core/Supply.cs)、[Layout.cs](Game/Core/Layout.cs)、[Motion.cs](Game/Core/Motion.cs) | 采购、配送、门店布局、绕障和碰撞。 |
| [Tempo.cs](Game/Core/Tempo.cs)、[TempoUI.cs](Game/Core/TempoUI.cs) | 摇茶节奏、帮拍、接杯、判定容差与表演小费。 |
| [StreetSession.cs](Game/Core/StreetSession.cs)、[StreetStage.cs](Game/Core/StreetStage.cs)、[StreetUI.cs](Game/Core/StreetUI.cs)、[Portrait.cs](Game/Core/Portrait.cs) | 舞台、街坊来信、四套合奏和合影。 |
| [Game/Core/Room.cs](Game/Core/Room.cs)、[Cloud.cs](Game/Core/Cloud.cs)、[LocalWalk.cs](Game/Core/LocalWalk.cs) | 主机权威联机、加密中继和客户端移动预演。 |
| [Game/Core/Checkpoints.cs](Game/Core/Checkpoints.cs)、[Partners.cs](Game/Core/Partners.cs) | 工牌识别、履历与营业暂停恢复。 |
| [Game/Client](Game/Client/) | Godot 输入、网格实例、灯光、音频、Jolt 接触、散落物和预览分镜。 |
| [SourceArt/BobaBuds.blend](SourceArt/BobaBuds.blend) | Blender 母版。278 组网格、784,428 个顶点、门面、四家店、商街、项目、20 杯菜单及 120 帧角色演示。 |
| [SourceArt/street.py](SourceArt/street.py)、[ArtTools/sound.py](ArtTools/sound.py) | 商铺、招牌、乐器和音效生成脚本。 |
| [Checks/BlenderCheck.py](Checks/BlenderCheck.py)、[mesh_stamp.py](SourceArt/mesh_stamp.py) | 母版校验、材质改色、商铺几何变更及选择性导出测试。 |
| [Cloud](Cloud/) | 独立的 WebSocket 房间模块和隔离测试。详见 [联机说明](Cloud/README.md)。 |

1. 修改 Blender 时保留第 99 号隐藏集合里的资产名和模型局部坐标。可通过链接实例编辑网格及材质色。用 `BLENDER_EXE` 或 `-Blender` 指定 Blender 4.5.9 的完整路径。
2. 保存母版后用 `.\Build.ps1 -PublishBlend -Meshes tea0,tea1 -Run` 只更新指定网格，省略 `-Meshes` 检查全部模型。导出工具 [publish.py](SourceArt/publish.py) 读取网格、法线和材质，计算局部遮蔽，写入 `Game/Art/atelier.boba`。未改动的母版网格沿用生成时的精确数据，避免对法线重复取整。要强制重算法线和遮蔽，可在直接调用脚本的 `--` 后加 `--rebuild`。在发布原版工程上用 `blender --background SourceArt/BobaBuds.blend --python-exit-code 1 --python Checks/BlenderCheck.py` 检查整库和单件导出。原始生成器 `model.py` 会重建母版，手工编辑之后要保留自己的副本。
3. 修改原料、配方与设备时，同步检查解锁日、菜单顺序、模型编号和存档迁移。来客表、项目表及饮料表的位置是持久编号，新增内容优先在末尾添加。关卡总量、印章位、来客结局位和配方掩码都有容量限制。超出当前结构或改变二进制布局时要升级版本并做读取兼容。
4. 加入新汉字后运行 `.\Build.ps1 -Atlas`，重做音频运行 `.\Build.ps1 -Sound`。参数 `-Python` 可指定已安装 Pillow 和 NumPy 的解释器。普通运行和编译直接用烘焙资产。
5. 授权说明见 [Licenses](Licenses/使用说明.txt)。4 首地区配乐、4 套合奏编曲和 28 种交互音效由本项目合成。[发行页](https://github.com/1205240810/boba-buds/releases/tag/v3.1.0) 另附实机预览和 SHA-256 校验值。

## 项目与素材

[第三方许可](Licenses/使用说明.txt) 包含引擎、物理库、字体及运行时声明。此仓库公开供查看和反馈，未为原创代码、角色、音乐或模型另行授予开源许可。反馈联机问题时请附上双方版本、关卡、游玩人数、复现步骤和发生现象，隐去邀请、地址、工牌文件和个人存档。
