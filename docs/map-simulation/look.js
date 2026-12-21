// Builds a map in 3D. The light of the fixed lamps is computed once for every corner of the walls and the things ("baked"),
// so there can be dozens of lamps. Only the flashlights of the guards are real lights.
const V = (x, y, z) => new THREE.Vector3(x, y, z);
const UNI = { uPow: { value: 1 }, uFlick: { value: 1 }, uGain: { value: 1 } };
const CUT = new THREE.Plane(V(0, -1, 0), 100);       // cuts the top of the walls in the view from above
const CUT_HEIGHT = 1.15; // just under the roof of the shaft, so its way in is open in the view from above
const loadedTextures = {};

function texture(name, isColor = true) {
  if (!loadedTextures[name]) {
    const t = new THREE.TextureLoader().load(TEXTURES[name]);
    t.wrapS = t.wrapT = THREE.RepeatWrapping; t.anisotropy = 8;
    if (isColor) t.encoding = THREE.sRGBEncoding;
    loadedTextures[name] = t;
  }
  return loadedTextures[name];
}

/** A round, soft dot, so the dust is not made of squares. */
function softDot() {
  const c = document.createElement('canvas'), x = c.getContext('2d'); c.width = c.height = 32;
  const g = x.createRadialGradient(16, 16, 0, 16, 16, 16); g.addColorStop(0, '#fff'); g.addColorStop(1, '#fff0'); x.fillStyle = g; x.fillRect(0, 0, 32, 32);
  return new THREE.CanvasTexture(c);
}

function bakedMaterial(map, normal, opts = {}) {
  const mat = new THREE.MeshPhongMaterial({ color: 0xffffff, vertexColors: true, shininess: 12, specular: 0x111111, clippingPlanes: [CUT], ...opts });
  if (map) mat.map = texture(map);
  if (normal) mat.normalMap = texture(normal, false);
  mat.shadowSide = THREE.DoubleSide;
  mat.onBeforeCompile = s => {
    Object.assign(s.uniforms, UNI);
    s.vertexShader = 'attribute vec3 bake;attribute vec3 bake2;varying vec3 vB;varying vec3 vB2;\n' + s.vertexShader.replace('#include <begin_vertex>', '#include <begin_vertex>\nvB=bake;vB2=bake2;');
    s.fragmentShader = 'varying vec3 vB;varying vec3 vB2;uniform float uPow,uFlick,uGain;\n' + s.fragmentShader.replace('#include <emissivemap_fragment>', `#include <emissivemap_fragment>
      vec3 bk=(vB+vB2*uFlick)*uPow;
      #ifdef USE_NORMALMAP
        vec3 nn=texture2D(normalMap,vUv).xyz*2.-1.;
        bk*=.35+1.05*clamp(dot(nn,vec3(.42,.42,.8)),0.,1.);
      #endif
      totalEmissiveRadiance+=diffuseColor.rgb*(bk*uGain+vec3(.006,.007,.009)*uGain);`);
  };
  return mat;
}
const MATERIALS = {
  concrete: () => bakedMaterial('Concrete', 'Concrete_Normal'),
  earth: () => bakedMaterial('Earth', 'Earth_Normal'),
  metal: () => bakedMaterial('Metal', 'Metal_Normal', { color: new THREE.Color(2.6, 2.6, 2.6), shininess: 40, specular: 0x333333 }),
  wood: () => bakedMaterial('Wood', null, { color: new THREE.Color(1.9, 1.9, 1.9) }), sack: () => bakedMaterial('Sack'), cloth: () => bakedMaterial('Cloth', null, { color: new THREE.Color(2.2, 2.2, 2.2) }),
  plain: () => bakedMaterial(), hamas: () => bakedMaterial('HamasFlag'), flag: () => bakedMaterial('PalestinianFlag'),
  wallmap: () => bakedMaterial('WallMap'), tally: () => bakedMaterial('TallyMarks', null, { transparent: true, depthWrite: false }),
  water: () => bakedMaterial(null, null, { transparent: true, opacity: 0.72, shininess: 160, specular: 0xaaaaaa }),
  ceiling: () => bakedMaterial('Concrete', 'Concrete_Normal'), roof: () => bakedMaterial('Earth', 'Earth_Normal'),
};

function buildWorld(m) {
  const T = TILE, group = new THREE.Group(), ceilings = new THREE.Group(), caps = new THREE.Group(), parts = {}, lights = [], moving = [];
  group.add(ceilings, caps);
  let seed = 7; const rnd = (a = 0, b = 1) => { seed = (seed * 16807) % 2147483647; return a + seed / 2147483647 * (b - a); };

  // ---- light
  const lamp = (x, y, h, color, power, range, flick) => lights.push({ p: V(x * T, h, y * T), c: new THREE.Color(color), power, range, flick });
  const isOpen = (map, x, y) => !!areaAt(map, x, y);
  const dir = V();
  function light(p, n, out, out2) {
    out.setRGB(0.01, 0.011, 0.014); out2.setRGB(0, 0, 0);
    for (const l of lights) {
      dir.subVectors(l.p, p); const d = dir.length();
      if (d > l.range) continue;
      const face = n ? Math.max(0, dir.dot(n) / (d || 1)) * 0.74 + 0.26 : 0.6;
      if (!clearLine(m, p.x + (n ? n.x * 0.12 : 0), p.z + (n ? n.z * 0.12 : 0), l.p.x, l.p.z, isOpen)) continue;
      const q = 1 - (d / l.range) ** 2, k = l.power * face * q * q / (1 + d * d * 0.35);
      const o = l.flick ? out2 : out; o.r += l.c.r * k; o.g += l.c.g * k; o.b += l.c.b * k;
    }
  }
  // ---- geometry collectors, one for every material
  const part = name => parts[name] ??= { pos: [], nor: [], uv: [], col: [], bake: [], bake2: [], idx: [] };
  const cA = new THREE.Color(), cB = new THREE.Color();
  function corner(g, p, n, u, v, tint, shade, at) {
    light(at || p, n, cA, cB);
    g.pos.push(p.x, p.y, p.z); g.nor.push(n.x, n.y, n.z); g.uv.push(u, v); g.col.push(tint.r, tint.g, tint.b);
    g.bake.push(cA.r * shade, cA.g * shade, cA.b * shade); g.bake2.push(cB.r * shade, cB.g * shade, cB.b * shade);
  }
  const wave = (x, y, z) => Math.sin(x * 2.1 + z * 1.3) * Math.cos(z * 2.7 - y * 1.9) + 0.5 * Math.sin(x * 5.3 + y * 4.1 - z * 3.7);
  const rough = (x, z) => {                     // how rough the rock is at a point: a lot in earth, a little in concrete
    let r = 0.02;
    for (const [dx, dz] of [[-.3, -.3], [.3, -.3], [-.3, .3], [.3, .3]]) { const a = areaAt(m, toTile(x + dx), toTile(z + dz)); if (a && AREA[a].wall === 'earth' && m.isNew) r += 0.045; }
    return r;
  };
  function surface(name, o, u, v, n, nu, nv, center, tint, ao) {
    const g = part(name), first = g.pos.length / 3, p = V(), at = V();
    for (let j = 0; j <= nv; j++) for (let i = 0; i <= nu; i++) {
      p.copy(o).addScaledVector(u, i / nu).addScaledVector(v, j / nv);
      at.copy(p); at.x += (center.x - at.x) * 0.04; at.z += (center.z - at.z) * 0.04;
      const uvx = n.y ? p.x : (n.x ? p.z : p.x), uvy = n.y ? p.z : p.y, shade = ao(p);
      const w = wave(p.x, p.y, p.z) * rough(p.x, p.z), y0 = p.y;
      p.x += w * (n.y ? 0 : 1); p.z += w * (n.y ? 0 : 0.8); if (n.y < 0) p.y -= Math.abs(w) * 1.6;
      if (n.y > 0) p.y = y0 + (rough(p.x, p.z) > 0.1 ? Math.abs(w) * 0.25 : 0);
      corner(g, p, n, uvx / 1.8, uvy / 1.8, tint, shade, at);
    }
    // Keep the front of the triangles on the side of the normal.
    const flip = V().crossVectors(u, v).dot(n) < 0;
    for (let j = 0; j < nv; j++) for (let i = 0; i < nu; i++) {
      const a = first + j * (nu + 1) + i, b = a + 1, c = a + nu + 1, d = c + 1;
      flip ? g.idx.push(a, c, b, b, c, d) : g.idx.push(a, b, c, b, d, c);
    }
  }
  const WHITE = new THREE.Color(1, 1, 1), matrix = new THREE.Matrix4(), quat = new THREE.Quaternion(), euler = new THREE.Euler();
  /** Adds a simple shape: a material, a geometry, where it is (in tiles, and meters for the height), its turn and its color. */
  function put(name, geo, x, h, y, rot = [0, 0, 0], tint = 0xffffff, uvScale = 1, scale = [1, 1, 1]) {
    const g = part(name), first = g.pos.length / 3, P = geo.attributes.position, N = geo.attributes.normal, U = geo.attributes.uv, c = new THREE.Color(tint), p = V(), n = V();
    matrix.compose(V(x * T, h, y * T), quat.setFromEuler(euler.set(...rot)), V(...scale));
    const nm = new THREE.Matrix3().getNormalMatrix(matrix);
    for (let i = 0; i < P.count; i++) {
      p.fromBufferAttribute(P, i).applyMatrix4(matrix); n.fromBufferAttribute(N, i).applyMatrix3(nm).normalize();
      corner(g, p, n, U.getX(i) * uvScale, U.getY(i) * uvScale, c, 0.55 + 0.45 * Math.min(1, p.y / 0.35));
    }
    if (geo.index) for (let i = 0; i < geo.index.count; i++) g.idx.push(first + geo.index.getX(i)); else for (let i = 0; i < P.count; i++) g.idx.push(first + i);
  }
  const box = (name, w, h, d, x, bottom, y, turn = 0, tint, uv) => put(name, new THREE.BoxGeometry(w, h, d), x, bottom + h / 2, y, [0, turn, 0], tint, uv);
  const tube = (name, r, len, x, h, y, rot, tint, r2 = r) => put(name, new THREE.CylinderGeometry(r2, r, len, 10), x, h, y, rot, tint);
  const glows = [];
  const glow = (geo, x, h, y, color, rot = [0, 0, 0], flick) => {
    const me = new THREE.Mesh(geo, new THREE.MeshBasicMaterial({ color, clippingPlanes: [CUT] }));
    me.position.set(x * T, h, y * T); me.rotation.set(...rot); me.userData = { c: new THREE.Color(color), flick }; group.add(me); glows.push(me); return me;
  };
  const sheet = (w, h) => new THREE.PlaneGeometry(w, h, 4, 3);

  // ---- things
  const bulb = (x, y, color = 0xffb66b, power = 2.2, range = 8, flick = false, top) => {
    const h = (top ?? heightAt(m, Math.round(x), Math.round(y))); lamp(x, y, h - 0.5, color, power, range, flick);
    tube('plain', 0.008, 0.4, x, h - 0.2, y, [0, 0, 0], 0x111111); glow(new THREE.SphereGeometry(0.05, 10, 8), x, h - 0.43, y, color, [0, 0, 0], flick);
  };
  const strip = (x, y, color, power, range, turn = 0, flick = false) => {
    const h = heightAt(m, Math.round(x), Math.round(y)); lamp(x, y, h - 0.3, color, power, range, flick);
    box('metal', 1.25, 0.05, 0.16, x, h - 0.14, y, turn, 0x99a0a0); glow(new THREE.BoxGeometry(1.15, 0.035, 0.06), x, h - 0.17, y, color, [0, turn, 0], flick);
  };
  const crate = (x, y, s = 0.8, bottom = 0, turn = rnd(-.2, .2), tint = 0xb99a70) => {
    box('wood', s, s * 0.8, s, x, bottom, y, turn, tint);
    for (const k of [0.06, s * 0.8 - 0.12]) box('wood', s + 0.03, 0.07, s + 0.03, x, bottom + k, y, turn, 0x7d6040);
  };
  const sacks = (x, y, rows, wide, turn = 0, tint = 0xffffff) => {
    for (let r = 0; r < rows; r++) for (let i = 0; i < wide; i++) {
      const off = (i - (wide - 1) / 2) * 0.56 + (r % 2 ? 0.2 : 0);
      put('sack', new THREE.SphereGeometry(0.5, 10, 7), x + Math.cos(turn) * off / T, 0.11 + r * 0.19, y - Math.sin(turn) * off / T, [0, turn + rnd(-.12, .12), rnd(-.05, .05)], tint, 1, [0.64, 0.25, 0.42]);
    }
  };
  const stones = (x, y, count, spread, size = 0.3) => {
    for (let i = 0; i < count; i++) { const s = size * rnd(0.4, 1.3); put('earth', new THREE.DodecahedronGeometry(s, 0), x + rnd(-spread, spread), s * 0.4, y + rnd(-spread, spread), [rnd(0, 3), rnd(0, 3), 0], 0xcbb8a0, 0.7, [1, 0.7, 0.9]); }
  };
  const chair = (x, y, turn, tint = 0xd8d4c4) => {
    const c = Math.cos(turn), s = Math.sin(turn), at = (dx, dz) => [x + (dx * c + dz * s) / T, y + (-dx * s + dz * c) / T];
    box('plain', 0.45, 0.04, 0.45, x, 0.43, y, turn, tint); const b = at(0, 0.21); box('plain', 0.45, 0.45, 0.04, b[0], 0.47, b[1], turn, tint);
    for (const [dx, dz] of [[-.19, -.19], [.19, -.19], [-.19, .19], [.19, .19]]) { const q = at(dx, dz); box('plain', 0.035, 0.43, 0.035, q[0], 0, q[1], turn, tint); }
  };
  const mattress = (x, y, turn = 0, tint = 0x8f8b7a) => { box('cloth', 0.85, 0.14, 1.9, x, 0.02, y, turn, tint); box('cloth', 0.6, 0.1, 0.35, x + Math.sin(turn) * -0.75 / T, 0.16, y - Math.cos(turn) * 0.75 / T, turn, 0xc9c2ae); box('cloth', 0.9, 0.05, 0.9, x + Math.sin(turn) * 0.45 / T, 0.16, y + Math.cos(turn) * 0.45 / T, turn + 0.08, 0x5c6472); };
  const cable = (x1, y1, x2, y2, h, sag = 0.18, tint = 0x15161a) => {
    const c = new THREE.QuadraticBezierCurve3(V(x1 * T, h, y1 * T), V((x1 + x2) / 2 * T, h - sag, (y1 + y2) / 2 * T), V(x2 * T, h, y2 * T));
    put('plain', new THREE.TubeGeometry(c, 14, 0.016, 5), 0, 0, 0, [0, 0, 0], tint);
  };
  const wallCables = (x1, x2, y, h) => { for (let i = 0; i < 3; i++) for (let x = x1; x < x2; x += 2) cable(x, y, Math.min(x2, x + 2), y, h + i * 0.09, rnd(0.03, 0.14), [0x17181c, 0x5a1712, 0x1d2a3a][i]); };
  const pipe = (x1, x2, y, h) => tube('metal', 0.07, (x2 - x1) * T, (x1 + x2) / 2, h, y, [0, 0, Math.PI / 2], 0x93806c);
  const puddle = (x, y, r) => put('water', new THREE.CircleGeometry(r, 26), x, 0.025, y, [-Math.PI / 2, 0, 0], 0x1c2a2c, 1, [1.25, 0.9, 1]);
  // A concrete frame around a corridor. It gives the walk a rhythm.
  const rib = (x, y, alongX) => { const h = heightAt(m, x, y); for (const s of [-1, 1]) alongX ? box('concrete', 0.22, h, 0.13, x, 0, y + s * 0.455, 0, 0x9d9a92, 0.6) : box('concrete', 0.13, h, 0.22, x + s * 0.455, 0, y, 0, 0x9d9a92, 0.6); alongX ? box('concrete', 0.22, 0.16, T, x, h - 0.16, y, 0, 0x9d9a92, 0.6) : box('concrete', T, 0.16, 0.22, x, h - 0.16, y, 0, 0x9d9a92, 0.6); };
  const shelf = (x, y, w, turn, tiers = 4) => {
    const c = Math.cos(turn), s = Math.sin(turn), at = (dx, dz) => [x + (dx * c + dz * s) / T, y + (-dx * s + dz * c) / T];
    for (const dx of [-w / 2, w / 2]) for (const dz of [-.24, .24]) { const p = at(dx, dz); box('metal', 0.05, 2.2, 0.05, p[0], 0, p[1], turn, 0x8b9299); }
    for (let t = 0; t < tiers; t++) {
      const h = 0.15 + t * 0.6; box('metal', w, 0.04, 0.52, x, h, y, turn, 0x9aa0a4);
      for (let dx = -w / 2 + 0.25; dx < w / 2 - 0.15; dx += rnd(0.36, 0.55)) {
        const p = at(dx, rnd(-.05, .05)), kind = rnd();
        if (kind < 0.45) box('wood', rnd(.26, .36), rnd(.22, .42), 0.34, p[0], h + 0.04, p[1], turn + rnd(-.1, .1), [0xcaa877, 0xb58f61, 0xd8c19a][Math.floor(rnd(0, 3))]);
        else if (kind < 0.7) for (const k of [-.09, .09]) { const q = at(dx + k, 0); tube('plain', 0.07, 0.24, q[0], h + 0.16, q[1], [0, 0, 0], [0x9c2f26, 0x3f6b4a, 0xb7a04a][Math.floor(rnd(0, 3))]); }
        else if (kind < 0.9) put('sack', new THREE.SphereGeometry(0.5, 9, 7), p[0], h + 0.16, p[1], [0, turn, 0], 0xf0e8d8, 1, [0.42, 0.28, 0.42]);
      }
    }
  };
  const bottles = (x, y, turn = 0) => { for (let i = 0; i < 3; i++) for (let j = 0; j < 2; j++) tube('plain', 0.05, 0.28, x + (i - 1) * 0.075, 0.15, y + (j - .5) * 0.075, [0, turn, 0], 0x86b7c9); box('plain', 0.36, 0.12, 0.24, x, 0, y, turn, 0x3f86a8); };

  // ---- the rooms of the proposal
  function dressNew() {
    const late = m.day > 23;
    // the cell
    bulb(4.6, 4.6, 0xffa04d, 2.0, 7.5); mattress(2.75, 4.2, 0); box('wood', 0.45, 0.35, 0.35, 3.6, 0, 3.0, 0.2, 0x8c7352);
    tube('metal', 0.14, 0.3, 6.1, 0.15, 7.1, [0, 0, 0], 0x7f8a90, 0.17); put('tally', sheet(1.3, 1), 5, 1.4, 2.545, [0, 0, 0], 0xe8e2d2);
    
    lamp(4, 8.4, 0.6, 0xffb060, late ? 0.3 : 0.5, 3.5);
    // rock around the hole, so it is only as big as a man who crawls
    for (let i = 0; i < 15; i++) { const side = i % 3, k = Math.floor(i / 3) / 4; put('earth', new THREE.DodecahedronGeometry(.17 + rnd(0, .05), 0), 4 + (side === 0 ? -.42 : side === 1 ? .42 : -.4 + k * .8), side === 2 ? 1.08 : .1 + k, 7.53, [i, i * 2, i], 0xcbb8a0, .7); }
    tube('metal', .012, 1.5, 4, 1.3, 7.42, [0, 0, Math.PI / 2], 0x8a8a8a);   // a wire to hang the blanket on
    // the junction
    strip(10.4, 5, 0xbfe0ff, 3.1, 11, 0, true); wallCables(8, 13.4, 3.56, 2.2); pipe(7.6, 13.4, 6.4, 2.6);
    box('metal', 0.7, 1.1, 0.22, 9.2, 0.9, 3.6, 0, 0x7d8b86); puddle(9.2, 5.9, 0.55); crate(12, 3.1, 0.62); crate(13.1, 6.25, 0.6, 0, 0.3); crate(13.1, 6.25, 0.42, 0.48, 0.8);
    put('hamas', sheet(1.1, 0.6), 11.2, 1.6, 6.46, [0, Math.PI, 0], 0xb8b8b8);
    // the corridors
    bulb(16.4, 5, 0xffb66b, 1.5, 7); bulb(21.5, 3, 0xffb66b, 1.5, 7); bulb(17, 8, 0xffb66b, 1.1, 6, true); bulb(13, 9, 0xff9a50, 1.2, 6);
    for (const x of [15, 18, 21, 23]) rib(x, x < 19 ? 5 : 3, true); for (const y of [7, 9]) rib(17, y, false); rib(12, 9, true); rib(14, 9, true); rib(10, 8, false);
    wallCables(14, 18.6, 4.56, 1.95); sacks(19.6, 7.7, 3, 1, 0); stones(16.6, 9.7, 5, 0.12, 0.12);
    // a memory, at the end of the dead end: a warm light between the stones
    lamp(21.1, 8, 0.7, 0xffc98a, 1.5, 4); if (late) { box('wood', 0.42, 0.3, 0.3, 21.1, 0, 8, 1.4, 0x8a6a45); box('plain', 0.16, 0.012, 0.22, 21.05, 0.31, 8, 0.3, 0xf3ead6); }   // the page of those who were here
    // the guards' room: warm, full, lived in
    bulb(28.5, 4, 0xffc27a, 3.4, 10); bulb(35, 4, 0xff9b52, 1.1, 5); lamp(32.9, 6, 1.1, 0x5f9dff, 2.0, 6, true);
    box('cloth', 5.6, 0.02, 3.2, 28.6, 0.01, 4.3, 0, 0x8c2f2a, 2); box('cloth', 5.1, 0.025, 2.7, 28.6, 0.012, 4.3, 0, 0xb0713f, 2);
    box('wood', 1.7, 0.06, 0.85, 28.5, 0.68, 4, 0, 0x9a7650); for (const a of [-.5, .5]) for (const b of [-.22, .22]) box('wood', 0.07, 0.68, 0.07, 28.5 + a, 0, 4 + b, 0, 0x6f5236);
    tube('metal', 0.09, 0.2, 28.3, 0.84, 4, [0, 0, 0], 0xb8b0a0, 0.06); for (const a of [.1, .25, .4]) tube('plain', 0.03, 0.09, 28.4 + a, 0.79, 4.05 + a / 5, [0, 0, 0], 0xb0672c); box('plain', 0.3, 0.02, 0.2, 28.05, 0.74, 3.9, 0.4, 0xe8e2d0);
    chair(27.4, 4.1, -Math.PI / 2); chair(29.6, 3.9, Math.PI / 2 + .2); chair(28.5, 3.1, Math.PI); chair(31.5, 5.2, -2.2);
    box('wood', 0.5, 0.6, 1.1, 33.2, 0, 6, 0, 0x6c4f34); box('plain', 0.3, 0.5, 0.7, 33.2, 0.6, 6, 0, 0x16171a); glow(new THREE.PlaneGeometry(0.58, 0.38), 33.09, 0.86, 6, 0x9cc4ff, [0, -Math.PI / 2, 0], true);
    put('flag', sheet(1.9, 0.95), 27.2, 1.75, 1.545, [0, 0, 0], 0xd0d0d0); put('hamas', sheet(1.9, 0.95), 30.6, 1.75, 1.545, [0, 0, 0], 0xd0d0d0); put('wallmap', sheet(1.5, 1.05), 28.9, 1.7, 1.55, [0, 0, 0], 0xffffff);
    for (const a of [0, .22, .44]) { box('plain', 0.05, 1.0, 0.07, 32.4 + a, 0.05, 1.75, 0, 0x17181a); box('wood', 0.05, 0.3, 0.1, 32.4 + a, 0.05, 1.75, 0, 0x5a3b22); }
    mattress(36, 3.05, Math.PI / 2, 0x7c8a78); mattress(36, 5, Math.PI / 2, 0x8a7a78); box('wood', 0.4, 0.45, 0.4, 36.2, 0, 4, 0, 0x7d6040);
    crate(25.2, 2.2, 0.8); crate(25.9, 2.1, 0.6); box('plain', 0.3, 0.2, 0.16, 25.2, 0.65, 2.2, 0.3, 0x2b2c30);
    // the hall: high, cold light falling from an air vent, chains, and cover to walk around
    lamp(17.5, 14, 4.9, 0xa9c8e8, 7.5, 15); lamp(13, 12, 3.4, 0x6f8fb5, 1.2, 8); bulb(22, 12, 0xffa04d, 1.8, 7, false, 3.4);
    const shaftBeam = new THREE.Mesh(new THREE.CylinderGeometry(0.5, 2.3, 5.1, 28, 1, true), beamMaterial(0x9cc0e8, 0.085)); shaftBeam.position.set(17.5 * T, 2.6, 14 * T); group.add(shaftBeam); moving.push({ topHide: shaftBeam });
    box('metal', 1.4, 0.08, 1.4, 17.5, 5.08, 14, 0, 0x6a7175); glow(new THREE.PlaneGeometry(1.1, 1.1), 17.5, 5.06, 14, 0xbcd8f5, [Math.PI / 2, 0, 0]);
    for (const x of [13, 16.6, 21.7]) for (let k = 0; k < 9; k++) put('metal', new THREE.TorusGeometry(0.06, 0.016, 5, 9), x, 5 - k * 0.13, 12.2 + x % 3, [0, k % 2 * 1.57, 0], 0x7d7268);
    pipe(11.5, 23.5, 10.75, 4.1); pipe(11.5, 23.5, 18.3, 3.7); wallCables(12, 23, 10.56, 2.6);
    crate(18, 12, 1.1, 0, .1); crate(18, 12, .9, .88, .5); crate(13, 14, 1.1, 0, -.1); crate(13.05, 14, .95, .88, .2); crate(22, 17, 1.15, 0, .15); crate(22, 17, .9, .92, -.3);
    crate(17, 15, 1.2, 0, 0); crate(18, 15, 1.2, 0, .06); crate(17.4, 15, 1.0, .96, .2); tube('metal', .29, .88, 23, .44, 15.8, [0, 0, 0], 0x3f6f86); tube('metal', .29, .88, 23.1, .44, 16.35, [0, 0, 0], 0x8a3b2a); tube('metal', .29, .88, 12.1, .3, 17.6, [1.57, 0, .5], 0x8a7a3a);
    puddle(17.4, 13.4, 1.15); sacks(21, 11.3, 4, 3); put('flag', sheet(2.8, 1.4), 20.4, 2.7, 10.55, [0, 0, 0], 0xa8a8a8);
    // the part that collapsed
    lamp(6.2, 17, 1.9, 0xd98a4a, 2.0, 8); lamp(4, 14, .7, 0xffb070, .8, 4); lamp(8.6, 18, 1.1, 0xe0a060, .9, 4.5);
    glow(new THREE.SphereGeometry(.05, 8, 6), 6.2, .34, 17, 0xffb060); box('metal', .14, .26, .14, 6.2, 0, 17, .4, 0x776a50);
    stones(4.6, 15.4, 12, .5, .36); stones(8, 18.8, 14, .55, .4); if (late) stones(10.6, 16, 11, .5, .2); else stones(9.2, 16.2, 14, .2, .5); stones(6.6, 14.6, 7, .4, .3);
    const beam = (x, h, y, r, len = 3) => put('wood', new THREE.BoxGeometry(.2, len, .2), x, h, y, r, 0x8c6b48);
    beam(5.4, 1.4, 16, [0, .3, .75], 3.4); beam(7.7, 1.3, 16.6, [.6, 0, -.45], 3.2); beam(7.2, 1.5, 19.4, [0, 0, .12], 3); beam(4, 1.5, 18.3, [.1, 0, -.1], 3); beam(5.6, 2.9, 18.9, [0, 0, 1.57], 4.8);
    if (!late) sacks(5, 20.3, 6, 2); else { sacks(4.45, 20.2, 5, 1, .3); sacks(5.75, 20.1, 4, 1, -.4); }
    put('tally', sheet(.9, .9), 7, 1.4, 13.6, [0, 0, 0], 0xe8e2d2); puddle(6.9, 18.1, .6);
    // the shaft
    lamp(4, 9.2, .8, 0xffa860, .5, 3.5); lamp(4, 12, .8, 0x7da0c0, .45, 3.5); stones(4, 11, 7, .25, .09); cable(3.65, 7.6, 3.65, 13.4, 1.0, .1);
    if (m.day > 140) { lamp(5, 22, .8, 0xffb060, .7, 3.4); lamp(1, 28, 1.1, 0x9fc4ff, 3, 4); }
    // the storeroom: rows of shelves to hide between
    strip(16, 23.4, 0xd8ecdf, 2.7, 9, 0); strip(22, 25.2, 0xd8ecdf, 2.2, 9, 0, true);
    shelf(16.5, 24, 2.9, 0); shelf(20.5, 24, 2.9, 0); shelf(14.2, 24.6, 2.2, Math.PI / 2 + 3.14); crate(23, 22, 1.1); crate(23, 22, .85, .88, .5); crate(24, 22.1, .8);
    sacks(24, 26.1, 5, 2, 0, 0xf2ead8); sacks(18.7, 26.25, 3, 3, 0, 0xf2ead8); bottles(15, 26.2); bottles(15.5, 26.25, .3); bottles(15.2, 26, .1); box('wood', 1.0, .5, .5, 17, 0, 26.2, 0, 0xa5855c); box('sack', .3, .13, .18, 16.9, .5, 26.2, .4, 0xd49a55); box('sack', .3, .13, .18, 17.15, .5, 26.2, -.2, 0xd49a55);
    for (const x of [17.55, 18.45]) box('metal', .1, 2.06, .2, x, 0, 21.46, 0, 0x5d6663); box('metal', 1.45, .12, .2, 18, 2.02, 21.46, 0, 0x5d6663);
    { const [x, y, turn] = [17.08, 21.62, .09]; box('metal', 1.18, 1.96, .05, x, .04, y, turn, 0x6f7a72); for (const h of [.35, 1.05, 1.75]) box('metal', 1.1, .07, .075, x, h, y, turn, 0x4c5450); for (const h of [.4, 1.62]) tube('metal', .022, .16, 17.49, h + .05, 21.55, [0, 0, 0], 0x8a8f8c); box('metal', .05, .2, .13, 16.78, .98, 21.68, turn, 0x9a9f9a); }   // the leaf, three bars, two hinges and a handle
    bulb(18, 20, 0xffb66b, 1, 5, true); bulb(11, 21, 0xff9a50, 1.2, 7); if (late) bulb(9, 24, 0xff9a50, .9, 5); rib(18, 20, false); rib(13, 24, true); rib(11, 20, false); rib(11, 22, false); if (late) crate(12.1, 21, .6); else { chair(12.2, 21, Math.PI / 2, 0x8f8672); lamp(12, 21, 1.3, 0xffc98a, .7, 2.6); } if (late) { rib(8, 22, false); stones(8, 21.4, 6, .3, .2); }
    if (!late) return;
    // the electrical room: green and red points of light, cabinets, cables like a spider's web
    lamp(30, 14, 2.4, 0x49e0a8, 2.6, 8); lamp(28.4, 12.2, 1.3, 0x4dffb0, 1.3, 4.5); lamp(33, 15.6, 1, 0xff5038, 1.6, 5, true); strip(31.5, 13, 0x9fffdc, 1.3, 7, 0, true);
    for (const x of [27.3, 28, 28.7, 31.2, 31.9, 32.6]) { box('metal', .92, 1.95, .5, x, 0, 11.75, 0, 0x86958f); for (let i = 0; i < 7; i++) glow(new THREE.BoxGeometry(.035, .035, .02), x - .2 + (i % 4) * .13, 1.35 + Math.floor(i / 4) * .14, 11.915, [0x4dffa6, 0xff4a36, 0xffc04a][i % 3], [0, 0, 0], i % 3 === 1); }
    box('metal', 1.3, 1.25, 1.1, 29, 0, 14, 0, 0x5e7a70); for (const a of [-.25, 0, .25]) { tube('plain', .07, .36, 29 + a, 1.42, 14, [0, 0, 0], 0xb9a48a); cable(29 + a, 14, 28 + a * 2, 11.8, 1.6, -.9); }
    for (let i = 0; i < 10; i++) cable(rnd(27, 33), 11.7, rnd(27, 33), 16.3, rnd(2.5, 3), rnd(.2, .7), [0x15161a, 0x6a1d14, 0x23344c][i % 3]);
    tube('wood', .5, .1, 32.6, .55, 15.8, [0, 0, 0], 0x9c7c54); tube('wood', .5, .1, 32.6, .05, 15.8, [0, 0, 0], 0x9c7c54); tube('plain', .3, .42, 32.6, .3, 15.8, [0, 0, 0], 0x17181b); chair(27.6, 15.8, .6, 0x55606a);
    bulb(25, 14, 0xffb66b, 1, 5); bulb(30, 9.6, 0xffb66b, 1.1, 5.5, true); rib(25, 14, true); rib(30, 9, false); crate(31, 10, .6);
  }

  // ---- today's map, close to how it looks in the game: the same bulb everywhere, and a few things along the walls
  function dressToday() {
    for (const [x, y] of [[3, 3], [9, 3], [13.5, 3], [11, 5.5], [14, 7], [16, 5], [20, 6], [19, 9], [20.5, 2], [14.5, 10], [17, 10], [8, 7.5], [10, 9]]) bulb(x, y, 0xffb66b, 1.9, 7.5);
    mattress(2, 2.2); tube('metal', .14, .3, 5.9, .15, 5, [0, 0, 0], 0x7f8a90, .17); box('wood', 1.0, .05, .6, 21.5, .5, 1.4, 0, 0x9a7650); chair(20.6, 1.4, 1.57); mattress(19, .95, Math.PI / 2, 0x7c8a78);
    put('flag', sheet(1, .5), 19.5, 1.35, .545, [0, 0, 0], 0xd0d0d0); put('hamas', sheet(1, .5), 22.5, 1.35, .545, [0, 0, 0], 0xd0d0d0); put('flag', sheet(1, .5), 14, 1.35, 2.545, [0, 0, 0], 0xd0d0d0);
    crate(13.2, 11.1, .7); crate(18, 11.1, .7); sacks(16, 11.2, 3, 2, 0, 0xf2ead8); bottles(15, 10); box('sack', .3, .13, .18, 14, .02, 10, 0, 0xd49a55); sacks(10, 7, 5, 2, Math.PI / 2);
    for (const [x, y] of m.rubble) stones(x, y, 7, .3, .2); for (const [x, y] of m.hides) crate(x, y, .6);
  }
  function beamMaterial(color, opacity) { return new THREE.MeshBasicMaterial({ color, transparent: true, opacity, blending: THREE.AdditiveBlending, depthWrite: false, side: THREE.DoubleSide }); }

  // The lamps come first, because the light of all of them is needed for every corner. So the things are placed twice.
  const dress = m.isNew ? dressNew : dressToday, realPut = put;
  dress(); const allLights = lights.slice();
  for (const k in parts) delete parts[k]; for (const g of glows.splice(0)) group.remove(g); for (const g of moving.splice(0)) group.remove(g.topHide);
  lights.length = 0; lights.push(...allLights); seed = 7;
  const before = lights.length; const keep = lights.push; lights.push = () => before; dress(); lights.push = keep;

  // ---- floors, walls and ceilings
  const tints = { cell: 0xb8aea0, cross: 0xa3adb3, guards: 0xd6c3a4, hall: 0xa7b0b8, power: 0x93a59e, store: 0xb9beb4, way: 0xc4b6a4, cave: 0xc7ab8c, shaft: 0xb89c80, niche: 0xc0a488, dig: 0xc79c70 };
  const today = new THREE.Color(0xc4b6a4);
  for (let y = 0; y < m.h; y++) for (let x = 0; x < m.w; x++) {
    const a = areaAt(m, x, y), cx = x * T, cz = y * T, e = T / 2;
    if (!a) {
      let near = false; for (let i = -1; i < 2; i++) for (let j = -1; j < 2; j++) near ||= !!areaAt(m, x + i, y + j);
      if (near) { const c = new THREE.Mesh(new THREE.PlaneGeometry(T, T), capMaterial); c.rotation.x = -Math.PI / 2; c.position.set(cx, CUT_HEIGHT - .01, cz); caps.add(c); }
      continue;
    }
    const h = heightAt(m, x, y), tint = m.isNew ? new THREE.Color(tints[a]) : today, center = V(cx, 0, cz), kind = m.isNew ? AREA[a] : { wall: 'concrete', floor: 'earth' };
    const sides = [[0, -1], [1, 0], [0, 1], [-1, 0]], solid = sides.map(([i, j]) => !areaAt(m, x + i, y + j));
    const edge = p => { let d = 1; if (solid[0]) d = Math.min(d, p.z - cz + e); if (solid[2]) d = Math.min(d, cz + e - p.z); if (solid[3]) d = Math.min(d, p.x - cx + e); if (solid[1]) d = Math.min(d, cx + e - p.x); return .42 + .58 * Math.min(1, d / .5); };
    surface(kind.floor, V(cx - e, 0, cz - e), V(T, 0, 0), V(0, 0, T), V(0, 1, 0), 5, 5, center, tint, edge);
    surface(kind.wall === 'earth' ? 'roof' : 'ceiling', V(cx - e, h, cz - e), V(T, 0, 0), V(0, 0, T), V(0, -1, 0), 4, 4, center, tint, p => edge(p) * .8);
    sides.forEach(([i, j], k) => {
      const hn = heightAt(m, x + i, y + j); if (!solid[k] && hn >= h) return;
      const o = i ? V(cx + i * e, hn, cz - e) : V(cx - e, hn, cz + j * e), u = i ? V(0, 0, T) : V(T, 0, 0);
      surface(kind.wall, o, u, V(0, h - hn, 0), V(-i, 0, -j), 4, Math.max(2, Math.round((h - hn) * 2.5)), center, tint, p => (.45 + .55 * Math.min(1, p.y / .5)) * (.6 + .4 * Math.min(1, (h - p.y) / .4)));
    });
  }
  for (const name in parts) {
    const g = parts[name], b = new THREE.BufferGeometry(), set = (n, a, s) => b.setAttribute(n, new THREE.Float32BufferAttribute(a, s));
    set('position', g.pos, 3); set('normal', g.nor, 3); set('uv', g.uv, 2); set('color', g.col, 3); set('bake', g.bake, 3); set('bake2', g.bake2, 3); b.setIndex(g.idx);
    const mesh = new THREE.Mesh(b, MATERIALS[name]()), roof = name === 'ceiling' || name === 'roof';
    mesh.receiveShadow = true; mesh.castShadow = !roof && name !== 'water' && name !== 'tally'; (roof ? ceilings : group).add(mesh);
  }
  // dust in the air
  const dust = new Float32Array(1400 * 3), open = []; for (let y = 0; y < m.h; y++) for (let x = 0; x < m.w; x++) if (areaAt(m, x, y)) open.push([x, y]);
  for (let i = 0; i < 1400; i++) { const [x, y] = open[Math.floor(rnd(0, open.length - .01))]; dust.set([(x + rnd(-.5, .5)) * T, rnd(.1, heightAt(m, x, y)), (y + rnd(-.5, .5)) * T], i * 3); }
  const dg = new THREE.BufferGeometry(); dg.setAttribute('position', new THREE.BufferAttribute(dust, 3));
  const motes = new THREE.Points(dg, new THREE.PointsMaterial({ color: 0xd8c8a8, size: .02, map: softDot(), transparent: true, opacity: .3, depthWrite: false })); group.add(motes);

  return { group, ceilings, caps, glows, moving, motes, tiles: open.length, light: (p, a, b) => light(p, null, a, b), beamMaterial };
}
const capMaterial = new THREE.MeshBasicMaterial({ color: 0x0c0a09 });
