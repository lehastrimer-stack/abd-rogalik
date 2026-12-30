const {surface,seeded,tint}=require('./art.cjs');

// Floor coordinates start below the skyline. Only feet, never the projected
// tops of machines, are registered as solid geometry.
const C={
    K:'151921',D:'202631',N:'2c3841',B:'40515a',M:'63747a',L:'97a8a6',S:'c6d1bc',W:'fff2c6',
    Y:'e6ac45',J:'ffda75',G:'a2753c',O:'d25a2c',F:'ff8d36',E:'853e30',R:'a83e34',
    T:'82e4de',U:'367886',A:'539ba0',I:'cffff6'
};
const pi=Math.PI;
const letters={
    '0':'75557','1':'26227','2':'71747','3':'71717','4':'55711','5':'74717','6':'74757','7':'71111','8':'75757','9':'75717',
    'А':'25755','Б':'74657','В':'65656','Г':'74444','Д':'25557','Е':'74647','Ж':'55755','З':'61616','И':'55775','К':'55655','Л':'35555',
    'М':[17,27,21,17,17],'Н':'55755','О':'75557','П':'75555','Р':'75644','С':'74447','Т':'72222','У':'55717','Х':'55255','Ц':'55557',
    'Ч':'55711','Ш':'55777','Ы':'54675','Э':'71317','Я':'75715','Ф':'27772','Ь':'44656','-':'00700',' ':'00000'
};
function letteringWidth(str){return [...str].reduce((w,c)=>w+(Array.isArray(letters[c])?6:4),-1);}
function stencil(p,str,x,y,col,sx=1,sy=sx,wear=0){
    for(let i=0;i<str.length;i++){
        const glyph=letters[str[i]];
        if(!glyph)throw Error('Missing stencil '+str[i]);
        const width=Array.isArray(glyph)?5:3;
        for(let v=0;v<5;v++)for(let u=0;u<width;u++)if(glyph[v]&(1<<(width-1-u))){
            for(let a=0;a<sx;a++)for(let b=0;b<sy;b++)
                if(!wear || p.rand(100)>=wear)p.at(x+u*sx+a,y+v*sy+b,col);
        }
        x+=(width+1)*sx;
    }
}
function room(w,h,seed,key,name,kind){
    const p=surface(w+20,h+66,C);
    p.shift(10,56);
    p.info={w,h,key,name,kind,blocks:[],lights:[]};
    p.rand=seeded(seed);
    p.read=(x,y)=>p.get(x+10,y+56);
    p.light=(x,y,radius,day=false)=>p.info.lights.push({x,y,radius,day});
    p.shade=(x,y,w,h,by)=>{
        for(let i=x;i<x+w;i++)for(let j=y;j<y+h;j++){
            const c=p.read(i,j);if(c)p.at(i,j,tint(c,by));
        }
    };
    p.block=(x,y,w,h,rise)=>{
        p.info.blocks.push({x,y,w,h,rise});
        for(let j=0;j<h+7;j++)p.shade(x+Math.floor(j*.35)-3,y+j,w+9,1,-Math.max(3,27-Math.abs(j-h)));
        p.shade(x-1,y+h,w+2,2,-22);
    };
    return p;
}
function stripe(p,x,y,w,h,vertical=false,weathered=false){
    for(let j=0;j<h;j++)for(let i=0;i<w;i++){
        if(weathered && p.rand(8)===0)continue;
        const q=(i+j)%12;
        p.at(x+i,y+j,q<6?(weathered?'a68046':q===0?'J':'Y'):(weathered?'3a3834':q===6?'N':'D'));
    }
    if(vertical)p.l(x,y,x,y+h-1,'B');
    else p.l(x,y,x+w-1,y,'B');
}
function grate(p,x,y,w,h){
    const {r,l,at}=p;
    r(x,y,w,h,'D');l(x,y,x+w-1,y,'K');
    for(let i=x+2;i<x+w-1;i+=3){
        r(i,y+2,1,h-3,'B');r(i+1,y+2,1,h-3,'N');
    }
    for(let j=y+8;j<y+h-2;j+=10)r(x+1,j,w-2,1,'N');
    r(x,y+h-1,w,1,'M');r(x+w-1,y+1,1,h-1,'B');
    for(let i=x+4;i<x+w-1;i+=27){at(i,y+1,'M');at(i,y+h-2,'M');}
}
function deck(p,base,layout,boss){
    const {w,h}=p.info,{r,l,at,rand,read,shade}=p;
    const steel=layout===2;
    const tileW=steel?32:48,tileH=steel?23:34;
    for(let y=0;y<h;y+=tileH)for(let x=0;x<w;x+=tileW){
        const c=tint(base,rand(9)-4);
        const t=Math.min(tileH,h-y),s=Math.min(tileW,w-x);
        r(x,y,s,t,c);
        r(x,y,s,1,tint(c,-16));r(x,y,1,t,tint(c,-13));
        if(t>2)r(x+1,y+1,s-1,1,tint(c,9));
        if(s>2)r(x+1,y+2,1,t-2,tint(c,6));
        for(let i=0;i<4;i++){
            const a=x+(i%2===0?3:s-3),b=y+(i<2?3:t-3);
            at(a,b,tint(c,steel?-28:-12));at(a,b+1,tint(c,13));
        }
        if(steel)for(let j=5;j<tileH-3;j+=6)for(let i=4;i<tileW-3;i+=8){
            let d=j%4===1?1:-1;
            l(x+i,y+j,x+i+2,y+j+d,tint(c,6));
        }
    }
    for(let i=0;i<40;i++){
        const x=rand(w),y=rand(h),sz=2+rand(14);
        for(let j=0;j<sz*2;j++){
            const u=x+rand(sz*2)-sz,v=y+rand(sz)-sz/2|0;
            if(u>0&&v>0&&u<w-5&&v<h)shade(u,v,1+rand(4),1,-rand(14));
        }
    }
    if(boss){
        for(let x of [18,w-46])grate(p,x,14,28,h-28);
        for(let y of [11,h-24])grate(p,52,y,w-104,13);
        const x=w/2,y=h/2;
        for(let a=0;a<8;a++) {
            let t=pi*a/4;
            p.arc(x,y,122,91,'374950',t,t+.7,2);
            p.arc(x,y,120,89,'82908b',t,t+.7);
            p.arc(x,y,111,82,'454e50',t+.12,t+.54,2);
            p.arc(x,y,105,78,'a68851',t+.24,t+.36,2);
        }
        for(let i=0;i<48;i++){
            const a=i/24*pi,u=x+Math.round(116*Math.cos(a)),v=y+Math.round(86*Math.sin(a));
            r(u,v,2,2,'N');r(u,v,2,1,'M');
        }
        for(let x of [67,w-67])for(let y of [52,h-52]){
            p.el(x,y,27,19,'N');p.el(x,y-1,25,17,'B');
            p.arc(x,y-2,24,16,'M');p.el(x,y,20,13,'N');p.el(x,y,18,12,'39474d');
            for(let i=-9;i<11;i+=4){
                let length=Math.floor(15*Math.sqrt(1-i*i/130));
                l(x-length,y+i,x+length,y+i,'D',2);
            }
            for(let i=0;i<8;i++)at(x+Math.round(22*Math.cos(i*pi/4)),y+Math.round(15*Math.sin(i*pi/4)),'S');
        }
        for(let y of [5,h-10])for(let x of [57,w-143])stripe(p,x,y,86,5);
    }else{
        if(layout===0 || layout===3){
            for(let y of [15,h-26]){
                grate(p,9,y,w-18,11);
                for(let i=12;i<w-10;i+=40){r(i,y,3,11,'D');r(i,y,1,11,'M');}
            }
        }
        if(layout===1||layout===2){
            for(let x of [25,w-39]){
                grate(p,x,8,14,h-16);
                for(let i=9;i<h-8;i+=24){r(x,i,14,2,'D');r(x,i,14,1,'M');}
            }
        }
        const paint=tint(base,32),rust='ac8b51';
        for(let y of [h/2-26,h/2+26]){
            for(let i=8;i<w-8;i++){
                if(i%36>20)continue;
                if(rand(9)>0)r(i,y,1,2,layout%2===0?rust:paint);
            }
        }
        if(layout===0||layout===2)for(let x of [w/2-31,w/2+30]){
            for(let j=4;j<h-4;j++)if(Math.abs(j-h/2)>26 && j%20<12 && rand(7)>0)r(x,j,2,1,paint);
        }
        if(layout===3){
            for(let y of [h/2-36,h/2+34]){
                r(0,y,w,3,tint(base,-21));r(0,y+1,w,1,tint(base,27));
                for(let x=2;x<w;x+=10)at(x,y+2,'B');
            }
        }
    }
    for(let i=0;i<w*h*.29;i++){
        const x=rand(w),y=rand(h),col=read(x,y);
        if(col)at(x,y,tint(col,rand(21)-10));
    }
    for(let j=0;j<12;j++)shade(0,j,w,1,j*2-24);
    for(let j=0;j<5;j++){shade(j,0,1,h,-18+j*3);shade(w-1-j,0,1,h,-11+j*2);}
}

function pipe(p,x,y,n,size=6,vertical=false,metal='steel'){
    const {r}=p;
    const bands=metal==='rust'?['432c2e','854833','c6794a','f1b269','b96840','965136','623935','392931']:
        metal==='blue'?['1c2a39','2a515d','57828b','90c3c4','54878e','365f6a','28404d','1a2636']:
        ['21222a','626568','a5a59a','ddd8b9','a4a69e','7b807e','535963','272b35'];
    function stripe(off,start,w,h,c){if(vertical)r(x+off,y+start,h,w,c);else r(x+start,y+off,w,h,c);}
    for(let k=0;k<size;k++)stripe(k,0,n,1,bands[Math.round(k*7/(size-1))]);
    for(let i=7;i<n-6;i+=39){
        stripe(-1,i,4,size+2,'D');
        stripe(-1,i+1,2,size+1,bands[2]);stripe(1,i+1,2,2,bands[3]);stripe(size-3,i+1,2,2,bands[6]);
    }
}
function wheel(p,x,y,size=6){
    const {l,el,arc}=p;
    for(let i=0;i<5;i++)l(x,y,x+size*Math.sin(i*.4*pi),y+size*.83*Math.cos(i*.4*pi),'R');
    arc(x,y+1,size,size*.84,'K',0,pi*2,2);arc(x,y,size,size*.84,'R',0,pi*2,2);
    arc(x,y-1,size,size*.84,'O',pi,pi*2);
    el(x,y,2,2,'E');el(x,y-1,1,1,'S');
}
function frame(p,x,y,w,h){
    const {r,at}=p;
    r(x,y,w,h,'K');r(x+1,y+1,w-2,h-2,'M');r(x+2,y+2,w-4,h-4,'B');
    r(x+2,y+h-3,w-4,2,'N');r(x+w-3,y+1,2,h-2,'N');
    for(let u of [x+2,x+w-3])for(let v of [y+2,y+h-3])at(u,v,'S');
}
function gauge(p,x,y){
    p.el(x,y,5,5,'D');p.el(x,y,4,4,'L');p.el(x,y,3,3,'S');
    p.l(x,y+1,x+2,y-2,'R');p.at(x,y,'D');
}
module.exports={C,room,stencil,letteringWidth,deck,grate,pipe,wheel,frame,stripe,gauge};
