// Underpass - Copyright (c) 2026-2027 YatkoRaca - https://github.com/YatkoRaca/UnderPass
// Free to use. You are welcome to share the official package and to read the code.
// Please do not sell it, present it as your own work, or remove or replace the owner's name or donation link. Terms: LICENSE

const { execFile } = require('child_process'), fs = require('fs'), K = process.argv[2], CURL = 'C:\\Windows\\System32\\curl.exe';
const W = ms => new Promise(r => setTimeout(r, ms));
async function apply(s) { fs.writeFileSync(K, s); for (let i = 0; i < 100; i++) { await W(50); try { if (fs.readFileSync(K + '.reply', 'utf8') === s) return; } catch { } } throw Error('engine did not reply'); }
const one = (u, a) => new Promise(r => execFile(CURL, ['-s', '-o', 'NUL', '-m', '4', ...a, '-w', '%{time_appconnect}', u], (e, o) => r(e ? 0 : Math.round(1000 * parseFloat(o)))));
const KINDS = { 'TLS 1.2': ['--tls-max', '1.2'], 'TLS 1.3': ['--tlsv1.3'], 'own DNS (1.2)': ['--tls-max', '1.2', '--doh-url', 'https://1.1.1.1/dns-query'] };
(async () => {
  try {
    await apply(CURL);
    for (const label in KINDS) {
      const s = await Promise.all(['updates.discord.com', 'discord.com', 'gateway.discord.gg', 'www.roblox.com', 'example.com'].map(async h => {
        const l = []; for (let i = 0; i < 5; i++) l.push(...await Promise.all([0, 1].map(() => one('https://' + h + '/', KINDS[label]))));
        const ok = l.filter(x => x).sort((a, b) => a - b); return `${h} ${ok.length}/10${ok.length ? ' ' + ok[ok.length >> 1] + 'ms' : ''}`;
      }));
      console.log(label.padEnd(16), s.join(', '));
    }
  } catch (e) { console.log('ERROR', e.message); } finally { fs.writeFileSync(K, 'finish'); }
})();
