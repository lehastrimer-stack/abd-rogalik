const {rnd,mix,p,r,get,line,box,oval,glint,bevel,grain,shadow,data,block,light,base,finish,ink,wine,paper,lino,runner,squares,tile}=require('./interior.cjs');
const {edge,doorway,closed}=require('./hall.cjs');
function doors(){
    base(data('Parts','',180,132,''));
    doorway(36);edge(-10,30,'side');edge(17,132,'bottom');
    tile('Front',11,-45,50,48);tile('Side',-10,26,10,46);tile('Sill',13,132,46,10);
    for(let i=0;i<38;i++){
        r(72+i,0,1,80,0x704638);
        for(let j=0;j<80;j+=10){p(72+i,j,0x3e272b);p(72+i,j+1,0x925f42)}
    }
    runner(76,4,30,72);
    tile('Walk',72,0,38,80)
}
function parquet(w,h){
    const tones=[0x875745,0x995f42,0x895032,0x976045,0x99624d,0xaf7453,0x825342];
    for(let i=0;i<w;i+=30)for(let j=0;j<h;j+=21){
        let dir=((i/30+j/21)%2===0);
        for(let z=0;z<3;z++){
            let x=i+(dir?10*z:0),y=j+(dir?0:7*z),c=tones[rnd(7)];
            bevel(x,y,dir?10:30,dir?21:7,mix(c,paper,.2),c,mix(c,ink,.38));
            for(let a=0;a<8;a++)r(x+1+rnd(dir?8:21),y+1+rnd(dir?12:5),dir?1:1+rnd(7),dir?1+rnd(7):1,a<2?ink:paper,.10)
        }
    }
}
function faded(w,bg=0xc4c39f){
    let leaf=mix(bg,0x4d6350,.41);
    r(0,-50,w,50,bg);
    for(let x=6;x<w;x+=23){
        r(x,-50,1,50,paper,.42);r(x+1,-50,1,50,ink,.08);
        for(let y=-46;y<0;y+=22){
            for(let j=0;j<17;j++){
                let u=x+10+Math.round(1.7*Math.sin(j/3));
                p(u,y+j,leaf,.8); if(j%4===0){
                    let sign=j%8?1:-1;
                    line(u,y+j,u+sign*3,y+j-3,leaf);
                    r(u+sign*3,y+j-3,2,2,leaf,.7)
                }
            }
        }
    }
}
function windowLace(x,w,kind=0){
    shadow(x,-42,w,43,3);
    r(x,-42,w,40,0x706057);
    r(x+1,-41,w-2,39,0xfff6d3);r(x+4,-39,w-8,34,0xb2dfe5);
    for(let j=0;j<32;j++)r(x+4,-39+j,w-8,1,0xfef1c6,j*.028);
    for(let i=x+4;i<x+w-9;i+=14){
        let h=rnd(13)+7;
        r(i,-6-h,13,h,0x92afb1,.65);
        for(let a=0;a<2;a++)for(let j=1;j<h-4;j+=5)r(i+2+a*6,-6-h+j,3,3,0x638d9a,.64)
    }
    for(let i=0;i<65;i++){
        let dx=rnd(w-18)+9,y=rnd(18)-21+Math.round(Math.sin(dx*.24)*3);
        oval(x+dx,y,2+rnd(4),2+rnd(3),[0x718859,0x88b15d,0xb6cb6e,0xcee69d][rnd(4)],.66)
    }
    for(let i=1;i<3;i++){let u=x+Math.round(w*i/3);bevel(u-1,-40,4,36,0xfafbe8,0xfff4e3,0x95887d)}
    r(x+4,-28,w-8,2,0xffffef,.9);
    bevel(x-4,-6,w+8,5,0xfffff4,0xe4cfad,0x866755);
    for(let i=0;i<w+16;i++){
        let a=i%10,t=(i<16||i>=w||kind===1)?.67:.32;
        let y=5+Math.round(2*Math.cos(i*.58)),u=x-8+i;

        r(u,-44,1,44+y,a<3?0x9ca6af:a<5?0xffffff:0xfff8e6,t);
        if(i%6===0)r(u,-43,1,42+y,0xfffaff,.6);
        for(let j=-42;j<y;j+=12){
            let t=3-Math.abs(i%8-4);
            p(u,j+t,kind===2?0xa7504b:0xfdfdf0,.63);
            p(u,j+6-t,kind===2?0xbf6055:0xfffff8,.8)
        }
        p(u,y,0x8e8477,.45);p(u,y-1,0xfffcdd)
    }
    bevel(x-13,-46,w+26,3,0xcb9159,0x6a3c30,ink);
    for(let i=x-8;i<=x+w+8;i+=8)r(i,-45,2,3,0xfbeac8);
    glint(x+(w>>1),-13,w,90,0xfffbea,.18);
    light(x+(w>>1),-16,w+12,true);
}
function sun(x,w,h,dx){
    for(let y=1;y<h;y++){
        let shift=Math.round(dx*y/h);
        for(let i=0;i<w;i++){
            let k=(1-y/h)**1.4;
            if(Math.abs(i-w/3)<2||Math.abs(i-w*2/3)<2)k*=.2;
            if(y>h*.17&&y<h*.21)k*=.25;
            if(i%11<3)k*=.82;
            p(x+i+shift,y,0xfff6d4,k*.29)
        }
    }
}
function photo(x,y,w=14,h=17){
    shadow(x+1,y+1,w,h,2);
    bevel(x,y,w,h,0xd39b61,0x6e3d33,0x3c2227);
    box(x+1,y+1,w-2,h-2,0xbe8754);
    r(x+2,y+2,w-4,h-4,0xffdeb1);r(x+3,y+3,w-6,h-6,0x9e8369);
    oval(x+6,y+6,2,2,0x44333b);r(x+5,y+7,2,2,0xdba077);
    r(x+4,y+9,4,h-12,0x493844);r(x+7,y+8,2,h-11,0xe1b789);
    p(x+9,y+7,0xf3cb97)
}
function pot(x,y,flowers=false){
    oval(x,y+1,8,2,ink,.44);
    r(x-5,y-7,10,8,ink);bevel(x-4,y-8,8,8,0xf6ba76,0xb85c36,0x67312a);
    bevel(x-6,y-9,12,4,0xf7a55c,0xa34b2b,0x532527);
    oval(x,y-8,5,1,0x3b2421);
    for(let i=0;i<16;i++){
        let dx=rnd(21)-10,dy=-11-rnd(9)-Math.round((10-Math.abs(dx))*.56);
        line(x,y-8,x+dx,y+dy,0x354229);
        oval(x+dx,y+dy,2,3,0x31422c);
        oval(x+dx,y+dy-1,2,2,[0x485c32,0x687a42,0x89a958][rnd(3)]);
        p(x+dx-1,y+dy-2,0xc3ca67);
        if(flowers&&i%3===0){oval(x+dx,y+dy-2,2,2,0xb13238);p(x+dx-1,y+dy-3,0xff9967);p(x+dx,y+dy-2,0xffdd84)}
    }
}
function wood(x,y,w,h,d=15,drawers=2,light=false){
    block(x,y-d,w,d,h);shadow(x-1,y-d,w+2,d+2,5);
    r(x,y-d-h,w,h+d,ink);
    const mid=light?0xcd8c53:0x874329,shine=light?0xffdb91:0xe69651,low=light?0x7d4329:0x50262a;
    bevel(x+1,y-d-h+1,w-2,d,shine,mix(mid,shine,.47),low);
    for(let i=0;i<d;i++)r(x+3+rnd(w/3),y-d-h+2+rnd(d-2),rnd(w/2),1,mid,.29);
    for(let i=0;i<drawers;i++){
        let u=x+2+Math.floor(i*(w-4)/drawers),v=x+1+Math.floor((i+1)*(w-4)/drawers);
        bevel(u,y-h+2,v-u,h-5,mix(mid,shine,.55),mid,low);
        box(u+2,y-h+4,v-u-4,h-9,low,.68);
        r(u+3,y-h+5,v-u-6,1,shine,.38);
        r(i%2?u+3:v-5,y-h+8,3,4,ink);r(i%2?u+3:v-5,y-h+8,2,2,0xffcc68)
    }
    r(x+1,y-2,w-2,1,low);
    grain(x+2,y-h+1,w-4,h-3,.07)
}
function mat(x,y,w,h,pal){
    let [base,side,dark,sun]=pal;
    shadow(x,y,w,h,4);
    bevel(x,y,w,h,sun,base,dark);box(x+2,y+2,w-4,h-4,dark);
    box(x+4,y+4,w-8,h-8,side);box(x+5,y+5,w-10,h-10,sun,.7);
    for(let i=7;i<w-8;i+=2){r(x+i,y,1,2,dark,.72);r(x+i,y+h-2,1,2,sun,.65)}
    for(let i=0;i<2;i++){
        let a=i?x+w-34:x+7;
        r(a,y+7,27,h-14,side);box(a+1,y+7,24,h-14,dark);
        for(let j=y+8;j<y+h-18;j+=22){
            let q=(j-y-8)/22%3;r(a+2,j,22,1,dark);
            if(q===1){oval(a+13,j+10,9,7,dark);oval(a+13,j+10,8,6,sun);r(a+2,j+4,3,12,base);r(a+21,j+4,2,12,base)}
            else if(q===0){
                r(a+3,j+2,10,14,dark);
                for(let z=0;z<3;z++)for(let n=0;n<3;n++)box(a+3+3*z,j+3+4*n,4,5,base,.78);
                r(a+15,j+3,7,17,base);r(a+17,j+4,2,10,side)
            }else{
                for(let z=0;z<17;z++)r(a+3,j+2+z,17-z,1,sun,.75);
                line(a+3,j+19,a+21,j+1,dark);r(a+18,j+12,2,8,base)
            }
        }
        r(a+26,y+7,1,h-14,dark)
    }
    box(x+36,y+6,w-72,h-12,dark,.65);
    for(let i=8;i<h-8;i+=4)for(let j=38;j<w-38;j+=4)p(x+j+(i%8?1:0),y+i,sun,.2);
    grain(x,y,w,h,.125)
}
module.exports={doors,parquet,faded,windowLace,sun,photo,pot,wood,mat};
