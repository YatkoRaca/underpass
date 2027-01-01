// Underpass - Copyright (c) 2026-2027 YatkoRaca - https://github.com/YatkoRaca/UnderPass
// Free to use. You are welcome to share the official package and to read the code.
// Please do not sell it, present it as your own work, or remove or replace the owner's name or donation link. Terms: LICENSE

const tls = require('tls');
const one = h => new Promise(r => {
  const t = Date.now();
  const s = tls.connect({ host: h, port: 443, servername: h, ecdhCurve: 'X25519MLKEM768:X25519', ALPNProtocols: ['http/1.1'], timeout: 8000 }, () => { r({ h, ms: Date.now() - t }); s.destroy(); });
  s.on('error', e => r({ h, error: e.code })); s.on('timeout', () => { r({ h, error: 'timeout' }); s.destroy(); });
});
(async () => {
  if (process.argv[2] === '--normal') {
    const out = [];
    for (const h of ['www.cloudflare.com', 'www.google.com']) {
      const l = []; for (let i = 0; i < 12; i++) l.push(await one(h));
      const ok = l.filter(x => !x.error).map(x => x.ms).sort((a, b) => a - b);
      out.push(`${h} ${ok.length}/12 median ${ok[ok.length >> 1]} ms max ${ok[ok.length - 1]} ms`);
    }
    return console.log(out.join(', '));
  }
  const r = await Promise.all(['discord.com', 'gateway.discord.gg', 'www.roblox.com'].map(one));
  console.log(r.map(x => x.h + ' ' + (x.error || 'OK')).join(', '));
})();
