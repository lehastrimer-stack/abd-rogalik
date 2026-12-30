const {surface,atlas}=require('./art.cjs');
// One cell per pixel. The silhouettes keep the short legs, gloves and
// expression of the first floors. Movement is keyed in whole pixels.
const metal={
  X:'150e21',d:'392541',b:'504565',m:'827e9e',s:'b6c8dd',h:'ecf5f1',w:'fffce4',
  g:'713348',u:'c05b34',o:'ffa32f',y:'ffe376',c:'136575',a:'1bb69e',t:'83f8cd',
  r:'941836',R:'f3322c',p:'ff975d',B:'227fb7',C:'68e6ff'
};
function stamp(p,str,x,y,skew=0,flip=false){
    const rows=str.trim().split('\n'),w=Math.max(...rows.map(r=>r.length));
    for(let i=0;i<rows.length;i++){
        const row=rows[i],u=x+Math.round(skew*(1-i/rows.length));
        for(let j=0;j<row.length;j++){
            const c=row[j];
            if(c==='.')continue;
            if(!metal[c])throw Error('Unknown pixel '+c);
            p.at(u+(flip?w-j-1:j),y+i,c);
        }
    }
}
const glove=`
..dd.
.dwhs
dwwhs
dwhsm
.dmmb`;
const shoe=`
..ddbb
.dbbbbb
dbmmbbb
ddddddd`;
const plane=`
...............XXX
..............XhhhX
.........XXXXXhwwwhXXXXX
........XRRhwhhshshhwhRRX
........XrrshhhshshhhsrrX
.........XXbbbXhwhXbbbXX
..............XhwhX
.............XhhwhsX
............XdhhhhsdX
...........XhhbXXbshhX
........XXhhshXCBXhshhXX
....XXXXhhshhXCwBBXhshhhXXXX
..XXhRshhshhhXCCBcXhhshhshRRXX
.XwRphwhhhhsbXBccbXhsXhhshhRphX
XhhRphhhhXhsbXbcbbXhsXXhshhRRshX
XhsRRhhsXXhsbbXXXbshshXwhshRRshX
XmsRrhhshshhhshhhshhhshshhhRrsmX
.XbbbsbbbbbbXshwhhsXbbbbbsbbbbX
..XXXdXXXXXXXsXhhXsXXXXXXdXXXX
.....X......XshhhhsX.....X
.............XshhsX
.............XRRRpX
..............XprX
...............XX`;
// Small, top-heavy FPV with a zip-tied battery, camera and two loose leads.
const fpv=`
......dXXXXXd
.....XmshhsmbX
.....XoyyoyooX
....XduuboubudX
...XbbbddXddbbbX
..XXdXmssmssbXdXX
.XdX.XgwwggugX.XdX
.XbX.XgwwggugX.XbX
..X.XdbbbddbbdX.X
...XbmXXrrrXXmbX
...XdbXrpwRRrbdX
...XdbXrpyRRrbdX
....XbbrRRrrbbX
.....XbXrrrXbX
.....XddXXXddX
....XdX.....XdX
....X.........X`;
const valve=`
.......bbmmmbb
.......bmhhhsb
........bmmsb
......bbshhhmbb
....ddbbbbbbbbddd
..dbbshhhaaaaacbbbd
.mhhmcttaaaaaaccshhm
.bssmcaataaacaacmssb
.bmsbcaXaaaaXaccmsmb
.bmsbcaXaaaaXaccmsmb
.bmsbcaaaaaaaaacmsmb
.bmsbccaaXXXaacccsmb
.bssbcccaaaaacccmssb
.bmmmbcccccccccbbmmb
..bbbdddddddddddbbb
......XbmssssbX
.......XbbbbbX`;
const handwheel=`
....XrrrrrrrrX
..XrRppppRRRRRrX
.XrRpyRRrrrrrRRrX
XrRpRrr......rRRrX
XrRRr.........rRrX
XrRRr.........rRrX
.XrRRr.......rRRrX
..XrRRrrrrrrrRRrX
....XrRRRRRRRrX
......XrrrrrX`;
const shutter=`
...........dd
.........dbmmbd
.........bshhsb
........dbmssmbd
..rrrrrrrrrrrrrrrrr
.dppRRRRpRRRRRRppRrd
.rRdddddXddddddddRrd
.rRgoyyyyyyyyyoogRrd
.rRguuouuuuugugugRrd
.bmbdddddddddddddmbd
.bmbXXXXXXXXXXXXXbmd
.bmbXXXXXXXXXXXXXbmd
.bmbXXXXXXXXXXXXXbmd
.bmbXXXXXXXXXXXXXbmd
.bmbXXXXXXXXXXXXXbmd
.bmbXXXXXXXXXXXXXbmd
.bmbXXXXXXXXXXXXXbmd
.bmbXXXXXXXXXXXXXbmd
.bmbXXXXXXXXXXXXXbmd
.bmbXXXXXXXXXXXXXbmd
.bmbXXXXXXXXXXXXXbmd
.bmbXXXXXXXXXXXXXbmd
.bmggggggggggggggmbd
.bmgouuuuuuuuuoogmbd
.bbggggggggggggggbbd
.ddddddddddddddddddd`;
const nut=`
......dddddddddd
.....dshwwwhhhhsd
....dshhssssssmhsd
...dshsmddddddbmhsd
..dshsmddXXXXddbmhsd
.dshhsmddbbbbddbmshsd
dshhhssmbmssmmbmssshsd
dhhssssshhhhhhhhsssshb
dshhssssssssssssssshmb
dmsmmhhhhhhhhhhhhhmmbb
dmsmmsssssssssssmmbbbb
dmsmmshXsssssXssmmbbbb
dmsmmshXsssssXssmmbbbb
dmsmmshsssssssssmmbbbb
dmsmmsmsssXXXsssmmbbbb
dbmmmmssssssssssmmbbbd
.dbbmmbbbbbbbbbbbbddd
..ddbbdddddddddddd`;
const screw=`
....dddddddddd
..ddhwwwhhhhhsdd
.dhwwhhmddmsshhmd
dhwhssmdXXdmsshhmd
dhhssmdXXXXXXdshsd
dhhsggdXXXXXXgshsd
dshhsmddXXdgmshsmd
dmswhhsmdgghhssmmb
dbmshhhhhhhhhsmmbb
.dmmssssssssssmbb
.dbmmsXssssXssmbb
..dbmsXssssXsmbb
...dmmssXXssmmb
....dbooooogbd
.....dugyyug
....dgoyyooud
....goyougggd
.....dggouogd
.....dgyyogud
......oggggd
......dgoyud
.......yoogd
.......dggg
.......dyug
........ou
........dg
.........d`;
const bolt=`
...dddddd
..dhwwhhhd
.dhssssshsd
dbmhhhhhhsbd
dbmssssssmbd
dbmXsssXsmbd
dbmXsssXsmbd
dbsssXsssmmd
.ddmmbbbmbd
...dsmmbd
..dbmshsbd
..dshmmbbd
...dmbmsd
..dbshsmbd
...dmmbbd
....dddd`;
const step=[0,1,2,1,0,-1,-2,-1],walkLean=[0,1,2,2,0,-1,-2,-1],lift=[0,1,1,0,0,1,1,0];
const prop=[[-8,0],[4,3],[-1,4],[7,-2],[-7,-1],[1,-4],[5,3],[7,1]];
function flyingWing(p,f,cast){
    const {at,r,l}=p;
    const bank=cast?0:walkLean[f],y=(cast?19:18)+step[f%8];
    stamp(p,plane,16,y,bank);
    const [dx,dy]=prop[(f*3)%8];
    l(31-dx,y+24-dy,31+dx,y+24+dy,'d',2);
    l(31-dx,y+24-dy,31+dx,y+24+dy,'m');
    r(30,y+23,4,3,'r');r(31,y+23,2,2,'p');at(31,y+23,'w');
    if(cast){
        r(20,y+18,3,3,'d');r(41,y+18,3,3,'d');
        for(let x of [21,42]){r(x,y+20,1,2,'R');at(x,y+21,f%2?'w':'y');}
    }
}
function rotor(p,x,y,f,warning,dir){
    p.r(x-2,y-1,5,6,'d');p.r(x-1,y,3,4,warning?'R':'m');
    p.l(x-1,y,x-1,y+2,warning?'y':'h');
    const [a,b]=prop[f%8],dx=Math.round(a*.82),dy=Math.round(b*.56)*dir;
    p.l(x-dx,y-dy,x+dx,y+dy,'b',2);
    p.l(x-dx,y-dy,x+dx,y+dy,'m');
    p.at(x-dx,y-dy,'p');p.at(x+dx,y+dy,'w');
    p.r(x-1,y-1,3,2,'d');p.at(x,y-1,dir===1?'o':'w');
}
function quad(p,f,cast){
    const {l,at,r,path}=p;
    const lean=cast?0:walkLean[f],y=cast?29+f-8:27+step[f];
    for(let i of [-1,1]){
        for(let j of [-1,1]){
            let u=32+i*(j>0?13:10),v=y+j*7+6+lean*i;
            l(31,y+7,u-1,v,'d',3);
            l(31,y+6,u-1,v,j>0?'m':'b');
            rotor(p,u,v-3,21+i*3+j*f,cast&&j<0,i*j);
        }
    }
    path('R',30,y+7,23,y+5,23,y+1,26,y-3,31,y-3);
    path('d',35,y+2,37,y-6,40,y-9);
    r(38,y-10,4,2,'m');at(41,y-10,cast?'p':'h');
    stamp(p,fpv,23,y,lean);
    if(cast){r(28,y+9,7,3,'R');r(29,y+9,4,2,f%2?'y':'p');at(30,y+9,'w');}
}
function fittings(p,row,f,cast){
    const {r,l,el,at,path}=p;
    const d=cast?0:step[f],tilt=cast?0:walkLean[f],n=cast?f-7:0;
    const y=cast?[0,1,2,2][f-8]:-lift[f];
    const width=[0,0,10,10,11,7,12][row];
    const speed=row===5?2:1;
    for(const dir of [-1,1]){
        const du=d*dir;
        const x=32+dir*6+Math.round(d*speed),v=51+Math.min(0,du);
        l(31+dir*4,44,x,v+1,'X',2);
        stamp(p,shoe,x-3,v,0,dir>0);
        const u=32+dir*(width+4)+Math.floor(d/2);
        const z=42+du+(cast?(row===2?-n*2:row===3?n:row===4?-n:row===5?1-n:Math.max(-2,dir*n)):0);
        l(31+dir*(width-1),38+y,u-1,z,'X',2);
        stamp(p,glove,u-2,z-2,0,dir>0);
    }
    if(row===2){
        stamp(p,valve,22,32+y,tilt);
        const x=31+tilt,v=25+y+(cast?n:0);
        const rot=Math.PI*(f%7)*.14;
        for(let i=0;i<4;i++){
            const t=rot+i*Math.PI/2;
            l(x,v,x+Math.cos(t)*7,v+Math.sin(t)*4,'r',2);
            l(x,v,x+Math.cos(t)*6,v+Math.sin(t)*4,'R');
        }
        stamp(p,handwheel,x-8,v-4);
        r(x-1,v-1,4,3,'r');r(x,v-1,2,2,'h');
        if(cast){
            l(27,39+y,29,40+y,'X');l(36,39+y,34,40+y,'X');
            at(22,37+y,'w');at(41,37+y,'w');
            for(const dx of [-1,1])r(32+dx*(10+n),37+y,1,3,'t');
        }
    }else if(row===3){
        stamp(p,shutter,21,23+y,tilt);
        const gap=cast?2*n:0;
        for(let i=0;i<5+gap;i++){
            const a=26+Math.round(tilt*(1-(i+10)/26));
            r(a,33+y+i,13,1,i%3===0?'d':i%3===1?'m':'b');
        }
        r(26,37+y+gap,13,3,'g');
        for(let i=0;i<3;i++)l(27+i*4,38+y+gap,29+i*4,37+y+gap,'y',2);
        if(n<3){
            for(let x of [28,35])r(x,41+y+gap,2,2,'w');
            r(31,43+y+gap,3,1,'h');
        }
        for(const x of [23,39]) {
            r(x,33+y,2,14,'r');r(x,33+y,1,11,'R');
            at(x,33+y,'p');at(x,46+y,'m');
        }
        r(31+tilt,25+y,3,2,cast&&f%2?'y':'R');
        for(let i=0;i<5;i++){
            r(44+tilt,30+y+2*i,2,1,'d');at(45+tilt,30+y+2*i,'s');
        }
        r(43+tilt,39+y,3,2,'R');
    }else if(row===4){
        stamp(p,nut,21,31+y,tilt*2);
        // A little nick on the rim travels with the head.
        l(23+tilt,38+y,26+tilt,39+y,'h');
        at(24+tilt,38+y,'w');
        if(cast){
            l(27,41+y,29,42+y,'X');l(35,42+y,37,41+y,'X');
            r(30,45+y,4,2,'X');r(31,45+y,2,1,'w');
        }
    }else if(row===5){
        const x=23+(cast?0:d);
        stamp(p,screw,x,21+y+(cast?n:0),cast?[0,-2,1,0][f-8]:tilt*2+1);
        if(cast) {
            for(let i=-1;i<2;i+=2){
                l(32+i*4,49,32+i*9,45,'u');at(32+i*10,44,'y');
            }
        }
    }else{
        const peaks=[0,-1,1];
        // Three screw heads crammed in the same rusty clamp.
        r(20,40+y,24,7,'d');r(22,41+y,21,4,'u');
        r(24,41+y,16,1,'o');r(27,45+y,11,2,'g');
        r(30,43+y,4,3,'y');r(31,44+y,2,2,'u');
        for(let i of peaks){
            let v=27+Math.abs(i)*7+step[(f+i+8)%8],u=26+i*9;
            if(cast && i===peaks[(n-1)%3])v-=5;
            const lean=tilt+i*2;
            stamp(p,bolt,u,v,lean);
            if(i===-1){
                r(u+lean+3,v+1,5,1,'o');
                l(u+lean+2,v+5,u+lean+4,v+6,'X');
            }
            if(i===1){
                l(u+lean+4,v+1,u+lean+7,v+2,'b');
                l(u+lean+7,v+4,u+lean+8,v+3,'X');
            }
            if(cast && i===peaks[(n-1)%3]) {
                r(u+lean+2,v+3,8,1,'R');r(u+lean+3,v+3,3,1,'p');
            }
        }
    }
}
function scrap(p,row){
    const {r,l,el}=p;
    r(24,52,15,2,'d');
    if(row===0){
        l(18,50,37,52,'h',2);r(18,50,4,2,'R');r(33,50,6,3,'s');
        l(29,51,32,49,'b',2);l(38,51,42,47,'R',2);r(44,52,3,1,'m');
    }else if(row===1){
        r(27,50,8,4,'b');r(30,49,5,3,'u');l(23,49,38,53,'d');l(19,48,26,48,'m');r(35,51,2,2,'r');
    }else if(row===2){
        r(28,48,12,6,'c');r(32,48,7,2,'a');el(26,51,7,2,'r');el(26,51,5,1,'d');l(20,50,27,49,'R');
    }else if(row===3){
        r(22,50,22,4,'b');r(27,49,12,2,'u');for(let x=23;x<43;x+=5)l(x,51,x+2,52,'y');
    }else if(row===4){
        el(32,51,9,3,'m');el(32,50,7,2,'s');el(32,50,5,1,'d');
    }else{
        for(let i=0;i<(row===5?1:3);i++){
            let x=row===5?29:19+i*9,v=52-(i%2)*3;
            r(x,v-1,8,3,'m');r(x+6,v-2,3,5,'s');for(let j=0;j<6;j+=2)l(x+j,v+1,x+j+1,v-1,'h');
        }
    }
}
function robot(row,f){
    const brass={...metal,b:'874138',m:'d07425',s:'ffc34c',h:'ffeb91'};
    const p=surface(64,64,row===4?brass:metal),cast=f>=8;
    if(f===12)scrap(p,row);
    else if(row===0)flyingWing(p,f,cast);
    else if(row===1)quad(p,f,cast);
    else fittings(p,row,f,cast);
    p.outline(metal.X);
    return p;
}
function shot(f){
    const p=surface(64,64,metal);
    if(f===2)stamp(p,`
..cca
.catta
catwtac
ctwtaac
caaaacc
.ccacc
..ccc`,29,29);
    else if(f===6)stamp(p,`
bshb
mwhbshsbs
mshbshsbsy
mshbmbmbmo
mmsb
.bbd`,27,29);
    else stamp(p,`
..rrru.
uoyyyyr
.ywwwyoR
uoyyyoR
..uurr`,28,30);
    p.outline(metal.X);return p;
}
module.exports={robot};
if(require.main===module){
    const rows=Array.from({length:8},(_,r)=>Array.from({length:13},(_,f)=>r===7?shot(f):robot(r,f)));
    atlas('Foes',rows,[0,3,6,8,10,11,12],3);
}
