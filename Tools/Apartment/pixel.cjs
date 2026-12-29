const fs=require("node:fs"), z=require("node:zlib");
const path=require("node:path");
const u32=i=>{const b=Buffer.alloc(4);b.writeUInt32BE(i>>>0);return b;};
function chunk(t,buf){
    let b=Buffer.concat([Buffer.from(t),buf]);
    return Buffer.concat([u32(buf.length),b,u32(z.crc32(b))]);
}
function save(n,w,h,fn,scale=1) {
    if (!path.isAbsolute(n)) n=path.resolve(__dirname,'../../Build/ApartmentArt',n);
    fs.mkdirSync(path.dirname(n),{recursive:true});
    const W=w*scale,H=h*scale,row=W*4+1,raw=Buffer.alloc(row*H);
    for(let i=0;i<H;i++)for(let j=0;j<W;j++){
        let c=fn(Math.floor(j/scale),Math.floor(i/scale));
        if(c)raw.writeUInt32BE(Number.parseInt(c.length===6?c+'ff':c,16),row*i+j*4+1);
    }
    fs.writeFileSync(n+'.png',Buffer.concat([Buffer.from('89504e470d0a1a0a','hex'),
        chunk('IHDR',Buffer.concat([u32(W),u32(H),Buffer.from([8,6,0,0,0])])),
        chunk('IDAT',z.deflateSync(raw,{level:9})),chunk('IEND',Buffer.alloc(0))]));
}
function canvas(w,h,inks={}) {
    let data=Array.from({length:h},()=>Array(w)),ox=0,oy=0;
    function at(x,y,c){x=Math.round(x)+ox;y=Math.round(y)+oy;if(x>=0&&x<w&&y>=0&&y<h)data[y][x]=inks[c]||c;}
    function get(x,y){return data[y]?.[x]}
    function r(x,y,a,b,c){for(let j=0;j<b;j++)for(let i=0;i<a;i++)at(x+i,y+j,c)}
    function el(x,y,a,b,c){for(let j=Math.ceil(y-b);j<=y+b;j++)for(let i=Math.ceil(x-a);i<=x+a;i++)if(((i-x)/a)**2+((j-y)/b)**2<=1)at(i,j,c)}
    function l(x,y,a,b,c,d=1){let t=Math.max(1,Math.abs(a-x),Math.abs(y-b));for(let i=0;i<=t;i++)r(x+(a-x)*i/t,y+(b-y)*i/t,d,d,c)}
    function path(c,...pts){for(let i=2;i<pts.length;i+=2)l(...pts.slice(i-2,i+2),c)}
    function art(x,y,s){s.trimEnd().split('\n').forEach((line,j)=>[...line].forEach((c,i)=>{if(c!=='.'&&c!==' ')at(x+i,y+j,c)}))}
    function outline(c) {let pts=[];for(let i=0;i<w;i++)for(let j=0;j<h;j++)if(!get(i,j)&&(get(i+1,j)||get(i-1,j)||get(i,j+1)||get(i,j-1)))pts.push([i,j]);ox=oy=0;pts.forEach(([x,y])=>at(x,y,c))}
    function shift(x=0,y=0){ox=x;oy=y}
    return {get,at,r,el,l,path,art,outline,shift};
}
function exportArt(n,w,h,frames,preview,zoom=8){
    save(n,w*frames.length,h,(x,y)=>frames[Math.floor(x/w)].get(x%w,y));
    save(n+'Preview',(w+4)*preview.length+4,h+8,(x,y)=>{
        let k=Math.floor((x-4)/(w+4)),u=(x-4)%(w+4);
        return preview[k]?.get(u,y-4) || (y>=h+1?'233039':'32454b');
    },zoom);
}
module.exports={save,canvas,exportArt};
