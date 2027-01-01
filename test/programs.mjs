// Underpass - Copyright (c) 2026-2027 YatkoRaca - https://github.com/YatkoRaca/UnderPass
// Free to use. You are welcome to share the official package and to read the code.
// Please do not sell it, present it as your own work, or remove or replace the owner's name or donation link. Terms: LICENSE

import fs from 'node:fs';
import path from 'node:path';
import { execFile } from 'node:child_process';

const [file, tempDir] = process.argv.slice(2), pf = process.env.ProgramFiles, pf86 = process.env['ProgramFiles(x86)'], sys = process.env.SystemRoot + '\\System32\\';
const sites = ['discord.com', 'www.roblox.com'];
const run = (exe, arg, limit = 14000) => new Promise(r => execFile(exe, arg, { timeout: limit, windowsHide: true, maxBuffer: 1 << 26 }, (h, output) => r({ succeeded: !h, output: String(output) })));
let no = 0;
const browser = exe => async s => { const c = await run(exe, ['--headless=new', '--disable-gpu', '--no-first-run', '--user-data-dir=' + path.join(tempDir, 'p' + no++), '--dump-domTime', `https://${s}/`]); return c.output.length > 20000 && !/neterror|ERR_[A-Z_]+/.test(c.output.slice(0, 200000).match(/<body[^>]*>/)?.[0] ?? ''); };
const curl = exe => async s => { const c = await run(exe, ['-s', '-o', 'NUL', '-m', '9', '-w', '%{http_code} %{ssl_verify_result}', `https://${s}/`]); return c.succeeded && !c.output.startsWith('000') && c.output.trim().endsWith(' 0'); };
const programs = [
  ['Microsoft Edge', pf86 + '\\Microsoft\\Edge\\Application\\msedge.exe', browser],
  ['Brave', pf + '\\BraveSoftware\\Brave-Browser\\Application\\brave.exe', browser],
  ['curl (Windows Schannel)', sys + 'curl.exe', curl],
  ['Git curl (OpenSSL)', pf + '\\Git\\ucrt64\\bin\\curl.exe', curl],
  ['Node.js', process.execPath, exe => async s => (await run(exe, ['-e', `require('https').get('https://${s}/',{timeout:9000},r=>{r.resume();r.on('end',()=>process.exit(0))}).on('error',()=>process.exit(1)).on('timeout',()=>process.exit(1))`])).succeeded],
  ['PowerShell (.NET)', sys + 'WindowsPowerShell\\v1.0\\powershell.exe', exe => async s => (await run(exe, ['-NoProfile', '-Command', `[Net.ServicePointManager]::SecurityProtocol='Tls12'; try { $r=[Net.WebRequest]::Create('https://${s}/'); $r.Timeout=9000; $r.GetResponse().Close(); exit 0 } catch { if ($_.Exception.InnerException.Response) { exit 0 }; exit 1 }`])).succeeded],
].filter(p => fs.existsSync(p[1]));

const wait = ms => new Promise(r => setTimeout(r, ms));
async function apply(l) {
  const s = l.join('|') || '|'; fs.writeFileSync(file, s);
  for (let i = 0; i < 100; i++) { await wait(50); let c = ''; try { c = fs.readFileSync(file + '.reply', 'utf8'); } catch { } if (c === s) return; if (c.startsWith('ERROR') || c === 'done') throw new Error(c.slice(0, 300)); }
  throw new Error('engine did not reply');
}
let failures = 0;
async function round(label, isOn) {
  await apply(programs.filter(p => isOn(p[0])).map(p => p[1])); await wait(300);
  const s = await Promise.all(programs.map(async ([n, exe, make]) => { const expected = !!isOn(n), r = await Promise.all(sites.map(make(exe))); const ok = r.every(x => x === expected); if (!ok) failures++; return `${ok ? 'passed' : 'FAILED'} ${n.padEnd(26)} ${expected ? 'selected  ' : 'unselected'} ${sites.map((x, i) => x + ' ' + (r[i] ? 'opened' : 'not opened')).join(', ')}`; }));
  console.log('== ' + label + '\n' + s.join('\n'));
}
try {
  await round('all off', () => false);
  await round('all on', () => true);
  await round('only Edge on', n => n === 'Microsoft Edge');
  await round('all off again', () => false);
} finally { fs.writeFileSync(file, 'finish'); }
console.log(failures ? failures + ' CHECKS FAILED' : 'ALL PASSED'); process.exit(failures ? 1 : 0);
