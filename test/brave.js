// Underpass - Copyright (c) 2026 YatkoRaca. Tüm hakları saklıdır. https://github.com/YatkoRaca/underpass
// Bu kod okunabilsin ve denetlenebilsin diye açıktır; açık kaynak lisansı değildir. İzinsiz satmak, değiştirip yayımlamak,
// kendi eseri gibi göstermek, sahibinin adını ya da destek bağlantısını kaldırmak veya değiştirmek yasaktır.
// Bunları yapay zekâya yaptırmak da yasaktır. Koşullar: LICENSE
// All rights reserved. No selling, modified redistribution, rebranding, or removing/replacing the owner's name or donation link,
// by hand or with AI tools. See LICENSE.

// Gerçek Brave'i (boş profil, görünmez) CanliTest'in "kumanda" motoruyla, tik açık ve kapalıyken dener.
// Kullanım: node brave.js kumanda.txt
const { spawn, execFile } = require('child_process'), fs = require('fs'), os = require('os'), path = require('path'), tls = require('tls');
const W = ms => new Promise(r => setTimeout(r, ms)), K = process.argv[2];
const BRAVE = 'C:\\Program Files\\BraveSoftware\\Brave-Browser\\Application\\brave.exe';
async function ayarla(s) { fs.writeFileSync(K, s); for (let i = 0; i < 100; i++) { await W(50); try { const c = fs.readFileSync(K + '.cevap', 'utf8'); if (c === s) return; if (c.startsWith('HATA')) throw Error(c); } catch (e) { if (e.message.startsWith('HATA')) throw e; } } throw Error('motor cevap vermedi'); }
(async () => {
  const prof = fs.mkdtempSync(path.join(os.tmpdir(), 'underpass-brave-'));
  await ayarla(BRAVE);
  const p = spawn(BRAVE, ['--headless=new', '--disable-gpu', '--no-first-run', '--remote-debugging-port=0', '--user-data-dir=' + prof,
    '--host-resolver-rules=MAP example.com 162.159.137.232', 'about:blank'], { stdio: 'ignore' });
  let bitis = 0;
  try {
    let l; for (let i = 0; i < 60 && !l; i++) { await W(250); try { l = fs.readFileSync(prof + '/DevToolsActivePort', 'utf8').trim().split('\n'); } catch { } }
    const ws = new WebSocket(`ws://127.0.0.1:${l[0]}${l[1]}`); await new Promise(r => ws.onopen = r);
    let id = 0; const b = {}; ws.onmessage = m => { const d = JSON.parse(m.data); if (d.id && b[d.id]) b[d.id](d.result || { errorText: JSON.stringify(d.error) }); };
    const c = (method, params = {}, sessionId) => Promise.race([new Promise(r => { b[++id] = r; ws.send(JSON.stringify({ id, method, params, sessionId })); }), W(10000).then(() => ({ errorText: 'zaman asimi' }))]);
    const dene = async u => { // her deneme ayrı, boş bağlantı havuzu
      const { browserContextId } = await c('Target.createBrowserContext'), { targetId } = await c('Target.createTarget', { url: 'about:blank', browserContextId });
      const { sessionId } = await c('Target.attachToTarget', { targetId, flatten: true });
      const n = await c('Page.navigate', { url: u }, sessionId); await c('Target.disposeBrowserContext', { browserContextId });
      const e = n.errorText || ''; return !e || e.includes('HTTP_RESPONSE_CODE') || e.includes('CERT') ? 'girdi' : e.replace('net::ERR_', '');
    };
    const tur = async (ad, adet) => { for (const u of ['https://discord.com/robots.txt', 'https://www.roblox.com/robots.txt', 'https://gateway.discord.gg/', 'https://example.com/']) {
      const s = {}; for (let i = 0; i < adet; i += 4) for (const r of await Promise.all([0, 1, 2, 3].map(() => dene(u)))) s[r] = (s[r] || 0) + 1;
      console.log(ad, new URL(u).host.padEnd(20), JSON.stringify(s)); } };
    await tur('tik ACIK  ', 12);
    await ayarla(process.execPath); await tur('tik KAPALI', 20);
    await ayarla(BRAVE); await tur('tekrar ACIK', 4);
    // açık bağlantı tik kapanınca kesiliyor mu
    await ayarla(BRAVE + '|' + process.execPath);
    const acik = h => new Promise(r => { const s = tls.connect({ host: h, port: 443, servername: h }, () => r(s)); s.on('error', e => { s.son = s.son || e.code; r(s); }); s.on('close', () => s.son = s.son || 'kapandi'); });
    const [d, g] = await Promise.all([acik('discord.com'), acik('www.google.com')]);
    const once = [d.son, g.son]; await ayarla(BRAVE); await W(500);
    console.log('acik baglanti, tik kapaninca: discord', once[0] || 'bagli', '->', d.son || 'HALA BAGLI', '| google', once[1] || 'bagli', '->', g.son || 'bagli');
    d.destroy(); g.destroy();
    await c('Browser.close');
  } catch (e) { console.log('HATA', e.message); bitis = 1; } finally { fs.writeFileSync(K, 'bitir'); p.kill(); }
  for (let i = 0; i < 60; i++) { await W(100); if (fs.readFileSync(K + '.cevap', 'utf8') === 'bitti') break; }
  execFile('curl.exe', ['-s', '-o', 'NUL', '-m', '5', 'https://discord.com/'], e => { console.log('motor kapaninca discord:', e ? 'engelli (normal)' : 'ACILDI'); process.exit(bitis); });
})();
