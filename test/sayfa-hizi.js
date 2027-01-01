// Underpass - Copyright (c) 2026 YatkoRaca. Tüm hakları saklıdır. https://github.com/YatkoRaca/underpass
// Bu kod okunabilsin ve denetlenebilsin diye açıktır; açık kaynak lisansı değildir. İzinsiz satmak, değiştirip yayımlamak,
// kendi eseri gibi göstermek, sahibinin adını ya da destek bağlantısını kaldırmak veya değiştirmek yasaktır.
// Bunları yapay zekâya yaptırmak da yasaktır. Koşullar: LICENSE
// All rights reserved. No selling, modified redistribution, rebranding, or removing/replacing the owner's name or donation link,
// by hand or with AI tools. See LICENSE.

// Gerçek Brave'de (boş profil) sayfa açılış süresi, tik kapalı ve açıkken. Kullanım: node sayfa-hizi.js kumanda.txt adres [adres...]
const {execFile,spawn}=require('child_process'),fs=require('fs'),os=require('os'),path=require('path');const K=process.argv[2],SITE=process.argv.slice(3);
const CURL='C:\\Windows\\System32\\curl.exe',BRAVE='C:\\Program Files\\BraveSoftware\\Brave-Browser\\Application\\brave.exe';const W=ms=>new Promise(r=>setTimeout(r,ms));
async function ayarla(s){fs.writeFileSync(K,s);for(let i=0;i<100;i++){await W(50);try{const c=fs.readFileSync(K+'.cevap','utf8');if(c===s)return;if(c.startsWith('HATA'))throw Error(c)}catch(e){if(e.message.startsWith('HATA'))throw e}}throw Error('cevap yok')}
const bir=u=>new Promise(r=>execFile(CURL,['-s','-o','NUL','-m','3','--tls-max','1.2','-w','%{time_appconnect}',u],(e,o)=>r(e?0:Math.round(1000*parseFloat(o)))));
(async()=>{let p;try{
 const prof=fs.mkdtempSync(path.join(os.tmpdir(),'underpass-brave-'));
 p=spawn(BRAVE,['--headless=new','--disable-gpu','--no-first-run','--remote-debugging-port=0','--user-data-dir='+prof,'about:blank'],{stdio:'ignore'});
 let l;for(let i=0;i<60&&!l;i++){await W(250);try{l=fs.readFileSync(prof+'/DevToolsActivePort','utf8').trim().split('\n')}catch{}}
 const ws=new WebSocket(`ws://127.0.0.1:${l[0]}${l[1]}`);await new Promise(r=>ws.onopen=r);let id=0;const b={},din=[];
 ws.onmessage=m=>{const d=JSON.parse(m.data);if(d.id)b[d.id]&&b[d.id](d.result||{});else for(const f of din)f(d)};
 const c=(method,params={},sessionId)=>Promise.race([new Promise(r=>{b[++id]=r;ws.send(JSON.stringify({id,method,params,sessionId}))}),W(14000).then(()=>({}))]);
 const sayfa=async(etiket,u)=>{const{browserContextId}=await c('Target.createBrowserContext'),{targetId}=await c('Target.createTarget',{url:'about:blank',browserContextId}),{sessionId}=await c('Target.attachToTarget',{targetId,flatten:true});
  const ses=new Set([sessionId]),ist={},yavas=[];let dom,yuk,n=0,hata={};const t0=Date.now();
  const ac=s=>{c('Network.enable',{},s);c('Target.setAutoAttach',{autoAttach:true,waitForDebuggerOnStart:false,flatten:true},s)};
  const f=d=>{if(!ses.has(d.sessionId))return;const q=d.params;
   if(d.method==='Target.attachedToTarget'){ses.add(q.sessionId);ac(q.sessionId)}
   if(d.method==='Page.domContentEventFired'&&d.sessionId===sessionId)dom=Date.now()-t0;if(d.method==='Page.loadEventFired'&&d.sessionId===sessionId)yuk=Date.now()-t0;
   if(d.method==='Network.requestWillBeSent')ist[q.requestId]={u:q.request.url,t:Date.now()};
   if(d.method==='Network.responseReceived'){n++;const t=q.response.timing,r=ist[q.requestId];if(r)r.ok=1;if(t&&r){const dns=t.dnsEnd-t.dnsStart,bag=t.sslStart>0?t.sslStart-t.connectStart:0,ssl=t.sslEnd-t.sslStart;if(dns>800||bag>800||ssl>800)yavas.push(new URL(r.u).host+` dns${dns|0} tcp${bag|0} tls${ssl|0}`)}}
   if(d.method==='Network.loadingFailed'){const r=ist[q.requestId];if(r&&!q.canceled&&!q.blockedReason){const k=new URL(r.u).host+' '+q.errorText.replace('net::ERR_','')+' ~'+Math.round((Date.now()-r.t)/100)/10+'s';hata[k]=1}if(r)r.ok=1}};
  din.push(f);await c('Page.enable',{},sessionId);ac(sessionId);c('Page.navigate',{url:u},sessionId);
  for(let i=0;i<120&&!yuk;i++)await W(100);await W(500);din.splice(din.indexOf(f),1);
  const bek=Object.values(ist).filter(r=>!r.ok&&r.u.startsWith('http')).map(r=>new URL(r.u).host);
  console.log(etiket,new URL(u).host.padEnd(20),'dom',dom,'yuklendi',yuk||'>12sn','istek',n,'| yavas:',[...new Set(yavas)].slice(0,6).join('; ')||'-','| hata:',Object.keys(hata).slice(0,6).join('; ')||'-','| bekleyen:',[...new Set(bek)].slice(0,6).join(' ')||'-');
  c('Target.disposeBrowserContext',{browserContextId})};
 for(const[e,x]of[['KAPALI','C:\\Windows\\System32\\where.exe'],['ACIK  ',BRAVE],['KAPALI','C:\\Windows\\System32\\where.exe'],['ACIK  ',BRAVE]]){await ayarla(x);await Promise.all(SITE.map(u=>sayfa(e,u)))}
 await c('Browser.close');
}catch(e){console.log('HATA',e.message)}finally{fs.writeFileSync(K,'bitir');if(p)p.kill()}setTimeout(()=>process.exit(0),1500)})();
