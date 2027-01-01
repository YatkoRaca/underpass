// Underpass - Copyright (c) 2026 YatkoRaca. Tüm hakları saklıdır. https://github.com/YatkoRaca/underpass
// Bu kod okunabilsin ve denetlenebilsin diye açıktır; açık kaynak lisansı değildir. İzinsiz satmak, değiştirip yayımlamak,
// kendi eseri gibi göstermek, sahibinin adını ya da destek bağlantısını kaldırmak veya değiştirmek yasaktır.
// Bunları yapay zekâya yaptırmak da yasaktır. Koşullar: LICENSE
// All rights reserved. No selling, modified redistribution, rebranding, or removing/replacing the owner's name or donation link,
// by hand or with AI tools. See LICENSE.

// Farklı türden programlar tikle açılıp kapanıyor mu? Gerçek sürücü ve gerçek bağlantıyla dener, yaklaşık 1 dakika sürer.
// Önce yönetici olarak: CanliTest.exe kumanda <dosya>   Sonra: node test/cesit.mjs <dosya> <geçici klasör>
// Açık bir Underpass, GoodbyeDPI ya da zapret varken sonuç yanıltır.
import fs from 'node:fs';
import path from 'node:path';
import { execFile } from 'node:child_process';

const [dosya, gecici] = process.argv.slice(2), pf = process.env.ProgramFiles, pf86 = process.env['ProgramFiles(x86)'], sys = process.env.SystemRoot + '\\System32\\';
const siteler = ['discord.com', 'www.roblox.com'];
const calis = (exe, arg, sure = 14000) => new Promise(r => execFile(exe, arg, { timeout: sure, windowsHide: true, maxBuffer: 1 << 26 }, (h, cikti) => r({ tamam: !h, cikti: String(cikti) })));
let no = 0;
// Tarayıcı, sayfanın kendi içeriğini getirebildiyse geçmiş sayılır; hata sayfasında bu adres yoktur.
const tarayici = exe => async s => { const c = await calis(exe, ['--headless=new', '--disable-gpu', '--no-first-run', '--user-data-dir=' + path.join(gecici, 'p' + no++), '--dump-dom', `https://${s}/`]); return c.cikti.length > 20000 && !/neterror|ERR_[A-Z_]+/.test(c.cikti.slice(0, 200000).match(/<body[^>]*>/)?.[0] ?? ''); };
const curl = exe => async s => { const c = await calis(exe, ['-s', '-o', 'NUL', '-m', '9', '-w', '%{http_code} %{ssl_verify_result}', `https://${s}/`]); return c.tamam && !c.cikti.startsWith('000') && c.cikti.trim().endsWith(' 0'); };
const programlar = [
  ['Microsoft Edge', pf86 + '\\Microsoft\\Edge\\Application\\msedge.exe', tarayici],
  ['Brave', pf + '\\BraveSoftware\\Brave-Browser\\Application\\brave.exe', tarayici],
  ['curl (Windows altyapısı)', sys + 'curl.exe', curl],
  ['Git curl (OpenSSL)', pf + '\\Git\\ucrt64\\bin\\curl.exe', curl],
  ['Node.js', process.execPath, exe => async s => (await calis(exe, ['-e', `require('https').get('https://${s}/',{timeout:9000},r=>{r.resume();r.on('end',()=>process.exit(0))}).on('error',()=>process.exit(1)).on('timeout',()=>process.exit(1))`])).tamam],
  ['PowerShell (.NET)', sys + 'WindowsPowerShell\\v1.0\\powershell.exe', exe => async s => (await calis(exe, ['-NoProfile', '-Command', `[Net.ServicePointManager]::SecurityProtocol='Tls12'; try { $r=[Net.WebRequest]::Create('https://${s}/'); $r.Timeout=9000; $r.GetResponse().Close(); exit 0 } catch { if ($_.Exception.InnerException.Response) { exit 0 }; exit 1 }`])).tamam],
].filter(p => fs.existsSync(p[1]));

const bekle = ms => new Promise(r => setTimeout(r, ms));
async function ayarla(l) {
  const s = l.join('|') || '|'; fs.writeFileSync(dosya, s);
  for (let i = 0; i < 100; i++) { await bekle(50); let c = ''; try { c = fs.readFileSync(dosya + '.cevap', 'utf8'); } catch { } if (c === s) return; if (c.startsWith('HATA') || c === 'bitti') throw new Error(c.slice(0, 300)); }
  throw new Error('motor cevap vermedi');
}
let hata = 0;
async function tur(ad, acikOlan) {
  await ayarla(programlar.filter(p => acikOlan(p[0])).map(p => p[1])); await bekle(300);
  const s = await Promise.all(programlar.map(async ([n, exe, yap]) => { const beklenen = !!acikOlan(n), r = await Promise.all(siteler.map(yap(exe))); const ok = r.every(x => x === beklenen); if (!ok) hata++; return `${ok ? 'gecti ' : 'KALDI '} ${n.padEnd(26)} ${beklenen ? 'tik acik  ' : 'tik kapali'} ${siteler.map((x, i) => x + ' ' + (r[i] ? 'acildi' : 'acilmadi')).join(', ')}`; }));
  console.log('== ' + ad + '\n' + s.join('\n'));
}
try {
  await tur('hepsi kapalı', () => false);
  await tur('hepsi açık', () => true);
  await tur('yalnız Edge açık', n => n === 'Microsoft Edge');
  await tur('yeniden kapalı', () => false);
} finally { fs.writeFileSync(dosya, 'bitir'); }
console.log(hata ? hata + ' DENEME KALDI' : 'TAMAM'); process.exit(hata ? 1 : 0);
