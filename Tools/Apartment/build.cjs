const {rnd,mix,p,r,get,line,box,oval,glint,bevel,grain,shadow,data,block,light,base,finish,ink,wine,paper,lino,runner,squares,catalog}=require('./interior.cjs');
const {flowers,lamp,mirror,hall}=require('./hall.cjs');
const {doors,parquet,faded,windowLace,sun,photo,pot,wood,mat}=require('./decor.cjs');
const {main,bed,couch,wallUnit,blanket,tv,cushion,size,rose}=require('./rooms.cjs');
const kitchen=require('./kitchen.cjs');
function panel(w,h,vertical=false){
    for(let i=0;i<w;i+=vertical?13:24)for(let j=0;j<h;j+=vertical?64:89){
        let dw=vertical?13:24,dh=vertical?64:89;
        let c=mix(0x783323,0xdd9142,rnd(10)/16);
        bevel(i,j,dw,dh,mix(c,paper,.28),c,0x552929);
        for(let q=0;q<dw;q++)r(i+rnd(dw-2)+1,j+rnd(dh-35)+1,1,rnd(32),rnd(2)?ink:paper,.10)
    }
}
function balcony(i){
    const w=360+20*i,h=176;
    base(data('Balcony'+i,'Балкон',w,h,'balcony'),panel,w=>panelWall(w));
    function panelWall(w){
        for(let x=0;x<w;x+=12)bevel(x,-50,12,50,0xe29d5b,mix(0xae6535,0xc88945,rnd(7)/7),0x6d3d2c)
    }
    for(let x of [30,w-128]){
        windowLace(x,98,1);sun(x,98,h-16,-24)
    }
    let x=i?w-151:13;
    shadow(x,7,138,26);
    for(let j=0;j<4;j++){
        let u=x+9+j*31;oval(u+8,26,10,3,ink,.5);
        bevel(u,8,17,18,0xc19a6f,[0x845d43,0x947333,0x9b4838,0x403934][j],0x492b2d);
        oval(u+8,9,8,4,0x473224);oval(u+8,9,7,3,0x232225);r(u+6,21,6,2,paper,.4)
    }
    bevel(x,0,138,16,0xffd482,0xcb8444,0x5c2c24);r(x,13,137,2,0x9e5632);
    for(let z=0;z<20;z++)r(x+1+rnd(112),rnd(12),2+rnd(23),1,0x613326,.20);
    for(let u of [x+3,x+128])bevel(u,16,6,13,0xa36c36,0x6f3a29,ink);
    block(x,0,138,29);
    const q=i?13:w-89;
    wood(q,32,72,17,24,2,true);pot(q+11,16,true);pot(q+59,15);
    for(let j=0;j<3;j++){
        let u=i?w-29-j*25:14+j*25;
        wood(u-4,h-10,23,12,17,1,true);pot(u+7,h-21,j%2===0)
    }
    finish(!i)
}
function landing(i){
    const w=328,h=196;
    base(data('Landing'+i,'Лестничная площадка',w,h,'stairs'),(w,h)=>kitchen.tiled(w,h,!i),w=>{
        r(0,-50,w,25,0xe8cba0);r(0,-26,w,26,0x518172);r(0,-28,w,3,0x31535a);
        for(let k=0;k<88;k++)r(rnd(w),-25+rnd(12),2,1+rnd(8),0x344c47,.25)
    });
    let x=213;
    for(let j=0;j<5;j++){
        bevel(x+j*16,-24,16,16,0xb7c1ad,0x677c78,0x384849);
        r(x+4+j*16,-20,9,2,0x273337);r(x+6+j*16,-16,3,4,0xa1ad97)
    }
    lamp(85,-54);light(w-13,h/2,80);
    for(let b of [44,w-68]){wood(b,24,38,10,14,1);pot(b+18,10)}
    runner(163,71,150,55);
    shadow(w-38,64,37,74);
    r(w-38,58,38,78,ink);bevel(w-37,59,35,76,0xc8c1a8,0x666569,0x48454a);
    r(w-28,62,27,70,0x231e29);
    for(let j=0;j<8;j++){
        let d=w-27+j*3;
        bevel(d,66,3,62,mix(0xffe6aa,0x3e3134,j*.09),mix(0xb69773,ink,j*.1),0x412b2d)
    }
    r(w-37,88,7,13,ink);r(w-36,89,5,11,0x524537);r(w-35,91,3,3,0xffcd6e);r(w-35,96,3,3,0x53e7a5);
    for(let i=0;i<3;i++){line(w-22+2*i,50,w-13+2*i,55,0xffbf5f);line(w-13+2*i,55,w-22+2*i,59,0xffbf5f)}
    finish(!i)
}
function neighbor(i){
    const w=516,h=390;
    base(data('Neighbor'+i,'Комната соседа',w,h,'neighbor'),parquet,w=>faded(w,0xb0ae90));
    mat(121,33,274,h-66,[0x994535,0x4e2729,0x3f2027,0xf2bc74]);
    windowLace(63,112);sun(63,112,215,70);
    lamp(w-45,-53);lamp(32,-53);
    for(let x of [14,w-96]){
        let a=x<90?0:1;
        if(a===i)wallUnit(x,40,82);else tv(x,35,74);
        couch(x,h-12,80,true);
        wood(x+8,124,50,12,29,2);pot(x+22,108);
        wood(x+8,h-85,50,12,29,2);kitchen.plate(x+32,h-103)
    }
    flowers(405,-28);
    for(let k=0;k<9;k++){
        let x=308+k*7;
        r(x,1,7,20,ink);bevel(x,-3,6,23,0xffffed,0xd4c9a8,0x705043)
    }
    block(308,1,63,21);r(305,-42,3,52,0x655b54);r(305,-42,1,52,0xeed6aa);
    for(let z of [1,15])r(305,z,69,2,0x978064);
    finish()
}
function passage(i){
    const w=342+i*16,h=192+i*6;
    base(data('Corridor'+i,'Коридор',w,h,'corridor'));
    runner(w/2-51,3,102,h-7);
    let left=i%2?13:w-94,other=i%2?w-94:13;
    mirror(left+25,-43);wood(left,25,80,17,20,3);pot(left+11,6,true);
    lamp(other+42,-55);photo(other,-38);photo(other+62,-34);
    wood(other,h-11,74,20,22);pot(other+53,h-34);
    if(i>1)wallUnit(left,h-13,78,false);
    finish()
}
doors();hall();main();kitchen.main();
for(let i=0;i<2;i++){balcony(i);landing(i);neighbor(i)}
for(let i=0;i<4;i++)passage(i);
require('./market.cjs')();
catalog()
