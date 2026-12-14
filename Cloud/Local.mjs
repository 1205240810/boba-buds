// Loopback test uses the exact module deployed to Tencent. No certificates or live access.
import { createServer } from 'node:http'
import { spawn } from 'node:child_process'
import { once } from 'node:events'
import { fileURLToPath } from 'node:url'
import { teaRelay } from './tea.js'

const relay=teaRelay(), server=createServer((req,res)=>res.writeHead(404).end())
server.on('upgrade',(req,socket,head)=>{
  if (req.url!=='/live') return socket.destroy()
  relay.upgrade(req,socket,head)
})
try {
  server.listen(0,'127.0.0.1')
  await once(server,'listening')
  const url='ws://127.0.0.1:'+server.address().port+'/live'
  const child=spawn('dotnet',['run','--project','Checks','--no-restore','--','cloud',url],{
    windowsHide:true,stdio:'inherit',cwd:fileURLToPath(new URL('../',import.meta.url))})
  const [code]=await once(child,'exit')
  process.exitCode=code??1
} finally { relay.close(); server.close() }
