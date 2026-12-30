// Companion to the pinned D09 extractor. Keep this derivative beside the private rig.
const fs = require('node:fs'), vm = require('node:vm');
module.exports = function ({A, AD, EYE, lines}) {
    // Adapt CE09D.1b before sampling, so the collar, lids, gaze and blink targets
    // follow the same recessed surface. Preserve the socket's outer skin loop.
    const caps = lines(86,103)
        .replace('+.0024+.006*','-.0018+.004*')
        .replace('band(.76,','band(.66,').replace('band(-1,-.76','band(-1,-.69')
        .replace('.56*t*Math.cos','.645*t*Math.cos').replace('.72*t*Math.sin','.79*t*Math.sin');
    const sample = vm.runInNewContext([lines(3,3),lines(40,41),lines(78,83),caps,lines(136,137),
        'ocularParts'].join('\n'), {A,EYE,atob,btoa,inheritedField:(x,y,z)=>[x,y,z]});
    const body = A.adult.parts[0];
    const eyes = sample({genome:{iris:0},age:21,life:80},body);
    const chunks = [Buffer.from('SW02')];
    const put = a => chunks.push(Buffer.from(a.buffer,a.byteOffset,a.byteLength));
    const bytes = s => Buffer.from(s,'base64');
    const floats = s => new Float32Array(Uint8Array.from(bytes(s)).buffer);
    const part = (p,meta,variants=[],eyeTargets=0) => {
        const pos = floats(p.v);
        if(meta?.sd) {
            const shift = floats(meta.sd);
            for(let i=0;i<pos.length;i++) pos[i]+=shift[i];
        }
        const faces=bytes(p.f);
        put(new Int32Array([pos.length/3,faces.length/4,variants.length,eyeTargets]));
        put(pos);
        chunks.push(faces,bytes(p.j),bytes(p.w),bytes(p.n));
        if(meta) chunks.push(bytes(meta.fd),bytes(meta.ids));
        for(const variant of variants) {
            if(p.f!==variant.f || p.w!==variant.w || p.j!==variant.j || p.ids!==variant.ids)
                throw Error('Wardrobe topology mismatch');
            chunks.push(bytes(variant.v));
        }
        if(eyeTargets) chunks.push(bytes(p.morph).subarray(0,eyeTargets*pos.byteLength));
    };
    A.adult.parts.forEach((p,i)=>part(i===0?{...p,f:EYE.cut}:p,AD.base[i]));
    for(const key of ['hair','shirt','pants']) {
        const {original,...variants}=AD.ward[key];
        part(original,original,Object.values(variants));
    }
    for(const e of eyes) {
        part(e.collar); part(e.white); part(e.iris,null,[],8);
        for(const lid of e.lids) part(lid,null,[],2);
    }
    for(const socket of EYE.sockets) put(new Int32Array(socket.loop));
    const target='Assets/SmallWonders/Content/Resources/Velunu/Population.bytes';
    fs.writeFileSync(target,Buffer.concat(chunks),{flag:'wx'});
    console.log(target,fs.statSync(target).size);
};
