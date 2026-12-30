const {surface,atlas}=require('./art.cjs');
// All stencils are drawn at native resolution. X is the ink outline, k tar,
// b and v cold half-tones, c a green reflection, W the few dry highlights.
const ink={
    X:'090810',k:'10101c',b:'22203d',v:'46406a',a:'805d89',c:'428e98',
    h:'a3cdbf',W:'fff5c3',s:'d19868',f:'f36633',y:'ffbd50',g:'a6ec63'
};
const pi=Math.PI;
const mask=`
...........XXXXXXXXX
.........XXbbbbbbbbvXX
.......XXbvhhhhhccvvbbX
......XbchWWccvvvvbbbbbX
.....XbhhhvvbbbbbkkbbbkbXX
....XbhcvbbkkkkkkkkkkbbkkX
...XbcvbbbbkkkkkkkkkkkbbbX
...XvvbbbkkkkkkkbbkkkkkbbX
..XcvbbbkkkbbbbbbbbbbbbkkbX
..XcvbbbkkbbvvvbbbbbvvbbkkX
..XvbbkkkbbvbbkkkkXkkbbkkkX
..XbbkkkkbbkkXXXXXkkkbbbbkX
..XbbkkkkkXXXXXXXkkkbbkkbkX
.XbbkkkXXXXXXXXXkkkXXXXkkbX
.XvkkkXXXsWWWXXXXkXXXXXkkbX
.XbkkkXXsWWWWWXXkkXWWsXXkkX
.XbkkXXXsWWWWWXXkXXWWWXXkkX
.XbkkXXXXsWWWXXXkXXWWsXXkbX
.XkkkXXXXXssXXXkkkXXXXXkkbX
.XkkkXXXXXXXXXXkkkXXXXXkkX
.XkkkXXXXkkXXkkbkkkXXkkbkX
XbkkbbkXkkkXkkkbbXkkXkkbX
XbkkbkkXkkXXkkkkXXkkXkkbX
XvkkbkkXkkXXkkXXXXXkkkXbX
XbkXkkkXkkXXkXXXXXXkkkXkX
XkkXkkkXkXXXsXXXXXXXkXXkX
XkXXkkkXkXXsXXXXXXXXXXkbX
XkX.XkkXkXXXXXXXXXsXXXkbX
XkX.XkkXkXXXXXXXsXXXXXkbX
XkX.XbkXkkXXXXXsXXXXkkbX
XX..XbkkXkXXXXXXXXXXkkbX
....XbkkXkkXXXXXXXXkkbX
....XkkkXkkkkXXXXXXkkX
....XkkXXkkkkkXkkXkkX
....XkkX.XbkkkXkkXkX
....XkX..XbkkXXkXXkX
.....X...XbkkX.X.XkX
.........XkkX....XX
.........XkkX
..........XX`;

// One shoulder has swollen up to the ear, the other is slipping off.
const shoulders=`
..........................................XXXXXXX
.......................................XXXbbbbbbbXX
.....................................XXbbvchhhcvvvbX
....................................XbvchWWcvvbbbbbbX
..................................XXbchhvvbbkkkkkkkbbXX
.................................XbbcvbbbbkkkkkkkkkkbbvX
...............................XXbvbbkkkkkkkkkkkbkkkkkbX
...........................XXXXbvbkkkkkkkkkkkkkkbkkkkkbbXX
......................XXXXXbbbbbbkkkkkkkkkkkkkkkbbkkkkkbvX
.................XXXXXbbbbbbkkkkkkkkkkkkkkkkkkkkkbbkkkkkbbX
............XXXXXbbbkkkbbkkkkkkkkkkkkkkkkkkkkkkkkkbbkkkkkbX
........XXXXbbbvvccvbkkkkkkkkkkkkkkkkkkkkkkkkkkkkkbbkkkkkkX
......XXbbvccchhhvbbbbkkkkkkkkkkkkkkkkkkkkkkkkkkkkbbkXXkkkX
.....XbvcchhhvvbbbbkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkbbkXXkkkX
...XXbvccvvbbbbkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkbkXXXkkkX
..XbbvcvbbkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkbkXXXkkkX
.XbbvvbbbkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkXXXXXkkX
.XbvbbbkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkXXXXkXkX
XbvbbkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkbkkXXXkkXkX
XbbkkkbbbbkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkbbkXXXkkXXX
XbkkkbbvvvbbkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkbvbkXXXkkX.X
XkkkbbvccvbbbkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkbvbkkXXkkkX
XkkkbvccvbkkXkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkbbkkkXXXkkX
XkkkbvvbbkkXXkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkbvkkkXX.XkkX
XkkkbbbkkkXXXkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkbvbkkkX..XkX
XkkkbbkkkXXXXkkkXkkkkkkkkkkkkkkkkkkkkkkkkkvvbkkkXX..XkX
XkkkbbkkXXX.XkkkXkkkkkkkkkkkkkkkkkkkkkkkkbvbbkkkX....X
XkkkbkkXX...XkkXXkkkkkkkkkkkkkkkkkkkkkkkbvbbkkkXX
XkkkkkX.....XkkXXkkkkkkkkkkkkkkkkkkkkkkbvvbkkkXX
.XkkkX......XkkX.XkkkkkkkkkkkkkkkkkkkkbbvbkkkXX
..XXX.......XkX..XkkkkkkkkkkkkkkkkkkkkbbbkkkXX
............XkX..XkkkkkkkkkkkkkkkkkkkbbbkkkXX
.............X...XkkkkkkkkkkkkkkkkkkkbbkkkXX`;
const trunk=`
.......XbkkkkkkkkkkkkkkkkkkbbbbkkkX
.......XbkkkXkkkkkkkkkkkkkbbbbkkkXX
.......XvkXXXkkkkkkkkkkkkbbvbkkkXX
.......XvXX.XkkkkkkkkkkkbbvbkkkXX
.......XbX..XkkkkkkkkkkbbbvkkkXX
.......XkX..XbkkkkkkkkbbvvbkkkX
.......XXX..XbkkkkkkkbbvvbkkkXX
.........X..XbkkkkkkkbvbbkkkXX
............XbbkkkkkkbbbkkkXX
............XbbkkkkkkbbkkkXX
...........XbbkkkkkkkbkkkkX
..........XbvkkkXkkkkkkkkkX
.........XbvkkkXXkkkkkkkkkX
.........XckkkkXXkkkkkkkkkX
........XbkkkkX.XkkkkkkkkbbX
........XbkkkX..XkkkkkkkkbbX
.......XbkkkX...XkkkkkbkkkbbX
......XbkkkX....XkkkkkbkkkbbX
....XXbkkkX....XbkkkkkkbkkkbbX
...XbbkkkX....XbkkkkkkkbbkkkbbX
.XXbbkkkXX....XbkkkkkkkbbkkkkbbXX
XbbkkkkkX....XbkkkkkkkkbbkkkkkbbbX
XkkkkkkXX...XbbkkkkkkkkkbbbkkkkkbbXX
kkkkkkkkXXXXbvbkkkkkkkkkbbbkkkkkkkbbXX
kkkkkkkkkkbbvvbkkkkkkkkkkbbkkkkkkkbbbbXX
kkkkkkkkbbcvvbbkkkkkkkkkkbbbkkkkkkkkkkkXXX
kkkkkbbvvvbbbbkkkkkkkkkkkkkkkkkkkkkkkkkkkkXX`;

const draggingHand=`
..........XXXXXX
........XXbbbkkkX
.......XbvcvvbkkkX
......XbchvbbkkkkX
.....XbvcbbkkkkkkX
....XbbvbbkkkkkkkXX
...XbvbbkkkkkkXkkkbXX
..XbvbkkkkXkkkXkkkkkbX
.XbcbbkkkXbkkkXXkkkkkbX
.XvbkkkkXbvkkkX.XkkkXbX
XbbkkXkXbvbkkkX.XXkkXX
XbkkXXkXbbkkXkX..XkkX
XkkXbkkXbkkkXkX...XkX
XkXbkkXXbkkXXkX....X
XXbbkkX.bbXX.XkX
.XbkkX.XbkX..XkX
XbkkX..XbkX..XkkX
XkkX..XbkX....XkX
XkX...XbkX.....X
XX....XkkX
......XkX
.......X`;
const claw=`
.....XXXX
...XXbbvvX.......XXX
..XbbvvccX......XbvbXX
.XbvcbbbbX......XbbvbXX
.XcvbbkkX.XXXXX..XkbbbXX
XbvbkkkX.XbbvvbX..XkkvbX
XvbkkkX.XbvbcvbX..XkkbbX
XbbkkkXXbbbbkkbX.XkkkkbX
XbkkkkkkkXkkkXX.XkkkkkbX
XbkkXkkkXkkkkXXXXkkkkbbX
XbkkXkkkkkkkXXkkkkkkbbX
XbkkXkkkkkkkkkkkkkkkbX
.XbkXXXkkkkkkkkkkkkkkX
.XkkX.XkkkkkkkkkkkkkXX
..XkX.XkkkkkkkkkkkkkX
..XX..XbkkkkkkkkkkkXX
......XbkkkkkkkkkbXX
......XbkkkkkkkkbbX
......XbkkkkkkkbbX
.......XkkkkkkbbX
.......XkkkkkkkX
........XXXXXXX`;
const fist=`
.......XXXXXXXXX
.....XXbvcchvcbvXXX
....XbbccvvbbbbbvbbX
...XbvvbbbkkkXkkkkbXX
.XXbbkkkbXkkkXkkkkkbbX
XbbvvbkkbXkkkXkkkkkkbX
XbchvbbkkXkkkXkkkXXkkX
XvbkbkkkkXkkkXkkXbvkbX
XbkkXkkkkXkkkXkXbbbkX
XkkkXkkkkXkkkXXbkkkkX
XkkkXkkkkXXXXXXXXkkkX
.XkkXkkXXkkkkkkkkkkkX
.XkkXXXbvvvbbkkkkkkXX
.XXkXbbvccvbbbkkkXXX
..XXXbvvbbkkkkkXXX
....XXbbkkkkkkkX
......XXXkkkkkXX
.........XXXXX`;

function spill(p,x,y,f,large){
    const {el,l,path,at,poly}=p;
    const t=[0,1,1,0,0,-1,-1,0][f];
    if(large){
        poly('X',x-46,y-3,x-29,y-8,x-18,y-6,x-11,y-9,x+19,y-9,x+32,y-4,
            x+37,y-6,x+47,y+1,x+36,y+5,x+20,y+4,x+13,y+10,x-14,y+11,x-28,y+6,x-41,y+6);
        for(let [dx,dy,w,h] of [[-41,1,9,4],[-28,-5,9,5],[-25,3,11,7],[-7,7,17,5],[17,3,14,6],[35,0,13,5],[48,2,5,2]])
            el(x+dx,y+dy,w+t,h,'X');
        el(x,y,38+t,9,'k');el(x+28,y,12,4,'k');el(x-35,y+2,11,3,'b');
        path('v',x-43,y+1,x-35,y,x-30,y+1,x-25,y+1);
        path('b',x-21,y+5,x-8,y+7,x+7,y+6,x+14,y+3,x+25,y+3);
        l(x-14+t,y+7,x-5+t,y+7,'c');l(x-23,y+5,x-19,y+6,'v');
        l(x+23,y+4,x+26+t,y+4,'h');l(x+31,y-2,x+35+t,y-2,'v');
        el(x-19-t,y+13,5,1,'X');el(x+31,y+8,4,1,'X');el(x+39,y+6,2,1,'X');
        at(x-17,y+13,'a');
    }else{
        el(x,y,15,13,'X');el(x-7,y+7,10,6,'X');el(x+7,y-5,10,7,'X');
        el(x-4,y-8,10,6,'X');el(x+8,y+5,9,7,'X');
        el(x-1,y,14+t,12,'k');
        path('v',x-13,y-3,x-11,y-7,x-8,y-9,x-3,y-9);
        path('v',x+2,y+9,x+6,y+9,x+7,y+7,x+11,y+7,x+13,y+4);
        l(x-11,y-8,x-9+t,y-9,'c');
        p.at(x+8,y+8,'h');
    }
}
function drip(p,x,y,n,detach){
    p.r(x,y,2,n,'X');p.el(x+1,y+n,1,2,'X');
    p.l(x,y,x,y+n-1,'b');
    if(detach){p.el(x+1,y+n+5,1,2,'X');p.at(x,y+n+4,'h');}
}
function trailingArm(p,side,root,height,pose,frame,slump){
    // Left wrist drags along the floor, right stays curled under the high shoulder.
    const {poly,path,el,l,art}=p;
    const left=side<0;
    const wrist=left?root-16:root+12;
    const y=height+(left?23:27)+slump;
    const elbowX=root+(left?-14:15);
    const elbowY=height+(left?12:13)+Math.round(pose*3);
    const u=wrist+Math.round(pose*(left?8:-4)),v=y-Math.round(pose*38);
    poly('X',root-8,height,root+9,height-4,elbowX+9,elbowY,elbowX+5,elbowY+6,elbowX-7,elbowY+7,elbowX-8,elbowY-4);
    poly('k',root-6,height,root+7,height-3,elbowX+7,elbowY,elbowX+3,elbowY+6,elbowX-6,elbowY+4,elbowX-6,elbowY-3);
    el(root,height,10,9,'X');el(root,height,9,8,'k');
    if(left){
        poly('b',root+4,height-8,root-4,height-8,root-11,height-2,elbowX-7,elbowY-5,elbowX-5,elbowY+2,root-2,height+1);
        path('v',root+2,height-8,root-5,height-6,root-11,height+1,elbowX-6,elbowY-4);
        path('c',root-1,height-7,root-5,height-6,root-10,height);
        l(root-6,height-6,root-8,height-4,'h');
    }else{
        poly('b',root-2,height-8,root+7,height-7,elbowX+6,elbowY-6,elbowX+7,elbowY+2,elbowX-2,elbowY-3);
        path('v',root,height-8,root+6,height-7,elbowX+4,elbowY-6,elbowX+6,elbowY-1);
        path('a',root+3,height-7,root+9,height-5,root+13,height-2);
    }
    const width=left?6:9;
    el(elbowX,elbowY,9,10,'X');
    el(elbowX,elbowY,8,9,'k');
    poly('X',elbowX-7,elbowY,elbowX+8,elbowY+4,u+width,v,u,v+5,u-width,v+2);
    poly('k',elbowX-6,elbowY-1,elbowX+6,elbowY-1,u+width-2,v,u,v+4,u-width+1,v+2);
    l(elbowX-5,elbowY-1,u-width+2,v,'b',3);
    l(elbowX-5,elbowY,u-width+2,v,'v');
    if(pose>.46){
        el(elbowX,elbowY+2,8,7,'k');
        path('b',elbowX-6,elbowY+1,elbowX-3,elbowY+5,elbowX+3,elbowY+5,elbowX+5,elbowY+2);
        if(left)art(u-10,v-13,fist.slice(1));
        else art(u-12,v-17,claw.slice(1));
        drip(p,elbowX+1,elbowY+4,frame%3+5,frame%2===0);
        drip(p,elbowX-5,elbowY+3,frame%5+9,false);
    }else{
        el(elbowX,elbowY-2,7,7,'k');
        el(elbowX+side*2,elbowY+4,7,7,'k');
        path('b',elbowX+side*3,elbowY-10,elbowX+side*7,elbowY-5,elbowX+side*7,elbowY+1,u+side*4,v+2);
        path(left?'v':'a',elbowX+side*5,elbowY-7,elbowX+side*7,elbowY-4,elbowX+side*7,elbowY);
        l(elbowX+side*6,elbowY-5,elbowX+side*7,elbowY-3,'c');
        path('b',elbowX-6,elbowY+4,elbowX-6,elbowY-1,elbowX-3,elbowY-4,elbowX,elbowY-4);
        path('v',elbowX-5,elbowY,elbowX-3,elbowY-3,elbowX-1,elbowY-3);
        l(elbowX-4,elbowY-2,elbowX-3,elbowY-3,'h');
        path('b',elbowX-2,elbowY+6,elbowX-3,elbowY+3,elbowX-2,elbowY+1);
        drip(p,elbowX-side*7,elbowY+4,4+frame%3,frame%3===0);
        if(left)art(u-11,v-1,draggingHand.slice(1));
        else{
            const hanging=claw.trim().split('\n').reverse().join('\n');
            art(u-11,v-4,hanging);
            drip(p,u-10,v+13,4+frame%3,frame%3===0);
        }
    }
}


// Keys are hold, inhale, settle and recoil. The head leads the rest of the body.
const spine=[0,-1,-2,-2,-1,0,1,1],lean=[0,0,-1,-1,0,1,2,1];
const surfaceY=[90,83,74,60,46,34,27,24];
function form(row,f){
    const p=surface(128,112,ink),a=surface(128,112,ink);
    const {el,l,at,path}=p;
    const rise=row===1,attack=row===2,swim=row===3;
    const pos=attack?[0,.15,.44,.74,.98,1,.48,0][f]:0;
    const sx=64+lean[f],sy=rise?surfaceY[f]:attack?[25,26,22,17,14,13,27,38][f]:24+spine[f];
    spill(p,64,92,f,true);
    if(swim||rise&&f<2){
        const lift=swim?[4,6,9,10,8,7,5,4][f]:f*4;
        for(let [x,z,r] of [[49,0,14],[79,1,13],[60,4,16],[70,2,10]]){
            el(x,91,r,lift+z+1,'X');el(x,91,r-1,lift+z,'k');
        }
        const y=88-lift;
        path('v',44,y+2,49,y-1,53,y-1,55,y-2,64,y-2,70,y);
        l(48,y,53,y-1,'c');l(50,y-1,52,y-1,'h');
        if(swim){
            el(sx-8,90-lift/2,2,2,'W');el(sx+1,89-lift/2,1,1,'W');
            at(sx-9,90-Math.round(lift/2),'s');
            for(let i=0;i<5;i++){
                const t=(f+i*3)%8,dx=i%2?1:-1;
                el(64+dx*(28+t*3),88-[1,5,9,11,9,6,3,1][t],i%2+1,2,'X');
            }
        }
        return p;
    }
    const bx=sx-30,by=sy+9;
    trailingArm(a,1,bx+52,by+10,pos,f,lean[f]*2);
    a.poly('k',sx-12,by+46,sx+4,by+44,sx+11,87,sx+23,94,sx-24,94,sx-15,88);
    a.path('b',sx+5,by+49,sx+6,84,sx+11,89,sx+24,93);
    a.path('v',sx+6,85,sx+10,89,sx+16,91);
    const waist=trunk.slice(1).split('\n');
    a.art(bx+11,by+29,waist.slice(0,attack&&pos>.4?20:waist.length).join('\n'));
    if(attack&&pos>.4){
        a.poly('k',sx-14,by+40,sx+7,by+40,sx+11,89,sx-18,89);
        a.path('b',sx-8,by+43,sx-10,80,sx-15,88,sx-25,92);
        a.path('v',sx-12,84,sx-15,88,sx-21,90);
        a.path('b',sx+3,by+42,sx+5,84,sx+14,90);
    }
    a.art(bx,by,shoulders.slice(1));
    trailingArm(a,-1,bx+7,by+19,pos,f,spine[(f+2)%8]);
    a.el(sx-4,sy+22,16,15,'k');
    a.art(sx-19,sy-7+lean[(f+4)%8],mask.slice(1));
    if(row===0&&f===6){
        a.r(sx-12,sy+8,6,6,'X');a.l(sx-11,sy+11,sx-8,sy+11,'s');
    }
    // An air bubble travels down the torn chest, then rejoins the pool.
    const chin=sy+28;
    drip(a,sx-8,chin,5+(f+2)%5,f%4===0);
    drip(a,sx-2,chin-2,3+f%5,false);
    a.path('b',sx+3,sy+31,sx+3,sy+35,sx+1,sy+38,sx+1,sy+42);
    a.path('b',sx+5,sy+31,sx+6,sy+39,sx+5,sy+53,sx+8,sy+57);
    if(attack&&f>=3&&f<=5){
        a.el(sx-5,sy+19,5,6,'X');a.el(sx-5,sy+21,2,3,'f');a.at(sx-4,sy+23,'y');
    }
    for(let x=0;x<128;x++)for(let y=0;y<104;y++){
        const color=a.get(x,y);
        if(!color)continue;
        if(y>95 && (x>30 && x<91 || rise || f===7&&attack))continue;
        p.at(x,y,color);
    }
    if(!rise||f>5){
        for(let j=0;j<3;j++){
            const t=(j*4+f)%8,x=67+j*5;
            if(t<6)el(x,72+3*t,1,1,'b');
            if(t===3)at(x,82,'v');
        }
    }
    path('b',43,94,50,94,56,95,64,94,73,94,84,95);
    path('v',38,96,44,96,54,94,59,94);
    l(54+lean[f],94,58+lean[f],94,'a');
    if(attack&&f===7)for(let x of [22,104]) {
        el(x,94,16,3,'k');l(x-7,95,x+2,95,'c');
        for(let [dx,dy] of [[-13,5],[-15,9],[-8,10],[13,13],[12,7],[8,4]])el(x+dx,94-dy,1,2,'X');
    }
    return p;
}

function eruption(f){
    const p=surface(64,96,ink),{poly,el,l,path,at}=p;
    const h=[9,31,53,66,61,44,21,6][f],x=32,y=80-h;
    el(x,80,22,8,'X');el(x+2,79,20,7,'k');
    if(f>0&&f<7){
        const z=80-Math.round(h*.68);
        poly('X',10,80,17,z+14,13,z+2,18,z+5,23,z+2,24,y+12,29,y+2,38,y+1,43,y+8,41,z+12,48,z-3,46,z+11,54,78,40,83);
        poly('k',15,79,21,z+13,18,z+9,24,z+11,26,y+11,31,y+4,38,y+3,41,y+8,38,z+26,45,z+5,44,z+18,51,78,36,82);
        poly('b',18,78,25,z+11,23,z-4,27,y+8,33,y+1,36,y+3,31,y+13,30,z+15,26,z+23,23,76);
        poly('v',22,76,26,z+14,26,y+14,30,y+5,32,y+4,28,y+19,28,z+18);
        // The jet splits and folds outwards at its crest.
        const k=[0,4,8,13,16,20,19,0][f];
        for(const [u,v,r] of [[32-k,y+9,7],[37+k,y+11,6],[24,y+6,7],[35,y,7],[41,y+4,6],[32,y+9,8]]){
            el(u,v,r,r+2,'X');el(u-1,v-1,r-2,r,'k');
            p.arc(u,v,r-1,r+1,'v',pi,pi*1.52);l(u-2,v-r,u,v-r,'h');
            if(u===32-k||u===37+k)drip(p,u+2,v+2,4+f,f===3);
        }
        l(30,y+9,27,y+24,'b',3);
        path('v',24,y+4,29,y+11,29,y+20,26,y+29);
        path('a',40,y+6,38,y+12,38,y+18,36,y+25);
        l(36,y-10,37,y-9,'X');
        el(25-k,y-1,2,3,'X');el(35+k,y-3,2,2,'X');at(24-k,y-2,'h');
        path('v',40,78,38,70,39,57,38,z+9);
        if(h>30)path('a',44,68,43,59,45,z+3);
        if(h>48)path('c',27,53,27,42,26,38,27,31);
    }
    for(let i=0;i<11;i++){
        const u=(f+i*3)%8,dx=i%2===0?-1:1;
        const height=[0,5,12,16,14,10,6,2][u];
        const x=32+dx*(10+i%6+u*2),v=Math.max(4,79-height-Math.floor(h*(i%4)/3.4));
        el(x,v,i%3?1:2,2+i%3,'X');at(x-1,v-1,'a');
    }
    path('v',10,79,18,81,27,82,32,81,41,82,50,78);
    l(17,81,24,81,'c');l(40,81,45,80,'h');
    return p;
}
function effect(f){
    const p=surface(64,96,ink),{el,at,l,arc}=p;
    if(f===4){
        el(32,48,5,5,'X');el(32,48,4,4,'b');el(32,48,3,3,'f');el(32,48,2,2,'y');
        l(30,46,32,46,'W');
    }else if(f<4){
        // Same ink at both edges so adjoining splashes merge without rings.
        el(32,48,15,15,'k');
        const lobes=[
            [[-11,6,6,5],[4,-9,7,7],[12,3,5,4]],
            [[-5,-10,6,6],[9,-7,7,6],[-3,12,7,4]],
            [[-10,-7,6,7],[10,7,6,4],[5,11,4,6]],
            [[-13,1,4,5],[8,-10,5,6],[-8,10,5,5]]
        ];
        for(let [x,y,w,h] of lobes[f])el(32+x,48+y,w,h,'k');
        const x=[-11,-4,9,13][f],y=[14,18,14,-12][f];
        el(32+x,48+y,2,1,'X');at(32+x-1,48+y,'b');
    }else{
        spill(p,32,48,f,false);
        for(let j=0;j<f-2;j++){
            const x=32+Math.round(Math.cos(j*7.7+f)*9),y=48+Math.round(Math.sin(j*7.7+f)*5);
            el(x,y,3,3,'X');arc(x,y,3,3,'f',pi*1.16,pi*1.83);at(x-1,y-3,'y');
        }
    }
    return p;
}
function bubbles(f){
    const p=surface(64,96,ink),{el,arc,at,path,l}=p;
    const x=32,y=48;
    const drift=[0,0,1,1,2,1,0,0][f];
    path('b',x-11,y+4,x-9,y+6,x-5,y+7,x+4,y+7,x+9,y+5);
    l(x-6+drift,y+6,x-3+drift,y+6,'v');
    l(x-7,y-7,x-5+drift,y-8,'c');
    if(f<5){
        const r=[1,2,3,3,4][f];
        el(x,y,r+1,r,'X');arc(x,y,r,r,'g',pi,pi*1.67);at(x-1,y-r,'W');
        if(f===2||f===3)at(x+5,y+1,'g');
    }else if(f<7){
        const h=f===5?4:8;
        at(x-4,y-h,'g');at(x+1,y-h-1,'g');at(x+4,y-h+1,'g');
        arc(x,y,5,2,'b',0,pi);
    }
    return p;
}
module.exports={form};
if(require.main===module){
    const frames=fn=>Array.from({length:8},(_,f)=>fn(f));
    atlas('Mazut',Array.from({length:4},(_,row)=>frames(f=>form(row,f))),[0,2,4,5,7],2);
    atlas('OilEffects',[frames(eruption),frames(effect),frames(bubbles)],[0,2,3,4,5,6,7],3);
}
