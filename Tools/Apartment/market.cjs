const {p,r,line,box,oval,bevel,grain,shadow,data,light,base,finish,ink,wine,paper,tile}=require('./interior.cjs');
const {lamp,flowers}=require('./hall.cjs');
const {parquet,faded,windowLace,sun,photo,pot,wood,mat}=require('./decor.cjs');
const {wallUnit,couch,tv}=require('./rooms.cjs');
const {plate,mug}=require('./kitchen.cjs');

const cream=0xffe6ad, gold=0xe6a557, red=0x9d3341, green=0x26615b;
function stitch(x,y,c){
    r(x-1,y,3,1,c);r(x,y-1,1,3,c);p(x,y,cream)
}

// Separate sprites keep Manakov behind the table and the merchandise above it.
function tables(){
    base(data('Tables','',112,40,''));
    r(0,0,112,35,0);
    for(let x of [4,101]){
        bevel(x,19,7,16,0xad6d43,0x713226,ink);
        r(x,31,6,2,gold)
    }
    bevel(1,11,110,18,gold,0x682f29,ink);
    for(let x of [5,83]){
        bevel(x,19,24,8,0xda8b4e,0x89422a,0x491f26);
        r(x+9,21,6,3,ink);r(x+9,21,5,1,paper);p(x+11,22,gold)
    }
    r(0,5,112,14,ink);bevel(1,6,110,12,cream,0xe3b98d,0x97584b);
    for(let x=3;x<111;x+=6){
        r(x,7,2,10,0xb86a5a,.36);r(x-1,16,4,3,cream);r(x,18,2,2,cream)
    }
    bevel(30,5,52,27,cream,red,wine);r(32,6,48,13,0xc0584b);
    for(let x=33;x<81;x+=3)r(x,32,1,2+(x%2),cream);
    for(let x=35;x<80;x+=7)stitch(x,26,0xf5c275);
    for(let y of [20,22,29])r(31,y,50,1,cream,.75);
    for(let i=0;i<3;i++){
        let x=40+i*11;
        bevel(x,7,10,11,cream,[green,0xb26334,0x4a466f][i],ink);
        box(x+1,8,7,8,gold);stitch(x+4,12,paper)
    }
    // A brass desk lamp and a glass of tea on a saucer.
    oval(14,13,9,2,0x623029);oval(14,12,7,2,gold);
    r(13,5,3,8,ink);r(14,6,1,6,paper);
    oval(13,4,9,4,ink);oval(13,4,8,3,green);
    r(6,5,15,2,0x102e32);r(8,6,11,1,0xffffb3);
    r(9,2,6,1,0x94d487);r(21,5,1,6,gold);
    plate(96,12);mug(95,11,0xf6d68d);
    tile('ShopCounter',0,0,112,35);

    r(0,0,34,18,0);r(1,2,32,16,ink);
    bevel(2,9,30,8,gold,0x86412e,wine);r(3,14,28,2,0x5d2927);
    bevel(0,0,34,12,cream,0xb06738,ink);
    r(2,1,30,9,red);box(3,2,28,7,gold);
    for(let x=3;x<33;x+=4)r(x,10,2,3,cream);
    for(let x of [6,27])stitch(x,5,paper);
    tile('ShopStand',0,0,34,18)
}

function plaque(x,y){
    for(let u of [x+6,x+51])line(u,y,u,y-9,wine);
    shadow(x,y+1,58,18,2);
    bevel(x,y,58,18,gold,wine,ink);box(x+1,y+1,56,16,0xdf9a54);
    r(x+2,y+2,54,14,0x21453f);stitch(x+6,y+9,gold);stitch(x+51,y+9,gold);
    const letters=[[7,5,5,5,5,5,9],[14,17,17,31,17,17,17],[30,17,17,30,17,17,30],[17,18,20,24,20,18,17]];
    [0,1,2,3,1].forEach((k,i)=>letters[k].forEach((bits,j)=>{
        for(let a=0;a<5;a++)if(bits&(16>>a))p(x+12+i*7+a,y+5+j,cream)
    }))
}

module.exports=function market(){
    tables();
    const w=396,h=238;
    base(data('Shop','Лавка Манакова',w,h,'shop'),parquet,w=>faded(w,0x91ac93));
    windowLace(266,101);sun(266,101,135,-18);
    lamp(155,-54);lamp(240,-54);
    plaque(82,-32);photo(11,-39);flowers(381,-26);
    mat(59,58,278,141,[0x654036,0x462436,0x2d2330,0xeeb876]);
    // A woven runner with a row of eight-pointed medallions.
    r(96,65,204,127,0x28504b);box(97,66,202,125,gold);
    for(let x=101;x<300;x+=9)for(let y of [70,187])stitch(x,y,0xcca972);
    for(let cx of [133,198,263]){
        for(let [d,c] of [[30,wine],[28,gold],[27,red],[21,0x692539],[16,0xec9858],[14,green],[6,gold],[4,red]]){
            for(let j=-d;j<=d;j++){
                let q=Math.min(d,Math.max(d-Math.abs(j),Math.abs(j)<d*.59?Math.floor(d*.6):0));
                r(cx-q,142+j,2*q+1,1,c)
            }
        }
        for(let [u,v] of [[-10,0],[10,0],[0,-10],[0,10]])stitch(cx+u,142+v,cream)
    }
    grain(96,65,204,127,.13);
    wallUnit(10,45,77);pot(68,-21,true);
    wood(287,27,83,16,19,3,true);pot(354,5,true);pot(302,4);
    for(let j=0;j<3;j++){
        let x=316+j*10;bevel(x,-5,9,11,paper,[red,green,0xbc7431][j],wine);
        r(x,-6,9,2,gold);r(x+2,0,5,3,cream);p(x+3,1,wine)
    }
    couch(14,227,84,true);tv(309,226,73);
    shadow(142,84,112,23,7);
    for(let x of [120,276])shadow(x-17,91,34,14,5);
    light(156,76,58);light(276,87,41);
    finish(true)
};
