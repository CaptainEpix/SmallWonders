// Companion to StageVelunu.cjs. Recover CE's sparse speech targets for the adult skin, lips and mouth
// interior. A separate private file, so the accepted D09 and D10 payloads are never rewritten.
const fs = require('node:fs'), crypto = require('node:crypto');
module.exports = function (adult) {
    const floats = s => new Float32Array(Uint8Array.from(Buffer.from(s,'base64')).buffer);
    const chunks = [Buffer.from('SW04')];
    for (const row of [0,4,5]) {
        const p = adult.parts[row], count = floats(p.v).length, morph = floats(p.morph);
        for (let k=0; k<9; k++) {
            const moved = [];
            for (let i=0; i<count; i+=3) {
                const d = morph.subarray(k*count+i,k*count+i+3);
                if (Math.hypot(...d)>1e-6) moved.push([i/3,d]);
            }
            // CE reserves nine slots. Only jaw open, lip round and lip spread carry geometry.
            if (k>2) { if (moved.length) throw Error('Unexpected target '+k+' in part '+row); continue; }
            const block = Buffer.alloc(4+16*moved.length);
            block.writeInt32LE(moved.length,0);
            moved.forEach(([i,d],n)=>{
                block.writeInt32LE(i,4+16*n);
                d.forEach((v,c)=>block.writeFloatLE(v,8+16*n+4*c));
            });
            chunks.push(block);
        }
    }
    const target = 'Assets/SmallWonders/Content/Resources/Velunu/Face.bytes';
    const data = Buffer.concat(chunks);
    fs.writeFileSync(target,data,{flag:'wx'});
    console.log(target,data.length,crypto.createHash('sha256').update(data).digest('hex'));
};
