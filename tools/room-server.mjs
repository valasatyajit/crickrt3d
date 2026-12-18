// Development-only simultaneous-turn cricket. Use localhost or a trusted HTTPS reverse proxy.
import http from 'node:http';
import {randomBytes,randomInt} from 'node:crypto';
import {pathToFileURL} from 'node:url';
const token = () => randomBytes(24).toString('hex');
const valid = n => Number.isInteger(n) && n >= 0 && n <= 2;
export function server(roll = () => randomInt(100)) {
  const rooms = new Map();
  function action({op,code,key,turn,lane,choice}) {
    for (const [id,r] of rooms) if(Date.now()-r.time>900000) rooms.delete(id);
    if(op==='create') {
      if(rooms.size>=200) throw Error('Room capacity reached');
      do { code=randomBytes(4).toString('hex').toUpperCase(); } while(rooms.has(code));
      key=token();
      rooms.set(code,{keys:[key],time:Date.now(), moves:[], turn:0,a:0,b:0,last:'Invite your opponent'});
    }
    const r=rooms.get(code);
    if(!r) throw Error('Room missing or expired');
    if(op==='join') {
      if(r.keys.length===2) throw Error('Room full');
      key=token(); r.keys.push(key); r.last='Choose your move';
    }
    const seat=r.keys.indexOf(key);
    if(seat<0) throw Error('Invalid player');
    r.time=Date.now();
    if(op==='play') {
      if(r.keys.length!==2 || turn!==r.turn || turn>=12 || r.moves[seat] ||
        !valid(lane) || !valid(choice)) throw Error('Invalid or stale move');
      r.moves[seat]={lane,choice};
      if(r.moves[0] && r.moves[1]){
        const first = turn<6;
        const [bat,bowl] = first ? r.moves : [r.moves[1],r.moves[0]];
        const distance=Math.abs(bat.lane-bowl.lane);
        const match=(bat.choice+1)%3===bowl.choice;
        const runs=distance===2 ? 0 : distance===1 ? (bat.choice===2?0:1) :
          (match ? [2,4,6] : roll()<30 ? [1,2,4] : [1,1,0])[bat.choice];
        r[first?'a':'b']+=runs;
        r.last='Ball '+(turn%6+1)+'  /  '+runs+' runs';
        r.moves=[];
        r.turn++;
        if(r.turn>6 && r.b>r.a) r.turn=12;
      }
    } else if(!['create','join','status'].includes(op)) throw Error('Bad request');
    return {key,code,seat,turn:r.turn,a:r.a,b:r.b,last:r.last,ready:r.keys.length===2,locked:!!r.moves[seat]};
  }
  return http.createServer(async (req,res)=>{
    res.setHeader('Content-Type','application/json');
    res.setHeader('Cache-Control','no-store');
    try {
      if(req.method!=='POST'||req.url!=='/room'||!req.headers['content-type']?.startsWith('application/json'))
        throw Error('Expected JSON POST /room');
      let body='';
      for await (const chunk of req) {
        body+=chunk;
        if(body.length>1024) throw Error('Request too large');
      }
      res.end(JSON.stringify(action(JSON.parse(body))));
    } catch(e) { res.writeHead(400); res.end(JSON.stringify({error:e instanceof SyntaxError?'Bad JSON':e.message})); }
  });
}
if(process.argv[1] && import.meta.url===pathToFileURL(process.argv[1]).href)
  server().listen(8787,'127.0.0.1',()=>console.log('Match Day rooms ready on http://127.0.0.1:8787/room'));
