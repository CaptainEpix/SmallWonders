// Offline only. Pin the handoff before evaluating its adult fit and wardrobe functions.
const fs = require('node:fs'), crypto = require('node:crypto'), vm = require('node:vm');
const root = 'Evidence/Raw/D09/src/SmallWonders_Unity_Handoff_v1.9/Portable/LivingPopulationReference/';
function read(file, hash) {
    const data = fs.readFileSync(root + file);
    if (crypto.createHash('sha256').update(data).digest('hex') !== hash.toLowerCase())
        throw Error('Unexpected v1.9 source ' + file);
    return data.toString();
}
const A = JSON.parse(read('Assets/live-assets.json', '9402E00EAD346C57AFBA4F44310909F721C9C036DDCEC3A720EE48A5367B7FAD'));
const AD = JSON.parse(read('Assets/adult-inheritance.json', '76D6716589E173A5E434A9D2245EBC463E30D6675D32BFE335D1DEE1736F422C'));
const EYE = JSON.parse(read('Assets/adult-eyes.json', '6DE946D0F3EE20097F9B638BDD0E270C49A5BEA4C62D4A8C1A97B06510508D4C'));
const src = read('Presentation/live-renderer.js', '45303770FDC7C944B4EC15A328BD81069C0DE7D416278CBDD4664092A2541908').split('\n');
const lines = (a,b) => src.slice(a-1,b).join('\n');
const make = vm.runInNewContext([lines(3,3), lines(39,83), lines(86,103), lines(130,130),
    lines(136,137), 'makeVariant'].join('\n'), {A, AD, EYE, atob, btoa, mesh:p=>p});
if (process.argv.includes('--population')) {
    // Private numerical source only. No research world, behavior or random stream in Unity.
    require('./StagePopulation.cjs')({A, AD, EYE, lines});
    return;
}
if (process.argv.includes('--face')) {
    require('./StageFace.cjs')(A.adult);
    return;
}
const {names,parents,pivots} = A.adult.face;
const {idle,walk} = A.adult.clips;
const adults = [];
for (let id=1; id<=4; id++) {
    // Presentation samples only. No persistent genome or procedural roster.
    const genome = {height:1,build:0,nose:.75,flat:.8,chin:.7,cheek:0,ear:1,eye:1,
        skin:[.26,.61,.43,.16][id-1],hair:[.72,.95,.34,.08][id-1],iris:id*.19,freckle:.25};
    const v = make({genome,age:21,life:80,appearanceSeed:'D09-'+id});
    // Restore the underlying scalp region to the hair swatch (source remaps it to skin).
    v.gpu[3].region = 3;
    const parts = [...v.gpu,...v.eyes.flatMap(e=>[...e.fixed.gpu,...e.iris.gpu,...e.lids.gpu])];
    console.log(id,v.wardrobe,v.geometryHash,v.triangles);
    adults.push({parts:parts.map(({v:pos,n,j,w,f,c,region})=>({v:pos,n,j,w,f,c,tint:v.palette[region]}))});

}
fs.writeFileSync('Evidence/Raw/D09/adults.json',JSON.stringify({
    names,parents,pivots:pivots.flat(),clips:[idle,walk],adults
}));
