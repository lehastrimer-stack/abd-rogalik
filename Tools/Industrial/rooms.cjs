const {room,stencil,letteringWidth,deck,grate,pipe,wheel,frame,stripe,gauge}=require('./plant.cjs');
const {png,catalog,save,out,surface,tint}=require('./art.cjs');
const path=require('node:path');
const pi=Math.PI;
function skyline(p,evening){
    const {w}=p.info,{r,l,el,at,rand,path}=p;
    const clouds=evening?['e4a77d','ffc187','edb89e']:['a5c1c1','d0d5c6','f0dfc2'];
    for(let i=0;i<56;i++){
        const color=evening?['807484','ab8080','d39577','e6a77a','edb680']:['6d979f','83a8b0','99b8b6','b5c6bf','c8caba'];
        r(0,i-56,w,1,color[Math.min(4,Math.floor(i/7))]);
    }
    for(let i=0;i<18;i++){
        let x=rand(w-37),y=-54+rand(18);
        for(let j=0;j<5;j++){
            const start=x+rand(28),length=rand(17)+4;
            r(start,y+rand(4),Math.min(w-start,length),1+rand(2),clouds[rand(3)]);
        }
    }
    // A hazy second row of small tanks, stacks and pipe gantries.
    for(let x=0;x<w;x+=5+rand(12)){
        const y=-25-rand(9),a=rand(2)?'71868a':'818f8d';
        r(x,y,Math.min(w-x,17),18,a);
        r(x+1,y-2,Math.min(w-x-1,8),2,a);
        if(rand(4)===1)r(x+1,y-9,3,14,a);
    }
    for(let x=6;x<w-8;x+=25+rand(13)){
        const y=-24-rand(16);
        r(x,y,7,30,'586770');r(x+1,y,2,27,'98a6a0');r(x-2,y+2,11,2,'495a62');
        r(x,y-2,3,2,'586770');l(x+8,y,x+8,-21,'586770');
        for(let j=y+5;j< -13;j+=6)r(x-1,j,10,1,'536164');
    }
    function stack(x,y,n){
        r(x-1,y,n+2,-y-10,'494953');
        for(let j=y+1;j< -10;j+=5){
            const red=(j-y-1)%10===0;
            r(x,j,n,5,red?'ae523f':'bdbbae');r(x+1,j,2,5,red?'dc8261':'ebe1bd');
            r(x+n-2,j,2,5,red?'823b33':'898884');
        }
        r(x-2,y,n+4,2,'3c4047');r(x-2,y+2,n+4,1,'b0927b');
        l(x-3,y+1,x-3,-12,'5c5555');
        for(let j=y+4;j<-20;j+=5)r(x-3,j,3,1,'575758');
        for(let j=y+11;j< -19;j+=14){r(x-3,j,n+6,2,'473f46');r(x-2,j-1,n+4,1,'b39761');}
        at(x-1,y-1,'O');at(x,y-1,'J');
    }
    stack(32,-51,7);stack(w-72,-48,5);
    stack(Math.floor(w*.36),-54,9);stack(Math.floor(w*.75),-43,4);
    for(let x=13;x<w-21;x+=41+rand(13)){
        const y=-42+rand(11);
        pipe(p,x,y,-y-12,9,true);
        l(x+12,y-2,x+12,-12,'D');
        r(x+2,y-2,4,3,'N');r(x+3,y-5,1,6,'N');
        for(let j=y+4;j<-14;j+=8){
            r(x-4,j,18,2,'D');r(x-4,j-3,18,1,'G');
            for(let k=-4;k<15;k+=4)r(x+k,j-3,1,3,'B');
        }
        if(x+31<w){
            path('B',x+7,y+6,x+20,y+6,x+20,y+17,x+29,y+17);
            path('S',x+7,y+5,x+21,y+5,x+21,y+16,x+29,y+16);
        }
    }
    for(let x=0;x<w;x+=20){
        l(x,-14,x+17,-25,'N',2);l(x,-25,x+16,-13,'B',2);
        r(x,-28,3,19,'D');r(x+1,-28,1,19,'M');
    }
    r(0,-29,w,2,'B');r(0,-27,w,1,'L');
    pipe(p,0,-22,w,5);pipe(p,0,-16,w,4,false,'rust');
    for(let x=5;x<w-8;x+=39)r(x,-24,3,14,'D');
}
function lamp(p,x,y,day){
    p.r(x-5,y-3,11,8,'D');p.r(x-4,y-2,9,6,'M');
    p.r(x-3,y-2,7,5,day?'T':'Y');p.r(x-2,y-1,5,3,day?'I':'W');
    p.r(x-6,y-4,13,2,'N');p.r(x-5,y-4,11,1,'L');p.r(x-4,y,9,1,day?'S':'J');
    p.light(x,y,day?74:58,day);
}
function wall(p,theme,label,tone){
    const {w,h,key}=p.info,{r,l,el,at,rand}=p;
    const open=theme==='Rack'||theme==='Tanks'||key==='Gate'||key==='Reservoir'||key==='Freight';
    const hot=theme==='Foundry'||key==='Reservoir';
    skyline(p,hot||theme==='Tanks');
    if(!open){
        r(0,-56,w,5,'D');r(0,-54,w,2,'M');
        for(let x=0;x<w;x+=54){
            const a=Math.min(54,w-x);
            r(x,-51,a,3,'B');r(x,-32,a,22,'N');
            for(let j=0;j<a-7;j+=11){
                r(x+j,-48,2,17,'N');r(x+j,-48,1,17,'M');
                for(let z=-46;z<-32;z+=3)at(x+j+3,z,hot?'J':'S');
            }
            r(x,-41,a,1,'N');r(x,-33,a,2,'B');
            r(x,-50,5,38,'D');r(x+1,-50,2,38,'B');
        }
        pipe(p,0,-30,w,7,false,hot?'rust':'steel');
        pipe(p,0,-22,w,6,false,tone);
        for(let x=28;x<w-10;x+=70){
            pipe(p,x,-35,31,7,true,tone);
            if(x< w/2-28 || x>w/2+28)wheel(p,x+2,-21);
        }
    }
    r(-9,-12,w+18,12,'K');
    for(let x=0;x<w;x+=38){
        const a=Math.min(38,w-x);
        if(a>6)frame(p,x,-12,a,12);
        if(a>20)grate(p,x+6,-9,a-12,6);
    }
    for(let x of [-10,w]){
        frame(p,x,-56,10,h+65);
        for(let y=-51;y<h-8;y+=30){
            pipe(p,x+2,y,27,5,true,tone);r(x+1,y+27,8,2,'D');
            at(x+2,y+26,'S');at(x+7,y+26,'S');
        }
        for(let y of [15,h-63])stripe(p,x+1,y,8,44,true);
    }
    frame(p,-9,h,w+18,10);pipe(p,-6,h+2,w+12,6,false,tone);
    for(let x=6;x<w-5;x+=39){r(x,h+1,4,8,'N');r(x,h+2,3,2,'L');}
    for(let u of [0,w-23]){
        r(u,-18,23,17,'N');stripe(p,u+2,-15,19,5);
        r(u+2,-8,19,4,'B');r(u+3,-8,15,1,'M');
    }
    for(let u of [16,w-17])lamp(p,u,-19,!hot&&tone==='blue');
    for(let u of [w/2-43,w/2+43]) {
        r(u-2,-22,5,20,'D');r(u-1,-21,2,16,'M');
        lamp(p,u,-12,!hot);
    }
    if(label){
        const mid=Math.round(w*.235),n=letteringWidth(label)*2+10;
        let x=mid-Math.floor(n/2);
        frame(p,x,-32,n,20);r(x+2,-30,n-4,16,'D');
        r(x+3,-29,n-6,1,hot?'O':'G');
        stencil(p,label,x+5,-27,hot?'J':'S',2);
    }
    // A safety rail and steam vents keep the foreground independent of the doors.
    for(let x of [38,w-46]){
        r(x,-10,8,9,'D');r(x+1,-11,6,6,'B');r(x,-12,8,2,'L');
        p.light(x+4,-13,0);
    }
}
function tank(p,x,y,tone='steel'){
    const {r,l,el,arc,at}=p;
    const c=tone==='blue'?['22313f','385766','537a84','7d9d9e','a1c9bd']:['353538','64656a','898884','a9a798','d5d3b9'];
    p.block(x,y,48,22,32);
    const u=x+24;
    el(u,y+13,23,9,'K');
    for(let i=0;i<42;i++){
        const a=i/42,dy=Math.round(7*Math.sqrt(1-(2*a-1)**2));
        const col=c[a<.05?1:a<.16?3:a<.24?4:a<.43?3:a<.72?2:a<.91?1:0];
        r(x+3+i,y-19+dy,1,32,col);
        for(let v of [y-15,y+1,y+9]){
            at(x+3+i,v+dy,c[0]);at(x+3+i,v+dy+1,c[3]);
        }
        r(x+3+i,y-7+dy,1,5,a<.15?'O':a<.59?'R':'E');
    }
    el(u,y-19,22,8,c[0]);el(u,y-20,21,7,c[4]);el(u,y-20,18,6,c[2]);
    arc(u,y-20,15,4,c[1]);el(u-1,y-22,8,4,c[0]);el(u-1,y-24,8,4,c[3]);
    el(u-1,y-24,6,2,c[1]);
    r(u+8,y-28,6,9,'B');r(u+9,y-28,2,8,'L');r(u+7,y-29,8,3,'N');
    for(let j=0;j<2;j++)l(x+33+j*7,y-20,x+33+j*7,y+16,'D',2);
    for(let j=0;j<9;j++)l(x+34,y-19+j*4,x+40,y-19+j*4,'G');
    stencil(p,'03',x+18,y+3,'W');
}
function pump(p,x,y,tone='blue'){
    const {r,at,el,arc,l}=p;
    p.block(x,y,50,21,22);
    frame(p,x,y,50,21);stripe(p,x+2,y+15,46,5);
    pipe(p,x+2,y-2,45,9,false,tone);pipe(p,x+8,y-14,24,8,true);
    pipe(p,x+8,y-17,33,7,false,'rust');wheel(p,x+13,y-14,6);
    r(x+23,y-13,17,26,'D');
    for(let j=0;j<4;j++){
        r(x+25+j*4,y-8,3,18,'U');r(x+25+j*4,y-9,1,17,'A');
    }
    el(x+33,y+2,12,12,'K');el(x+33,y+1,11,11,'M');
    el(x+33,y+1,9,9,'N');arc(x+33,y+1,10,10,'L',pi,pi*1.72);
    for(let i=0;i<7;i++){
        const a=pi*2*i/7,b=a+.46;
        p.poly('M',x+33,y+1,x+33+Math.round(8*Math.cos(a)),y+1+Math.round(8*Math.sin(a)),
            x+33+Math.round(7*Math.cos(b)),y+1+Math.round(7*Math.sin(b)));
    }
    el(x+33,y+1,3,3,'D');el(x+33,y+1,2,2,'G');at(x+33,y,'Y');
    pipe(p,x+9,y-2,14,5,true,'blue');gauge(p,x+10,y-2);
}
function furnace(p,x,y){
    const {r,poly,l,rand}=p;
    p.block(x,y,52,24,27);
    frame(p,x,y-21,52,45);frame(p,x+4,y-24,44,13);
    for(let j=0;j<4;j++)r(x+7+j*10,y-26,6,14,'D');
    pipe(p,x+1,y-24,49,6,false,'rust');
    r(x+6,y-11,40,30,'D');r(x+8,y-9,36,26,'E');
    r(x+10,y-7,32,22,'O');r(x+12,y-4,28,17,'F');r(x+12,y+5,28,8,'Y');
    for(let i=0;i<8;i++)l(x+13+i*3,y+10,x+12+i*3,y+rand(7),'J',2);
    for(let i=0;i<7;i++)r(x+10+i*5,y-10,3,26,'D');
    r(x+6,y+3,40,3,'N');r(x+6,y+3,40,1,'G');r(x+6,y+15,40,4,'G');
    stripe(p,x+2,y+18,48,4);p.light(x+26,y+5,53);
}
function crate(p,x,y,variant=0){
    const {r,l,at}=p;
    p.block(x,y,34,21,10);
    frame(p,x,y-10,34,31);
    const col=['77614b','537373','8b4e34'][variant%3];
    r(x+2,y-8,30,15,col);r(x+2,y+8,30,10,tint(col,-19));
    for(let i=0;i<4;i++){r(x+4+i*7,y-7,1,14,'N');r(x+4+i*7,y+9,1,9,'D');}
    for(let i of [6,25]){
        r(x+i,y-9,3,28,'D');r(x+i,y-8,1,15,'M');at(x+i+1,y+12,'S');
    }
    l(x+2,y+8,x+31,y+8,'L');r(x+12,y+10,10,6,'S');stencil(p,'3',x+15,y+11,'N');
    if(variant%2===0)stripe(p,x+10,y-5,14,7);
    else {l(x+11,y-6,x+22,y+4,'M',2);l(x+11,y+4,x+22,y-6,'M',2);}
}
function barrels(p,x,y,variant=0){
    const {r,el,arc,at}=p;
    p.block(x,y,39,20,16);
    for(let i=0;i<2;i++){
        const u=x+10+18*i,v=y+11+i*3;
        const col=(i+variant)%3===0?'975039':(i+variant)%3===1?'3a6970':'9a763e';
        el(u,v,10,5,'K');r(u-9,v-20,19,21,'D');r(u-8,v-20,17,21,col);el(u,v-1,8,4,col);
        r(u-6,v-19,3,20,tint(col,28));r(u+5,v-19,3,20,tint(col,-28));
        for(let z of [v-17,v-5]){
            arc(u,z,9,4,'D',0,pi,2);arc(u,z,9,4,'M',0,pi);
        }
        el(u,v-20,9,5,'D');el(u,v-20,8,4,tint(col,28));el(u,v-20,6,3,col);
        r(u+2,v-22,3,2,'D');at(u+2,v-22,'S');r(u-2,v-11,5,5,'S');r(u,v-10,1,3,'K');
    }
}
function manifold(p,x,y){
    p.block(x,y,66,21,18);
    frame(p,x,y-6,66,27);
    for(let i=0;i<3;i++)pipe(p,x+1,y-5+i*8,64,7,false,['steel','blue','rust'][i]);
    for(let u of [x+14,x+49]) {
        pipe(p,u,y-13,32,6,true,'steel');wheel(p,u+2,y,7);
    }
    gauge(p,x+34,y-11);p.light(x+4,y-10,0);
}
function cabinet(p,x,y){
    const {r,at}=p;
    p.block(x,y,35,18,24);frame(p,x,y-24,35,42);
    r(x+3,y-21,29,6,'M');r(x+3,y-15,29,29,'N');
    r(x+5,y-13,25,10,'K');r(x+6,y-12,23,7,'U');
    for(let i=0;i<10;i++)r(x+7+i*2,y-6-i%4,1,1+i%4,'T');
    for(let j=0;j<2;j++)for(let i=0;i<6;i++)r(x+5+i*4,y-1+j*4,2,2,['O','J','T','M'][(i+j*2)%4]);
    grate(p,x+5,y+7,24,7);at(x+3,y+14,'S');p.light(x+16,y-9,29,true);
}
function press(p,x,y){
    const {r,l,at}=p;
    p.block(x,y,46,21,28);
    // Two hydraulic columns flank an open die with a crooked billet.
    frame(p,x+2,y-14,42,33);
    r(x+6,y-11,34,25,'K');r(x+8,y-11,30,20,'D');
    for(let i of [2,35]){
        let u=x+i;
        r(u,y-20,9,38,'K');r(u+1,y-18,7,31,'B');
        r(u+2,y-18,2,31,'M');r(u+5,y-16,2,29,'N');
        r(u+3,y-11,3,20,'L');l(u+3,y-9,u+3,y+8,'S');
        for(let v of [-10,5]){r(u+1,y+v,7,4,'G');r(u+2,y+v,5,2,'Y');}
    }
    frame(p,x+12,y-28,22,12);
    pipe(p,x+17,y-25,24,12,true);
    r(x+18,y-25,2,23,'S');r(x+23,y-13,3,12,'L');
    frame(p,x,y-23,46,13);stripe(p,x+3,y-17,40,5);
    r(x+8,y-20,27,2,'D');r(x+9,y-20,14,1,'M');
    gauge(p,x+36,y-21);
    r(x+13,y-5,20,5,'K');r(x+14,y-5,18,3,'M');
    l(x+16,y-1,x+28,y-1,'L');
    r(x+12,y+7,22,3,'M');r(x+12,y+7,15,1,'L');
    l(x+18,y+4,x+28,y+3,'E',3);l(x+19,y+4,x+27,y+3,'F');
    frame(p,x,y+10,46,11);grate(p,x+5,y+13,23,5);
    r(x+32,y+13,10,5,'D');r(x+33,y+14,3,3,'R');at(x+34,y+14,'F');r(x+38,y+14,2,2,'T');
    p.light(x+22,y+4,18);
}
const machines={tank:[tank,48],pump:[pump,50],furnace:[furnace,52],press:[press,46],crate:[crate,34],barrels:[barrels,39],manifold:[manifold,66],cabinet:[cabinet,35]};
const workshops={
    Rack:['Эстакада','6b7470','steel',['manifold','cabinet','pump','crate','barrels','manifold'],'НПЗ'],
    Pumps:['Насосная','626f6f','blue',['pump','pump','tank','manifold','cabinet','barrels'],'НАСОС'],
    Foundry:['Литейная','775f53','rust',['furnace','furnace','cabinet','crate','pump','barrels'],'ПЕЧЬ'],
    Press:['Цех прессов','626e7a','blue',['press','manifold','cabinet','press','crate','crate'],'ПРЕСС'],
    Tanks:['Нефтебаза','7f7561','steel',['tank','tank','barrels','pump','tank','barrels'],'НЕФТЬ']
};
const special={
    Gate:['Проходная','777a70','steel',['cabinet','tank','barrels','manifold'],'КПП'],
    Dispatch:['Лавка Манакова','626f6b','blue',['cabinet','cabinet','crate','barrels'],'ЛАВКА'],
    Spares:['Склад запчастей','786c5e','steel',['crate','manifold','crate','crate','barrels','cabinet'],'СКЛАД'],
    Tools:['Инструментальная','64706c','blue',['cabinet','crate','manifold','pump','crate','barrels'],'СКЛАД'],
    Cache:['Тайник','605e5c','rust',['barrels','crate','crate','barrels','tank','cabinet'],'ЗАПАС'],
    Reservoir:['Мазут','626969','rust',[],'МАЗУТ'],
    Freight:['Грузовой лифт','646c6a','steel',['tank','cabinet','manifold','crate'],'ВЫХОД']
};
function buildRoom(kind,index,seed){
    const unique=kind in special;
    const [name,base,tone,objects,label]=unique?special[kind]:workshops[kind];
    const boss=kind==='Reservoir',hall=kind==='Gate',end=kind==='Freight';
    const key=unique?kind:kind+index;
    const w=boss?448:unique?368:[384,400,376,392][index],h=boss?264:unique?224:[232,240,224,232][index];
    const p=room(w,h,seed,key,name,unique?'special':kind);
    const {at,r,el,l,arc,shade,rand}=p;
    const layout=unique?seed%4:index;
    deck(p,base,layout,boss);
    wall(p,kind,label,tone);
    const midX=w/2,midY=h/2;
    if(hall){
        // Worn floor paint along the route from the freight platform.
        for(let x of [midX-69,midX+58])for(let dir of [-1,1])
            for(let i=0;i<11;i++)if(rand(9)!==0)r(x-i,midY+dir*i,6,2,'caac65');
        stencil(p,'03',midX-21,midY+42,'aeaa88',6,5,14);
        stencil(p,'ПРОМЗОНА',midX-66,midY-76,'bdb89a',4,4,9);
        for(let y of [midY-50,midY+33])stripe(p,midX-70,y,140,5,false,true);
    }else if(end){
        const x=w-51,y=midY-37;
        frame(p,x,y-10,51,84);
        r(x+4,y-6,43,76,'D');r(x+6,y-3,39,58,'K');
        for(let i=0;i<6;i++)r(x+6,y+i*7,39,4,'N');
        r(x+5,y+46,41,20,'B');grate(p,x+7,y+49,37,14);
        stripe(p,x+3,y+65,45,5);
        for(let i of [x+3,x+43]){r(i,y-1,4,45,'U');r(i+1,y+1,2,41,'T');}
        r(x+14,y-7,24,7,'U');stencil(p,'ВЫХОД',x+16,y-6,'I');
        p.light(x+25,y-3,55,true);
        stencil(p,'03',midX-28,midY-69,'a7a78e',8,5,22);
    }else if(boss){
        for(let x of [15,w-16])for(let y of [24,h-33]){
            r(x-5,y-6,11,13,'D');r(x-3,y-4,7,9,'R');r(x-2,y-3,5,6,'F');r(x-1,y-2,3,4,'J');
            p.light(x,y,55);
        }
        // Feeder slots lie flush with the ground. The boss can cross the entire court.
        for(let x of [101,w-135]){
            stencil(p,'03',x,midY-8,'92907c',5,4,24);
            stripe(p,x-3,midY+18,41,4,false,true);
        }
        for(const y of [midY-7,midY+6])for(let u of [0,w-55]){
            for(let x=0;x<55;x+=6)r(u+x,y,3,1,'L');
        }
    }else if(!unique){
        let number=String(index+1).padStart(2,'0');
        stencil(p,number,midX-18,midY+38,tint(base,33),5,4,19);
        for(let x of [midX-18,midX+7])for(let i=0;i<5;i++){
            const y=midY-54+i;
            r(x+i,y,3,1,'b5a26c');r(x+8-i,y,3,1,'b5a26c');
        }
    }
    const coords=[
        [[17,25],[18,26],[24,49],[24,50],[100,39],[102,46]],
        [[52,24],[86,42],[90,66],[40,64],[37,62],[102,38]],
        [[96,53],[51,24],[43,41],[96,67],[15,26],[20,35]],
        [[21,24],[25,32],[44,56],[17,50],[98,60],[101,73]]
    ];
    // Each bay is mirrored into its own quadrant. All four door axes stay clear.
    for(let i=0;i<objects.length;i++){
        const right=i%2===1,front=i===2||i===3||i===5;
        let [dx,dy]=coords[unique?0:layout][i];
        const obj=objects[i],[fn,width]=machines[obj];
        if(unique && i>=4)dx=88;
        if(!unique && (layout===1||layout===2)){
            if(i===4){dx=layout===1?9:17;dy=layout===1?54:24;}
            if(i===5){dx=layout===1?101:17;dy=layout===1?36:37;}
            if(layout===1 && i===0)dx=86;
        }
        if(!unique && layout===3 && i===5)dy=69;
        const x=right?w-dx-width:dx,y=front?h-dy:dy;
        const onFloor=kind==='Rack'||kind==='Pumps'||kind==='Press';
        if(onFloor && i<4)stripe(p,x-4,y+24,width+8,4,false,true);
        fn(p,x,y,obj==='crate'||obj==='barrels'?i+index:tone);
    }
    if(!boss){
        for(const x of [12,w-15])for(let y of [h/2-50,h/2+45]){
            r(x-2,y-2,7,6,'D');r(x-1,y-1,5,4,'G');r(x,y,3,2,'J');
            p.light(x+1,y+1,31);
        }
    }
    return p;
}
function gates(){
    const C=require('./plant.cjs').C;
    function art(name,w,h,draw){
        const p=surface(w,h,C);draw(p);
        png(name,w,h,p.get);
    }
    art('Front',50,48,p=>{
        frame(p,0,0,50,48);p.r(5,2,40,44,'K');
        for(let j=0;j<7;j++){
            const y=4+j*6;
            p.r(6,y,38,5,'B');p.r(6,y,38,1,'M');p.r(8,y+1,1,1,'L');p.r(41,y+1,1,1,'L');
        }
        stripe(p,6,37,38,6);
        for(let x of [2,45]){p.r(x,5,3,36,'D');p.r(x+1,6,1,30,'L');}
        p.r(16,0,18,5,'D');p.r(18,1,14,2,'Y');
        p.r(20,19,10,8,'D');stencil(p,'03',22,20,'S');
    });
    for(const side of [true,false]){
        const w=side?10:46,h=side?46:10;
        art(side?'Side':'Sill',w,h,p=>{
            frame(p,0,0,w,h);stripe(p,2,2,w-4,h-4,side);
            for(let i of [0,41]){
                frame(p,side?0:i,side?i:0,side?10:5,side?5:10);
                p.r(side?4:i+1,side?i+1:4,2,2,'O');
            }
        });
    }
    art('Walk',38,104,p=>{
        p.r(0,0,38,104,'B');grate(p,5,0,28,104);
        for(let x of [0,33])pipe(p,x,0,104,5,true,'steel');
        for(let y of [7,49,91]){p.r(2,y,34,4,'D');p.r(3,y+1,32,1,'M');p.r(6,y+1,3,1,'J');p.r(29,y+1,3,1,'J');}
    });
    art('ShopCounter',112,35,p=>{
        frame(p,0,0,112,35);p.r(2,2,108,15,'M');p.r(4,4,104,10,'N');
        p.r(3,16,106,2,'L');stripe(p,4,19,104,5);
        for(let j=0;j<4;j++)grate(p,4+j*26,25,24,8);
        p.r(10,4,11,9,'S');p.l(10,9,20,9,'B');p.r(97,4,7,8,'U');p.r(98,5,5,3,'T');
    });
    art('ShopStand',34,18,p=>{
        frame(p,0,0,34,18);p.r(3,2,28,9,'D');p.r(5,3,24,6,'N');stripe(p,3,12,28,5);
    });
}
module.exports={wall};
if(require.main===module){
    const rooms=[];
    for(const [i,key] of Object.keys(special).entries())rooms.push(buildRoom(key,0,64+i));
    for(const [i,kind] of Object.keys(workshops).entries())for(let j=0;j<4;j++)rooms.push(buildRoom(kind,j,173+i*487+j*11));
    for(const p of rooms) {
        png(p.info.key,p.w,p.h,p.get);
        if(['Gate','Reservoir','Press1','Pumps1','Foundry3','Rack2','Tanks0'].includes(p.info.key))
            save(path.join(out,p.info.key),p.w,p.h,p.get,2);
    }
    gates();
    catalog(rooms.map(p=>p.info));
    console.log('Painted '+rooms.length+' rooms, gates, catwalk and market.');
}
