const http = require('http');
const fs = require('fs');
const path = require('path');
const { spawn } = require('child_process');
const readline = require('readline');
const executable = process.env.DOTNET || 'dotnet';
const assembly = process.env.GAME_DLL || path.join(__dirname, '../Platformer/bin/Release/net8.0/Platformer.dll');
const game = spawn(executable, [assembly], { stdio: ['pipe', 'pipe', 'inherit'] });
let state = '{}';
let input = { left: false, right: false, jump: false, dash: false, restart: false, retry: false };
let lastInput = Date.now();
let busy = false;
readline.createInterface({ input: game.stdout }).on('line', line => { state = line; busy = false; });
setInterval(() => {
  if (Date.now() - lastInput > 500) input = { left: false, right: false, jump: false, dash: false, restart: false, retry: false };
  if (!busy && game.exitCode === null) {
    busy = true;
    game.stdin.write(JSON.stringify(input) + '\n');
    input.restart = false;
    input.retry = false;
  }
}, 1000 / 60);
http.createServer((req, res) => {
  if (req.method === 'GET' && req.url === '/') {
    res.writeHead(200, { 'Content-Type': 'text/html; charset=utf-8' });
    return fs.createReadStream(path.join(__dirname, 'index.html')).pipe(res);
  }
  if (req.method === 'GET' && req.url === '/state') {
    res.writeHead(200, { 'Content-Type': 'application/json', 'Cache-Control': 'no-store' });
    return res.end(state);
  }
  if (req.method === 'POST' && req.url === '/input') {
    let body = '';
    req.on('data', chunk => { body += chunk; if (body.length > 1000) req.destroy(); });
    req.on('end', () => {
      try {
        const next = JSON.parse(body);
        input = { left: next.left === true, right: next.right === true, jump: next.jump === true, dash: next.dash === true, restart: next.restart === true || input.restart, retry: next.retry === true || input.retry };
        lastInput = Date.now();
        res.end('ok');
      } catch { res.writeHead(400); res.end(); }
    });
    return;
  }
  res.writeHead(404); res.end();
}).listen(18764, '127.0.0.1', () => console.log('http://127.0.0.1:18764'));
