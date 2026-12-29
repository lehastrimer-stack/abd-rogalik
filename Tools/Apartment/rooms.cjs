const {rnd,mix,p,r,get,line,box,oval,glint,bevel,grain,shadow,data,block,light,base,finish,ink,wine,paper,lino,runner,squares}=require('./interior.cjs');
const {flowers,lamp,mirror}=require('./hall.cjs');
const {parquet,faded,windowLace,sun,photo,pot,wood,mat}=require('./decor.cjs');
function cushion(x,y,w,h,tone){
    let hi=mix(tone,0xffffec,.62),dark=mix(tone,wine,.45);
    r(x,y+2,w,h-4,dark);r(x+2,y,w-4,h,dark);
    r(x+1,y+2,w-2,h-5,tone);r(x+2,y+1,w-4,h-4,tone);
    r(x+3,y+1,w-6,1,hi);r(x+2,y+2,2,h-6,hi);
    for(let i=0;i<5;i++){
        let dx=rnd(w-8)+4;
        line(x+dx,y+2,x+dx+2,y+4,dark,.24);p(x+dx+1,y+h-4,dark,.7)
    }
}
function rose(x,y,col){
    let dark=mix(col,0x651e41,.55);
    line(x-4,y+1,x+4,y-2,0x607251);r(x-4,y+1,3,2,0x6a8c58);r(x+2,y-2,3,2,0x758749);
    oval(x,y,3,2,col);oval(x+1,y-1,2,2,col);
    p(x+1,y,dark);r(x-1,y,2,1,dark);r(x-1,y-2,2,1,0xffd5bc);r(x-2,y+2,4,1,dark)
}
function bed(x,y,w,h,tone){
    block(x,y,w,h);shadow(x-1,y,w+3,h,7);
    r(x,y-16,w,h+16,ink);
    for(let i=0;i<w;i++){
        let v=y-19-Math.round(7*Math.sin(Math.PI*i/w)**4);
        r(x+i,v,1,15,ink);r(x+i,v+2,1,12,0x62322a);p(x+i,v+1,0xbe7250);p(x+i,v+4,0x924329);
    }
    bevel(x+1,y-10,w-2,h+6,0xffdfba,0xb2817b,0x70403a);
    let pw=Math.floor((w-10)/2);
    cushion(x+4,y-11,pw,17,0xe3c7bc);cushion(x+w-4-pw,y-12,pw,18,0xf6e2c7);
    rose(x+12,y-3,tone);rose(x+24,y+1,tone);
    r(x+1,y+5,w-2,h-12,0xd1938c);
    for(let i=1;i<w-1;i++){
        let dy=Math.floor(Math.sin(i*.18)*1.6+Math.cos(i*.5)*.8);
        let shade=Math.sin(i*.38)*.06+Math.cos(i*.17)*.09;
        r(x+i,y+6+dy,1,h-17,mix(0xf6cfbf,0x8c475b,.20+shade));
        p(x+i,y+6+dy,0xffeed6);r(x+i,y+h-13+dy,1,6,0xab6d65);
        if(i<4||i>w-6)r(x+i,y+7,1,h-13,0x975e61,.38)
    }
    for(let i=0;i<w-8;i+=9)for(let j=12;j<h-16;j+=6){
        line(x+1+i,y+j,x+5+i,y+j+3,0xffdfb8,.48);line(x+5+i,y+j+3,x+9+i,y+j,0xffddda,.55)
    }
    for(let i=x+9;i<x+w-9;i+=16)for(let j=y+12;j<y+h-17;j+=15){
        let t=i+Math.round(Math.cos(j)*4);
        rose(t,j+rnd(4),rnd(4)?tone:0xb65a76)
    }
    for(let i=0;i<w;i++){
        let v=y+h-7-Math.round(6*Math.sin(Math.PI*i/w)**5);
        r(x+i,v,1,y+h-v,0x5d2b2c);p(x+i,v,ink);p(x+i,v+1,0xb86943);p(x+i,v+3,0x441e25)
    }
    for(let i of [x,x+w-4]){bevel(i,y+h-14,4,15,0xc37845,0x733727,ink);oval(i+1,y+h-15,2,2,0xc58850)}
    grain(x+1,y+5,w-2,h-6,.063)
}
function blanket(x,y,w,h,red){
    const dark=red?0x561f2c:0x9d613f,light=red?0xd59371:0xe6bf8c;
    r(x,y,w,h,dark);
    for(let i=0;i<w;i++)for(let j=0;j<h;j++){
        let a=Math.abs((i+2)%10-5),b=Math.abs((j+3)%9-4);
        if(a+b===4||a+b===0||a===4&&b===4)p(x+i,y+j,light,.74);
        else if(a+b===3||a===1&&b===1)p(x+i,y+j,red?0xa64c4c:0xd9a16c)
    }
    for(let i=1;i<w;i+=2)r(x+i,y+h,1,1+rnd(3),0xffebce,.82)
}
function couch(x,y,w,red=true,arm=false){
    block(x,y-20,w,20,15);shadow(x,y-21,w,23);
    r(x,y-32,w,32,ink);
    cushion(x,y-35,w,22,red?0xcaac91:0x90472d);
    r(x+5,y-29,w-10,15,0x653836);
    blanket(x+7,y-32,w-14,14,red);
    r(x+4,y-18,w-8,16,0x38212a);
    blanket(x+5,y-16,w-10,12,red);
    r(x+5,y-17,w-10,2,ink,.5);
    for(let a of [x-1,x+w-8]){
        r(a,y-24,9,24,ink);bevel(a+1,y-23,7,21,0xc98958,red?0x7d4238:0x552c2b,0x3e1f29);
        r(a+2,y-21,5,11,0xe5bc91);r(a+2,y-20,5,9,red?0x994042:0x94532f)
    }
    if(!arm||rnd(2)){
        cushion(x+10,y-25,arm?14:22,arm?13:14,arm?0xe1b786:0xf2ddbe);
        if(arm)rose(x+17,y-18,0xcd493c)
    }
    if(!red)cushion(x+w-31,y-27,20,13,0xf4dcc4);
}
function wallUnit(x,y,w,glass=true){
    wood(x,y,w,48,18,3);
    for(let i=0;i<3;i++){
        const a=x+2+Math.floor((w-4)*i/3),b=x+1+Math.floor((w-4)*(i+1)/3);
        bevel(a,y-47,b-a,13,0xde914a,0x9d592f,0x432231);
        box(a+2,y-45,b-a-4,9,0x5f3226);
        p(b-5,y-37,0xffcc79);
    }
    if(glass){
        let a=x+Math.floor(w*.38),u=w-Math.floor(w*.38)-4;
        r(a,y-34,u,21,0x33262b);r(a+1,y-31,u-2,15,0x534443);
        r(a,y-23,u,2,0x39211f);
        for(let i=3;i<u-5;i+=7)for(let j=0;j<2;j++){
            let v=y-26+j*9;
            oval(a+i,v,3,2,0x847b70);r(a+i-1,v-2,4,2,0xc3b89e);
            r(a+i,v+1,1,2,0xc1bba4);r(a+i-1,v+2,4,1,0xe2c699)
        }
        for(let i=0;i<u;i++)for(let j=0;j<20;j++)p(a+i,y-34+j,0x85c2c7,((i+j)%19<5)?.34:.15);
        r(a+Math.floor(u/2),y-34,2,21,0x452224);box(a,y-34,u,21,0x30202a);
        for(let i=0;i<2;i++){
            bevel(a+i*Math.floor(u/2),y-13,Math.floor(u/2),11,0xb97142,0x924527,0x402328)
        }
    }
}
function tv(x,y,w=54){
    wood(x,y,w,14,16,2);
    const m=x+Math.floor(w/2);
    oval(m,y-15,11,2,0x30232a);r(m-3,y-20,6,5,ink);
    r(m-21,y-44,42,26,ink);bevel(m-20,y-43,40,24,0x535055,0x342c37,0x16141a);
    r(m-18,y-41,36,19,0x1c2633);
    for(let j=0;j<17;j++)for(let i=0;i<34;i++){
        let v=i+j;p(m-17+i,y-40+j,0x789592,v<20?.26:v<24?.14:.05)
    }
    p(m+16,y-20,0xff5d3d);r(m-2,y-20,4,1,0x98837a);r(m-16,y-12,31,5,0x25212b);
    r(m-13,y-11,13,1,0x695a59);r(m+10,y-11,3,1,0x49ca9a);
}
function sample(kind,i){
    let {w,h,flipped,alt,key,title}=kind;
    let j=i%4;
    base(data(key+i,title,w,h,key),key==='Toys'||key==='Bed'?lino:parquet,u=>faded(u,key==='Living'?0xdbccba:key==='Bed'?0xc6c99c:0xbcc6a1));
    let cx=w/2,cy=h/2,wx=flipped?35:w-127;
    let big=flipped?w-112:14,small=flipped?18:w-98;
    let rugWidth=alt?126:142,rugX=cx-rugWidth/2;
    if(key==='Bed')runner(cx-45+10*(j-1),9,90,h-20);
    else {
        let short=j===2||j===3;
        mat(short?cx-105:rugX,short?cy-54:9,short?210:rugWidth,short?110:h-19,key==='Living'?[0xb08e71,0x485039,0x302f2a,0xd9b783]:[0xad826d,0x7c4340,0x542a24,0xd6ac87]);
    }
    windowLace(wx,92,key==='Living'?2:0);
    sun(wx,92,Math.min(h,145),flipped?40:-40);
    if(key!=='Toys'){photo(big+9,-40);photo(big+26,-39,16,17)}
    else {photo(flipped?big-18:big+96,-39,13,16);photo(flipped?big-34:big+111,-38,12,16)}
    if(key==='Bed'){
        bed(big,6,alt?72:80,cy-36,j%2?0xd9878b:0xe184a0);
        wood(small,32,57,20,21,2,true);pot(small+44,10,true);
        wallUnit(alt?big:small,h-9,alt?82:65,false);
        if(j!==1)wood(alt?small:big,h-22,46,16);
        if(j===0)mirror(big+57,-43);
    }
    if(key==='Living'){
        couch(small-5,41,74,true);
        if(alt){tv(big,29,77);flowers(big+74,-26)}
        else{flowers(big+66,-25);wood(big+8,26,54,18);pot(big+29,6,true)}
        let a=alt?(flipped?12:w-106):big;
        couch(a,h-10,41,true,true);
        couch(a+53,h-10-(j===2?16:0),41,true,true);
        let b=alt?big:small;
        if(!alt)tv(b,h-10,60);
        else {wood(b,h-13,54,17,16,2);pot(b+29,h-32,true)}
    }
    if(key==='Toys'){
        wallUnit(big,36,92);
        couch(small-6,47,78,false);
        let a=alt?big:small;
        wood(a,h-10,64,23,17,2);pot(a+13,h-35);
        if(j!==2)couch((alt?small:big)+6,h-13,47,false,true);
    }
    if(j===3||j===1){
        let q=flipped?cx-72:cx+28;
        if(key==='Bed' && q<big+80 && q+44>big)q=flipped?118:w-162;
        wood(q,cy-30,44,11,18,1,true);pot(q+11,cy-42,true);
    }
    if(j===2||j===3){
        let a=flipped?cx+20:cx-82;
        wood(a,cy+56,62,11,25,2,true);
        r(a+3,cy+23,56,17,0xf5edc2,.88);
        for(let z=0;z<52;z+=3){p(a+4+z,cy+24,0xbda288);p(a+4+z,cy+39,0xd89588)}
        pot(a+15,cy+36,true);r(a+40,cy+27,6,11,ink);r(a+41,cy+28,4,1,0x80939b);
    }
    finish(i===0)
}
const specs={Bed:'Спальня',Living:'Гостиная',Toys:'Комната с игрушками',Kitchen:'Кухня'};
function size(key,i){
    return {key,title:specs[key],w:[352,388,332,372,384,344,364,402][i],h:[228,212,208,238,218,206,226,240][i],flipped:i>=4,alt:i%3===0||i===5}
}
function main(){for(let key of ['Bed','Living','Toys'])for(let i=0;i<8;i++)sample(size(key,i),i)}
module.exports={main,bed,couch,wallUnit,blanket,tv,cushion,size,rose};
if(require.main===module)main()
