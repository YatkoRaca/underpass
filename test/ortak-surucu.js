// Underpass - Copyright (c) 2026-2027 YatkoRaca - https://github.com/YatkoRaca/UnderPass
// Ücretsizdir. Dilediğiniz gibi kullanabilir, resmi paketi paylaşabilir ve kodu inceleyebilirsiniz.
// Satılması, başkasının eseri gibi gösterilmesi, sahibinin adının ya da destek bağlantısının kaldırılması veya değiştirilmesi yasaktır. Koşullar: LICENSE
// Free to use. You are welcome to share the official package and to read the code.
// Please do not sell it, present it as your own work, or remove or replace the owner's name or donation link. Terms: LICENSE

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
