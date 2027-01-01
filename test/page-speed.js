// Underpass - Copyright (c) 2026-2027 YatkoRaca - https://github.com/YatkoRaca/UnderPass
// Free to use. You are welcome to share the official package and to read the code.
// Please do not sell it, present it as your own work, or remove or replace the owner's name or donation link. Terms: LICENSE

const {execFile,spawn}=require('child_process'),fs=require('fs'),os=require('os'),path=require('path');const K=process.argv[2],SITES=process.argv.slice(3);
const CURL='C:\\Windows\\System32\\curl.exe',BRAVE='C:\\Program Files\\BraveSoftware\\Brave-Browser\\Application\\brave.exe';const W=ms=>new Promise(r=>setTimeout(r,ms));
async function apply(s){fs.writeFileSync(K,s);for(let i=0;i<100;i++){await W(50);try{const c=fs.readFileSync(K+'.reply','utf8');if(c===s)return;if(c.startsWith('ERROR'))throw Error(c)}catch(e){if(e.message.startsWith('ERROR'))throw e}}throw Error('no reply')}
const one=u=>new Promise(r=>execFile(CURL,['-s','-o','NUL','-m','3','--tls-max','1.2','-w','%{time_appconnect}',u],(e,o)=>r(e?0:Math.round(1000*parseFloat(o)))));
(async()=>{let p;try{
 const prof=fs.mkdtempSync(path.join(os.tmpdir(),'underpass-brave-'));
 p=spawn(BRAVE,['--headless=new','--disable-gpu','--no-first-run','--remote-debugging-port=0','--user-data-dir='+prof,'about:blank'],{stdio:'ignore'});
 let l;for(let i=0;i<60&&!l;i++){await W(250);try{l=fs.readFileSync(prof+'/DevToolsActivePort','utf8').trim().split('\n')}catch{}}
 const ws=new WebSocket(`ws://127.0.0.1:${l[0]}${l[1]}`);await new Promise(r=>ws.onopen=r);let id=0;const b={},listeners=[];
 ws.onmessage=m=>{const d=JSON.parse(m.data);if(d.id)b[d.id]&&b[d.id](d.result||{});else for(const f of listeners)f(d)};
 const c=(method,params={},sessionId)=>Promise.race([new Promise(r=>{b[++id]=r;ws.send(JSON.stringify({id,method,params,sessionId}))}),W(14000).then(()=>({}))]);
 const page=async(label,u)=>{const{browserContextId}=await c('Target.createBrowserContext'),{targetId}=await c('Target.createTarget',{url:'about:blank',browserContextId}),{sessionId}=await c('Target.attachToTarget',{targetId,flatten:true});
  const sessions=new Set([sessionId]),requests={},slow=[];let domTime,loadTime,n=0,errors={};const t0=Date.now();
  const enable=s=>{c('Network.enable',{},s);c('Target.setAutoAttach',{autoAttach:true,waitForDebuggerOnStart:false,flatten:true},s)};
  const f=d=>{if(!sessions.has(d.sessionId))return;const q=d.params;
   if(d.method==='Target.attachedToTarget'){sessions.add(q.sessionId);enable(q.sessionId)}
   if(d.method==='Page.domContentEventFired'&&d.sessionId===sessionId)domTime=Date.now()-t0;if(d.method==='Page.loadEventFired'&&d.sessionId===sessionId)loadTime=Date.now()-t0;
   if(d.method==='Network.requestWillBeSent')requests[q.requestId]={u:q.request.url,t:Date.now()};
   if(d.method==='Network.responseReceived'){n++;const t=q.response.timing,r=requests[q.requestId];if(r)r.ok=1;if(t&&r){const dns=t.dnsEnd-t.dnsStart,connect=t.sslStart>0?t.sslStart-t.connectStart:0,ssl=t.sslEnd-t.sslStart;if(dns>800||connect>800||ssl>800)slow.push(new URL(r.u).host+` dns${dns|0} tcp${connect|0} tls${ssl|0}`)}}
   if(d.method==='Network.loadingFailed'){const r=requests[q.requestId];if(r&&!q.canceled&&!q.blockedReason){const k=new URL(r.u).host+' '+q.errorText.replace('net::ERR_','')+' ~'+Math.round((Date.now()-r.t)/100)/10+'s';errors[k]=1}if(r)r.ok=1}};
  listeners.push(f);await c('Page.enable',{},sessionId);enable(sessionId);c('Page.navigate',{url:u},sessionId);
  for(let i=0;i<120&&!loadTime;i++)await W(100);await W(500);listeners.splice(listeners.indexOf(f),1);
  const pending=Object.values(requests).filter(r=>!r.ok&&r.u.startsWith('http')).map(r=>new URL(r.u).host);
  console.log(label,new URL(u).host.padEnd(20),'dom',domTime,'loaded',loadTime||'>12s','requests',n,'| slow:',[...new Set(slow)].slice(0,6).join('; ')||'-','| errors:',Object.keys(errors).slice(0,6).join('; ')||'-','| pending:',[...new Set(pending)].slice(0,6).join(' ')||'-');
  c('Target.disposeBrowserContext',{browserContextId})};
 for(const[e,x]of[['OFF','C:\\Windows\\System32\\where.exe'],['ON ',BRAVE],['OFF','C:\\Windows\\System32\\where.exe'],['ON ',BRAVE]]){await apply(x);await Promise.all(SITES.map(u=>page(e,u)))}
 await c('Browser.close');
}catch(e){console.log('ERROR',e.message)}finally{fs.writeFileSync(K,'finish');if(p)p.kill()}setTimeout(()=>process.exit(0),1500)})();
