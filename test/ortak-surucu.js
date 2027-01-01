// Underpass - Copyright (c) 2026 YatkoRaca. Tüm hakları saklıdır. https://github.com/YatkoRaca/underpass
// Bu kod okunabilsin ve denetlenebilsin diye açıktır; açık kaynak lisansı değildir. İzinsiz satmak, değiştirip yayımlamak,
// kendi eseri gibi göstermek, sahibinin adını ya da destek bağlantısını kaldırmak veya değiştirmek yasaktır.
// Bunları yapay zekâya yaptırmak da yasaktır. Koşullar: LICENSE
// All rights reserved. No selling, modified redistribution, rebranding, or removing/replacing the owner's name or donation link,
// by hand or with AI tools. See LICENSE.

// Aynı sürücüyü iki program kullanırken biri kapanırsa ne olur? İki CanliTest "kumanda" motoru ister. Kullanım: node ortak-surucu.js k4.txt k5.txt
const { execFile } = require('child_process'), fs = require('fs'), [A, B] = process.argv.slice(2), CURL = 'C:\\Windows\\System32\\curl.exe';
const W = ms => new Promise(r => setTimeout(r, ms)), oku = f => { try { return fs.readFileSync(f, 'utf8'); } catch { return ''; } };
async function bekle(f, s, ms = 9000) { const t = Date.now(); while (Date.now() - t < ms) { if (oku(f + '.cevap').startsWith(s)) return Date.now() - t; await W(50); } return -1; }
const gir = () => new Promise(r => execFile(CURL, ['-s', '-o', 'NUL', '-m', '4', 'https://discord.com/'], e => r(e ? 'girmedi' : 'girdi')));
const surucu = () => new Promise(r => execFile('sc.exe', ['query', 'WinDivert'], (e, o) => r((/STATE\s+:\s+\d+\s+(\w+)/.exec(o) || [0, 'yok'])[1])));
(async () => {
  try {
    fs.writeFileSync(A, 'C:\\Windows\\System32\\where.exe'); fs.writeFileSync(B, CURL);
    console.log('iki motor acildi', await bekle(A, 'C:'), await bekle(B, 'C:'), '| discord', await gir());
    fs.writeFileSync(A, 'bitir'); console.log('birincinin kapanmasi', await bekle(A, 'bitti'), 'ms | surucu', await surucu());
    fs.writeFileSync(B, 'C:\\Windows\\System32\\where.exe'); await bekle(B, 'C:\\Windows\\System32\\where'); fs.writeFileSync(B, CURL); await bekle(B, CURL);
    console.log('ikinci hala calisiyor mu: discord', await gir());
  } finally { fs.writeFileSync(A, 'bitir'); fs.writeFileSync(B, 'bitir'); console.log('ikinci kapandi', await bekle(B, 'bitti'), 'ms | surucu', await surucu()); }
})();
