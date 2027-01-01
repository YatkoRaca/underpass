// Underpass - Copyright (c) 2026 YatkoRaca. Tüm hakları saklıdır. https://github.com/YatkoRaca/underpass
// Bu kod okunabilsin ve denetlenebilsin diye açıktır; açık kaynak lisansı değildir. İzinsiz satmak, değiştirip yayımlamak,
// kendi eseri gibi göstermek, sahibinin adını ya da destek bağlantısını kaldırmak veya değiştirmek yasaktır.
// Bunları yapay zekâya yaptırmak da yasaktır. Koşullar: LICENSE
// All rights reserved. No selling, modified redistribution, rebranding, or removing/replacing the owner's name or donation link,
// by hand or with AI tools. See LICENSE.

// Brave gibi büyük (kuantum anahtarlı, iki pakete yayılan) ClientHello gönderir.
// --normal: engelsiz sitelere arka arkaya bağlanıp el sıkışma süresini ölçer.
const tls = require('tls');
const bir = h => new Promise(r => {
  const t = Date.now();
  const s = tls.connect({ host: h, port: 443, servername: h, ecdhCurve: 'X25519MLKEM768:X25519', ALPNProtocols: ['http/1.1'], timeout: 8000 }, () => { r({ h, ms: Date.now() - t }); s.destroy(); });
  s.on('error', e => r({ h, hata: e.code })); s.on('timeout', () => { r({ h, hata: 'zaman asimi' }); s.destroy(); });
});
(async () => {
  if (process.argv[2] === '--normal') {
    const out = [];
    for (const h of ['www.cloudflare.com', 'www.google.com']) {
      const l = []; for (let i = 0; i < 12; i++) l.push(await bir(h));
      const ok = l.filter(x => !x.hata).map(x => x.ms).sort((a, b) => a - b);
      out.push(`${h} ${ok.length}/12 ortanca ${ok[ok.length >> 1]} ms en cok ${ok[ok.length - 1]} ms`);
    }
    return console.log(out.join(', '));
  }
  const r = await Promise.all(['discord.com', 'gateway.discord.gg', 'www.roblox.com'].map(bir));
  console.log(r.map(x => x.h + ' ' + (x.hata || 'OK')).join(', '));
})();
