const {rnd,mix,p,r,get,line,box,oval,glint,bevel,grain,shadow,data,block,light,base,finish,ink,wine,paper,lino,runner,squares}=require('./interior.cjs');
const {flowers,lamp}=require('./hall.cjs');
const {parquet,faded,windowLace,sun,photo,pot,wood,mat}=require('./decor.cjs');
const {size,rose}=require('./rooms.cjs');
function plate(x,y){
    oval(x,y+1,7,4,0x77514c);oval(x,y,7,4,0xe2dcca);
    oval(x,y-1,7,3,0xffffef);oval(x,y-1,5,2,0xa9bbc0);oval(x,y,4,1,0xedece0)
}
function mug(x,y,c=0xffefcd){
    box(x+1,y-4,5,4,0x9c7564);box(x+1,y-5,5,4,c);oval(x,y,4,2,ink,.5);
    bevel(x-3,y-6,7,7,paper,c,0x8e7166);oval(x,y-6,3,1,0xfffcdd);r(x-2,y-6,5,1,0x723422)
}
function stove(x,y){
    block(x,y-24,42,24);shadow(x,y-19,42,20);
    r(x,y-43,42,43,ink);bevel(x+1,y-42,40,41,0xfff8e6,0xcac1ab,0x938987);
    r(x+2,y-41,38,19,0xf7edd5);
    for(let i=0;i<4;i++){
        let u=x+11+(i%2)*19,v=y-37+Math.floor(i/2)*10;
        oval(u,v,6,4,0x484248);oval(u,v,5,3,0xa6a09a);oval(u,v,3,2,ink);
        r(u-8,v,17,1,ink);r(u,v-4,1,9,ink)
    }
    bevel(x+1,y-22,40,6,0xfffdee,0xefe9d2,0xa19b8f);
    for(let i=0;i<5;i++){oval(x+7+i*7,y-19,2,2,0x6a6361);r(x+6+i*7,y-20,2,2,0xfff5dc)}
    r(x+4,y-15,34,13,0x675e58);r(x+6,y-12,30,9,0x39383f);
    r(x+9,y-14,24,2,0xf5ebca);r(x+10,y-10,15,2,0x88725d,.6);
    r(x+22,y-45,17,3,ink);bevel(x+24,y-47,13,12,0xfffdeb,0xefe1c0,0x78797e);
    rose(x+31,y-41,0xce6452);
    oval(x+30,y-47,7,3,0x908987);oval(x+30,y-48,6,2,paper);r(x+29,y-51,3,3,ink);
}
function fridge(x,y){
    block(x,y-22,36,22,40);shadow(x,y-20,36,20);
    r(x,y-62,36,62,ink);bevel(x+1,y-61,34,60,0xffffff,0xdfd7bf,0x8c8585);
    r(x+2,y-60,31,13,0xfff5df);r(x+1,y-47,34,1,0xb7afa2);
    r(x+1,y-30,34,2,0x786868);r(x+4,y-34,16,2,0x927c6a);r(x+4,y-26,3,12,0x9a8b7b);
    bevel(x+21,y-20,9,12,paper,0xffefcb,0xab9f9e);r(x+23,y-17,5,1,0x7d8e86);r(x+23,y-14,3,1,0x7d8e86);
    oval(x+26,y-20,2,2,0xba3f34);r(x+13,y-43,13,2,0x707672)
}
function cabinets(x,y,w){
    wood(x,y,w,20,22,3,true);
    bevel(x-1,y-42,w+2,24,0xffdeb0,0xe7b57b,0x7d4a36);
    r(x,y-42,w,3,0x925432);r(x,y-31,w,2,0xb17041);
    for(let j=0;j<4;j++)mug(x+8+j*10,y-33,[0xf8e4c1,0xf6e3c9,0xcc7740,0x96a276][j]);
    plate(x+14,y-25);mug(x+30,y-20);oval(x+w-16,y-26,8,3,0x76513b);
    bevel(x+w-24,y-33,16,7,0xf8c954,0xd18d32,0x946537);oval(x+w-16,y-33,8,2,0xf6c346);
    r(x+w-18,y-37,4,3,0x785029);
    r(x,y-68,w,27,ink);
    for(let i=0;i<3;i++){
        bevel(x+1+i*24,y-67,23,25,0xffd998,0xe4ac6d,0x9d673e);
        box(x+4+i*24,y-64,17,17,0xe9b879);r(x+17+i*24,y-47,3,2,0x743c26)
    }
}
function dinner(x,y,w,h){
    block(x,y-h,w,h,16);shadow(x,y-h,w,h);
    for(let i of [x+3,x+w-8])bevel(i,y-24,5,24,0xc58350,0x7e442e,0x4f2324);
    r(x-1,y-16-h,w+2,h+8,ink);r(x,y-15-h,w,h+6,0xf3ddc1);
    for(let i=0;i<w;i++)for(let j=0;j<h+6;j++){
        let c=((i%12<5)?1:0)+((j%12<5)?1:0);
        if(c)p(x+i,y-h-15+j,0xc56972,c*.23);
        if(j>h-2)p(x+i,y-h-15+j,0x6b4244,.34)
    }
    r(x,y-16,w,2,0xffedca,.95);r(x,y-11,w,1,0xb35761);
    plate(x+15,y-21);plate(x+w-17,y-h-7);
    mug(x+w-11,y-20,0xffdb94);mug(x+10,y-h-6);
    if(w>55){
        bevel(x+24,y-20-h,22,16,0xfff6dc,0xc8bc9e,0x746257);r(x+26,y-17-h,12,9,0x3c3942);r(x+41,y-16-h,2,3,0x574946);
        r(x+42,y-23,9,4,0x547643);p(x+43,y-22,0xc5c97b)
    }
}
function kitchen(i){
    let {w,h,flipped,alt,key,title}=size('Kitchen',i);
    w-=22;
    base(data(key+i,title,w,h,key),lino,u=>faded(u,0xe0d5b9));
    const a=flipped?w-128:8,b=flipped?23:w-115;
    windowLace(b,88);sun(b,88,h*.65|0,flipped?59:-59);
    runner(w/2-47,5,94,h-12);
    cabinets(a,31,74);stove(a+77,28);
    if(i===2||i===6){
        dinner(b,62,73,37);fridge(a+3,h-9);wood(b+17,h-14,52,15,13,2,true)
    }else{
        dinner(b+(alt?0:20),h-9,alt?81:59,alt?46:37);
        fridge(a+(alt?5:58),h-7);
        wood(b+9,29,53,18,16,2,true);pot(b+20,7,true);plate(b+44,7)
    }
    if(i%2===1){
        let u=a+(flipped?12:62);
        wood(u,h/2+66,45,14,24,2,true);mug(u+23,h/2+42);plate(u+11,h/2+44)
    }
    finish(!i)
}
function tiled(w,h,green){
    let palette=green?[0x42695b,0x658465,0x86a780,0x284c47]:[0x476483,0x789db0,0xa4c5c6,0x37536b];
    for(let i=0;i<w;i+=16)for(let j=0;j<h;j+=13){
        bevel(i,j,16,13,palette[2],mix(palette[1],palette[0],rnd(6)/10),palette[3]);
        line(i+1,j+6,i+5,j+2,palette[2],.54)
    }
}
function bathWall(w,green){
    for(let j=0;j<3;j++)for(let i=0;i<w;i+=16){
        let y=-48+j*16;
        bevel(i,y,16,16,0xfff8de,j<2?(green?0xd4d3bd:0xb8cdda):(green?0x728950:0x547d9c),j<2?0xa9afb5:0x394751);
        for(let z=0;z<3;z++)line(i+2+z,y+9,i+8+z,y+2,0xfff2d6,.15)
        if((i/16)%4===1&&j===1){oval(i+8,y+7,2,3,0x869596);p(i+8,y+6,paper)}
    }
    r(0,-18,w,3,0xf2e5be);for(let i=0;i<w;i+=5)r(i,-17,3,1,green?0x718353:0x3a6482)
}
function bath(green,i){
    let w=green?154:112,h=160-i*12,cx=w/2;
    base(data((green?'Bath':'WC')+i,green?'Ванная':'Туалет',w,h,green?'bath':'wc'),
        (w,h)=>tiled(w,h,green),w=>bathWall(w,green));
    runner(cx-29,h-59,58,51);
    if(green){
        block(12,1,130,38);shadow(13,1,130,40);
        r(12,-11,130,51,ink);bevel(13,16,128,23,0x9cb583,0x337158,0x265242);
        box(17,19,120,17,0x50975f);r(76,24,3,5,0xa7b299);
        bevel(13,-10,128,29,0xfffaff,0xf7f1df,0x93999f);
        bevel(17,-7,119,21,0x949396,0xb4bdba,0xfffff7);
        for(let j=0;j<16;j++)r(18,-6+j,117,1,0xfff9e8,j/17);
        oval(121,3,3,2,0x647078);
        r(18,-20,5,12,0x387652);r(19,-22,3,3,0xefe7be);r(19,-15,3,4,0x8cab63);
        r(122,-28,3,22,0x5c6d6c);r(123,-27,1,20,0xf4f4d2);
        r(117,-25,14,3,0x6a7470);r(118,-25,12,1,0xfffffa);
        line(132,-22,134,7,0x686767);line(132,-22,138,3,0x888a88);
        bevel(109,12,17,17,0xffe98a,0xd5ae4b,0x98633e);r(110,24,15,2,0xffde81);
        let x=i?110:5;
        block(x,h-37,39,29,21);shadow(x,h-38,39,29);
        bevel(x,h-58,39,49,0xffffff,0xd6d2c2,0x746766);
        bevel(x+1,h-57,37,15,0xffffee,0xf5eed8,0xbebbac);
        oval(x+19,h-24,11,10,0x838388);oval(x+19,h-24,9,8,0x3f4954);oval(x+17,h-26,5,4,0x738999);
        r(x+4,h-39,15,3,0xa0a5a2);r(x+29,h-39,5,3,0x455158);
    }else{
        block(cx-17,3,34,43);shadow(cx-17,6,34,39);
        bevel(cx-16,-20,32,28,0xfffefa,0xf4f2dc,0x747c84);
        r(cx-3,-19,7,2,0x666d78);
        oval(cx,23,13,21,0xb1b5b4);oval(cx,16,18,17,0x687d8b);oval(cx,14,18,16,0xfdf8e3);oval(cx,12,13,11,0x889c9e);oval(cx,15,12,9,0xcedadb);oval(cx,18,7,5,0x6c9db1);
        let a=i?12:w-25;block(a,1,13,19);
        bevel(a,0,13,20,0xebe5d7,0xbbb9b0,0x655f60);oval(a+6,0,6,4,0x716964);oval(a+6,-1,6,3,0xeeeaca);
        bevel(9,-21,14,12,0xfffffe,0xece3d0,0x798697);r(12,-20,4,2,0x79776c)
    }
    light(cx,-14,116,true);finish(i===0)
}
function main(){for(let i=0;i<8;i++)kitchen(i);for(let i=0;i<2;i++){bath(true,i);bath(false,i)}}
module.exports={main,plate,mug,dinner,tiled};
if(require.main===module)main()
