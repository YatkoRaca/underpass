// Underpass - Copyright (c) 2026-2027 YatkoRaca - https://github.com/YatkoRaca/UnderPass
// Free to use. You are welcome to share the official package and to read the code.
// Please do not sell it, present it as your own work, or remove or replace the owner's name or donation link. Terms: LICENSE

const { spawn, execFile } = require('child_process'), fs = require('fs'), os = require('os'), path = require('path'), tls = require('tls');
const W = ms => new Promise(r => setTimeout(r, ms)), K = process.argv[2];
const BRAVE = 'C:\\Program Files\\BraveSoftware\\Brave-Browser\\Application\\brave.exe';
async function apply(s) { fs.writeFileSync(K, s); for (let i = 0; i < 100; i++) { await W(50); try { const c = fs.readFileSync(K + '.reply', 'utf8'); if (c === s) return; if (c.startsWith('ERROR')) throw Error(c); } catch (e) { if (e.message.startsWith('ERROR')) throw e; } } throw Error('engine did not reply'); }
(async () => {
  const prof = fs.mkdtempSync(path.join(os.tmpdir(), 'underpass-brave-'));
  await apply(BRAVE);
  const p = spawn(BRAVE, ['--headless=new', '--disable-gpu', '--no-first-run', '--remote-debugging-port=0', '--user-data-dir=' + prof,
    '--host-resolver-rules=MAP example.com 162.159.137.232', 'about:blank'], { stdio: 'ignore' });
  let exitCode = 0;
  try {
    let l; for (let i = 0; i < 60 && !l; i++) { await W(250); try { l = fs.readFileSync(prof + '/DevToolsActivePort', 'utf8').trim().split('\n'); } catch { } }
    const ws = new WebSocket(`ws://127.0.0.1:${l[0]}${l[1]}`); await new Promise(r => ws.onopen = r);
    let id = 0; const b = {}; ws.onmessage = m => { const d = JSON.parse(m.data); if (d.id && b[d.id]) b[d.id](d.result || { errorText: JSON.stringify(d.error) }); };
    const c = (method, params = {}, sessionId) => Promise.race([new Promise(r => { b[++id] = r; ws.send(JSON.stringify({ id, method, params, sessionId })); }), W(10000).then(() => ({ errorText: 'timeout' }))]);
    const visit = async u => {
      const { browserContextId } = await c('Target.createBrowserContext'), { targetId } = await c('Target.createTarget', { url: 'about:blank', browserContextId });
      const { sessionId } = await c('Target.attachToTarget', { targetId, flatten: true });
      const n = await c('Page.navigate', { url: u }, sessionId); await c('Target.disposeBrowserContext', { browserContextId });
      const e = n.errorText || ''; return !e || e.includes('HTTP_RESPONSE_CODE') || e.includes('CERT') ? 'reached' : e.replace('net::ERR_', '');
    };
    const round = async (label, count) => { for (const u of ['https://discord.com/robots.txt', 'https://www.roblox.com/robots.txt', 'https://gateway.discord.gg/', 'https://example.com/']) {
      const s = {}; for (let i = 0; i < count; i += 4) for (const r of await Promise.all([0, 1, 2, 3].map(() => visit(u)))) s[r] = (s[r] || 0) + 1;
      console.log(label, new URL(u).host.padEnd(20), JSON.stringify(s)); } };
    await round('selected  ', 12);
    await apply(process.execPath); await round('unselected', 20);
    await apply(BRAVE); await round('selected again', 4);
    await apply(BRAVE + '|' + process.execPath);
    const open = h => new Promise(r => { const s = tls.connect({ host: h, port: 443, servername: h }, () => r(s)); s.on('error', e => { s.last = s.last || e.code; r(s); }); s.on('close', () => s.last = s.last || 'closed'); });
    const [d, g] = await Promise.all([open('discord.com'), open('www.google.com')]);
    const before = [d.last, g.last]; await apply(BRAVE); await W(500);
    console.log('open connection after unselecting: discord', before[0] || 'connected', '->', d.last || 'STILL CONNECTED', '| google', before[1] || 'connected', '->', g.last || 'connected');
    d.destroy(); g.destroy();
    await c('Browser.close');
  } catch (e) { console.log('ERROR', e.message); exitCode = 1; } finally { fs.writeFileSync(K, 'finish'); p.kill(); }
  for (let i = 0; i < 60; i++) { await W(100); if (fs.readFileSync(K + '.reply', 'utf8') === 'done') break; }
  execFile('curl.exe', ['-s', '-o', 'NUL', '-m', '5', 'https://discord.com/'], e => { console.log('discord after the engine stops:', e ? 'blocked (expected)' : 'OPENED'); process.exit(exitCode); });
})();
