const {canvas,save}=require('./pixel.cjs');
const assert=require('node:assert/strict');

// 64 × 64 cells, feet at (32,58). Walk 0–7, wind-up 8–11, remains 12.
const inks={
 k:'160f20',b:'40192a',m:'76333d',d:'a14a36',o:'e77a33',y:'ffba4e',h:'ffe686',
 w:'fff8db',s:'decabb',a:'978694',u:'59475d',l:'302138',
 r:'b51e35',R:'f13c3e',p:'ff8872',G:'30432d',g:'75953a',L:'c5da55',
 P:'641f4a',V:'922659',v:'d63971',f:'ff75a1',F:'ffbdd2',W:'ffe2dd',
 t:'0c4456',T:'197e8a',C:'3ccdb7',c:'95fff1',i:'e1fff7'
};
const swing=[0,1,2,1,0,-1,-2,-1],bob=[0,-1,-2,-1,0,-1,-2,-1];
function boots(c,f,spacing=5){
    for(const dir of [-1,1]){
        const step=dir*(swing[f]||0);
        const x=32+dir*spacing+Math.round(step/2),y=55-Math.max(0,step);
        c.r(x-1,49,3,7,'k');c.r(x,49,1,6,'u');
        c.el(x+dir,y,3.8,2.1,'k');c.el(x+dir,y-.5,3,1.5,'u');
        c.r(x+dir-2,y-1,3,1,'a');c.r(x+dir-3,y+1,7,1,'l');
    }
}
function mitt(c,x,y,dir,reach,lift){
    c.l(x-1,y,x+reach*dir-1,y+lift, 'k',3);
    c.l(x,y,x+reach*dir,y+lift,'u');
    c.art(x+dir*reach-3,y+lift-1,`..aaa..
.aswws.
aswwwsa
aswwssa
.aaasa.
..uuu..`);
}
function pastry(c,f,t){
    const {at,r,el,path,art}=c;
    boots(c,f);
    c.shift(Math.round((swing[f]||0)/2),t?1:bob[f]);
    for(const dir of [-1,1])mitt(c,32+dir*7,44,dir,t?5:4,t?-4:3+dir*swing[f]);
    // Red casing protruding at both ends of a spiral of baked dough.
    art(26,19,`.....mm.mm..
....mpRdRd..
....bdddd...
...bmppppmb.
..bppRRRRRmb
.bppRwwRRRrd
.bppRRRrRRrm
.bpRRrrrRrrm
.mRRrRrrrdrm
.mrrrdrdddm.
.brmddddmb..`);
    el(32,49,5.6,4.7,'b');el(32,49,5,3.9,'r');el(31,50,4,2,'R');
    r(29,51,3,1,'p');r(27,28,11,21,'b');
    for(let n=0;n<3;n++){
        const y=29+n*6;
        art(24,y,`...bbbbbb........
..byhhhhyybb.....
.bywwyyyyooyyb...
.byyyyooooodyyb..
boyyooooooooddyb.
bdooooodddddddyb.
.bdddddddbbbbddb.
..bbbbbbb....bb..`);
    }
    // A sickly mash with potato skin, sprouts and two flies.
    art(22,34,`...GG...G.....
..GLhgggLG..GG
.GhhyhLLLgggLhG
GLwyhLLgyhhLLggG
.GyLggLLhLLgGLLLG
.GgGLLLggggLGgLgG
..GgGLggGGG.gGGgG
..GgGG.G.....G.gG
...G...........G`);
    for(const dir of [-1,1]){
        const x=32+dir*(t?5:4);
        el(x,37,t?2.7:1.9,2.1,'G');el(x,36.5,t?2:1,1.4,'k');at(x,36,'w');
        c.l(x-dir,34,x+2*dir,33,'b');
    }
    if(t){el(32,40,1+t,1+t*.66,'b');el(32,40,t,t*.6,'g');r(31,39,2,1,'L')}
    else {path('b',30,40,32,39,34,40);r(34,41,1,3,'G');at(34,41,'L')}
    for(const dir of [-1,1]){
        let x=32+dir*11+(swing[f]||0),y=29+3*dir+dir*(bob[f]||0);
        r(x,y,2,1,'k');at(x-1,y-1,'h');at(x+2,y-1,'s');
    }
}
function wine(c,f){
    const {r,at,art,path}=c;
    boots(c,f);
    const wave=swing[f]||0;
    c.shift(Math.round(wave/2),bob[f]||0);
    for(const dir of [-1,1])mitt(c,32+dir*9,42,dir,4,3+dir*wave);
    art(21,25,`klklklklklklklklklklk
kawwwwwwwwwwwwwsssauk
kasssaassssssausuuulk
.uvfffvvvvvvvvvVVVul.
.uvFVvvvvvvvVVVVVPul.
.uvVVvvvvvvvvVVVVPul.
.uvVVvvvvgLgwVVVVPul.
.uvVvvvvLGLggPVVVPul.
.uvVvvvggbbbPLVVVPul.
.uaWWWWPPvPvPWWWWsul.
.uawwwPvFvVvVbwwWsul.
.uawwwwPVvPvPwwwwsul.
.uawwwwwPVPVwwwwwsul.
.uawwwwwwPPwwwwwwsul.
.uasswwwwwwwwwwwssul.
.uvfffvvVVVVVVVVVPul.
.uvvVVVPPPPPPPPPVPul.
.uvVVVPFFFFFFFFFPVul.
.uvVVPFFWWFFWWFFFVul.
.uVVPPFFFFFFFFFFFPul.
.uVVVVPFFFFFFFFFPVul.
.uaVVVVPPPPPPPPVVPul.
.uassVVVVVVVVVVVPual.
kusssaaasssaaaaauauuk
kaaaaaaaaaaaaaaaaauuk
klklklklklklklklklklk`);
    // Corner folds, punched spout and a falling drop.
    path('P',24,29,25,31,24,34);path('a',37,28,40,31,40,32);
    r(28,43,2,f===6?1:2,'k');r(35,43,2,f===6?1:2,'k');r(31,45,3,1,'k');
    r(39,49,4,3,'P');r(40,50,2,3,'v');at(40,50,'F');
    let y=52+f%4*2;
    r(41,y,1,2,'v');if(f%4<3){r(40,y+1,3,2,'P');at(41,y+1,'f')}
}
function maki(c,x,y){
    c.el(x,y+2,3.7,2.5,'k');c.el(x,y,3.7,2.5,'G');
    c.el(x,y,2.7,1.8,'w');c.r(x-1,y,2,1,'R');c.at(x+1,y-1,'g');
}
function fuji(c,f,t){
    const {at,r,l,el,art,path}=c;
    boots(c,0,10);
    const open=t?1+t*2:f===5?1:0;
    for(const dir of [-1,1])mitt(c,32+dir*14,44,dir,3,2-open);
    r(17,40,31,11,'k');r(18,43,29,9,'b');r(19,46,27,6,'r');
    r(20,46,22,5,'R');r(20,51,25,1,'m');r(18,52,29,1,'l');
    for(let x=20;x<45;x+=4) {r(x,47,2,1,'y');at(x+2,48,'o')}
    r(24,46,17,5,'b');r(25,46,15,4,'l');
    r(27,46,2,2,'w');r(36,46,2,2,'w');r(31,48,3,1,'s');
    r(16,40,33,4,'l');r(17,41,31,2,'r');
    for(let i=0;i<4;i++)maki(c,21+i*7,40-(i+f)%2);
    if(open>3){
        maki(c,25,36-open%2);maki(c,38,36+open%2);
        art(28,35,`..ppppp..
.pwRRpRRo
RRpRpRRRd
.swwwwws.
..ssass..`);
    }
    c.shift(0,-open);
    r(15,35,35,10,'k');r(16,34,33,7,'u');r(18,33,29,6,'b');
    r(17,35,31,5,'l');r(16,40,33,2,'r');r(16,40,32,1,'R');
    r(16,42,33,1,'l');r(17,43,31,1,'y');r(42,43,6,1,'o');
    for(let x of [20,43]){ r(x,34,2,10,'r');r(x,34,1,9,'R');at(x,34,'p'); }
    // Snow, mountain and red sun on the black lid.
    el(36,35,3.6,3.6,'r');el(35,34,2.7,2.7,'R');
    art(24,32,`......www.......
.....wswws......
....wwwwwws.....
...wwawawwss....
..wiaTaaassua...
.iaTTTtTuuuuua..
saaaaauaauuuuuu.`);
    path('u',18,34,17,36,17,38);at(19,41,'h');
    l(39,35,48,26,'d');l(40,35,49,26,'h');l(41,36,52,30,'d');l(42,36,53,30,'y');
}
function sushi(c,f,t){
    const {art,at,r}=c;
    const jump=t?[0,-2,-5,-4,0][t]:bob[f]||0;
    c.shift(0,jump);
    for(const d of [-1,1]){
        let x=32+d*3; r(x-1,54,2,3,'l');r(x-1,56+(d*(swing[f]||0)>0?-1:0),3,1,'k');
    }
    art(25,45,`...dddddddd...
..oppRppRpRo..
.opwRpwpRpRRo.
opwRRpRRpRrrdo
dRRrpRrprrrm.d
dmswwwllwwwsm.
..wwwkllkwws..
.aswwkllkwwsa.
..ssswllwssa..
...aaallaaa...`);
    r(31,46,2,6,'G');r(31,46,1,3,'g');at(31,49,'t');
    r(29,51,1,2,'k');r(34,51,1,2,'k');
}
function mine(c,f,t){
    const {r,el,at,art}=c;
    for(const x of [22,27,37,42]){r(x-1,47,3,6,'l');r(x-1,46,3,2,'a');at(x,46,'w')}
    el(32,54,12,4,'k');r(20,51,25,4,'k');
    el(32,53,11,3.5,'u');r(21,51,23,3,'u');
    for(let x=23;x<43;x+=4)c.l(x,53,x-1,55,'y',2);
    el(32,51,12,3.7,'l');el(32,50,11.3,3.2,'a');el(32,50,10,2.6,'u');
    for(const x of [23,41])r(x-1,50,2,1,'s');
    el(32,49,7,3,'k');el(32,48,6,3,'b');
    const on=t?t%2===0:f<2;
    el(32,48,5,2.6,on?'R':'r');el(31,47,3.5,1.8,on?'y':'R');r(29,46,3,1,on?'w':'p');
    if(t)art(30,37,`hwwwh
.hwh.
.hwh.
..h..
..w..`);
}

function doll(c,f,t){
    const {at,r,el,path,art,l}=c;
    const wave=swing[f]||0;
    for(const dir of [-1,1]){
        const x=32+dir*4,y=55-Math.max(0,dir*wave);
        r(x-1,48,3,7,'w');r(x-1,y-2,3,1,'r');r(x-1,y-4,3,1,'m');
        el(x+dir,y,3.3,1.8,'k');r(x-2,y-1,4,1,'r');at(x-2,y-1,'p');
    }
    c.shift(0,t?2:bob[f]);
    for(const dir of [-1,1]){
        const x=32+dir*(t?15:10),y=45+wave*dir-t*2;
        l(31+dir*5,40,x-1,y,'m',3);l(32+dir*5,40,x,y,'s',2);
        el(x,y+1,2.4,2.3,'s');r(x-1,y,3,2,'w');
        el(32+dir*6,41,3,3,'b');el(32+dir*6,40,2.3,2,'R');
    }
    art(22,39,`.....mmsswssmbb.....
....mRRRWswRRRrb....
....brrRRsRrrrrb....
.....brrrwrmrrb.....
.....bsssssssab.....
....mrRRrwrrmrrb....
....rRRRrRrrmrrb....
...mrRRrrRrrmrrrb...
..mrRRRrRrrrrmrrrb..
..bRRRrRRrrrmmrrrb..
.brRrrrRrrrmmbmrrrb.
bmrrmmrrmmmmbbmmrrrb
.wwsaswwsawwsaawssa.
..ks..kk..kk..kk.a..`);
    // Twist at the neck as the clockwork catches.
    const tilt=t>=2?-2:Math.sign(wave);
    c.shift(tilt,t?1:bob[f]);
    for(const dir of [-1,1]){
        let x=32+dir*11,y=29+dir*tilt;
        el(x,y,5.3,5.8,'k');el(x,y,4.4,5,'l');el(x-1,y-2,3,2,'u');
        path('u',x-dir,y,x+dir,y+3,x,y+7,x-dir,y+8);r(x-2,y+4,4,3,'l');
        el(x-dir*3,y-4,3,2.8,'r');el(x-dir*3,y-6,2.5,2,'R');at(x-dir*3-1,y-6,'p');
    }
    el(32,31,10.4,9.5,'k');el(32,30,9.6,8.8,'l');
    el(32,33,8.7,7.2,'a');el(32,32,8.3,7.2,'s');el(31,32,7.7,6.6,'w');
    art(23,22,`......uuuuuu......
....ullllullll....
..ulluuaauuluul...
.luluuullllllull..
luullllluulllulll.
lllllllullklllklll
lllkllklllklllklll
llkklkkllkkllkkkll
lkkklkkll.kklk..kl
kk..k...k..k.....k`);
    for(const dir of [-1,1]){
        const x=32+dir*4,y=33+Math.round(dir*tilt*.5);
        el(x,y,2.8,2.6,'a');el(x,y,2.1,2.1,'k');at(x-1,y-1,'w');
        if(t){r(x,y,2,2,'R');at(x,y,'h');r(x+1,y+2,1,t,'r')}
        else at(x,y,'r');
        r(x+dir,y+3,2,1,'p');
    }
    path('u',37,28,36,29,38,30,37,31);
    path('b',29,36,30,37,34,37,35,36);
    for(let i=30;i<36;i+=2)r(i,36,1,3,'m');
    if(t>=3){el(32,37,3.5,2.1,'k');r(30,36,5,1,'w');r(31,38,3,1,'R')}
}
function bear(c,f,t){
    const {at,r,el,l,path,art}=c;
    const wave=swing[f]||0;
    function plush(x,y,w,h){
        el(x,y,w,h,'P');el(x,y-.5,w-1,h-1,'V');
        el(x-.5,y-1.3,w-1.6,h-2,'v');el(x-1,y-2,w-2.6,h-2.8,'f');
        el(x-w*.32,y-h*.61,w*.33,h*.17,'F');
    }
    function paw(x,y){
        plush(x,y,7.5,7.8);
        el(x,y+1,4.4,3.4,'P');el(x-.5,y+.5,3.8,2.9,'F');
        el(x-.5,y+1,2.7,1.8,'v');
        for(const i of [-1,0,1])el(x+i*3,y-3+Math.abs(i),1.2,1.4,'W');
    }
    for(const dir of [-1,1])paw(32+dir*10+Math.sign(wave),50-Math.max(0,wave*dir));
    c.shift(Math.round(wave/2),t?1:bob[f]);
    plush(32,38,16,14);
    el(32,41,10,8.5,'V');el(32,40,9.5,8,'F');el(31,39,8,7,'W');
    art(27,37,`.rrr...rrr.
rppRr.rpRRr
rRRRRrRRRRr
rRRRRRRRRrr
.rrRRRRRrr.
..rrRRRrr..
...rrrrr...
....rrr....
.....r.....`);
    path('P',33,38,31,40,33,42,32,44);
    r(30,40,4,1,'P');r(31,42,3,1,'P');
    // Round ears with inset linings and tufts of stuffing.
    for(const dir of [-1,1]){
        let x=32+dir*12;
        plush(x,15,7.6,7.6);el(x,15,4.3,4.6,'P');el(x,15,3.4,3.6,'F');
    }
    plush(32,22,17.4,13.8);
    el(32,26,16.3,8.7,'v');el(31,25,15.7,8.3,'f');
    path('F',20,18,22,16,24,16,26,14,30,13);
    r(24,16,2,1,'W');r(30,11,3,2,'f');at(31,10,'F');
    // A sewn-on button and a mismatched glass eye.
    el(25,22,4.6,4.5,'V');el(25,22,4,4,'k');el(25,21,3.1,3.1,'l');
    l(23,20,27,24,'F');l(23,24,27,20,'F');
    el(39,22,3.2,3.4,'P');el(39,22,2.6,2.8,'k');r(38,20,2,2,'w');at(40,23,'r');
    path('P',41,16,39,17,40,19,39,20);l(39,16,41,18,'b');l(38,19,41,19,'b');
    r(19,26,4,2,'v');r(41,26,4,2,'v');
    el(32,28,8,5.7,'V');el(32,27,7.4,5,'F');el(31.5,26.5,6.6,4.2,'W');
    art(28,24,`.PbbbbbP.
.baukkkb.
..bkkkb..
...bkb...
....k....
.k..k..k.
..kk.kk..`);
    if(t){
        path('k',35,21,39,19,41,19);r(39,22,2,2,'R');
        el(32,30,3.6,2.1,'b');r(30,30,5,1,'w');r(31,31,3,1,'R');
    }
    for(const dir of [-1,1]){
        const y=t?37-6*t:41+dir*wave;
        const x=32+dir*(t?21:17);
        plush(32+dir*15,Math.round((y+33)/2),6.4,Math.abs(y-33)*.5+5);
        if(t) paw(x,y); else plush(x,y,6.5,7);
    }
    art(22,31,`rr...............rr
rRRrr.........rrRRr
rRppRRrbbbbbrrRpRRr
rRRRRrbRRRRrbRRRRrr
rrrrrrbRppRrbrrrrrr
.rrrrrbrRRrrbrrrrr.
.rrr...bbbbb...rrr.`);
}
function ghost(c,f,t){
    const {at,el,r,l,path}=c;
    const wave=swing[f]||0;
    c.shift(0,bob[f]||0);
    // Each strip of the hem drifts at a different phase.
    for(let i=0;i<4;i++){
        const color=['253663','235879','1f9ea9','68e6d9'][i];
        el(32,36,12.4-i,11.8-i,color);
        for(let x=-12+i;x<=12-i;x++){
            const tail=51+Math.sin(x*.63-f*.8)*2.1+Math.cos(x*.23+f*.79)*1.7-i*1.6;
            for(let y=36;y<=tail;y++)at(x+32+Math.sin(f*.76+y*.28)*(y-36)/7,y,color);
        }
    }
    el(32,36,8.9,8.9,'c');el(31,34,7.5,6.7,'i');
    path('i',25,37,26,43,29,45,33,44,36,41);
    for(const dir of [-1,1]){
        let x=32+dir*5,y=36+dir*(t?1:0);
        el(x,y,2.6,4.1,'T');el(x,y,2,3.4,'k');at(x-1,y-2,'i');
        if(t>0){r(x,y,1,2,'C');at(x,y,'w')}
        const h=44+dir*wave-t*2;
        l(31+dir*10,41,x+dir*9,h,'t',3);
        el(x+dir*10,h,3.4,4.2,'T');el(x+dir*10,h-1,2.8,3.5,'c');
        el(x+dir*10,h-2,2,2,'i');at(x+dir*13,h,'C');
        r(x+dir*7,53+dir*wave,2,2,'C');at(x+dir*7,53+dir*wave,'i');
    }
    el(32,42,2.6+t*.36,2.6+t*.62,'t');el(32,42,2+t*.38,2+t*.64,'k');
    if(t)el(32,43,t*.68,t*.65,'C');
    r(29,53+wave,2,1,'c');at(38,55-wave,'T');
}

// The face uses the 16-pixel grid and sampled colours of the supplied frame.
function redbox(c,f,t){
    const {at,r,el,path,art}=c;
    const wave=swing[f]||0;
    boots(c,f,7);
    c.shift(t?f%2:Math.round(wave/2),t?-1:bob[f]);
    for(const dir of [-1,1])mitt(c,32+dir*12,43,dir,6,4+dir*wave-t*3);
    r(19,31,27,21,'411217');r(20,30,25,21,'98121b');r(20,31,22,18,'c31b1e');
    r(19,32,1,16,'R');r(21,51,21,1,'r');r(42,32,1,18,'681218');
    r(18,28,29,5,'b');r(19,27,27,4,'R');r(20,26,25,3,'R');
    r(20,26,23,1,'p');r(19,29,23,1,'p');r(43,27,2,4,'r');
    r(19,30,24,2,'c31b1e');r(44,30,2,2,'98121b');
    art(27,21,`....oy....
...yohh...
..yohhyyo.
..oyhyyoy.
.oooyyyooo
....oo....`);
    const face=[
        'efeeeeheggheeeggea',
        'feeeeheggheeeggea.',
        'eefffahghgaheeegga',
        'efijjfhgehfhfjjfeg',
        'fjiijjhheehfjjiifg',
        'fjiijfgeeegfjiiijf',
        'fjjjjggeeeggfjjjfg',
        'efaheggeeeeggffffe',
        'eeefeegggegggeeffe',
        'gefeegeggghhegeeae',
        'gaegeeeggggeggeaeg',
        'gfgegfffffffgegagh',
        'gfggjjjjjjjjjggagh',
        'ffggjjjjjjjjjfgahh',
        'hfghjjfjfjfjjfghha',
        'ahfefjjjjjjjjgghha',
        'ahfgejfjjjfjgghha.'
    ];
    const red={a:'21060c',e:'c31b1e',f:'411217',g:'98121b',h:'681218',i:'3e4b76',j:'ccb1a3'};
    face.forEach((line,y)=>[...line].forEach((letter,x)=>{
        if(red[letter])at(23+x,32+y,red[letter]);
    }));
    if(t || f===2 || f===3 || f===6){
        for(const dir of [-1,1]){
            const x=32+6*dir,y=37+(t?dir*(t%3-1):0);
            el(x,y,3.8,3.3,'411217');el(x,y,3,2.4,t?'s':'ccb1a3');
            const dx=t?dir*(t%2?1:-1):f===6?-1:1;
            r(x+dx-1,y-2,2,4,'3e4b76');at(x+dx-1,y-1,'w');
            if(t)r(x+1,y+2,1,t+1,'681218');
        }
    }
    if(t){
        const y=43-Math.floor(t/2);
        r(26,y,13,6+t,'411217');r(27,y+1,11,4+t,'21060c');
        for(let x=27;x<=37;x+=2){
            r(x,y+1,1,1+(x%3),'s');r(x,y+3+t,1,2,'ccb1a3');
        }
        r(29,y+2+t,6,1,'r');path('R',20,49,21,47,22,46);at(43,48,'R');
        if(t===4){r(24,37,5,1,'R');r(36,36,5,1,'R');at(27,37,'h');at(38,36,'h')}
    }
}
function remains(c,row){
    const {at,el,r,art,path}=c;
    switch(row){
        case 0:
            el(32,56,10,3,'d');el(30,55,7,2,'o');r(29,53,4,2,'y');
            el(39,55,4,2,'r');r(38,54,4,1,'p');r(25,57,3,2,'g');break;
        case 1:
            el(32,57,13,3,'P');r(24,55,17,4,'V');r(25,54,11,2,'v');
            path('s',23,54,27,56,34,54,39,55,42,54);r(34,56,5,2,'F');break;
        case 2:
            r(16,54,29,5,'l');r(19,55,25,3,'r');r(17,54,28,1,'y');
            maki(c,22,53);maki(c,36,55);c.l(34,54,47,50,'y');break;
        case 5:
            el(32,55,10,3,'r');el(35,52,7,5,'l');el(34,54,5.5,4,'s');
            r(35,54,3,2,'k');at(32,54,'k');r(39,50,5,3,'R');r(26,56,5,2,'w');break;
        case 6:
            for(let x=19;x<46;x+=5)el(x,55+x%3,4,2.7,'W');
            el(26,54,8.5,5,'V');el(25,53,7,4.2,'f');el(24,53,4,3,'F');
            el(41,56,3,3,'l');at(40,56,'s');at(42,56,'s');r(31,53,5,4,'r');break;
        case 8:
            r(19,53,22,6,'r');r(20,53,19,4,'R');r(23,58,14,1,'m');
            art(27,52,`..b..bb.
.bsssssab
bsiiiswab
bsiiissa.
.bssssb..`);
            r(42,56,3,2,'y');at(43,55,'h');break;
    }
}
function effects(c,f){
    const {at,r,el,art,path}=c;
    if(f<4){
        for(const [color,d] of [['48102ed9',0],['9d124dcb',1],['c51a61b2',2],['871040cf',4]]){
            el(32,32,14.4-d,12-d,color);
            el(24,34,6-d,6-d,color);el(39,26,6-d,6-d,color);el(38,38,7-d,7-d,color);
        }
        path('f',20,32,22,30,24,30,25,29);
        path('v',34,41,38,42,40,41);r(24,37,3,1,'v');r(38,24,3,1,'F');
        for(let i=0;i<3;i++){
            const phase=(f+i)%4,x=26+5*i,y=36-i-3*phase;
            if(phase===3){at(x-2,y,'L');at(x+2,y-1,'L')}
            else {el(x,y,2,2,'G');el(x,y,1.3,1.3,'L');at(x,y-1,'w')}
        }
    }
    if(f===4)art(27,27,`...GGGG...
.GGyhhLG..
.GyhhygLGo
GywhhGLhhG
GhgyygLyyG
.GyLhLLgoG
.GogGoyod.
..GGGGGG..`);
    if(f===5)art(27,26,`......t...
....ttTt..
..tTCct.t.
.tTCicCTt.
tTCiiicCTt
tCiiCiicTt
tCcCiCiCTt
.tCcccCTt.
..tTCCTt..
...tttt...`);
    if(f===6)art(27,26,`....b....
...bRb...
..bRpRb..
.bRphpRb.
brpkwkpRb
brpwwhpRb
.bRpypRb.
..brpRb..
...bRb...
....b....`);
    if(f===7)art(26,26,`...GGGGG...
..GLLLLLG..
.GLLwwLLLG.
.GLggLggLG.
.GGkkLkkGG.
.GLgLLLgLG.
..GGGgGGG..
...GLGLG...
...GGGGG...`);
}

const sheets=[pastry,wine,fuji,sushi,mine,doll,bear,ghost,redbox,effects].map((draw,row)=>
    Array.from({length:13},(_,f)=>{
        const c=canvas(64,64,inks);
        if(f===12)remains(c,row);
        else draw(c,f,Math.max(0,f-7));
        if(row!==9)c.outline('k');
        for(let x=0;x<64;x++)for(let y=0;y<64;y++){
            const color=c.get(x,y);
            if(!color)continue;
            assert.match(color,/^[0-9a-f]{6}([0-9a-f]{2})?$/);
            assert(x>0 && x<63 && y>0 && y<63,`clipped ${row}:${f}`);
        }
        return c;
    }));
save('Foes',13*64,sheets.length*64,(x,y)=>sheets[y>>6][x>>6].get(x%64,y%64));
save('FoesPreview',6*64,sheets.length*64,(x,y)=>sheets[y>>6][[0,2,6,9,11,12][x>>6]].get(x%64,y%64) ||
    (((x>>6)+(y>>6))%2===0?'3f3542':'373240'),3);
