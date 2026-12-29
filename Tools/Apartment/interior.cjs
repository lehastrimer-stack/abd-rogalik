const {save}=require('./pixel.cjs');
const fs=require('node:fs');
const path=require('node:path');
const out=path.resolve(__dirname,process.argv.includes('--write')?'../../Assets/Resources/Apartment':'../../Build/ApartmentArt/Draft');
fs.mkdirSync(out,{recursive:true});
let img,W,H,state=97,room;
const rooms=[];
const ink=0x241a26, wine=0x4a222d, paper=0xffecb9;
const hex=c=>c?c.toString(16).padStart(6,'0'):null;
const rnd=n=>Math.floor((state=(state*16807)%2147483647)/2147483647*n);
function mix(c,k,t){
    if(t>=1)return k;
    let a=1-t;
    return (Math.round((c>>16)*a+(k>>16)*t)<<16)+(Math.round(((c>>8)&255)*a+((k>>8)&255)*t)<<8)+Math.round((c&255)*a+(k&255)*t);
}
const index=(x,y)=>(y+56)*W+x+10;
function get(x,y){return img[index(x,y)]}
function p(x,y,c,t=1){
    x=Math.round(x);y=Math.round(y);if(x< -10||x>=W-10||y< -56||y>=H-56)return;
    const i=index(x,y);img[i]=t===1?c:mix(img[i],c,t);
}
function r(x,y,w,h,c,t=1){for(let j=0;j<h;j++)for(let i=0;i<w;i++)p(x+i,y+j,c,t)}
function line(x,y,a,b,c,t=1){const n=Math.max(Math.abs(a-x),Math.abs(b-y),1);for(let i=0;i<=n;i++)p(x+(a-x)*i/n,y+(b-y)*i/n,c,t)}
function box(x,y,w,h,c,t=1){r(x,y,w,1,c,t);r(x,y+h-1,w,1,c,t);r(x,y+1,1,h-2,c,t);r(x+w-1,y+1,1,h-2,c,t)}
function oval(x,y,a,b,c,t=1){for(let i=-Math.floor(b);i<=b;i++){let d=Math.floor(a*Math.sqrt(1-i*i/(b*b))+.2);r(x-d,y+i,d*2+1,1,c,t)}}
function glint(x,y,a,b,c,t=1){
    for(let i=-a;i<=a;i++)for(let j=-b;j<=b;j++){
        let q=1-(i*i/(a*a)+j*j/(b*b));
        if(q>0&&get(x+i,y+j))p(x+i,y+j,c,t*q*q);
    }
}
function bevel(x,y,w,h,top,face,dark){
    r(x,y,w,h,face);r(x,y,w,1,top);r(x,y,1,h-1,top);r(x+w-1,y,1,h,dark);r(x,y+h-1,w,1,dark)
}
function grain(x,y,w,h,t=.06){
    for(let j=0;j<h;j++)for(let i=0;i<w;i++){
        const d=rnd(13)-6;
        if(d && get(x+i,y+j))p(x+i,y+j,d<0?ink:paper,t*Math.abs(d)/6)
    }
}
function shadow(x,y,w,h,d=6){
    for(let i=d;i>=0;i--)r(x-i,y-i/2,w+i*2,h+i*1.6,0x211425,.62/(d+1))
}
function data(key,name,w,h,kind){return {key,name,w,h,kind,blocks:[],lights:[]}}
function block(x,y,w,h,rise=0){room.blocks.push({x,y,w,h,rise})}
function light(x,y,radius,day=false){room.lights.push({x,y,radius,day})}
function lino(w,h){
    const tones=[0x845341,0x895944,0x885742,0x925f4a,0x8e5c46,0x97634b];
    for(let y=0;y<h;y+=24)for(let x=0;x<w;x+=32){
        let t=tones[rnd(6)];
        bevel(x,y,32,24,0x613c35,t,0xb87e59);
        box(x+2,y+2,28,20,0xbd845d,.53);
        box(x+3,y+3,26,18,0x603432,.8);
        for(let i=-9;i<=9;i++)for(let j=-13;j<=13;j++){
            let a=Math.abs(i)*1.5+Math.abs(j);
            if(a>14||a<=4)p(x+j+16,y+i+12,0x52272b,a>=19?.12:.4);
            else if(a>11.8||a<6.2)p(x+16+j,y+i+12,0xd18d60,a>13?.52:.24);
            else if((i%3===0&&Math.abs(j)<2)||(j%4===0&&Math.abs(i)<2))p(x+16+j,y+i+12,0x52272b,.32);
        }
        for(let z=0;z<17;z++)r(x+1+rnd(26),y+rnd(24),1+rnd(4),1,0x4a2424,.13)
    }
}
function runner(x,y,w,h){
    shadow(x,y,w,h,3);
    bevel(x,y,w,h,0xc18a6b,0x4a3738,ink);
    box(x+2,y+2,w-4,h-4,0x805047);
    box(x+5,y+4,w-10,h-8,0x352a2e);
    for(let i=0;i<4;i++)box(x+7+i,y+6+i,w-14-2*i,h-12-2*i,[0xcb7843,0xe2914e,0xc56e3c,0xa65a37][i]);
    box(x+13,y+12,w-26,h-24,0x987465);
    r(x+15,y+14,w-30,h-28,0x986c5d);
    for(let i=15;i<w-15;i++)for(let j=14;j<h-14;j++){
        if((i+j)%3===1)p(x+i,y+j,0x613b38,.13)
        if((i-j)%4===1)p(x+i,y+j,paper,.09)
    }
    for(let i=x+1;i<x+w-1;i+=2){r(i,y-rnd(3),1,3,0xd0a780,.8);r(i,y+h,1,1+rnd(3),0xd0a780,.8)}
    grain(x,y,w,h,.115)
}
function squares(w){
    r(0,-50,w,50,0xdbc9a7);
    for(let y=-58;y<0;y+=22)for(let x=-8;x<w;x+=28){
        box(x,y,21,17,0xad9b88,.64);box(x+1,y+1,21,17,0xffefd2,.5);
        box(x+13,y+10,12,11,0xac9785,.58);box(x+14,y+11,12,11,paper,.4);
        r(x+18,y+13,5,5,0xd0bfa1);box(x+2,y+3,6,5,0xc7b598);
    }
}
function base(d,floor=lino,wall=squares){
    room=d;const {w,h}=d; W=w+20;H=h+66;img=new Uint32Array(W*H);
    state=(w*119+h*3);
    floor(w,h);
    for(let y=h;y<h+24;y++)r(-10,y,w+20,1,0);
    r(w,-56,10,h+56,0);
    grain(0,0,w,h);
    wall(w);
    r(-10,-56,10,h+66,0);r(w,-56,10,h+66,0);
    grain(0,-48,w,45,.05);
    for(let y=0;y<18;y++)r(0,y,w,1,ink,.42*(1-y/18)**2);
    for(let i=0;i<22;i++){
        r(i,-48,1,h+48,ink,.35*(1-i/22)**2);
        r(w-1-i,-48,1,h+48,ink,.35*(1-i/22)**2);
        r(0,h-1-i,w,1,ink,.32*(1-i/22)**2);
    }
    r(0,-5,w,5,0x49252b);r(0,-5,w,1,0x9a5743);r(0,-3,w,2,0x683630);
    r(-10,-56,w+20,9,ink);bevel(-8,-55,w+16,7,0xddb782,0x996c58,0x4e3535);
    r(-6,-54,w+12,2,0xc0946d);r(0,-47,w,2,0xa57d63);r(0,-46,w,1,paper);
    for(const x of [-10,w]){
        r(x,-56,10,h+66,ink);bevel(x+2,-54,6,h+62,0xbb825f,0x715048,0x432936);
        r(x+3,-53,2,h+60,0x916048)
    }
    r(-10,h,w+20,10,ink);bevel(-8,h+2,w+16,6,0xc19063,0x805244,0x4f3030);
    for(let i=0;i<9;i++){
        for(const [x,y,a,b] of [[-10,-56,1,1],[w+9,-56,-1,1],[-10,h+9,1,-1],[w+9,h+9,-1,-1]])p(x+a*i,y+b*i,ink,.86);
    }
}
function finish(preview=false){
    const {w,h,key}=room;
    for(let b of room.blocks) if(b.x<0||b.y<0||b.x+b.w>w||b.y+b.h>h)throw Error(key+' bounds '+JSON.stringify(b));
    for(let b of room.blocks)for(let a of room.blocks)if(a!==b&&a.x<b.x+b.w&&a.x+a.w>b.x&&a.y<b.y+b.h&&a.y+a.h>b.y)throw Error(key+' furniture overlap');
    const pix=(x,y)=>hex(img[y*W+x]);
    if(preview)save(key+'Preview',W+12,H+12,(x,y)=>x>=6&&x<W+6&&y>=6&&y<H+6&&pix(x-6,y-6)||'11171a',3);
    rooms.push(room);
    save(out+'/'+key,W,H,pix);
}
function catalog(){fs.writeFileSync(out+'/Plan.json','{ "templates": [\n'+rooms.map(a=>'  '+JSON.stringify(a)).join(',\n')+'\n]}\n')}
function tile(name,x,y,w,h){save(out+'/'+name,w,h,(i,j)=>hex(get(x+i,y+j)))}
module.exports={save,hex,rnd,mix,p,r,get,line,box,oval,glint,bevel,grain,shadow,data,block,light,base,finish,ink,wine,paper,lino,runner,squares,catalog,tile};
