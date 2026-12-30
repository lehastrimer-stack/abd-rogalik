const fs=require('node:fs'),path=require('node:path');
const dir=path.resolve(__dirname,process.argv.includes('--draft')?'../../Build/IndustrialArt/Draft':'../../Assets/Resources/Industrial');
const {templates}=JSON.parse(fs.readFileSync(path.join(dir,'Plan.json'),'utf8'));
const errors=[];
function checkSize(key,w,h){
    const data=fs.readFileSync(path.join(dir,key+'.png'));
    if(data.readUInt32BE(16)!==w || data.readUInt32BE(20)!==h)errors.push('Image size: '+key);
}
for(const [k,w,h] of [['Foes',832,512],['Mazut',1024,448],['OilEffects',512,288],['Front',50,48],
    ['Side',10,46],['Sill',46,10],['Walk',38,104],['ShopCounter',112,35],['ShopStand',34,18]])checkSize(k,w,h);
let doors=0,walkable=0;
for(const {w,h,key,kind,blocks} of templates){
    checkSize(key,w+20,h+66);
    // Include the objects Unity adds dynamically to the painted room.
    const add=(x,y,w,h)=>blocks.push({x,y,w,h,rise:0});
    if(['Tools','Spares','Cache'].includes(key))add(w/2-21,h/2-48,42,20);
    if(key==='Dispatch'){
        add(w/2-16,h/2-49,32,10);add(w/2-56,h/2-31,112,18);
        for(let d of [-1,1]) add(w/2+78*d-17,h/2-28,34,14);
    }
    for(const [i,b] of blocks.entries()){
        if(b.x<0||b.y<0||b.x+b.w>w||b.y+b.h>h||b.y-b.rise< -56)errors.push(key+' block out of bounds '+i);
        if(blocks.slice(0,i).some(q=>b.x<q.x+q.w && q.x<b.x+b.w && b.y<q.y+q.h && q.y<b.y+b.h))
            errors.push(key+' overlapping block '+i);
    }
    const radius=6,walk=new Uint8Array(w*h);
    for(let y=radius;y<h-radius;y++)walk.fill(1,y*w+radius,(y+1)*w-radius);
    for(const b of blocks)
        for(let y=Math.max(0,b.y-radius);y<Math.min(h,b.y+b.h+radius);y++)
            walk.fill(0,y*w+Math.max(0,b.x-radius),y*w+Math.min(w,b.x+b.w+radius));
    const start=w*h/2+w/2;
    if(!walk[start])errors.push(key+' blocked center');
    let queue=[start];walk[start]=2;
    for(let i=0;i<queue.length;i++){
        const j=queue[i];
        for(let n of [j-1,j+1,j-w,j+w])if(walk[n]===1){walk[n]=2;queue.push(n);}
    }
    if(walk.includes(1))errors.push(key+' unreachable floor');
    walkable+=queue.length;
    const points=key==='Gate'?[[w-7,h/2,0]]:key==='Freight'?[[6,h/2,0],[w-18,h/2,0]]:
        [[6,h/2,0],[w-7,h/2,0],[w/2,6,1],[w/2,h-7,1]];
    for(let [x,y,v] of points){
        for(let i=-13;i<13;i++)if(walk[(v?y:y+i)*w+(v?x+i:x)]!==2)errors.push(key+' blocked approach '+[x,y,i]);
        doors++;
    }
}
if(errors.length)throw Error(errors.join('\n'));
console.log('PASS:',templates.length,'rooms,',doors,'approaches,',walkable,'connected positions, all atlas sizes.');
