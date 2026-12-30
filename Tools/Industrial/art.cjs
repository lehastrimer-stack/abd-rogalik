// Shared low-resolution drawing primitives. Asset coordinates are game pixels.
const fs=require('node:fs'),path=require('node:path');
const {randomUUID}=require('node:crypto');
const {canvas,save}=require('../Apartment/pixel.cjs');
const root=path.resolve(__dirname,'../..');
const out=path.join(root,'Build/IndustrialArt');
const resources=path.join(root,'Assets/Resources');
const write=process.argv.includes('--write');
const folder=write?path.join(resources,'Industrial'):path.join(out,'Draft');
fs.mkdirSync(folder,{recursive:true});

function meta(file,source){
    if(!write||fs.existsSync(file+'.meta'))return;
    const template=fs.readFileSync(path.join(resources,source+'.meta'),'utf8');
    fs.writeFileSync(file+'.meta',template.replace(/^guid: .+$/m,'guid: '+randomUUID().replaceAll('-','')));
}
meta(folder,'Apartment');
function png(name,w,h,pixel){
    const file=path.join(folder,name);
    save(file,w,h,pixel);
    meta(file+'.png','Apartment/Foes.png');
}
function catalog(templates){
    const file=path.join(folder,'Plan.json');
    fs.writeFileSync(file,JSON.stringify({templates},null,2)+'\n');
    meta(file,'Apartment/Plan.json');
}

function seeded(seed){
    let state=seed>>>0;
    return n=>{state=(Math.imul(state,1664525)+1013904223)>>>0;return Math.floor(state*n/4294967296)};
}
function tint(col,by){
    let v=parseInt(col,16);
    return [v>>16,v>>8&255,v&255].map(n=>Math.max(0,Math.min(255,n+by)).toString(16).padStart(2,'0')).join('');
}
function surface(w,h,inks){
    const p=canvas(w,h,inks);
    function poly(color,...pts) {
        const ys=pts.filter((_,i)=>i%2),lo=Math.floor(Math.min(...ys)),hi=Math.ceil(Math.max(...ys));
        for(let y=lo;y<=hi;y++){
            const ends=[];
            for(let i=0;i<pts.length;i+=2){
                let j=(i+2)%pts.length,x0=pts[i],y0=pts[i+1],x1=pts[j],y1=pts[j+1];
                if((y0<=y && y<y1)||(y1<=y && y<y0))ends.push(x0+(y-y0)*(x1-x0)/(y1-y0));
            }
            ends.sort((a,b)=>a-b);
            for(let i=1;i<ends.length;i+=2){
                const x=Math.ceil(ends[i-1]);
                p.r(x,y,Math.floor(ends[i])-x+1,1,color);
            }
        }
        p.path(color,...pts,pts[0],pts[1]);
    }
    function arc(x,y,rx,ry,c,start=0,end=Math.PI*2,d=1){
        const steps=Math.ceil(Math.max(rx,ry)*(end-start)*1.5);
        for(let i=0;i<=steps;i++){
            const t=start+(end-start)*i/steps;
            p.r(x+rx*Math.cos(t),y+ry*Math.sin(t),d,d,c);
        }
    }
    return {...p,w,h,poly,arc};
}
function atlas(name,rows,previewColumns,zoom=3){
    const {w,h}=rows[0][0];
    const sample=(x,y)=>rows[Math.floor(y/h)][Math.floor(x/w)].get(x%w,y%h);
    png(name,w*rows[0].length,h*rows.length,sample);
    save(path.join(out,name+'Preview'),w*previewColumns.length,h*rows.length,(x,y)=>
        sample(w*previewColumns[Math.floor(x/w)]+x%w,y) || ((Math.floor(x/w)+Math.floor(y/h))%2?'49575a':'414f52'),zoom);
}
module.exports={surface,seeded,tint,png,atlas,catalog,out,folder,save};
