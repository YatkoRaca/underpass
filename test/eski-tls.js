// Underpass - Copyright (c) 2026 YatkoRaca. Tüm hakları saklıdır. https://github.com/YatkoRaca/underpass
// Bu kod okunabilsin ve denetlenebilsin diye açıktır; açık kaynak lisansı değildir. İzinsiz satmak, değiştirip yayımlamak,
// kendi eseri gibi göstermek, sahibinin adını ya da destek bağlantısını kaldırmak veya değiştirmek yasaktır.
// Bunları yapay zekâya yaptırmak da yasaktır. Koşullar: LICENSE
// All rights reserved. No selling, modified redistribution, rebranding, or removing/replacing the owner's name or donation link,
// by hand or with AI tools. See LICENSE.

// curl.exe listedeyken engelli siteleri TLS 1.2 (Discord güncelleyicisi gibi) ve 1.3 ile dener. Kullanım: node eski-tls.js kumanda.txt
const { execFile } = require('child_process'), fs = require('fs'), K = process.argv[2], CURL = 'C:\\Windows\\System32\\curl.exe';
const W = ms => new Promise(r => setTimeout(r, ms));
async function ayarla(s) { fs.writeFileSync(K, s); for (let i = 0; i < 100; i++) { await W(50); try { if (fs.readFileSync(K + '.cevap', 'utf8') === s) return; } catch { } } throw Error('motor cevap vermedi'); }
const bir = (u, a) => new Promise(r => execFile(CURL, ['-s', '-o', 'NUL', '-m', '4', ...a, '-w', '%{time_appconnect}', u], (e, o) => r(e ? 0 : Math.round(1000 * parseFloat(o)))));
const TUR = { 'TLS 1.2': ['--tls-max', '1.2'], 'TLS 1.3': ['--tlsv1.3'], 'kendi DNS (1.2)': ['--tls-max', '1.2', '--doh-url', 'https://1.1.1.1/dns-query'] };
(async () => {
  try {
    await ayarla(CURL);
    for (const ad in TUR) {
      const s = await Promise.all(['updates.discord.com', 'discord.com', 'gateway.discord.gg', 'www.roblox.com', 'example.com'].map(async h => {
        const l = []; for (let i = 0; i < 5; i++) l.push(...await Promise.all([0, 1].map(() => bir('https://' + h + '/', TUR[ad]))));
        const ok = l.filter(x => x).sort((a, b) => a - b); return `${h} ${ok.length}/10${ok.length ? ' ' + ok[ok.length >> 1] + 'ms' : ''}`;
      }));
      console.log(ad.padEnd(16), s.join(', '));
    }
  } catch (e) { console.log('HATA', e.message); } finally { fs.writeFileSync(K, 'bitir'); }
})();
