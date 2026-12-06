const $=s=>document.querySelector(s);
const esc=s=>String(s??'').replace(/[&<>"']/g,c=>({'&':'&amp;','<':'&lt;','>':'&gt;','"':'&quot;',"'":'&#39;'}[c]));
const CATS={Sportif:['💪','#8b5cf6'],Sanatsal:['🎨','#c084fc'],Zihinsel:['🧠','#3b82f6'],Biyolojik:['🌱','#22d3ee'],Sosyal:['🤝','#6366f1']};
const EMO=['🦊','🐼','🦉','🐙','🦄','🐲','🚀','⭐'];
const K='habits_web_v3';
let db=JSON.parse(localStorage.getItem(K)||'null')||seed();
let S={v:'habits',cat:'Sportif',tf:'all',anim:1};

function seed(){
 const N={Sportif:['Koşu','Fitness','Yüzme','Bisiklet','Yoga'],Sanatsal:['Resim','Enstrüman','Yazı yazma','Fotoğraf','El sanatı'],Zihinsel:['Kitap okuma','Meditasyon','Yeni dil','Bulmaca','Günlük tutma'],Biyolojik:['2L su','Erken uyku','Sağlıklı öğün','Vitamin','Yürüyüş'],Sosyal:['Arkadaş ara','Yardım et','Aileyle vakit','Etkinliğe katıl','Gönüllülük']};
 let id=1,h=[];
 for(const c in N)N[c].forEach((n,i)=>{const pv=[5,10,5,10,15][i];h.push({id:id++,name:n,cat:c,pv,goal:pv*10})});
 const u=[['admin','admin123','admin','🛡️','Yönetici'],['ayse','1234','user','🦊','Küçük adımlar, büyük değişim.'],['mert','1234','user','🐼','Her gün biraz daha iyi.'],['deniz','1234','user','🦉','Kitap kurdu.']].map((x,i)=>({id:i+1,name:x[0],pass:x[1],role:x[2],emo:x[3],bio:x[4],friends:[],reqs:[]}));
 u[1].friends=[3];u[2].friends=[2];
 return{u,h,prog:{2:{1:{p:40},3:{p:25},11:{p:30}},3:{2:{p:60},6:{p:20}},4:{1:{p:15}}},proofs:{},posts:[{id:1,uid:2,text:'Bu hafta 3 kez koştum! 🏃‍♀️',t:Date.now()-36e5,likes:[3]}],stories:[],ch:[],todo:{},me:null,nid:100};
}
function save(){try{localStorage.setItem(K,JSON.stringify(db))}catch(e){toast('Depolama dolu. Eski fotoğrafları sil.')}}
const U=id=>db.u.find(x=>x.id==id),H=id=>db.h.find(x=>x.id==id),me=()=>U(db.me);
const P=(u,h)=>db.prog[u]?.[h]?.p??0;
const tot=u=>Object.values(db.prog[u]||{}).reduce((a,x)=>a+x.p,0);
const lvl=u=>Math.floor(tot(u)/100)+1;
const ago=t=>{const m=(Date.now()-t)/6e4|0;return m<1?'şimdi':m<60?m+' dk önce':m<1440?(m/60|0)+' sa önce':(m/1440|0)+' g önce'};
const av=u=>`<span class="av" data-a="prof" data-id="${u.id}">${u.emo}</span>`;
const T=id=>db.todo[me().id].find(x=>x.id==id);
const err=m=>{$('#er').textContent=m};
function toast(m){const t=$('#toast');t.textContent=m;t.classList.add('on');clearTimeout(toast.x);toast.x=setTimeout(()=>t.classList.remove('on'),2400)}
function openM(h){$('#mc').innerHTML=h;$('#modal').classList.add('open')}
function closeM(){$('#modal').classList.remove('open')}
function pick(cb){const i=document.createElement('input');i.type='file';i.accept='image/*';i.onchange=()=>{const f=i.files[0];if(!f)return;const r=new FileReader();r.onload=()=>{const im=new Image();im.onload=()=>{const k=Math.min(1,360/Math.max(im.width,im.height)),c=document.createElement('canvas');c.width=im.width*k;c.height=im.height*k;c.getContext('2d').drawImage(im,0,0,c.width,c.height);cb(c.toDataURL('image/jpeg',.7))};im.src=r.result};r.readAsDataURL(f)};i.click()}

function pts(h,d,img){
 const m=me(),r=db.prog[m.id]?.[h];if(!r)return;
 const o=r.p,hd=H(h);r.p=Math.max(0,r.p+d);
 if(img){db.proofs[m.id]=[{h,img,t:Date.now()},...(db.proofs[m.id]||[])].slice(0,12)}
 if(d>0&&o<hd.goal&&r.p>=hd.goal)toast('🎉 '+hd.name+' tamamlandı!');
 db.ch.filter(c=>c.st=='on'&&c.h==h&&(c.a==m.id||c.b==m.id)).forEach(c=>{if(r.p-c.base[m.id]>=c.t){c.st='done';c.w=m.id;toast('🏆 Meydan okumayı kazandın!')}});
 save();render();
}
function start(c){[c.a,c.b].forEach(u=>{db.prog[u]??={};db.prog[u][c.h]??={p:0};c.base[u]=db.prog[u][c.h].p});c.st='on'}

/* ---------- görünümler ---------- */
function auth(){
 const r=S.reg;
 return `<div class="auth"><div class="logo">🔥 Habits</div><h1>${r?'Hesap oluştur':'Tekrar hoş geldin'}</h1><input id="un" placeholder="Kullanıcı adı" autocomplete="username"><input id="pw" type="password" placeholder="Şifre">${r?'<input id="pw2" type="password" placeholder="Şifre tekrar">':''}<p class="err" id="er"></p><button class="btn" data-a="${r?'reg':'login'}">${r?'Kayıt ol':'Giriş yap'}</button><button class="btn ghost" data-a="swap">${r?'Zaten hesabım var':'Yeni hesap oluştur'}</button><small>Deneme hesapları: admin / admin123 · ayse / 1234</small></div>`;
}
function shell(){
 const m=me(),adm=m.role=='admin';
 const nav=adm?[['admin','🛠️','Yönetim']]:[['habits','🔥','Alışkanlık'],['feed','💬','Akış'],['friends','👥','Arkadaş'],['todo','✅','Yapılacak'],['board','🏆','Liderlik'],['prof','🙂','Profil']];
 const V={habits,feed,friends,todo,board,admin,prof:()=>profile(m.id),pview:()=>profile(S.pid)};
 return `<aside><div class="logo">🔥 Habits</div>${nav.map(n=>`<a class="${S.v==n[0]?'on':''}" data-a="go" data-v="${n[0]}"><i>${n[1]}</i><b>${n[2]}</b></a>`).join('')}<a data-a="out"><i>🚪</i><b>Çıkış</b></a></aside><main><section class="view${S.anim?' in':''}">${V[S.v]()}</section></main>`;
}
function habits(){
 const m=me(),mine=db.prog[m.id]||{};
 const chips=Object.keys(CATS).map(c=>`<button class="chip ${S.cat==c?'on':''}" data-a="cat" data-c="${c}">${CATS[c][0]} ${c}</button>`).join('');
 const cat=db.h.filter(h=>h.cat==S.cat).map(h=>`<div class="row"><div class="grow"><b>${esc(h.name)}</b><small>+${h.pv} puan · hedef ${h.goal}</small></div>${mine[h.id]?'<span class="tag">Ekli</span>':`<button class="btn sm blue" data-a="add" data-id="${h.id}">Ekle</button>`}</div>`).join('');
 const my=Object.keys(mine).map(id=>{
  const h=H(id);if(!h)return'';
  const p=mine[id].p,pc=Math.min(100,p/h.goal*100);
  return `<div class="card h" style="--c:${CATS[h.cat][1]}"><div class="top"><span class="ic">${CATS[h.cat][0]}</span><div class="grow"><b>${esc(h.name)}</b><small>${h.cat} · ${p}/${h.goal} puan</small></div>${p>=h.goal?'<span class="tag ok">Tamamlandı!</span>':''}</div><div class="bar"><i style="width:${pc}%"></i></div><div class="acts"><button class="btn sm" data-a="do" data-id="${id}">+${h.pv}</button><button class="btn sm blue" data-a="photo" data-id="${id}">📷 Kanıtla</button><button class="btn sm ghost" data-a="dec" data-id="${id}">−${h.pv}</button><button class="btn sm ghost" data-a="rm" data-id="${id}">Sil</button></div></div>`;
 }).join('');
 return `<h2>Alışkanlıklarım <span class="xp">${tot(m.id)} puan · Seviye ${lvl(m.id)}</span></h2>${my||'<p class="empty">Henüz alışkanlık yok. Aşağıdan kategori seçip ekle.</p>'}<h3>Katalog</h3><div class="chips">${chips}</div><div class="card">${cat}</div>`;
}
function post(p){
 const u=U(p.uid);if(!u)return'';
 const m=me(),l=p.likes.includes(m.id);
 return `<div class="card post"><div class="top">${av(u)}<div class="grow"><b>${esc(u.name)}</b><small>${ago(p.t)}</small></div>${p.uid==m.id?`<button class="x" data-a="pdel" data-id="${p.id}">✕</button>`:''}</div>${p.text?`<p>${esc(p.text)}</p>`:''}${p.img?`<img class="pimg" src="${p.img}">`:''}<button class="btn sm ${l?'':'ghost'}" data-a="like" data-id="${p.id}">❤ ${p.likes.length}</button></div>`;
}
function feed(){
 const m=me(),ids=[m.id,...m.friends],now=Date.now();
 const st=ids.map(U).filter(u=>u&&db.stories.some(s=>s.uid==u.id&&now-s.t<864e5));
 const stories=`<div class="stories"><button class="story" data-a="newstory"><span class="av">＋</span><small>Story ekle</small></button>${st.map(u=>`<button class="story" data-a="story" data-id="${u.id}"><span class="av ring">${u.emo}</span><small>${esc(u.name)}</small></button>`).join('')}</div>`;
 const posts=db.posts.filter(p=>ids.includes(p.uid)).sort((a,b)=>b.t-a.t).map(post).join('');
 return `<h2>Akış</h2>${stories}<div class="card"><textarea data-in="pt" placeholder="Ne var ne yok, ${esc(m.name)}?">${esc(S.pt||'')}</textarea>${S.pimg?`<img class="pimg" src="${S.pimg}">`:''}<div class="acts"><button class="btn sm blue" data-a="pimg">📷 Fotoğraf</button><button class="btn sm" data-a="post">Paylaş</button></div></div>${posts||'<p class="empty">Akış boş. Arkadaş ekle ya da ilk gönderini paylaş.</p>'}`;
}
function chRow(c,m){
 const h=H(c.h),A=U(c.a),B=U(c.b);if(!h||!A||!B)return'';
 const pr=u=>c.st=='pending'?0:Math.min(c.t,Math.max(0,P(u.id,c.h)-c.base[u.id]));
 const bar=u=>`<div class="vs"><span>${u.emo} ${esc(u.name)}</span><div class="bar"><i style="width:${pr(u)/c.t*100}%"></i></div><small>${pr(u)}/${c.t}</small></div>`;
 let act='';
 if(c.st=='pending')act=c.b==m.id?`<button class="btn sm" data-a="cacc" data-id="${c.id}">Kabul et</button><button class="btn sm ghost" data-a="crej" data-id="${c.id}">Reddet</button>`:'<span class="tag">Yanıt bekleniyor</span>';
 else if(c.st=='done')act=`<span class="tag ok">🏆 ${esc(U(c.w)?.name)} kazandı</span>`;
 return `<div class="card"><b>⚔️ ${esc(h.name)} · ${c.t} puan yarışı</b>${bar(A)}${bar(B)}<div class="acts">${act}</div></div>`;
}
function friends(){
 const m=me();
 const fr=m.friends.map(U),rq=m.reqs.map(U);
 const oth=db.u.filter(u=>u.role!='admin'&&u.id!=m.id&&!m.friends.includes(u.id)&&!m.reqs.includes(u.id));
 const row=(u,b)=>`<div class="row">${av(u)}<div class="grow"><b>${esc(u.name)}</b><small>Seviye ${lvl(u.id)} · ${tot(u.id)} puan</small></div>${b}</div>`;
 const chs=db.ch.filter(c=>c.a==m.id||c.b==m.id).map(c=>chRow(c,m)).join('');
 return `<h2>Arkadaşlar</h2>${rq.length?`<h3>İstekler</h3><div class="card">${rq.map(u=>row(u,`<button class="btn sm" data-a="acc" data-id="${u.id}">Kabul</button><button class="btn sm ghost" data-a="rej" data-id="${u.id}">Reddet</button>`)).join('')}</div>`:''}<h3>Arkadaşlarım</h3><div class="card">${fr.map(u=>row(u,`<button class="btn sm" data-a="chal" data-id="${u.id}">⚔️ Meydan oku</button>`)).join('')||'<p class="empty">Henüz arkadaşın yok.</p>'}</div><h3>Meydan okumalar</h3>${chs||'<p class="empty">Aktif meydan okuma yok. Bir arkadaşına meydan oku.</p>'}<h3>Kişiler</h3><div class="card">${oth.map(u=>row(u,u.reqs.includes(m.id)?'<span class="tag">İstek gönderildi</span>':`<button class="btn sm blue" data-a="req" data-id="${u.id}">Ekle</button>`)).join('')||'<p class="empty">Başka kullanıcı yok.</p>'}</div>`;
}
function todo(){
 const m=me(),L=db.todo[m.id]||[],today=new Date().toISOString().slice(0,10);
 const f=L.filter(x=>S.tf=='done'?x.done:S.tf=='open'?!x.done:S.tf=='today'?x.d==today:true).sort((a,b)=>(a.done-b.done)||(a.d||'9').localeCompare(b.d||'9'));
 const fl=[['all','Hepsi'],['open','Bekleyen'],['today','Bugün'],['done','Biten']].map(x=>`<button class="chip ${S.tf==x[0]?'on':''}" data-a="tf" data-f="${x[0]}">${x[1]}</button>`).join('');
 const pn={y:'Yüksek',o:'Orta',d:'Düşük'};
 const items=f.map(x=>`<div class="card t ${x.done?'dn':''} p${x.pr}"><div class="top"><button class="ck" data-a="tck" data-id="${x.id}">${x.done?'✔':''}</button><div class="grow"><b>${esc(x.t)}</b><small>${pn[x.pr]} öncelik${x.d?' · '+x.d:''}${x.d&&x.d<today&&!x.done?' · gecikti':''}</small>${x.n?`<p>${esc(x.n)}</p>`:''}</div><button class="x" data-a="tdel" data-id="${x.id}">✕</button></div>${x.sub.map((s,i)=>`<div class="sub"><button class="ck sm" data-a="sck" data-id="${x.id}" data-i="${i}">${s.done?'✔':''}</button><span class="${s.done?'dn':''}">${esc(s.t)}</span></div>`).join('')}<input class="si" data-enter="${x.id}" placeholder="Alt görev ekle (Enter)"></div>`).join('');
 return `<h2>Yapılacaklar <span class="xp">${L.filter(x=>x.done).length}/${L.length} tamam</span></h2><div class="card form"><input id="tt" placeholder="Görev başlığı"><textarea id="tn" placeholder="Not / detay"></textarea><div class="acts"><select id="tp"><option value="o">Orta öncelik</option><option value="y">Yüksek öncelik</option><option value="d">Düşük öncelik</option></select><input id="td" type="date"><button class="btn sm" data-a="tadd">Ekle</button></div></div><div class="chips">${fl}</div>${items||'<p class="empty">Bu filtrede görev yok.</p>'}`;
}
function board(){
 const L=db.u.filter(u=>u.role!='admin').sort((a,b)=>tot(b.id)-tot(a.id));
 return `<h2>Liderlik Tablosu</h2><div class="card">${L.map((u,i)=>`<div class="row" data-a="prof" data-id="${u.id}">${i<3?['🥇','🥈','🥉'][i]:`<span class="rk">${i+1}</span>`}<span class="av">${u.emo}</span><div class="grow"><b>${esc(u.name)}</b><small>Seviye ${lvl(u.id)} · ${esc(u.bio||'')}</small></div><b class="pt">${tot(u.id)}</b></div>`).join('')}</div>`;
}
function profile(id){
 const u=U(id),m=me(),own=u.id==m.id;
 const habs=Object.keys(db.prog[u.id]||{}).map(H).filter(Boolean);
 const pf=db.proofs[u.id]||[],ps=db.posts.filter(p=>p.uid==u.id).sort((a,b)=>b.t-a.t);
 const bd=[[tot(u.id)>=50,'🌟 50 puan'],[tot(u.id)>=200,'🚀 200 puan'],[habs.some(h=>P(u.id,h.id)>=h.goal),'🏅 İlk hedef'],[u.friends.length>=1,'🤝 Sosyal']].filter(b=>b[0]).map(b=>`<span class="tag">${b[1]}</span>`).join(' ');
 let act;
 if(own)act='<button class="btn sm blue" data-a="edit">Profili düzenle</button>';
 else if(m.friends.includes(u.id))act=`<button class="btn sm" data-a="chal" data-id="${u.id}">⚔️ Meydan oku</button>`;
 else if(m.reqs.includes(u.id))act=`<button class="btn sm" data-a="acc" data-id="${u.id}">İsteği kabul et</button>`;
 else if(u.reqs.includes(m.id))act='<span class="tag">İstek gönderildi</span>';
 else act=`<button class="btn sm blue" data-a="req" data-id="${u.id}">Arkadaş ekle</button>`;
 return `<div class="card prof"><span class="av big">${u.emo}</span><h2 style="justify-content:center;margin:0">${esc(u.name)}</h2><p>${esc(u.bio||'')}</p><div class="stats"><div><b>${tot(u.id)}</b><small>puan</small></div><div><b>${lvl(u.id)}</b><small>seviye</small></div><div><b>${u.friends.length}</b><small>arkadaş</small></div></div><div>${bd}</div><div class="acts" style="justify-content:center">${act}</div></div>${habs.length?`<h3>Alışkanlıklar</h3><div class="card">${habs.map(h=>`<div class="row"><span>${CATS[h.cat][0]}</span><div class="grow"><b>${esc(h.name)}</b></div><small>${P(u.id,h.id)} puan</small></div>`).join('')}</div>`:''}${pf.length?`<h3>Kanıt fotoğrafları</h3><div class="gal">${pf.map(x=>`<img src="${x.img}" alt="${esc(H(x.h)?.name)}">`).join('')}</div>`:''}<h3>Gönderiler</h3>${ps.map(post).join('')||'<p class="empty">Henüz gönderi yok.</p>'}`;
}
function admin(){
 const us=db.u.filter(u=>u.role!='admin');
 return `<h2>Yönetim</h2><div class="card stats"><div><b>${us.length}</b><small>kullanıcı</small></div><div><b>${db.h.length}</b><small>alışkanlık</small></div><div><b>${db.posts.length}</b><small>gönderi</small></div></div><h3>Yeni alışkanlık</h3><div class="card form"><input id="an" placeholder="Alışkanlık adı"><div class="acts"><select id="ac">${Object.keys(CATS).map(c=>`<option>${c}</option>`).join('')}</select><input id="ap" type="number" min="1" value="5" title="Tık başına puan"><input id="ag" type="number" min="1" value="50" title="Hedef puan"><button class="btn sm" data-a="hadd">Ekle</button></div></div><h3>Katalog</h3><div class="card">${db.h.map(h=>`<div class="row"><span>${CATS[h.cat][0]}</span><div class="grow"><b>${esc(h.name)}</b><small>${h.cat} · +${h.pv} puan · hedef ${h.goal}</small></div><button class="btn sm ghost" data-a="hdel" data-id="${h.id}">Sil</button></div>`).join('')}</div><h3>Kullanıcılar</h3><div class="card">${us.map(u=>`<div class="row"><span class="av">${u.emo}</span><div class="grow"><b>${esc(u.name)}</b><small>${tot(u.id)} puan</small></div><button class="btn sm ghost" data-a="udel" data-id="${u.id}">Sil</button></div>`).join('')}</div>`;
}
function render(){
 const m=me();
 if(m&&m.role=='admin')S.v='admin';
 if(m&&m.role!='admin'&&S.v=='admin')S.v='habits';
 $('#app').innerHTML=m?shell():auth();
 S.anim=0;
}

/* ---------- eylemler ---------- */
const A={
 swap(){S.reg=!S.reg;S.anim=1;render()},
 login(){const n=$('#un').value.trim().toLowerCase(),u=db.u.find(x=>x.name==n&&x.pass==$('#pw').value);if(!u)return err('Kullanıcı adı veya şifre hatalı');db.me=u.id;S.v='habits';S.anim=1;save();render()},
 reg(){
  const n=$('#un').value.trim().toLowerCase(),p=$('#pw').value;
  if(n.length<3)return err('Kullanıcı adı en az 3 karakter olmalı');
  if(db.u.some(x=>x.name==n))return err('Bu kullanıcı adı alınmış');
  if(p.length<4)return err('Şifre en az 4 karakter olmalı');
  if(p!=$('#pw2').value)return err('Şifreler aynı değil');
  const u={id:db.nid++,name:n,pass:p,role:'user',emo:EMO[Math.random()*EMO.length|0],bio:'',friends:[],reqs:[]};
  db.u.push(u);db.me=u.id;S.v='habits';S.anim=1;save();render();
 },
 out(){db.me=null;S.reg=0;S.anim=1;save();render()},
 go(d){S.v=d.v;S.anim=1;render()},
 prof(d){if(me().role=='admin')return;S.pid=+d.id;S.v=S.pid==me().id?'prof':'pview';S.anim=1;render()},
 cm(){closeM()},
 /* alışkanlık */
 cat(d){S.cat=d.c;render()},
 add(d){(db.prog[me().id]??={})[d.id]={p:0};save();render()},
 do(d){pts(d.id,H(d.id).pv)},
 dec(d){pts(d.id,-H(d.id).pv)},
 photo(d){pick(img=>pts(d.id,H(d.id).pv,img))},
 rm(d){delete db.prog[me().id][d.id];save();render()},
 /* akış */
 pimg(){pick(i=>{S.pimg=i;render()})},
 post(){const t=(S.pt||'').trim();if(!t&&!S.pimg)return toast('Bir şey yaz ya da fotoğraf ekle');db.posts.push({id:db.nid++,uid:me().id,text:t,img:S.pimg,t:Date.now(),likes:[]});S.pt='';S.pimg=null;save();render()},
 like(d){const p=db.posts.find(x=>x.id==d.id),m=me().id;p.likes=p.likes.includes(m)?p.likes.filter(x=>x!=m):[...p.likes,m];save();render()},
 pdel(d){db.posts=db.posts.filter(x=>x.id!=d.id);save();render()},
 newstory(){S.simg=null;openM('<h3>Yeni story</h3><textarea id="st" placeholder="Story metni (24 saat görünür)"></textarea><div id="sp"></div><div class="acts"><button class="btn sm blue" data-a="simg">📷 Fotoğraf</button><button class="btn sm" data-a="sshare">Paylaş</button></div>')},
 simg(){pick(i=>{S.simg=i;$('#sp').innerHTML=`<img class="pimg" src="${i}">`})},
 sshare(){const t=$('#st').value.trim();if(!t&&!S.simg)return;db.stories.push({id:db.nid++,uid:me().id,text:t,img:S.simg,t:Date.now()});closeM();save();render()},
 story(d){const L=db.stories.filter(s=>s.uid==d.id&&Date.now()-s.t<864e5).reverse();openM(`<h3>${U(d.id).emo} ${esc(U(d.id).name)}</h3>${L.map(s=>`<div class="card">${s.img?`<img class="pimg" src="${s.img}">`:''}<p>${esc(s.text)}</p><small>${ago(s.t)}</small></div>`).join('')}`)},
 /* arkadaş & meydan okuma */
 req(d){const o=U(d.id);if(!o.reqs.includes(me().id))o.reqs.push(me().id);save();render();toast('İstek gönderildi')},
 acc(d){const m=me(),o=U(d.id);m.reqs=m.reqs.filter(x=>x!=o.id);if(!m.friends.includes(o.id))m.friends.push(o.id);if(!o.friends.includes(m.id))o.friends.push(m.id);save();render()},
 rej(d){const m=me();m.reqs=m.reqs.filter(x=>x!=d.id);save();render()},
 chal(d){openM(`<h3>⚔️ ${esc(U(d.id).name)} kişisine meydan oku</h3><select id="chh">${db.h.map(h=>`<option value="${h.id}">${esc(h.name)}</option>`).join('')}</select><input id="cht" type="number" min="5" value="30" title="Hedef puan"><button class="btn" data-a="csend" data-id="${d.id}">Gönder</button>`)},
 csend(d){const c={id:db.nid++,a:me().id,b:+d.id,h:+$('#chh').value,t:+$('#cht').value||30,st:'pending',base:{}};if(c.b<=4)start(c);db.ch.push(c);closeM();save();render();toast('Meydan okuma gönderildi')},
 cacc(d){start(db.ch.find(c=>c.id==d.id));save();render()},
 crej(d){db.ch=db.ch.filter(c=>c.id!=d.id);save();render()},
 /* profil */
 edit(){const m=me();openM(`<h3>Profili düzenle</h3><input id="bio" maxlength="80" placeholder="Kısa biyografi" value="${esc(m.bio)}"><div class="chips">${EMO.map(e=>`<button class="chip ${m.emo==e?'on':''}" data-a="emo" data-e="${e}">${e}</button>`).join('')}</div><button class="btn" data-a="sbio">Kaydet</button>`)},
 emo(d){const m=me();m.bio=$('#bio').value;m.emo=d.e;save();A.edit()},
 sbio(){me().bio=$('#bio').value.trim();closeM();save();render()},
 /* yapılacaklar */
 tadd(){const t=$('#tt').value.trim();if(!t)return toast('Görev başlığı gerekli');(db.todo[me().id]??=[]).push({id:db.nid++,t,n:$('#tn').value.trim(),pr:$('#tp').value,d:$('#td').value,done:0,sub:[]});save();render()},
 tck(d){const x=T(d.id);x.done=x.done?0:1;save();render()},
 tdel(d){db.todo[me().id]=db.todo[me().id].filter(x=>x.id!=d.id);save();render()},
 sck(d){const s=T(d.id).sub[d.i];s.done=s.done?0:1;save();render()},
 tf(d){S.tf=d.f;render()},
 /* yönetim */
 hadd(){const n=$('#an').value.trim();if(!n)return toast('Ad gerekli');const pv=+$('#ap').value||5;db.h.push({id:db.nid++,name:n,cat:$('#ac').value,pv,goal:+$('#ag').value||pv*10});save();render()},
 hdel(d){db.h=db.h.filter(h=>h.id!=d.id);for(const u in db.prog)delete db.prog[u][d.id];db.ch=db.ch.filter(c=>c.h!=d.id);save();render()},
 udel(d){const id=+d.id;db.u=db.u.filter(u=>u.id!=id);db.u.forEach(u=>{u.friends=u.friends.filter(x=>x!=id);u.reqs=u.reqs.filter(x=>x!=id)});delete db.prog[id];delete db.todo[id];db.posts=db.posts.filter(p=>p.uid!=id);db.stories=db.stories.filter(s=>s.uid!=id);db.ch=db.ch.filter(c=>c.a!=id&&c.b!=id);save();render()}
};

document.addEventListener('click',e=>{
 if(e.target.id=='modal')return closeM();
 const b=e.target.closest('[data-a]');
 if(b&&A[b.dataset.a])A[b.dataset.a](b.dataset);
});
document.addEventListener('input',e=>{if(e.target.dataset.in)S[e.target.dataset.in]=e.target.value});
document.addEventListener('keydown',e=>{
 if(e.key!='Enter')return;
 const t=e.target;
 if(t.dataset.enter&&t.value.trim()){T(t.dataset.enter).sub.push({t:t.value.trim(),done:0});save();render()}
 else if(t.id=='pw'||t.id=='pw2')A[S.reg?'reg':'login']();
});
render();
