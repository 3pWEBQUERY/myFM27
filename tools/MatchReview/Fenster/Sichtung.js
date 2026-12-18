'use strict';
(() => {
  const $ = id => document.getElementById(id);
  const de = JSON.parse($('de').textContent);
  const {review, scenes, buildSha256, dataSha256} = JSON.parse($('data').textContent);
  $('data').remove();
  const labels = {yes:de.yes, no:de.no, open:de.open};
  const n = scenes.length;
  const text = (id, value) => {
    const el = $(id);
    if (el.textContent !== String(value)) el.textContent = value;
  };
  const bounded = (x,a,b) => Math.max(a,Math.min(b,x));
  const decimal = (x,k) => x.toFixed(k).replace('.',',');
  const xy = p => decimal(p[0]/1000,1)+' / '+decimal(p[1]/1000,1)+' m';
  const team = i => i<11 ? de.home : de.away;
  const shirt = (i,p) => team(i)+' '+de.number+' '+p[2];
  const tag = x => x === true ? 'yes' : x === false ? 'no' : 'open';
  const options = $('player');
  const timeline = $('timeline');
  const canvas = $('pitch');
  const ctx = canvas.getContext('2d');
  let ratings = review.observations.map(() => null);
  let sceneIndex=0, frameIndex=0, focus=-1, zoom=false, running=false, changed=false;
  let nextFrame=0, request=0, playerKey='', markers=[];
  const scene = () => scenes[sceneIndex];
  const frame = () => scene().frames[frameIndex];
  const last = () => scene().frames.length - 1;
  const goal = () => scene().tick-scene().first;
  const colour = i => i<11 ? '#a1f8cd' : '#a6acff';

  // Das Fenster bewegt nur die Kamera. Die Positionen stammen aus demselben 50-ms-Schritt.
  function draw() {
    const f=frame(), c=ctx, w=canvas.clientWidth, h=canvas.clientHeight;
    if (!w || !h) return;
    const dpr=Math.min(devicePixelRatio || 1,3);
    if (canvas.width !== Math.round(w*dpr) || canvas.height !== Math.round(h*dpr)) {
      canvas.width=Math.round(w*dpr);
      canvas.height=Math.round(h*dpr);
    }
    c.setTransform(dpr,0,0,dpr,0,0);
    c.fillStyle='#0c2827';
    c.fillRect(0,0,w,h);
    const aim = focus>=0 ? f.players[focus] : f.ball;
    const k = Math.min(w/111000,h/74000)*(zoom?2.7:1);
    const camera = (size,len,where) => k*(len+6000) <= size ? (size-k*len)/2 :
      bounded(size/2-k*where,size-k*(len+3000),k*3000);
    const x0=camera(w,105000,aim[0]), y0=camera(h,68000,aim[1]);
    const x = t => x0+k*t, y = t => y0+k*t;
    const chalk='#cfefe5a0';
    function line(x1,y1,x2,y2,col,width=1,dash=[]) {
      c.beginPath();c.setLineDash(dash);c.strokeStyle=col;c.lineWidth=width;
      c.moveTo(x1,y1);c.lineTo(x2,y2);c.stroke();c.setLineDash([]);
    }
    function dot(px,py,r,col,border,width=1) {
      c.beginPath();c.arc(px,py,r,0,2*Math.PI);
      if(col){c.fillStyle=col;c.fill()}
      if(border){c.strokeStyle=border;c.lineWidth=width;c.stroke()}
    }
    for(let i=0;i<10;i++) {
      c.fillStyle=i%2===0?'#1c6251':'#216b57';
      c.fillRect(x(i*10500),y0,k*10500+0.5,k*68000);
    }
    const tint=c.createLinearGradient(0,y0,0,y(68000));
    tint.addColorStop(0,'#03352a50');tint.addColorStop(.5,'#78f2b70f');tint.addColorStop(1,'#012e2680');
    c.fillStyle=tint;c.fillRect(x0,y0,k*105000,k*68000);
    c.strokeStyle=chalk;c.lineWidth=1.2;c.strokeRect(x0,y0,k*105000,k*68000);
    line(x(52500),y0,x(52500),y(68000),chalk,1.2);
    dot(x(52500),y(34000),9150*k,null,chalk,1.2);
    dot(x(52500),y(34000),2.2,chalk);
    for (const sign of [1,-1]) {
      const base=sign===1 ? 0 : 105000;
      const origin=x(base);
      c.strokeStyle=chalk;c.lineWidth=1.2;
      c.strokeRect(origin,y(13840),sign*16500*k,40320*k);
      c.strokeRect(origin,y(24840),sign*5500*k,18320*k);
      c.fillStyle='#bce5e120';c.fillRect(origin,y(30340),-sign*2000*k,7320*k);
      c.strokeStyle='#dbfff9ce';c.strokeRect(origin,y(30340),-sign*2000*k,7320*k);
      const px=x(base+sign*11000),a=sign===1 ? 0 : Math.PI;
      const q=Math.acos(5500/9150);
      dot(px,y(34000),2,chalk);
      c.beginPath();c.strokeStyle=chalk;c.arc(px,y(34000),k*9150,a-q,a+q);c.stroke();
      for(const top of [true,false]) {
        const angle = sign===1 ? (top ? 0 : -Math.PI/2) : (top ? Math.PI/2 : Math.PI);
        c.beginPath();c.arc(origin,top?y0:y(68000),k*1000,angle,angle+Math.PI/2);c.stroke();
      }
    }
    if ($('offside').checked) {
      f.lines.forEach((a,i) => line(x(a),y0,x(a),y(68000),colour(i*11),2,i?[4,3]:[10,4]));
    }
    const r=bounded(k*1550,6,zoom?13:12);
    function marking(p,m) {
      const ax=x(p[0]), ay=y(p[1]), bx=x(m[0]), by=y(m[1]);
      const width=focus<0?1.5:2.5;
      if (Math.hypot(bx-ax,by-ay)>2*r+10) {
        line(ax,ay,bx,by,'#ff9e94',width,[6,4]);
        return;
      }
      // Die Verbindung liegt bei enger Deckung hinter den Trikots.
      // Die beiden äusseren Halbkreise halten die Nummern lesbar.
      const angle=Math.atan2(by-ay,bx-ax), pad=r+(focus<0?3:6);
      c.beginPath();
      c.arc(ax,ay,pad,angle+Math.PI/2,angle+3*Math.PI/2);
      c.arc(bx,by,pad,angle-Math.PI/2,angle+Math.PI/2);
      c.closePath();
      c.strokeStyle='#ff9e94';c.lineWidth=width;c.stroke();
    }
    for (const [i,p] of f.players.entries()) {
      if (!p[2] || (focus>=0 && focus!==i)) continue;
      if ($('targets').checked) {
        line(x(p[0]),y(p[1]),x(p[5]),y(p[6]),'#ffdb80',focus<0?1:2.5);
        dot(x(p[5]),y(p[6]),focus<0?2:4,'#ffdb80');
      }
      const m=f.players[p[7]];
      if($('mark').checked && m && m[2]) marking(p,m);
    }
    if ($('trail').checked) {
      for (let i=frameIndex; i>Math.max(0,frameIndex-16); i--) {
        const a=scene().frames[i].ball,b=scene().frames[i-1].ball;
        if (Math.hypot(a[0]-b[0],a[1]-b[1])>3500) break;
        c.globalAlpha=(16+i-frameIndex)/18;
        line(x(a[0]),y(a[1]),x(b[0]),y(b[1]),'#fff',2.2);
      }
      c.globalAlpha=1;
    }
    markers=f.players.map((p,i)=>({p,i,x:x(p[0]),y:y(p[1]),r})).filter(v=>v.p[2]);
    const order=m=>m.i===focus?2:m.i===f.owner?1:0;
    markers.sort((a,b)=>order(a)-order(b));
    for (const {p,i,x:px,y:py} of markers) {
      if (focus===i) dot(px,py,r+3.5,null,'#ffdc76',2);
      dot(px,py+1.4,r+1,'#04242966');
      dot(px,py,r,colour(i),'#0e2934',1.2);
      if (p[4]===1) dot(px,py,r-2,null,'#142d4380',1);
      c.font='bold '+Math.max(7,Math.round(r*1.04))+'px system-ui,sans-serif';
      c.textAlign='center';c.textBaseline='middle';c.fillStyle='#0a2630';
      c.fillText(p[2],px,py+.45);
    }
    const bx=x(f.ball[0]),by=y(f.ball[1]);
    const size=bounded(r*.44,3.2,6.5);
    if(f.ball[2]>400) dot(bx,by,size+bounded(f.ball[2]/500,3,15),null,'#ffffffaa',1.5);
    dot(bx,by,size,'#fff','#061a23',1.7);
  }

  function nearest(event) {
    const bounds=canvas.getBoundingClientRect();
    const px=event.clientX-bounds.left,py=event.clientY-bounds.top;
    let pick=-1,best=Infinity;
    for (const m of markers) {
      const d=Math.hypot(m.x-px,m.y-py);
      if(d<=m.r+4 && d<=best){pick=m.i;best=d}
    }
    return pick;
  }
  function describe(i) {
    if(i<0) return de.selectTip;
    const p=frame().players[i];
    return shirt(i,p)+(p[4]?' · '+de.keeper:'')+' · '+de.person+' '+p[3]+' · '+xy(p)+' · '+de.path+' '+xy(p.slice(5));
  }
  canvas.addEventListener('pointermove',e=>{canvas.title=describe(nearest(e))});
  canvas.addEventListener('click',e=>{focus=nearest(e);display()});
  options.addEventListener('change',()=>{focus=Number(options.value);display()});
  $('zoom').onclick=()=>{zoom=!zoom;$('zoom').setAttribute('aria-pressed',String(zoom));draw()};
  for(const id of ['trail','offside','mark','targets']) $(id).onchange=draw;
  function display() {
    const f=frame();
    text('step',scene().first+frameIndex);
    text('score',f.score.join(' – '));
    text('height',decimal(f.ball[2]/1000,2)+' m');
    const offset=frameIndex-goal();
    const relative=(offset<0?'−':offset>0?'+':'')+decimal(Math.abs(offset)*.05,2)+' s';
    text('time',relative);
    timeline.value=frameIndex;
    timeline.setAttribute('aria-valuetext',relative+' · '+de.step+' '+(scene().first+frameIndex));
    timeline.parentElement.style.setProperty('--progress',(100*frameIndex/Math.max(1,last()))+'%');
    for(const id of ['time','target','stepDisplay']) $(id).classList.toggle('on',offset===0);
    $('start').disabled=$('back').disabled=frameIndex===0;
    $('forward').disabled=frameIndex===last();
    const key=f.players.map(p=>p[2]+'/'+p[3]).join('_');
    if (key!==playerKey) {
      options.replaceChildren(new Option(de.ball,'-1'));
      f.players.forEach((p,i)=>{if(p[2]) options.add(new Option(shirt(i,p),String(i)))});
      playerKey=key;
    }
    if (focus>=0 && !f.players[focus][2]) focus=-1;
    options.value=String(focus);
    const owner=f.owner<0?de.loose:shirt(f.owner,f.players[f.owner]);
    const selected=focus>=0 ? f.players[focus] : f.ball;
    text('position',xy(selected)+' · '+(focus<0?owner:de.person+' '+selected[3]));
    $('position').title=focus<0?de.possession+' · '+owner:describe(focus);
    draw();
  }
  function playing(value) {
    running=value;
    $('playIcon').setAttribute('href',value?'#i-pause':'#i-play');
    $('play').title=value?de.pause:de.play;
    $('play').setAttribute('aria-label',$('play').title);
    cancelAnimationFrame(request);
    if(value) {
      nextFrame=performance.now()+50/Number($('speed').value);
      request=requestAnimationFrame(advance);
    }
  }
  function advance(now) {
    if(!running) return;
    if(now>=nextFrame) {
      if(frameIndex<last()) frameIndex++;
      display();
      if(frameIndex===last()) {playing(false);return}
      const delay=50/Number($('speed').value);
      // Bei langsamer Anzeige kein Bild überspringen.
      nextFrame=Math.max(now,nextFrame+delay);
    }
    request=requestAnimationFrame(advance);
  }
  function jump(index) {
    playing(false);
    frameIndex=bounded(index,0,last());
    display();
  }
  $('play').onclick=()=>{
    if (!running && frameIndex===last()) jump(0);
    playing(!running);
  };
  $('start').onclick=()=>jump(0);
  $('target').onclick=()=>jump(goal());
  $('back').onclick=()=>jump(frameIndex-1);
  $('forward').onclick=()=>jump(frameIndex+1);
  timeline.oninput=()=>jump(Number(timeline.value));
  timeline.addEventListener('pointerdown',()=>playing(false));
  document.addEventListener('visibilitychange',()=>{if(document.hidden) playing(false)});

  // Jeder Eintrag bleibt offen, bis er ausdrücklich bewertet oder aus einer geprüften Datei geladen wird.
  const cells=scenes.map((s,i)=>{
    $('scene').add(new Option(String(i+1).padStart(3,'0'),String(i)));
    const button=document.createElement('button');
    button.onclick=()=>visit(i);
    button.addEventListener('keydown',event=>{
      const delta={ArrowLeft:-1,ArrowRight:1,ArrowUp:-20,ArrowDown:20}[event.key];
      if(!delta) return;
      event.preventDefault();event.stopPropagation();
      visit(bounded(i+delta,0,n-1));
      cells[sceneIndex].focus();
    });
    $('grid').append(button);
    return button;
  });
  function note(message,kind='') {
    text('notice',message);
    $('notice').className=kind;
  }
  function refresh() {
    const yes=ratings.filter(x=>x===true).length, no=ratings.filter(x=>x===false).length;
    const done=yes+no;
    text('count',done);text('positive',yes);text('negative',no);text('remaining',n-done);
    const status=tag(ratings[sceneIndex]);
    text('status',labels[status]);
    $('status').className=status;
    $('yes').setAttribute('aria-pressed',String(status==='yes'));
    $('no').setAttribute('aria-pressed',String(status==='no'));
    $('unset').disabled=status==='open';
    $('open').disabled=done===n;
    $('open').title=done===n?de.noOpen:de.nextOpen;
    $('finish').disabled=done!==n;
    $('result').hidden=done!==n;
    $('result').className=no>4?'no':'yes';
    text('result',no>4?de.allBad:de.allGood);
    $('finish').title=done===n?de.finishTip:de.downloadHint;
    cells.forEach((b,i)=>{
      b.className=tag(ratings[i]);
      b.title=de.scene+' '+(i+1)+' · '+labels[b.className];
      b.setAttribute('aria-label',b.title);
      b.setAttribute('aria-current',String(i===sceneIndex));
      b.tabIndex=i===sceneIndex?0:-1;
    });
  }
  function visit(i) {
    if (i<0||i>=n) return;
    sceneIndex=i;
    focus=-1;
    const s=scene();
    $('scene').value=String(i);
    text('home',s.home);text('away',s.away);text('seed',s.seed);
    text('match',review.observations[i].match);text('goal',s.tick);text('traceHash',s.traceHash);
    $('prev').disabled=i===0;$('next').disabled=i===n-1;
    timeline.max=last();
    timeline.parentElement.style.setProperty('--goal',(100*goal()/Math.max(1,last()))+'%');
    jump(0);refresh();
  }
  $('scene').onchange=()=>visit(Number($('scene').value));
  $('prev').onclick=()=>visit(sceneIndex-1);
  $('next').onclick=()=>visit(sceneIndex+1);
  $('open').onclick=()=>{
    for(let offset=1;offset<=n;offset++) {
      const i=(sceneIndex+offset)%n;
      if (ratings[i]===null) {visit(i);return}
    }
  };
  function judge(value) {
    playing(false);
    if(ratings[sceneIndex]===value) return;
    ratings[sceneIndex]=value;
    changed=true;
    refresh();
    note(de.unsaved,'warn');
  }
  $('yes').onclick=()=>judge(true);
  $('no').onclick=()=>judge(false);
  $('unset').onclick=()=>judge(null);

  function packed() {
    return {runSha256:review.runSha256,observations:review.observations.map(
      (entry,i)=>({match:entry.match,tick:entry.tick,plausible:ratings[i]}))};
  }
  function unpacked(raw) {
    const input=JSON.parse(raw);
    // JSON.parse würde doppelte Schlüssel überschreiben. Nur das exakte Laborschema zulassen.
    const shape=(obj,keys)=>obj && typeof obj==='object' && !Array.isArray(obj) &&
      Object.keys(obj).length===keys.length && keys.every(k=>Object.prototype.hasOwnProperty.call(obj,k));
    const matches=raw.match(/"(?:\\.|[^"\\])*"\s*:/g);
    const integers=raw.match(/:\s*(?:0|[1-9]\d*)(?=\s*[,}])/g);
    if (!matches || matches.length!==2+n*3 || !integers || integers.length!==n*2 ||
        !shape(input,['runSha256','observations']) || !Array.isArray(input.observations) ||
        input.observations.length!==n) throw new Error(de.invalid);
    if (input.runSha256!==review.runSha256) throw new Error(de.mismatch);
    return input.observations.map((row,i)=>{
      const expected=review.observations[i];
      if (!shape(row,['match','tick','plausible']) || row.match!==expected.match ||
          row.tick!==expected.tick || (row.plausible!==null && typeof row.plausible!=='boolean'))
        throw new Error(de.invalid);
      return row.plausible;
    });
  }
  $('file').addEventListener('change',async e=>{
    const file=e.target.files[0];
    e.target.value='';
    if(!file) return;
    $('load').disabled=true;
    try {
      if(file.size>131072) throw new Error(de.invalid);
      const result=unpacked(await file.text());
      if((changed || ratings.some(x=>x!==null)) && !window.confirm(de.replace)) return;
      ratings=result;changed=false;
      visit(Math.max(0,result.indexOf(null)));
      note(de.replaced);
    } catch (err) {
      note(err.message===de.mismatch?de.mismatch:de.invalid,'error');
    } finally {
      $('load').disabled=false;
    }
  });
  $('load').onclick=()=>{playing(false);$('file').click()};
  function download(final) {
    if(final && ratings.some(x=>x===null)) return;
    playing(false);
    const output=new Blob([JSON.stringify(packed(),null,2)+'\n'],{type:'application/json'});
    const href=URL.createObjectURL(output);
    const link=document.createElement('a');
    link.href=href;link.download=final?'review.json':'Sichtung-'+review.runSha256.slice(0,12)+'.json';
    document.body.append(link);link.click();link.remove();
    setTimeout(()=>URL.revokeObjectURL(href),60000);
    changed=false;note(final?de.downloaded:de.saved);
  }
  $('save').onclick=()=>download(false);
  $('finish').onclick=()=>download(true);
  window.addEventListener('beforeunload',e=>{if(changed){e.preventDefault();e.returnValue=''}});
  $('help').onclick=()=>{playing(false);$('instructions').showModal()};
  $('close').onclick=()=>$('instructions').close();
  document.addEventListener('keydown',e=>{
    if ($('instructions').open || e.ctrlKey || e.metaKey || e.altKey || e.target.matches('select,input')) return;
    const key=e.key.toLowerCase();
    if(key===' ' && e.target.matches('button') && e.target!==$('play')) return;
    const action={' ':'play',arrowleft:'back',arrowright:'forward',z:'target',n:'open'}[key];
    if(!action || typeof action!=='string') return;
    e.preventDefault();
    if (e.repeat && (action==='play'||action==='open')) return;
    $(action).click();
  });
  text('runHash',review.runSha256);text('buildHash',buildSha256);text('dataHash',dataSha256);
  new ResizeObserver(draw).observe(canvas);
  visit(0);
})();
