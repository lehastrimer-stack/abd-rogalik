const fs=require('node:fs'),path=require('node:path');
const exec=require('node:child_process').execFileSync;
const root=path.resolve(__dirname,'../..');
const local=path.join(root,'Build/PreviewTools/imageio_ffmpeg/binaries/ffmpeg-win-x86_64-v7.1.exe');
const ffmpeg=fs.existsSync(local)?local:'ffmpeg';
const industrial=process.argv.includes('--industrial');
const dir=path.join(root,'Build/Previews',industrial?'IndustrialReel':'ApartmentTour');
const output=path.join(root,'Build/Previews',industrial?'Industrial/Industrial.mp4':'Apartment/Walkthrough.mp4');
fs.mkdirSync(path.dirname(output),{recursive:true});
const count=industrial?Number(fs.readFileSync(path.join(dir,'frames.txt'),'utf8')):1560;
const frames=fs.readdirSync(dir).filter(n=>n.match(/^\d{4}\.png$/)).sort().slice(0,count);
if(!Number.isInteger(count)||count<=0||frames.length!==count||frames[count-1]!==String(count-1).padStart(4,'0')+'.png')
    throw Error('Missing frames '+frames.length);
const hz=44100,starthz=30;
let events=fs.readFileSync(dir+'/sounds.txt','utf8').trim().split(/\r?\n/).map(x=>x.split(' '));
let cache={};
function clip(key){
    if(cache[key])return cache[key];
    const file=path.join(root,'Assets/Resources/Sfx',key.toLowerCase()+(key==='Doorbell'?'.mp3':'.wav'));
    const bytes=exec(ffmpeg,['-loglevel','error','-i',file,'-ac','1','-ar','44100','-f','f32le','-'],{maxBuffer:5e6});
    return cache[key]=new Float32Array(bytes.buffer,bytes.byteOffset,bytes.length/4);
}
const length=frames.length*hz/starthz;
let mix=new Float32Array(length*2);
for(let [frame,id,gain,pan,pitch] of events){
    let data=clip(id);
    let at=Math.round(frame*hz/starthz),phase=(1+Number(pan))*Math.PI*.25;
    for(let i=at; i<length;i++){
        let ix=(i-at)*pitch;
        if(ix>=data.length-1)break;
        let lo=Math.floor(ix),f=ix-lo,v=gain*(data[lo]*(1-f)+data[lo+1]*f);
        mix[i*2]+=Math.cos(phase)*v;
        mix[i*2+1]+=Math.sin(phase)*v;
    }
}
const marker=industrial?'Victory':'Doorbell';
const ring=events.filter(e=>e[1]===marker);
if(ring.length!==1)throw Error(marker+' count: '+ring.length);
let peak=0,sum=0;
for(let i=0;i<length*2;i++){
    peak=Math.max(peak,Math.abs(mix[i]));sum+=mix[i]**2;
}
let gain=Math.min(2.1,.9/peak);
for(let i=0;i<mix.length;i++)mix[i]*=gain*Math.min(1,(mix.length-i)/12000);
console.log(count,'frames',events.length,'events',Object.keys(cache),marker+' at',Number(ring[0][0])/starthz,'peak',peak*gain,'rms',Math.sqrt(sum/mix.length)*gain);
fs.writeFileSync(dir+'/sound.f32',Buffer.from(mix.buffer));
exec(ffmpeg,['-y','-loglevel','error','-framerate',String(starthz),'-i',dir+'/%04d.png','-f','f32le','-ar','44100','-ac','2','-i',dir+'/sound.f32','-frames:v',String(count),'-c:v','libx264','-threads','6','-preset','veryfast','-crf','15','-pix_fmt','yuv420p','-c:a','aac','-b:a','192k','-movflags','+faststart',output],{stdio:'inherit'});
