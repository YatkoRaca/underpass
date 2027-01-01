// Underpass - Copyright (c) 2026-2027 YatkoRaca - https://github.com/YatkoRaca/UnderPass
// Free to use. You are welcome to share the official package and to read the code.
// Please do not sell it, present it as your own work, or remove or replace the owner's name or donation link. Terms: LICENSE

const { execFile } = require('child_process'), fs = require('fs'), [A, B] = process.argv.slice(2), CURL = 'C:\\Windows\\System32\\curl.exe';
const W = ms => new Promise(r => setTimeout(r, ms)), read = f => { try { return fs.readFileSync(f, 'utf8'); } catch { return ''; } };
async function wait(f, s, ms = 9000) { const t = Date.now(); while (Date.now() - t < ms) { if (read(f + '.reply').startsWith(s)) return Date.now() - t; await W(50); } return -1; }
const reach = () => new Promise(r => execFile(CURL, ['-s', '-o', 'NUL', '-m', '4', 'https://discord.com/'], e => r(e ? 'not reached' : 'reached')));
const driver = () => new Promise(r => execFile('sc.exe', ['query', 'WinDivert'], (e, o) => r((/STATE\s+:\s+\d+\s+(\w+)/.exec(o) || [0, 'none'])[1])));
(async () => {
  try {
    fs.writeFileSync(A, 'C:\\Windows\\System32\\where.exe'); fs.writeFileSync(B, CURL);
    console.log('both engines started', await wait(A, 'C:'), await wait(B, 'C:'), '| discord', await reach());
    fs.writeFileSync(A, 'finish'); console.log('first one closed in', await wait(A, 'done'), 'ms | driver', await driver());
    fs.writeFileSync(B, 'C:\\Windows\\System32\\where.exe'); await wait(B, 'C:\\Windows\\System32\\where'); fs.writeFileSync(B, CURL); await wait(B, CURL);
    console.log('second one still works: discord', await reach());
  } finally { fs.writeFileSync(A, 'finish'); fs.writeFileSync(B, 'finish'); console.log('second one closed in', await wait(B, 'done'), 'ms | driver', await driver()); }
})();
