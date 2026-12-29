const {save,hex,rnd,mix,p,r,get,line,box,oval,glint,bevel,grain,shadow,data,block,light,base,finish,ink,wine,paper,lino,runner,squares}=require('./interior.cjs');
function flowers(x,y){
    oval(x+2,y+2,13,10,ink,.19);
    oval(x,y,13,10,0x714939);oval(x,y,12,9,0xc4834d);
    oval(x,y,11,8,0x8c633f);oval(x,y,10,7,0xbfa277);
    for(let i=0;i<33;i++){
        let a=i*2.39,dx=Math.round(Math.cos(a)*(4+rnd(9))),dy=Math.round(Math.sin(a)*(3+rnd(7)));
        line(x,y,x+dx,y+dy,0x38402b);
        oval(x+dx,y+dy,2,1,[0x48532d,0x6a6e34,0x394131][rnd(3)]);
        p(x+dx-1,y+dy-1,0x9ca14b)
    }
    for(let [a,b] of [[-7,1],[4,-5],[6,4],[-1,0]]){
        oval(x+a,y+b,3,3,0x61242b);oval(x+a,y+b-1,2,2,0xb6272a);
        p(x+a-1,y+b-2,0xff8256);p(x+a+1,y+b-1,0xf5552b);p(x+a,y+b,0x7d1924)
    }
}
function lamp(x,y){
    oval(x,y+3,4,2,0x512d28);r(x-1,y,3,7,ink);p(x-1,y+2,0xf9bd69);
    for(let i=0;i<18;i++){
        let dx=Math.round(6*Math.sin(i*.34));
        p(x+dx,y+6+i,ink);p(x+dx-1,y+6+i,0x614133);p(x-dx,y+6+i,ink);
        p(x-dx+1,y+6+i,0xad6d3e)
    }
    r(x-3,y+22,7,4,ink);r(x-2,y+23,4,2,0xd18d4e);
    oval(x,y+31,10,7,0x4a2d2b);oval(x,y+30,9,7,0xd69050);
    oval(x,y+29,8,6,0xffcd6b);oval(x,y+28,7,5,0xfff9c5);
    r(x-10,y+28,21,2,0x644331);r(x-10,y+28,21,1,0xc38442);
    r(x-4,y+38,9,1,0x77412e);r(x-1,y+39,3,2,0xa35a34);
    glint(x,y+31,32,28,0xffbc40,.26);glint(x,y+31,14,12,0xfff7a3,.42);
    light(x,y+31,63)
}
function closed(cx,mirror=false){
    let x=cx-19;
    r(x,-40,38,40,0x2a1720);
    bevel(x,-40,38,40,0x904635,0x53242b,0x371624);
    for(let i=0;i<18;i++)r(x+1+rnd(35),-39,1,38,0xc9704e,.08);
    for(let j=0;j<2;j++){
        let y=j?-14:-37,h=j?11:21;
        bevel(x+5,y+2,28,h-2,0x351522,0x75372e,0x9b5438);
        bevel(x+7,y+3,24,h-4,0xa55d3b,0x59252b,0x301420);
        for(let i=-13;i<=13;i++){
            let top=y+Math.floor(i*i/66);
            r(cx+i,top,1,4,0x59252b);p(cx+i,top,0x321021);p(cx+i,top+1,0x8e4733)
        }
        r(x+9,y+4,1,h-6,0x7f362b)
    }
    r(x+2,-38,1,35,0x71322c);r(x+34,-38,1,34,0x391820);
    let u=mirror?x+4:x+32;
    r(u-1,-21,3,7,ink);r(u,-20,1,5,0xad7844);r(u-(mirror?0:4),-19,5,2,0xcf8845);r(u-(mirror?0:4),-19,5,1,0xffdd91);
    p(u,-16,ink);for(let y of [-34,-10])r(mirror?x+37:x,y,1,5,0xd6914e);
}
function doorway(cx,mirror=false){
    let x=cx-19;
    shadow(x-4,-44,46,46,5);
    r(x-6,-45,50,45,ink);
    for(let i of [x-5,x+39])bevel(i,-44,4,44,0x9d503c,0x642c30,0x3c1b2b);
    bevel(x-5,-44,48,3,0xae5a41,0x6c2f31,0x391925);
    r(x,-40,38,40,0x291e27);r(x-1,-2,40,2,0xd3824c);
    bevel(x-5,0,48,3,0xb07049,0x924e39,0x3b2425);
    closed(cx,mirror);
}
function edge(x,y,side){
    const w=side==='bottom'?38:10,h=side==='bottom'?10:38;
    r(x,y,w,h,0x24131e);
    for(let i=0;i<3;i++){
        const c=[0x91503c,0x5d2830,0x4b1f26][i];
        if(w===38)r(x+1,y+1+i*3,36,2,c);else r(x+1+i*3,y+1,2,36,c)
    }
    if(w===38)r(x+30,y+3,4,2,0xffd385);else r(x+3,y+31,2,4,0xffd385);
    for(let i of [-4,38]){
        const a=w===38?x+i:x,b=w===38?y:y+i;
        r(a,b,w===38?4:10,h===38?4:10,ink);
        bevel(a+1,b+1,w===38?2:8,h===38?2:8,0xd08b4d,0x863e30,0x65262b)
    }
}
function mirror(x,y){
    shadow(x+1,y+2,30,33,3);
    r(x,y,30,34,ink);bevel(x+1,y+1,28,32,0xc99a62,0x945433,0x54352b);
    bevel(x+3,y+3,24,28,0x6b3630,0x9eaeab,0xd2a065);
    for(let i=1;i<26;i++)for(let j=1;j<23;j++){
        let t=i+j;
        p(x+3+j,y+3+i,0xfff6dc,t<17?.22:t<20?.48:t<23?.32:t<32?.07:t<37?.28:.05)
    }
    r(x+4,y+4,22,1,0xfff9d7);
    r(x+4,y+28,22,2,0x6e766d);r(x+5,y+19,3,9,0x726159,.7);
}
function shoes(x,y){
    shadow(x,y+3,55,18,6);block(x,y+4,55,14);
    r(x,y-6,55,24,ink);bevel(x+1,y+2,53,15,0x9b5536,0x572c26,0x321a21);
    for(let i=0;i<2;i++){
        bevel(x+3+i*25,y+3,24,13,0xc2743a,0x8c462c,0x3b2022);
        r(x+12+i*25,y+6,6,2,ink);r(x+12+i*25,y+6,5,1,0xfbd081)
    }
    bevel(x-1,y-6,57,9,0xffc777,0xc57843,0x603028);
    for(let i=0;i<9;i++)r(x+2+rnd(37),y-6+rnd(7),3+rnd(12),1,0x964727,.35);
    for(let j=0;j<2;j++)for(let i=0;i<2;i++){
        let a=x+5+i*8+j*25,b=y+18+j*2+i;
        oval(a,b+2,5,5,ink,.32);
        oval(a,b,3,5,ink);oval(a,b,2,4,j?0x966154:0x5b5562);
        oval(a,b+1,2,2,0x321c23);
        r(a-1,b-3,3,1,j?0xe6a57b:0x92a6b0)
    }
    r(x+9,y-4,9,3,ink,.48);box(x+9,y-5,4,4,0xffdb7a);r(x+13,y-4,6,1,0xffd064);r(x+17,y-3,2,1,paper);
    oval(x+44,y-1,6,2,ink,.5);bevel(x+40,y-9,9,9,0xda7650,0xab4430,0x65252c);
    r(x+39,y-10,11,3,0x763528);r(x+40,y-9,9,1,ink);
    for(let i=0;i<13;i++){
        let dx=rnd(15)-7,dy=-11-rnd(9);
        line(x+44,y-9,x+44+dx,y+dy,0x466039);
        oval(x+44+dx,y+dy,2,2,[0x34472d,0x5e733a,0x829849][rnd(3)]);p(x+43+dx,y+dy-1,0xc1ba56)
    }
}
function hall(){
    let w=336,h=214;
    base(data('Hall','Прихожая',w,h,'hall'));
    runner(108,11,120,199);
    mirror(20,-42);shoes(8,4);
    flowers(168,-29);
    bevel(165,-11,6,5,0xffedcd,0xe6c793,0x937861);r(167,-9,2,1,wine);
    for(let a of [119,211,278]){bevel(a,-23,5,6,0xfff6dd,0xecd9b2,0x947858);r(a+2,-21,1,2,0xae9276)}
    lamp(302,-55);
    for(let i=0;i<54;i++){
        r(i,0,1,h,0x211428,.22*(1-i/54)**2);
        r(w-1-i,0,1,h,0x211428,.22*(1-i/54)**2);
        r(0,h-1-i,w,1,0x221627,.27*(1-i/54)**2);
    }
    glint(290,0,110,120,0xffae44,.23);
    glint(116,50,148,174,0xffdf8c,.11);
    finish()
}
module.exports={flowers,lamp,mirror,doorway,edge,closed,hall};
if(require.main===module)hall()
