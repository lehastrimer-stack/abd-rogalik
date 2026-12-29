const {canvas,exportArt}=require('./pixel.cjs');
// 64 x 64. The feet stay on the ground, the shoulders and knees move separately.
const colors={k:'170f1c',b:'3a1c24',g:'633129',v:'97503a',f:'bf6541',s:'e38a55',a:'fcae69',h:'ffd393',i:'ffe8b7',r:'c5473d',R:'f06c4e',d:'8a3235',p:'ee8970',
W:'fffbe1',w:'f2e5c9',m:'c5b8b2',u:'907780',B:'131931',D:'1d3261',P:'28518f',L:'407cc0',H:'90bed8',T:'ffcd62',C:'a14128',S:'77312a',t:'58242a'};
function sprite(f){
 const c=canvas(64,64,colors);
 const {art,at,l,el,shift,r,path,outline}=c;
 const up=f>=4,angry=f>=5,step=f===2?-2:f===3?2:0;
 const lift=[0,-1,-1,-1,0,-1,1,1][f];
 function limb(ax,ay,bx,by,size){
    for(let [rad,col,ox,oy] of [[size+1,'b',0,0],[size,'v',0,0],[size-.65,'s',-.2,-.55],[size-1.6,'a',-.45,-1],[size-3,'h',-1,-1.7]]){
        let n=Math.max(Math.abs(ax-bx),Math.abs(ay-by));
        for(let i=0;i<=n;i++)el(ax+(bx-ax)*i/n+ox,ay+(by-ay)*i/n+oy,rad,rad,col)
    }
 }
 function leg(x,d){
    const y=55+(d===step?0:-Math.abs(step));
    const u=x+d;
    r(x-5,43,11,9,'B');r(x-4,46,9,7,'P');
    l(x-4,49,u-4,y-2,'B',9);
    l(x-3,49,u-3,y-2,'D',7);
    l(x-3,48,u-3,y-4,'P',6);
    l(x-1,49,u-2,y-2,'L',2);
    const edge=x<29?-4:4;
    l(x+edge,46,u+edge,y+3,'H');
    l(x+edge-Math.sign(edge)*2,46,u+edge-Math.sign(edge)*2,y+2,'w');
    r(u-4,y,8,1,'B');r(u-3,y+1,7,1,'m');
    art(u-7,y+2,`...bbbbbbbb.
..bmmmmmumub
.bwWWWWWwwmb
bwWWWWWWWwmb
bmmmmmumuuub
.bbbbbbbbbb.`);
 }
 leg(22,step); leg(36,-step);
 shift(0,lift);
 el(29,45,13,6,'B');el(29,45,12,5,'D');
 el(29,46,11,3,'P');
 // Free arm and fist
 limb(18,30,11,38,4.7);limb(11,38,12,43,4);
 art(7,40,`..gggaaa.
.gaahhhhhg
gaahhaaaasg
gsaagsagsag
vsffgsfgsfv
.gffvffvfg.
..vgggggg..`);
 // The far arm rotates up at the elbow.
 if(up){
   limb(39,30,49,29,4.6);limb(49,29,49,18,4.2);
 } else {
   limb(39,30,46,39,4.6);limb(46,39,51,37,4.2);
 }
 // Vest, neckline, folds and the stretched hem
 el(29,35,13.4,11,'b');
 el(29,35,12.4,10,'m');el(29,35,11.3,10,'w');
 el(29,31,9,6,'W');el(29,29,7,5,'u');
 el(29,28,6.6,5,'s');el(29,28,6,4,'v');
 path('g',25,31,27,33,29,32,31,33,33,31);
 at(29,34,'g');at(30,35,'v');
 r(18,28,3,7,'W');r(37,28,2,7,'w');
 path('u',16,33,17,35,17,37,20,39);
 path('u',41,33,40,36,39,37,37,38);
 el(28,42,13.4,7.8,'b');el(28,41.5,12.7,7.3,'u');
 el(28,41,12.6,6.8,'m');el(27.5,40.5,11.6,6.7,'w');
 el(26.5,41,10,5.1,'W');
 r(17,35,5,3,'W');r(34,35,6,3,'w');
 path('m',16,37,20,38,23,38);path('m',37,38,34,39,32,39);
 path('m',37,43,35,45,33,46);path('w',18,42,20,44,21,44);
 path('m',19,46,23,47,30,47,33,46);
 path('w',20,39,23,40,26,40);r(17,47,2,1,'s');r(36,47,1,1,'v');
 // Hair, ears and face
 shift(angry?-1:0,lift+(angry?1:0));
 art(14,7,`..........bbbbggbbbbb.......
.......bbbsaaassvbbbbb......
.....bgshhhhaaaaaaasgggb....
....bvaaiiiihhhaaaaaavvgb...
...bvaaiihhhhhaaaaaaassvgk..
...gsahhhhhhaaaaaaaaassgbbk.
..bgsaahaaavvvvsaaaaasgbggk.
..kbgsaaaaassssaaaaaagbggbk.
..kgbsaavvvsssssaaaaabggbbk.
..kgbgaaaaaaaaaaaasssgbgbbk.
..bbgvaaaaaassaaaasssvbbbgk.
.bsvbfggbbaaaaabbbgggfgbvvb.
gaagfsabkkkbsbkkkbaasffsaasb
gsfvsawWWkkgagkkWWwasffsfsfg
vsfvsswWWkkfahkkWWwassfsfsfv
.gssrrssssfaahsfsrrrrsfffsg.
..vvfrrsagahhhasgssrrsffvg..
...gvssabbvsassvbbbassfvg...
....gsgbbkbbggbbkkbbgsvg....
....vgbkkkbbkkbbkkkkbgvg....
....vbbkgvbbbbbbvgbkbsvg....
.....gfsasgiwwwigssssvg.....
......gfssssvvssssssvg......
.......gvssaaaassffvg.......
.........ggvvvvvvgg.........`);
 path('b',14+8,11,14+10,9,14+15,8,14+18,9);
 path('g',22,12,26,10,29,10);
 path('v',24,15,28,14,31,15);
 if(angry)art(23,27,`gbkkkkkkbg
bkwwwwwwkb
bkkkkkkkkb
bkdrRRrdkb
.gbbbbbbg.
..vssssv..`);
 // Checked felt slipper and gripping hand
 const x=up?45:46,y=up?3:21;
 shift(x,y+lift);
 art(0,0,`.......kkkkk...
.....kkTTTTTkk.
....kThRCRRCRTk
...kThRhCRhRRSk
...kTCRhRRhCCSk
..kTThhThhThhSk
..kTCRhCRhCCCSk
.kThRRhCRhCCSSk
.kTCChhThhhSSk.
.kTbkbbbgSSSk..
kTTkbvvbbggtk..
kTabfsvvgbgk...
kTabssaavbgk...
kTagasaavgk....
kTtvasaagk.....
kTtgvvvgk......
kTttgggk.......
.kttttk........
..kkkk.........`);
 art(-2,14,`....gggg..
..ggahhag.
.gaahassg..
gahhgbbbbg.
gaaaaasaavg
gsssassssvg
.vffvsfffg.
..ggggggg..`);
 shift(); outline('k');return c;
}
let frames=Array.from({length:8},(_,i)=>sprite(i));
exportArt('Neighbor',64,64,frames,[frames[0],frames[5]],7);
