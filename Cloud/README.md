# 奶茶店联机模块

游戏客户端通过 `wss://tscjj.com/sunny/live` 发起 WebSocket 连接，声明子协议 `boba-islands-v3`。公网加密入口由两款游戏共用。服务端在握手时将带有该子协议的连接交给 [tea.js](tea.js)。其他项目仍使用自己的连接池、房间和消息格式。

## 如何接入

1. 运行环境为 Node.js 和 `ws`。在宿主服务启动时创建一个 `teaRelay()` 实例。收到目标子协议的升级请求时只调用一次 `relay.upgrade(req, socket, head)`，然后返回。其他连接走游戏原有的分发逻辑。
2. `relay.size` 和 `relay.active` 用于查询房间和参与人数。奶茶店最多 6 间房，每间一位店长和三位伙伴，独立限制为 24 个套接字。结束服务时调用 `relay.close()`。
3. 房间码为随机八位字符。房间只在内存中存在，店长离线后销毁。服务检查帧方向、大小、速率和连接状态，转发二进制消息。具体玩法、身份校验、结算和存档由游戏内的店长端处理。工牌私钥不发往服务器。
4. 转发模块和 [C# 客户端](../Game/Core/Cloud.cs) 共用协议标记。调整消息布局时需同时复核 [Room.cs](../Game/Core/Room.cs)、帧长度和兼容策略。独立 TCP 中继见 [Relay](../Relay/说明.txt)。

## 在本机测试

在工程根目录准备 .NET 10 SDK、Node.js 和 npm 后运行以下命令。

```powershell
npm install --prefix Cloud --ignore-scripts
dotnet restore Checks
node Cloud/Local.mjs
```

[Local.mjs](Local.mjs) 绑定回环地址的临时端口，用同一份房间模块测试 4 个工牌、采购、来访、个人回礼、断线、重新开房、换序入场、暂存恢复和结算。看到 `CLOUD_OK` 即通过。此测试无需服务器权限。

## 自行托管

接入自有的 WSS 网关时，配对更新游戏的默认连接地址和客户端版本，在本机完成验证后再邀请伙伴。线上房间仅用于正常游戏。测试使用 `Local.mjs` 提供的回环地址。不要把私有密钥、证书或维护脚本提交到仓库。
