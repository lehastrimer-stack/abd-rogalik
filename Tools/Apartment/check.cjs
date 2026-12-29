const fs=require('node:fs');
const path=require('node:path');
const catalog=process.argv.includes('--draft')?'../../Build/ApartmentArt/Draft':'../../Assets/Resources/Apartment';
const {templates}=JSON.parse(fs.readFileSync(path.resolve(__dirname,catalog,'Plan.json'),'utf8'));
for(const kind of ['hall','bath','wc','balcony','shop','neighbor','stairs']){
  if(!templates.some(room=>room.kind===kind))throw Error('Missing apartment room: '+kind);
}
for(const key of [...templates.map(room=>room.key),'ShopCounter','ShopStand']){
  if(!fs.existsSync(path.resolve(__dirname,catalog,key+'.png')))throw Error('Missing artwork: '+key+'.png');
}
let total=0,passed=0,unreachable=0;
for(let {w,h,key,kind,blocks} of templates){
  let walk=new Uint8Array(w*h),radius=6;
  function paint(x,y,width,height,v){
     for(let j=Math.max(0,y);j<Math.min(h,y+height);j++)
         walk.fill(v,j*w+Math.max(0,x),j*w+Math.min(w,x+width))
  }
  paint(radius,radius,w-2*radius,h-2*radius,1);
  for(let b of blocks)paint(b.x-radius,b.y-radius,b.w+2*radius,b.h+2*radius,0);
  let seed=w*(h/2)+w/2;
  if(!walk[seed])throw Error('Blocked center '+key);
  let queue=[seed];walk[seed]=2;
  for(let i=0;i<queue.length;i++){
    let j=queue[i];
    for(let n of [j+1,j-1,j-w,j+w])if(walk[n]===1){walk[n]=2;queue.push(n)}
  }
  let blocked=walk.reduce((s,n)=>s+(n===1),0);
  if(blocked){console.log(key,blocked,'unreachable pixels');unreachable+=blocked}
  let exits;
  if(kind==='hall')exits=[[w-1-radius,h/2,0],[90,radius,1],[246,radius,1]];
  else if(['wc','bath'].includes(kind))exits=[[w/2,h-1-radius,1]];
  else if(kind==='stairs')exits=[[radius,h/2,0],[w-18,h/2,0]];
  else exits=[[radius,h/2,0],[w-1-radius,h/2,0],[w/2,radius,1],[w/2,h-1-radius,1]];
  for(let [x,y,v] of exits){
    for(let a=-13;a<13;a++){
        let dx=v?x+a:x,dy=v?y:y+a;
        if(walk[dy*w+dx]!==2)throw Error('Unreachable '+key+' '+dx+','+dy);
        total++;
    }
    passed++;
  }
}
if(unreachable)throw Error('Disconnected floor area: '+unreachable+' pixels');
console.log('PASS:',templates.length,'rooms,',passed,'possible openings,',total,'approach points at radius 6,',unreachable,'unreachable pixels.');
