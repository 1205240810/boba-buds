// Boba Buds Islands — optional private TCP rendezvous for friends on different networks.
// Run on a machine you control. No account, save files, telemetry or external services.
'use strict';
const net = require('node:net');
const port = Number(process.argv[2] || 27529);
const hostname = process.argv[3] || '0.0.0.0';
if (!Number.isInteger(port) || port < 1 || port > 65535) throw Error('Invalid TCP port');
const rooms = new Map();
const server = net.createServer(socket => {
  let header = Buffer.alloc(0), owner, partner, started = false;
  socket.setNoDelay(true);
  socket.setTimeout(9000, () => socket.destroy());
  function unlink() {
    if (!owner) return;
    const queue = rooms.get(owner);
    if (!queue) return;
    const idx = queue.indexOf(socket);
    if (idx >= 0) queue.splice(idx, 1);
    if (queue.length === 0) rooms.delete(owner);
  }
  socket.on('error', () => socket.destroy());
  socket.once('close', () => { unlink(); if (partner) partner.destroy(); });
  function identify(chunk) {
    if (started) return;
    header = Buffer.concat([header,chunk]);
    const end = header.indexOf(10);
    if (end < 0) { if (header.length > 18) socket.destroy(); return; }
    const match = /^(HOST|JOIN) ([23456789ABCDEFGHJKMNPQRSTUVWXYZ]{8})$/.exec(header.toString('ascii',0,end));
    if (!match) return socket.destroy();
    const tail = header.subarray(end+1);
    started=true;socket.off('data', identify);
    const key=match[2];
    if (match[1] === 'HOST') {
      if (tail.length || (rooms.get(key)?.length ?? 0) >= 3) return socket.destroy();
      owner=key;
      if (!rooms.has(key)) rooms.set(key,[]);
      rooms.get(key).push(socket);
      socket.setTimeout(140000);
      socket.pause();
      // A pre-paired host sends nothing until receiving the player's hello.
      return;
    }
    const waiting=rooms.get(key);
    while (waiting?.length && waiting[0].destroyed) waiting.shift();
    if (!waiting?.length) return socket.end();
    partner=waiting.shift();
    if (!waiting.length) rooms.delete(key);
    socket.setTimeout(22000);partner.setTimeout(22000);
    partner.once('close',()=>socket.destroy());
    if (tail.length) partner.write(tail);
    socket.pipe(partner).pipe(socket);
  }
  socket.on('data',identify);
});
server.maxConnections=128;
server.on('error', e => {console.error('Boba relay:',e.message);process.exitCode=1;});
server.listen(port,hostname,()=>console.log('Boba relay listening on '+hostname+':'+port));
