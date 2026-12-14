// Independent transport for the C# game. No Sunny game objects, credentials,
// player data or global lobby are shared. All game state lives on the host device.
import { randomInt } from 'node:crypto'
import { WebSocket, WebSocketServer } from 'ws'
export const teaProtocol = 'boba-islands-v3'
const alphabet = '23456789ABCDEFGHJKMNPQRSTUVWXYZ'
const makeCode = () => Array.from({length:8}, () => alphabet[randomInt(alphabet.length)]).join('')

export function teaRelay() {
  const sockets = new WebSocketServer({noServer:true,maxPayload:4096,perMessageDeflate:false})
  const rooms = new Map()
  function send(ws, data) {
    if (!ws || ws.readyState !== WebSocket.OPEN) return
    if (ws.bufferedAmount > 256 * 1024) { ws.terminate(); return }
    ws.send(data, {binary:true})
  }
  const tell = (ws, op, id) => send(ws, Buffer.from([op, id]))
  function reject(ws, reason) {
    tell(ws, 5, reason)
    ws.close(1000)
  }
  function drop(ws) {
    const r = ws.room
    if (!r) return
    ws.room = null
    if (r.host === ws) {
      rooms.delete(r.code)
      for (const child of r.peers.values()) {
        child.room = null
        reject(child, 3)
      }
      r.peers.clear()
    } else if (r.peers.get(ws.slot) === ws) {
      r.peers.delete(ws.slot)
      tell(r.host, 4, ws.slot)
    }
  }
  function enter(ws, msg) {
    if (msg.length === 1 && msg[0] === 1) {
      if (rooms.size >= 6) return reject(ws, 4)
      let code = makeCode()
      while (rooms.has(code)) code = makeCode()
      const room = {host: ws, code, next:0, peers:new Map()}
      rooms.set(code, room)
      ws.room = room
      send(ws, Buffer.from([1, ...Buffer.from(code, 'ascii')]))
      return
    }
    if (msg.length !== 9 || msg[0] !== 2) return reject(ws, 5)
    const code = msg.subarray(1).toString('latin1')
    const r = rooms.get(code)
    if (!r || r.host.readyState !== WebSocket.OPEN) return reject(ws, 1)
    if (r.peers.size >= 3) return reject(ws, 2)
    do { r.next = r.next % 254 + 1 } while (r.peers.has(r.next))
    ws.slot = r.next
    ws.room = r
    r.peers.set(ws.slot, ws)
    tell(r.host, 3, ws.slot)
    tell(ws, 2, ws.slot)
  }
  sockets.on('connection', ws => {
    ws.since = ws.lastPong = ws.bucket = Date.now()
    ws.count = ws.bytes = 0
    ws.on('pong', () => { ws.lastPong = Date.now() })
    ws.on('close', () => drop(ws))
    ws.on('error', () => ws.terminate())
    ws.on('message', (msg, binary) => {
      if (ws.readyState !== WebSocket.OPEN) return
      if (!binary || !msg.length) return reject(ws, 5)
      const now = Date.now()
      if (now - ws.bucket >= 1000) { ws.bucket = now; ws.count = ws.bytes = 0 }
      const r = ws.room, host = r?.host === ws
      ws.bytes += msg.length
      if (++ws.count > (host ? 180 : 85) || ws.bytes > (host ? 480000 : 16000)) return ws.terminate()
      if (!r) return enter(ws, msg)
      if (host && msg[0] === 32 && msg.length === 2) {
        r.peers.get(msg[1])?.close(1000)
        return
      }
      // Check the game marker, frame direction and upstream bound before forwarding.
      if (msg[0] !== 16 || msg.length < 7 || msg.readUInt32LE(2) !== 0x4255420c) return reject(ws, 5)
      if (host) {
        if (![2,4,5,6].includes(msg[6])) return reject(ws, 5)
        send(r.peers.get(msg[1]), msg)
      } else {
        if (msg[1] !== 0 || msg.length > 196 || ![1,3,7].includes(msg[6])) return reject(ws, 5)
        msg[1] = ws.slot
        send(r.host, msg)
      }
    })
  })
  const pulse = setInterval(() => {
    const now = Date.now()
    for (const ws of sockets.clients) {
      if (now - ws.lastPong > 21000 || (!ws.room && now - ws.since > 8000)) ws.terminate()
      else if (ws.readyState === WebSocket.OPEN) ws.ping()
    }
  }, 5000)
  pulse.unref()
  return {
    get size() { return rooms.size },
    get active() { return [...rooms.values()].reduce((n, r) => n + 1 + r.peers.size, 0) },
    upgrade(req, socket, head) {
      if (sockets.clients.size >= 24 || req.headers['sec-websocket-protocol'] !== teaProtocol) return socket.destroy()
      sockets.handleUpgrade(req, socket, head, ws => sockets.emit('connection', ws, req))
    },
    close() {
      clearInterval(pulse)
      for (const ws of sockets.clients) ws.terminate()
      sockets.close()
    }
  }
}
