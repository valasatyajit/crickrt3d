// Portable smoke checks. The C# score subset is projected to JS for environments without Unity.
// The Editor's Test Match Scoring menu is the native check.
import assert from 'node:assert/strict';
import {readFileSync} from 'node:fs';
import {server} from './room-server.mjs';
import vm from 'node:vm';
const read = name => readFileSync(new URL('../Cricket-3D-Starter/Assets/Scripts/MatchDay/'+name,import.meta.url),'utf8');
const src=read('Score.cs');
const projection=src.slice(src.indexOf('class Score'),src.lastIndexOf('}'))
  .replace(/public (int|bool|string) /g,'')
  .replace(/public void Add\([^)]+\)\s*\{/,'Add(completed,wide,noBall,wicket) {')
  .replace('void Swap','Swap')
  .replace(/\b(bool|int) /g,'let ')
  .replace(/\.Length/g,'.length').replace(/\.Substring/g,'.substring').replace(/\.IndexOf/g,'.indexOf')
  .replace(/\bSwap\(\);/g,'this.Swap();')
const names=Array.from(src.matchAll(/public (?:int|bool|string) (\w+) =/g),m=>m[1]);
const methods=projection.indexOf('Swap()');
const body=projection.slice(0,methods)+projection.slice(methods).replace(new RegExp('\\b('+names.join('|')+')\\b','g'),'this.$1');
const Score=vm.runInNewContext(body+'\nScore',{}, {timeout:1000});
let s=new Score();
const play=(n=0,w=false,nb=false,out='')=>s.Add(n,w,nb,out);
play(0,true,true,'Bowled'); play(0,true);
assert.deepEqual([s.balls,s.extras,s.runs,s.free],[0,2,2,true]);
play(1,false,false,'Caught');
assert.deepEqual([s.wickets,s.free,s.striker],[0,false,2]);
for(let i=0;i<5;i++) play();
assert.equal(s.striker,1);
for(let i=0;i<6;i++) play();
assert.deepEqual([s.first,s.firstExtras,s.innings,s.balls],[3,2,2,0]);
play(4);play(6);
assert.ok(s.finished && s.runs===4);
s=new Score();
for(let i=0;i<10;i++)play(0,false,false,'Bowled');
assert.equal(s.firstWickets,10);
play(0,true);
assert.ok(s.finished);
s=new Score();s.limit=120;
for(let i=0;i<240;i++) play(1);
assert.ok(s.finished && s.first===120 && s.runs===120);
s=new Score();play(0,false,true,'Run out');assert.ok(s.free && s.wickets===1);
console.log('Scoring projection OK: extras, strike, free hit, chase, all out, tie, run out, history trimming');
const app=server(()=>99);
await new Promise(resolve=>app.listen(0,'127.0.0.1',resolve));
try{
  const url='http://127.0.0.1:'+app.address().port+'/room';
  async function post(data,ok=true){
    const res=await fetch(url,{method:'POST',headers:{'Content-Type':'application/json'},body:JSON.stringify(data)});
    assert.equal(res.ok,ok);
    return res.json();
  }
  const a=await post({op:'create'}),code=a.code;
  const b=await post({op:'join',code});
  await post({op:'join',code},false);
  await post({op:'status',code,key:'bad'},false);
  const move=(key,turn,lane=1,choice=1)=>({op:'play',code,key,turn,lane,choice});
  await post(move(a.key,0,3),false);
  for(let i=0;i<12;i++){
    const pending=await post(move(a.key,i));
    assert.ok(pending.locked);
    await post(move(a.key,i),false);
    const state=await post({op:'status',code,key:b.key});
    assert.equal(state.locked,false);
    assert.ok(!('moves' in state) && state.key===b.key);
    const result=await post(move(b.key,i,1,i<6?2:1));
    assert.equal(result.turn,i+1);
    await post(move(b.key,i),false);
    if(i===11) assert.deepEqual([result.a,result.b],[24,6]);
  }
  await post(move(b.key,12),false);
  const c=await post({op:'create'}),d=await post({op:'join',code:c.code});
  for(let i=0;i<7;i++){
    await post({...move(c.key,i,0),code:c.code});
    const result=await post({...move(d.key,i,i<6?2:0),code:c.code});
    if(i===6) assert.equal(result.turn,12);
  }
  console.log('Room HTTP tests OK: both innings, privacy, stale/invalid/duplicate moves, early chase, full rooms, terminal state');
}finally{ app.close(); }
