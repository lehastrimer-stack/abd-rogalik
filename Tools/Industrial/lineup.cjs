// Compact motion check. Reuse the game's native poses, without combat FX or HUD.
const fs=require('node:fs'),path=require('node:path');
const exec=require('node:child_process').execFileSync;
const {surface,save,out}=require('./art.cjs');
const {room,deck,stripe}=require('./plant.cjs');
const {wall}=require('./rooms.cjs');
const {robot}=require('./foes.cjs');
const {form}=require('./oil.cjs');

const ground=room(462,112,331,'Lineup','Промзона','Rack');
deck(ground,'6c7878',0,false);
wall(ground,'Rack','ПРОМЗОНА','steel');
for(let x of [6,128,250,372])stripe(ground,x,102,84,5,false,true);
const {w,h}=ground;
const dir=path.join(out,'Lineup');
const target=path.resolve(out,'../Previews/Industrial');
fs.mkdirSync(target,{recursive:true});
function render(n){
    const fg=surface(w,h,{});
    function place(sprite,x,y,feet){
        const left=x+10-sprite.w/2,top=y+56-feet;
        for(let i=0;i<sprite.w;i++)for(let j=0;j<sprite.h;j++){
            const c=sprite.get(i,j);
            if(c)fg.at(left+i,top+j,c);
        }
    }
    const start=[6,11,16,24,30,35,41];
    for(let i=0;i<7;i++){
        const phase=n-start[i],walk=(n+3*i)%8;
        const cast=phase>=0&&phase<8;
        const f=cast?8+Math.floor(phase/2):walk;
        const x=27+i*49,y=[65,71,64,69,67,65,68][i];
        fg.el(x+10,y+57,i===1?8:11,2,'40434c');
        place(robot(i,f),x,y,54);
    }
    let row=0,pose=Math.floor(n*2/3)%8,dx=0;
    if(n>=14&&n<26){row=2;pose=Math.floor((n-14)*2/3);}
    if(n>=33&&n<41){row=1;pose=40-n;}
    if(n>=41&&n<52){
        row=3;pose=(n-41)%8;
        dx=Math.round(12*Math.sin((n-41)*Math.PI*2/11));
    }
    if(n>=52&&n<60){row=1;pose=n-52;}
    place(form(row,pose),397+dx,81,94);
    const pixel=(x,y)=>fg.get(x,y)||ground.get(x,y);
    save(path.join(dir,String(n).padStart(3,'0')),w,h,pixel,2);
    if(n===0)save(path.join(target,'Lineup'),w,h,pixel,3);
}
for(let n=0;n<72;n++)render(n);
const local=path.resolve(out,'../PreviewTools/imageio_ffmpeg/binaries/ffmpeg-win-x86_64-v7.1.exe');
const ffmpeg=fs.existsSync(local)?local:'ffmpeg';
exec(ffmpeg,['-hide_banner','-loglevel','error','-y','-framerate','12','-i',path.join(dir,'%03d.png'),
    '-filter_complex','split[a][b];[a]palettegen=stats_mode=diff[p];[b][p]paletteuse=dither=none:diff_mode=rectangle',
    '-frames:v','72','-loop','0',path.join(target,'Lineup.gif')],{stdio:'inherit'});
console.log('Lineup: 72 frames, 8 enemies');
