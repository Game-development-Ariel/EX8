// Hands. Every hand is one closed surface around its bones, so there are no seams between the palm and the fingers.
// In its own space the wrist is at 0, the fingers point to -z, the palm looks down, and the thumb of a right hand is on the -x side. Meters.
const HANDS = (() => {
  const FINGERS = [   // where the knuckle is, the three bones, and how thick it is
    { x: -.027, z: -.086, bones: [.042, .025, .02], r: .0092 }, { x: -.009, z: -.09, bones: [.046, .029, .021], r: .0095 },
    { x: .009, z: -.086, bones: [.043, .027, .021], r: .0091 }, { x: .0255, z: -.077, bones: [.033, .02, .019], r: .0079 }];
  // curl: how much every joint of the fingers is bent, in degrees. spread opens them to the sides. thumb: the way its two bones go.
  const POSES = {
    open: { curl: [[18, 22, 14], [22, 26, 16], [27, 28, 18], [32, 30, 20]], spread: .09, thumb: [[-.45, -.28, -.85], [-.18, -.3, -.94]] },
    flat: { curl: [[2, 7, 5], [0, 7, 5], [2, 8, 5], [5, 9, 6]], spread: .2, thumb: [[-.72, -.05, -.69], [-.55, -.08, -.83]] },
    round: { curl: [[42, 48, 30], [44, 50, 30], [46, 50, 32], [48, 50, 34]], spread: .05, thumb: [[-.15, -.72, -.68], [.18, -.72, -.67]] },
    fist: { curl: [[62, 84, 48], [66, 86, 50], [68, 86, 50], [70, 84, 50]], spread: 0, thumb: [[.05, -.75, -.66], [.62, -.55, -.56]] },
  };
  const rad = Math.PI / 180, unit = v => { const l = Math.hypot(...v); return v.map(c => c / l); }, plus = (a, b, k) => [a[0] + b[0] * k, a[1] + b[1] * k, a[2] + b[2] * k];
  const smooth = (a, b, k) => { const h = Math.max(k - Math.abs(a - b), 0) / k; return Math.min(a, b) - h * h * k * .25; };
  /** The distance from a point to a bone that gets thinner toward its end. */
  function bone(p, [a, b, ra, rb]) { const dx = b[0] - a[0], dy = b[1] - a[1], dz = b[2] - a[2], px = p[0] - a[0], py = p[1] - a[1], pz = p[2] - a[2], t = Math.max(0, Math.min(1, (px * dx + py * dy + pz * dz) / (dx * dx + dy * dy + dz * dz))); return Math.hypot(px - dx * t, py - dy * t, pz - dz * t) - ra - (rb - ra) * t; }
  function skeleton({ curl, spread, thumb }) {
    const palm = FINGERS.map(f => [[f.x * .55, 0, -.012], [f.x, .001, f.z + .004], .0165, .0118]), fingers = [], joints = [], nails = [];
    palm.push([[-.012, 0, .09], [-.011, 0, -.01], .021, .019], [[.012, 0, .09], [.011, 0, -.01], .021, .018], [[.02, -.006, -.02], [.022, -.005, -.06], .015, .012]);
    FINGERS.forEach((f, i) => {
      let at = [f.x, .001, f.z], turn = 0; const own = [], side = (i - 1.3) * spread; joints.push([at, .011]);
      f.bones.forEach((len, j) => { turn += curl[i][j] * rad; const d = unit([side, -Math.sin(turn), -Math.cos(turn)]), next = plus(at, d, len), r = f.r * (1 - j * .1); own.push([at, next, r, r * (j === 2 ? .8 : .92)]); if (j < 2) joints.push([next, .008]); else nails.push([plus(plus(next, d, -.002), [0, Math.cos(turn), -Math.sin(turn)], r * .85), .0056]); at = next; });
      fingers.push(own);
    });
    const root = [-.016, -.006, -.018], base = [-.041, -.016, -.05], [d1, d2] = thumb.map(unit), mid = plus(base, d1, .034), end = plus(mid, d2, .026);
    joints.push([mid, .009]); nails.push([plus(plus(end, d2, -.002), unit([-.75, .6, 0]), .008), .0065]);
    return { palm, fingers, thumb: [[root, base, .0165, .0135], [base, mid, .0125, .0105], [mid, end, .0108, .0085]], joints, nails };
  }
  function distance(s) {
    return p => {
      let hand = 1; for (const b of s.palm) hand = smooth(hand, bone(p, b), .012);
      const ball = smooth(hand, bone(p, s.thumb[0]), .016); let d = smooth(ball, smooth(bone(p, s.thumb[1]), bone(p, s.thumb[2]), .004), .006);
      for (const [a, b, c] of s.fingers) { const da = bone(p, a); d = Math.min(d, smooth(hand, da, .007), smooth(smooth(da, bone(p, b), .003), bone(p, c), .003)); }
      return d;
    };
  }
  const grain = (x, y, z) => { const n = Math.sin(x * 12.9898 + y * 78.233 + z * 37.719) * 43758.5453; return n - Math.floor(n); };
  const cloud = (x, y, z) => .5 + .25 * (Math.sin(x * 1.3 + y * 2.1) + Math.sin(z * 1.7 - x * .9 + 2) * Math.cos(y * 1.9 + z));

  /** Turns the bones into a surface: a net of points where the distance is zero. step is the size of its holes. */
  function build(pose, step) {
    const s = skeleton(POSES[pose]), f = distance(s), low = [-.085, -.115, -.215], n = [.15, .15, .3].map(v => Math.ceil(v / step)), id = (i, j, k) => (k * n[1] + j) * n[0] + i, value = new Float32Array(n[0] * n[1] * n[2]), at = (i, j, k) => [low[0] + i * step, low[1] + j * step, low[2] + k * step];
    for (let k = 0; k < n[2]; k++) for (let j = 0; j < n[1]; j++) for (let i = 0; i < n[0]; i++) value[id(i, j, k)] = f(at(i, j, k));
    const spot = new Int32Array(value.length).fill(-1), pos = [], nor = [], col = [], uv = [], index = [];
    const corners = [[0, 0, 0], [1, 0, 0], [0, 1, 0], [1, 1, 0], [0, 0, 1], [1, 0, 1], [0, 1, 1], [1, 1, 1]], edges = [[0, 1], [0, 2], [0, 4], [1, 3], [1, 5], [2, 3], [2, 6], [3, 7], [4, 5], [4, 6], [5, 7], [6, 7]];
    for (let k = 0; k < n[2] - 1; k++) for (let j = 0; j < n[1] - 1; j++) for (let i = 0; i < n[0] - 1; i++) {
      const v = corners.map(([a, b, c]) => value[id(i + a, j + b, k + c)]); if (v.every(x => x > 0) || v.every(x => x <= 0)) continue;
      const m = [0, 0, 0]; let count = 0; for (const [a, b] of edges) if (v[a] > 0 !== v[b] > 0) { const t = v[a] / (v[a] - v[b]); for (let q = 0; q < 3; q++) m[q] += corners[a][q] + (corners[b][q] - corners[a][q]) * t; count++; }
      const p = [i, j, k].map((c, q) => low[q] + (c + m[q] / count) * step), e = .0008, g = unit([0, 1, 2].map(q => { const a = [...p], b = [...p]; a[q] += e; b[q] -= e; return f(a) - f(b); }));
      spot[id(i, j, k)] = pos.length / 3; pos.push(...p); nor.push(...g); uv.push((p[0] + p[1]) * 14, p[2] * 14);
      // The color: skin, redder on the joints, dark where two parts touch, and the earth he has been digging in.
      const near = (list, soft) => Math.max(0, ...list.map(([c, r]) => 1 - Math.max(0, Math.hypot(p[0] - c[0], p[1] - c[1], p[2] - c[2]) - r) / soft)), shade = Math.max(.25, Math.min(1, f(plus(p, g, .009)) / .009)), red = near(s.joints, .006) * .3 * Math.max(0, g[1] + .3), nail = near(s.nails, .0012), dirt = Math.max(0, cloud(p[0] * 110, p[1] * 90, p[2] * 70) - .45) * .75 + grain(...p) * .05, dark = shade * (1 - dirt);
      const skin = [.6 + red * .12, .4 - red * .2, .29 - red * .16], plate = [.7, .56, .47]; for (let q = 0; q < 3; q++) col.push((skin[q] + (plate[q] - skin[q]) * nail * .8) * dark);
    }
    const quad = (a, b, c, d) => { if (a < 0 || b < 0 || c < 0 || d < 0) return; const P = q => pos.slice(q * 3, q * 3 + 3), A = P(a), u = P(b).map((x, q) => x - A[q]), v = P(c).map((x, q) => x - A[q]), N = [u[1] * v[2] - u[2] * v[1], u[2] * v[0] - u[0] * v[2], u[0] * v[1] - u[1] * v[0]], out = N[0] * nor[a * 3] + N[1] * nor[a * 3 + 1] + N[2] * nor[a * 3 + 2] > 0; index.push(...(out ? [a, b, c, a, c, d] : [a, c, b, a, d, c])); };
    for (let k = 1; k < n[2] - 1; k++) for (let j = 1; j < n[1] - 1; j++) for (let i = 1; i < n[0] - 1; i++) {
      const v = value[id(i, j, k)] > 0;
      if (v !== value[id(i + 1, j, k)] > 0) quad(spot[id(i, j - 1, k - 1)], spot[id(i, j, k - 1)], spot[id(i, j, k)], spot[id(i, j - 1, k)]);
      if (v !== value[id(i, j + 1, k)] > 0) quad(spot[id(i - 1, j, k - 1)], spot[id(i, j, k - 1)], spot[id(i, j, k)], spot[id(i - 1, j, k)]);
      if (v !== value[id(i, j, k + 1)] > 0) quad(spot[id(i - 1, j - 1, k)], spot[id(i, j - 1, k)], spot[id(i, j, k)], spot[id(i - 1, j, k)]);
    }
    const geo = new THREE.BufferGeometry(); geo.setIndex(index); for (const [name, list, size] of [['position', pos, 3], ['normal', nor, 3], ['color', col, 3], ['uv', uv, 2]]) geo.setAttribute(name, new THREE.Float32BufferAttribute(list, size)); return geo;
  }

  const made = {}, get = (pose, step) => made[pose + step] ??= build(pose, step);
  let pores = null;
  /** Skin. The light that comes from the material itself also takes the color of every point, so the hand keeps its shape in the dark. */
  function skin(glow = 0) {
    if (!pores) { const c = document.createElement('canvas'); c.width = c.height = 256; const q = c.getContext('2d'), im = q.createImageData(256, 256); for (let i = 0; i < 65536; i++) { const v = 150 + Math.random() * 70 + 25 * Math.sin(i / 256 * .9 + Math.sin((i % 256) * .11) * 2); im.data.set([v, v, v, 255], i * 4); } q.putImageData(im, 0, 0); pores = new THREE.CanvasTexture(c); pores.wrapS = pores.wrapT = THREE.RepeatWrapping; }
    const mt = new THREE.MeshPhongMaterial({ vertexColors: true, shininess: 14, specular: 0x1c1512, bumpMap: pores, bumpScale: .0007, emissive: new THREE.Color(glow, glow, glow) });
    mt.onBeforeCompile = sh => { sh.fragmentShader = sh.fragmentShader.replace('#include <emissivemap_fragment>', '#include <emissivemap_fragment>\n totalEmissiveRadiance *= vColor;'); }; return mt;
  }
  /** A worn sleeve with folds, from the wrist back. */
  function sleeve(color, glow) {
    const geo = new THREE.CylinderGeometry(.036, .058, .34, 28, 26, true), a = geo.attributes.position;
    for (let i = 0; i < a.count; i++) { const x = a.getX(i), y = a.getY(i), z = a.getZ(i), t = Math.atan2(z, x), cuff = y > .148 ? .004 : 0, k = 1 + .055 * Math.sin(y * 95 + Math.sin(t * 2) * 1.6) * (1 - cuff * 200) + .035 * Math.sin(t * 5 + y * 30) + cuff * 22; a.setX(i, x * k); a.setZ(i, z * k); }
    geo.computeVertexNormals(); const o = new THREE.Mesh(geo, new THREE.MeshPhongMaterial({ color, emissive: new THREE.Color(color).multiplyScalar(glow), shininess: 2, side: THREE.DoubleSide })); o.rotation.x = -Math.PI / 2; o.position.z = .205; return o;
  }
  return { mesh: (pose, material, step = .0028) => new THREE.Mesh(get(pose, step), material), skin, sleeve };
})();

/** A folding digging tool, the kind that is left in tunnels: a short handle with a crossbar, and a pointed blade. The blade is toward -z. */
function makeSpade(glow) {
  const g = new THREE.Group(), mt = (color, shine) => new THREE.MeshPhongMaterial({ color, emissive: new THREE.Color(color).multiplyScalar(glow), shininess: shine, side: THREE.DoubleSide }), wood = mt(0x7a5530, 12), steel = mt(0x5d6462, 60), edge = mt(0xb5bcba, 90), add = (geo, m, x, y, z, rx = 0, rz = 0) => { const o = new THREE.Mesh(geo, m); o.position.set(x, y, z); o.rotation.set(rx, 0, rz); g.add(o); return o; };
  add(new THREE.CylinderGeometry(.0125, .0135, .3, 14), wood, 0, 0, .05, Math.PI / 2); add(new THREE.CylinderGeometry(.0125, .0125, .1, 14), wood, 0, 0, .205, 0, Math.PI / 2); add(new THREE.CylinderGeometry(.0165, .0165, .035, 14), steel, 0, 0, .195, Math.PI / 2); add(new THREE.CylinderGeometry(.018, .016, .06, 14), steel, 0, 0, -.115, Math.PI / 2);
  add(new THREE.CylinderGeometry(.011, .011, .044, 12), steel, 0, 0, -.148, 0, Math.PI / 2);
  const blade = (w, from, tip) => { const s = new THREE.Shape(); s.moveTo(-w * .8, from); s.lineTo(w * .8, from); s.quadraticCurveTo(w, from + .01, w, from + .03); s.lineTo(w * .95, tip - .075); s.quadraticCurveTo(w * .7, tip - .02, 0, tip); s.quadraticCurveTo(-w * .7, tip - .02, -w * .95, tip - .075); s.lineTo(-w, from + .03); s.quadraticCurveTo(-w, from + .01, -w * .8, from); return s; };
  for (const [w, tip, m, y] of [[.068, .37, edge, 0], [.063, .358, steel, .0016], [.063, .358, steel, -.0016]]) { const geo = new THREE.ShapeGeometry(blade(w, .15, tip), 18), a = geo.attributes.position; for (let i = 0; i < a.count; i++) { const x = a.getX(i), z = a.getY(i); a.setXYZ(i, x, x * x * 3.2 + y + (z - .15) * -.03, -z); } geo.computeVertexNormals(); g.add(new THREE.Mesh(geo, m)); }
  add(new THREE.CylinderGeometry(.004, .009, .12, 10), steel, 0, .001, -.2, -Math.PI / 2);
  return g;
}
