// The verses. A prayer brings one of fifty, at random, and none of them comes back before all the others were said.
// The words were compared letter by letter with the text of the Bible (the name of God is written ה׳).
const VERSES = [
  ['קוה אל ה׳ חזק ויאמץ לבך וקוה אל ה׳', 'תהלים כז, יד'],
  ['הנה לא ינום ולא יישן שומר ישראל', 'תהלים קכא, ד'],
  ['אשא עיני אל ההרים מאין יבא עזרי', 'תהלים קכא, א'],
  ['הזרעים בדמעה ברנה יקצרו', 'תהלים קכו, ה'],
  ['בשוב ה׳ את שיבת ציון היינו כחלמים', 'תהלים קכו, א'],
  ['ה׳ אורי וישעי ממי אירא', 'תהלים כז, א'],
  ['כי אבי ואמי עזבוני וה׳ יאספני', 'תהלים כז, י'],
  ['בערב ילין בכי ולבקר רנה', 'תהלים ל, ו'],
  ['זה עני קרא וה׳ שמע ומכל צרותיו הושיעו', 'תהלים לד, ז'],
  ['קרוב ה׳ לנשברי לב', 'תהלים לד, יט'],
  ['ה׳ מתיר אסורים', 'תהלים קמו, ז'],
  ['הוציאה ממסגר נפשי להודות את שמך', 'תהלים קמב, ח'],
  ['יוציאם מחשך וצלמות ומוסרותיהם ינתק', 'תהלים קז, יד'],
  ['ממעמקים קראתיך ה׳', 'תהלים קל, א'],
  ['קויתי ה׳ קותה נפשי ולדברו הוחלתי', 'תהלים קל, ה'],
  ['כי שמע אל אביונים ה׳ ואת אסיריו לא בזה', 'תהלים סט, לד'],
  ['תבוא לפניך אנקת אסיר', 'תהלים עט, יא'],
  ['כי אתה תאיר נרי ה׳ א-להי יגיה חשכי', 'תהלים יח, כט'],
  ['ויוציאני למרחב יחלצני כי חפץ בי', 'תהלים יח, כ'],
  ['א-להים לנו מחסה ועז עזרה בצרות נמצא מאד', 'תהלים מו, ב'],
  ['יום אירא אני אליך אבטח', 'תהלים נו, ד'],
  ['שימה דמעתי בנאדך', 'תהלים נו, ט'],
  ['אך לא-להים דומי נפשי כי ממנו תקותי', 'תהלים סב, ו'],
  ['לא אמות כי אחיה ואספר מעשי יה', 'תהלים קיח, יז'],
  ['ה׳ לי לא אירא מה יעשה לי אדם', 'תהלים קיח, ו'],
  ['נר לרגלי דברך ואור לנתיבתי', 'תהלים קיט, קה'],
  ['גם חשך לא יחשיך ממך ולילה כיום יאיר', 'תהלים קלט, יב'],
  ['הרפא לשבורי לב ומחבש לעצבותם', 'תהלים קמז, ג'],
  ['עמו אנכי בצרה אחלצהו ואכבדהו', 'תהלים צא, טו'],
  ['נפשנו כצפור נמלטה מפח יוקשים', 'תהלים קכד, ז'],
  ['אל תירא כי עמך אני', 'ישעיהו מא, י'],
  ['כי תעבר במים אתך אני', 'ישעיהו מג, ב'],
  ['לאמר לאסורים צאו לאשר בחשך הגלו', 'ישעיהו מט, ט'],
  ['גם אלה תשכחנה ואנכי לא אשכחך', 'ישעיהו מט, טו'],
  ['העם ההלכים בחשך ראו אור גדול', 'ישעיהו ט, א'],
  ['וקוי ה׳ יחליפו כח יעלו אבר כנשרים', 'ישעיהו מ, לא'],
  ['קומי אורי כי בא אורך', 'ישעיהו ס, א'],
  ['ופדויי ה׳ ישבון ובאו ציון ברנה', 'ישעיהו לה, י'],
  ['לקרא לשבוים דרור ולאסורים פקח קוח', 'ישעיהו סא, א'],
  ['ויש תקוה לאחריתך נאם ה׳ ושבו בנים לגבולם', 'ירמיהו לא, טז'],
  ['מנעי קולך מבכי ועיניך מדמעה', 'ירמיהו לא, טו'],
  ['לתת לכם אחרית ותקוה', 'ירמיהו כט, יא'],
  ['חזקו ואמצו אל תיראו ואל תערצו מפניהם', 'דברים לא, ו'],
  ['אם יהיה נדחך בקצה השמים משם יקבצך', 'דברים ל, ד'],
  ['כי נפלתי קמתי כי אשב בחשך ה׳ אור לי', 'מיכה ז, ח'],
  ['קראתי שמך ה׳ מבור תחתיות', 'איכה ג, נה'],
  ['קראתי מצרה לי אל ה׳ ויענני', 'יונה ב, ג'],
  ['שובו לבצרון אסירי התקוה', 'זכריה ט, יב'],
  ['כי יש לעץ תקוה אם יכרת ועוד יחליף', 'איוב יד, ז'],
  ['חזק ואמץ אל תערץ ואל תחת', 'יהושע א, ט']
];
const VALLEY = ['גם כי אלך בגיא צלמות לא אירא רע כי אתה עמדי', 'תהלים כג, ד'];      // next to the marks of those who were here before
const SHEMA = ['שמע ישראל ה׳ א-להינו ה׳ אחד', 'דברים ו, ד'];      // he says it by himself when the hope is gone
const NARROW = ['מן המצר קראתי יה ענני במרחב יה', 'תהלים קיח, ה'];      // only at the very end, under the sky
const deck = [];
function nextVerse() {
  if (!deck.length) { deck.push(...VERSES); for (let i = deck.length - 1; i > 0; i--) { const j = Math.floor(Math.random() * (i + 1)); [deck[i], deck[j]] = [deck[j], deck[i]]; } }
  return deck.pop();
}

/**
 * A verse inside the world. While it is here the time stands: dust of light comes out of the floor and the walls and becomes letters,
 * the letters stay for as long as it takes to read them, and then they go into the stone and stay there. Only he sees them.
 */
class VerseSight {
  constructor(scene, camera, calm) {
    Object.assign(this, { scene, camera, calm, now: null, carved: [], said: [], counted: [], days: new THREE.Group(), stones: new THREE.Group(), light: new THREE.PointLight(0xffc27a, 0, 6, 1.6) });
    scene.add(this.stones, this.days, this.light);
  }
  get active() { return !!this.now; }

  // ---- letters
  static FONT = '"New Peninim MT","Guttman Stam","FrankRuehl","Frank Ruhl Libre",David,"Times New Roman",serif';
  /** The words in one to three lines of about the same length, and the source under them. */
  static lines([text]) {
    const words = text.split(' '), n = words.length < 4 ? 1 : words.length < 8 ? 2 : 3, out = []; let left = text.length;
    for (let i = n, at = 0; i > 0; i--) { let line = words[at++]; while (at < words.length - (i - 1) && (i === 1 || line.length + words[at].length / 2 < left / i)) line += ' ' + words[at++]; out.push(line); left -= line.length + 1; }
    return out;
  }
  /** Draws the verse. paint gets the canvas and a function that writes all the lines with the current style. */
  static draw(verse, paint) {
    const lines = VerseSight.lines(verse), c = document.createElement('canvas'), q = c.getContext('2d'), SIZE = 150, ROW = 176, EDGE = 60; q.font = `bold ${SIZE}px ${VerseSight.FONT}`;
    c.width = Math.ceil(Math.max(...lines.map(l => q.measureText(l).width)) + EDGE * 2); c.height = ROW * lines.length + 90 + EDGE;
    q.textAlign = 'center'; q.textBaseline = 'middle'; q.direction = 'rtl';
    const write = (dx = 0, dy = 0) => { q.font = `bold ${SIZE}px ${VerseSight.FONT}`; lines.forEach((l, i) => q.fillText(l, c.width / 2 + dx, EDGE / 2 + ROW * (i + .5) + dy)); q.font = `62px ${VerseSight.FONT}`; q.fillText(verse[1], c.width / 2 + dx, EDGE / 2 + ROW * lines.length + 44 + dy); };
    paint(q, c, write); return { canvas: c, rows: lines.length, row: ROW, top: EDGE / 2, aspect: c.width / c.height };
  }
  /** Red is the letters, and green is the light around them. */
  static burning(verse) {
    const d = VerseSight.draw(verse, (q, c, write) => { q.fillStyle = '#000'; q.fillRect(0, 0, c.width, c.height); q.globalCompositeOperation = 'lighter'; q.shadowColor = '#0f0'; q.shadowOffsetX = c.width * 2; q.fillStyle = '#0f0'; for (const b of [10, 40]) { q.shadowBlur = b; write(-c.width * 2); } q.shadowColor = 'transparent'; q.fillStyle = '#f00'; write(); });
    d.map = new THREE.CanvasTexture(d.canvas); d.map.minFilter = THREE.LinearFilter; d.map.generateMipmaps = false; return d;
  }
  /** Cut in the stone: a dark side, a light side, and a little light that stayed inside. */
  static cut(verse) {
    const d = VerseSight.draw(verse, (q, c, write) => { q.fillStyle = 'rgba(12,6,2,.95)'; write(-5, -6); q.fillStyle = 'rgba(255,226,180,.4)'; write(4, 5); q.shadowColor = '#ff9a3c'; q.shadowBlur = 26; q.fillStyle = '#f0a546'; write(); });
    d.map = new THREE.CanvasTexture(d.canvas); d.map.encoding = THREE.sRGBEncoding; d.map.minFilter = THREE.LinearFilter; d.map.generateMipmaps = false; return d;
  }

  /** The letters are written from right to left, one line after the other, with a hot edge where the light works now. */
  letters(d) {
    return new THREE.Mesh(new THREE.PlaneGeometry(d.aspect, 1), new THREE.ShaderMaterial({
      transparent: true, depthTest: false, depthWrite: false, blending: THREE.AdditiveBlending,
      uniforms: { map: { value: d.map }, k: { value: 0 }, fade: { value: 1 }, t: { value: 0 }, rows: { value: d.rows }, row: { value: d.row / d.canvas.height }, top: { value: d.top / d.canvas.height } },
      vertexShader: 'varying vec2 u;void main(){u=uv;gl_Position=projectionMatrix*modelViewMatrix*vec4(position,1.);}',
      fragmentShader: `varying vec2 u;uniform sampler2D map;uniform float k,fade,t,rows,row,top;
        void main(){vec4 m=texture2D(map,u);float line=clamp(floor((1.-u.y-top)/row),0.,rows);float w=(line+1.-u.x)/(rows+.6);float on=smoothstep(w-.02,w+.05,k*1.12);float edge=on*(1.-smoothstep(w+.04,w+.2,k*1.12));
        float live=.9+.1*sin(t*2.3+u.x*9.+line*2.);vec3 c=mix(vec3(1.,.66,.24),vec3(1.,.95,.82),edge)*smoothstep(.35,.65,m.r)*(.86+.25*edge)*live+vec3(1.,.42,.1)*m.g*(1.-m.r)*(.3+edge)*live;gl_FragColor=vec4(c*on*fade,1.);}` }));
  }
  /** Dust of light: every grain has a place in a letter. */
  dust(d) {
    const c = d.canvas, px = c.getContext('2d').getImageData(0, 0, c.width, c.height).data, spots = []; for (let y = 0; y < c.height; y += 5) for (let x = 0; x < c.width; x += 5) if (px[(y * c.width + x) * 4] > 140) spots.push([x, y]);
    const n = Math.min(4200, spots.length), at = new Float32Array(n * 3), from = new Float32Array(n * 3), more = new Float32Array(n * 2), r = (a, b) => a + Math.random() * (b - a);
    for (let i = 0; i < n; i++) {
      const [x, y] = spots[Math.floor(i * spots.length / n)], line = Math.max(0, Math.min(d.rows, Math.floor((y - d.top) / d.row))), turn = r(0, 6.28), far = r(.5, 1.5) * d.aspect;
      at.set([(x / c.width - .5) * d.aspect, .5 - y / c.height, 0], i * 3); from.set([Math.cos(turn) * far * .6, r(-1.7, -.5) + Math.abs(Math.sin(turn)) * .5, r(-.9, .5)], i * 3); more.set([(line + 1 - x / c.width) / (d.rows + .6), Math.random()], i * 2);
    }
    const g = new THREE.BufferGeometry(); g.setAttribute('position', new THREE.BufferAttribute(at, 3)); g.setAttribute('from', new THREE.BufferAttribute(from, 3)); g.setAttribute('more', new THREE.BufferAttribute(more, 2));
    const o = new THREE.Points(g, new THREE.ShaderMaterial({ transparent: true, depthWrite: false, depthTest: false, blending: THREE.AdditiveBlending, uniforms: { k: { value: 0 }, t: { value: 0 }, fade: { value: 1 }, size: { value: 1 } },
      vertexShader: `attribute vec3 from;attribute vec2 more;uniform float k,t,size;varying float a;
        void main(){float go=clamp((k*1.12-more.x+.42)/.42,0.,1.);float e=go*go*(3.-2.*go);vec3 p=mix(from,position,e);float loose=(1.-e);p+=vec3(sin(t*1.3+more.y*40.),cos(t*1.1+more.y*31.),sin(t*.9+more.y*23.))*.09*loose;p.xy+=vec2(sin(e*3.14)*.22*(more.y-.5),sin(e*3.14)*.16);
        a=smoothstep(0.,.25,go)*(1.-.93*smoothstep(.9,1.,e))*(.5+.5*sin(t*5.+more.y*60.)*.6+.2);vec4 m=modelViewMatrix*vec4(p,1.);gl_PointSize=size*(1.+loose*1.6)*(.6+more.y*.8)/-m.z;gl_Position=projectionMatrix*m;}`,
      fragmentShader: 'varying float a;uniform float fade;void main(){float d=length(gl_PointCoord-.5)*2.;gl_FragColor=vec4(vec3(1.,.72,.36)*max(0.,1.-d)*a*fade,1.);}' }));
    o.frustumCulled = false; return o;
  }

  // ---- the wall
  meet(world) { this.solid = []; world.group.traverse(o => { if (o.isMesh && o.parent !== world.caps && !o.material.transparent) this.solid.push(o); }); }
  hit(from, dir, far) { this.ray ??= new THREE.Raycaster(); this.ray.set(from, dir); this.ray.far = far; return this.ray.intersectObjects(this.solid, false)[0]?.distance ?? Infinity; }
  /** The wall he looks at, or the closest one when that is far, and a free place on it. Null when there is no wall near. */
  wall(player, d) {
    const eye = new THREE.Vector3(player.x, 1.45, player.z), all = [[0, -1], [1, 0], [0, 1], [-1, 0]].map(([x, z]) => { const v = new THREE.Vector3(x, 0, z); return { v, far: this.hit(eye, v, FAR_WALL), looks: Math.sin(player.yaw) * x - Math.cos(player.yaw) * z }; }).filter(w => w.far < FAR_WALL);
    if (!all.length) return null; all.sort((a, b) => (b.looks > .7) - (a.looks > .7) || a.far - b.far);
    const wide = Math.min(CUT_WIDE, CUT_TALL * d.aspect), tall = wide / d.aspect;
    // First in front of him, then lower, then to the sides, and then on the other walls.
    for (const { v, far } of all) for (const off of [0, -1.4, 1.4]) for (const h of CUT_HEIGHTS) {
      const n = v.clone().negate(), side = new THREE.Vector3(n.z, 0, -n.x), at = eye.clone().addScaledVector(v, far).addScaledVector(side, off); at.y = h;
      if (this.carved.some(o => Math.hypot(o.at.x - at.x, o.at.z - at.z) < CUT_WIDE && Math.abs(o.at.y - h) < .5)) continue;
      if (this.counted.some(o => Math.hypot(o.x - at.x, o.z - at.z) < .5 && Math.abs(o.y - h) < .5)) continue;   // never over the marks of the days
      if (off && [-.55, 0, .55].some(k => Math.abs(this.hit(eye.clone().addScaledVector(side, off + k), v, FAR_WALL) - far) > .3)) continue;
      return { n, side, at, wide, tall, reach: far, v };
    }
    const old = this.carved.find(o => Math.hypot(o.at.x - eye.x, o.at.z - eye.z) < FAR_WALL); if (!old) return null; this.drop(old); return this.wall(player, d);   // no place is left: the oldest one here makes place
  }
  drop(o) { this.stones.remove(o.mesh); o.mesh.geometry.dispose(); o.mesh.material.map.dispose(); o.mesh.material.dispose(); this.carved.splice(this.carved.indexOf(o), 1); }
  /** A sheet that lies on the rock itself, also where it is not flat. */
  onRock(w, NX, NY) {
    const geo = new THREE.PlaneGeometry(w.wide, w.tall, NX, NY), a = geo.attributes.position, p = new THREE.Vector3(), back = new THREE.Vector3();
    for (let i = 0; i < a.count; i++) {
      p.copy(w.at).addScaledVector(w.side, a.getX(i)); p.y += a.getY(i); back.copy(p).addScaledVector(w.v, -Math.min(.5, w.reach * .8)); const k = this.hit(back, w.v, 1.2) - Math.min(.5, w.reach * .8), deep = Math.abs(k) < .32 ? k : 0;
      p.addScaledVector(w.v, deep - .012); a.setXYZ(i, p.x, p.y, p.z);
    }
    return geo;
  }
  /** Those who were here before counted their days on the three walls of the dead end: four lines and one across, again and again. */
  count(world, [tx, ty]) {
    for (const o of this.days.children.slice()) { this.days.remove(o); o.geometry.dispose(); o.material.map.dispose(); o.material.dispose(); } this.counted = []; this.meet(world);
    const eye = new THREE.Vector3(tx * TILE, 1.45, ty * TILE);
    [[1, 0], [0, -1], [0, 1]].forEach(([x, z], i) => {
      const v = new THREE.Vector3(x, 0, z), reach = this.hit(eye, v, FAR_WALL); if (reach > 1.3) return; const n = v.clone().negate(), at = eye.clone().addScaledVector(v, reach); at.y = COUNT_HEIGHT;
      const map = new THREE.CanvasTexture(VerseSight.tally(i + 3)); map.encoding = THREE.sRGBEncoding;
      const sheet = (at, NX, NY) => this.onRock({ at, v, side: new THREE.Vector3(n.z, 0, -n.x), wide: 1.3, tall: .78, reach }, NX, NY);
      const lay = (map, at, geo, tone, order) => { const m = new THREE.Mesh(geo, new THREE.MeshBasicMaterial({ map, transparent: true, depthWrite: false, side: THREE.DoubleSide, clippingPlanes: [CUT], polygonOffset: true, polygonOffsetFactor: -3, polygonOffsetUnits: -3 })); m.frustumCulled = false; m.renderOrder = order; m.userData.tone = tone; this.days.add(m); this.counted.push(at); };
      const rock = sheet(at, 10, 6); lay(map, at, rock, 1, 0);
      if (i < 2) { const red = new THREE.CanvasTexture(VerseSight.bled(i)); red.encoding = THREE.sRGBEncoding; const low = at.clone(); if (i) low.y = HAND_HEIGHT; lay(red, low, i ? sheet(low, 6, 4) : rock.clone(), OLD_BLOOD, 1); }
    });
  }
  /** Whoever counted here scratched until the fingers bled: a smear where the count stopped, and on the wall beside it a hand that slid down. */
  static bled(isHand) {
    const c = document.createElement('canvas'); c.width = 1040; c.height = 624; const { drop, splash, drag, drip, hand } = bloodBrush(c.getContext('2d'), isHand ? 29 : 11);
    if (isHand) { hand(560, 230, 1.15, 300); drip(500, 300, 250, 8); drip(612, 290, 170, 6); splash(300, 170, 9, 14, 110); }
    else { drag(398, 444, 270, 3.08); drop(440, 392, 12, 1.3, .4, .75); drip(440, 398, 84, 6); drip(396, 446, 72, 7); splash(250, 500, 6, 10, 80); }
    return c;
  }
  /** Lines that were scratched with a stone: every one is a little different, dark inside and light on one edge. */
  static tally(seed) {
    const c = document.createElement('canvas'), q = c.getContext('2d'); c.width = 1040; c.height = 624; q.lineCap = 'round'; const r = (a, b) => { seed = (seed * 16807) % 2147483647; return a + (b - a) * seed / 2147483647; }; for (let i = 0; i < 9; i++) r(0, 1);
    const scratch = (x1, y1, x2, y2, w) => { const bx = (x1 + x2) / 2 + r(-5, 5), by = (y1 + y2) / 2 + r(-4, 4); for (const [dx, color, k] of [[3.5, 'rgba(255,226,186,.6)', 1], [0, 'rgba(38,20,9,.88)', 1.05], [-1, 'rgba(18,9,4,.75)', .45]]) { q.strokeStyle = color; q.lineWidth = w * k; q.beginPath(); q.moveTo(x1 + dx, y1 + dx * .6); q.quadraticCurveTo(bx + dx, by + dx * .6, x2 + dx, y2 + dx * .6); q.stroke(); } };
    for (let row = 0; row < 3; row++) for (let k = 0; k < 6; k++) {
      if (row === 2 && k > 3) break; const x = c.width - 60 - k * 163 - r(0, 18), y = 34 + row * 148 + r(-9, 9), tall = r(92, 112), lines = row === 2 && k === 3 ? 3 : 4;   // from right to left. The last group was never finished
      for (let i = 0; i < lines; i++) scratch(x - i * 25 + r(-4, 4), y + r(-7, 7), x - i * 25 + r(-7, 7), y + tall + r(-9, 9), r(6, 9)); if (lines === 4) scratch(x + 18, y + tall * r(.68, .85), x - 96, y + tall * r(.12, .3), r(6, 9));
    }
    return c;
  }
  carve(verse, w) {
    const d = VerseSight.cut(verse), geo = this.onRock(w, 14, 4);
    const mesh = new THREE.Mesh(geo, new THREE.MeshBasicMaterial({ map: d.map, transparent: true, depthWrite: false, side: THREE.DoubleSide, toneMapped: false, fog: true, clippingPlanes: [CUT], polygonOffset: true, polygonOffsetFactor: -4, polygonOffsetUnits: -4 })); mesh.frustumCulled = false;
    this.stones.add(mesh); const o = { at: w.at.clone().addScaledVector(w.n, .25), mesh, verse }; this.carved.push(o); return o;
  }
  /** A verse in the stone holds him: next to it the hope does not fall. */
  holds(p) { return this.carved.some(o => Math.hypot(o.at.x - p.x, o.at.z - p.z) < VERSE_HOLDS); }

  // ---- the sight itself
  /** stays: it goes into the stone at the end. all: every verse he said comes back around it. then runs when it is over. */
  show(verse, player, world, { stays = true, all = false, then } = {}) {
    if (this.now) this.end();
    const { camera } = this, d = VerseSight.burning(verse), g = new THREE.Group(), letters = this.letters(d), dust = this.calm ? null : this.dust(d);
    this.meet(world);
    const look = new THREE.Vector3(0, 0, -1).applyQuaternion(camera.quaternion), wide = Math.min(2.5, 2.4 * camera.aspect, .95 * d.aspect), tall = wide / d.aspect, corner = new THREE.Vector3(); let near = 1;
    for (const x of [-1, 0, 1]) for (const y of [-1, 0, 1]) { corner.set(x * wide / 2, y * tall / 2, -FLOATS_AT).applyQuaternion(camera.quaternion); const far = corner.length(); near = Math.min(near, (this.hit(camera.position, corner.normalize(), far + .2) - .08) / far); }
    near = Math.max(.12, near); g.add(letters); if (dust) g.add(dust); letters.renderOrder = 21; if (dust) dust.renderOrder = 20;
    g.position.copy(camera.position).addScaledVector(look, FLOATS_AT * near); g.quaternion.copy(camera.quaternion); g.scale.setScalar(tall * near); this.scene.add(g);
    const place = stays ? this.wall(player, d) : null, words = verse[0].split(' ').length, writes = this.calm ? .8 : 1.7 + d.rows * .45, reads = 1.5 + words * .24 + (all ? 2.5 : 0);
    if (!all && !this.said.includes(verse)) this.said.push(verse);
    this.now = { verse, d, g, letters, dust, place, t: 0, writes, reads, leaves: place ? 1.3 : 1.1, then, from: { p: g.position.clone(), q: g.quaternion.clone(), s: g.scale.x }, carved: null, around: all ? this.around(near) : [], sky: all ? this.sky() : null };
    if (place) { const m = new THREE.Matrix4().makeBasis(place.side, new THREE.Vector3(0, 1, 0), place.n); this.now.to = { p: place.at.clone().addScaledVector(place.n, .02), q: new THREE.Quaternion().setFromRotationMatrix(m), s: place.tall }; }
  }
  /** On the last night all the verses he said come back, small, and rise around the last one like stars. */
  around(near) {
    return this.said.filter(v => v !== SHEMA).slice(-10).map((v, i, list) => {
      const d = VerseSight.burning(v), o = this.letters(d), turn = Math.PI * 2 * (i + .5) / list.length, tall = .1 * VerseSight.lines(v).length + .06; o.renderOrder = 19; o.scale.setScalar(tall * near); o.material.uniforms.k.value = 1.5; o.material.uniforms.fade.value = 0;
      o.userData = { x: Math.cos(turn) * 1.75, y: Math.sin(turn) * .95, near, wait: 1.2 + i * .25, d }; o.quaternion.copy(this.camera.quaternion); this.scene.add(o); return o;
    });
  }
  /** The first stars he sees. */
  sky() {
    const n = 1100, at = new Float32Array(n * 3), col = new Float32Array(n * 3), g = new THREE.BufferGeometry(); for (let i = 0; i < n; i++) { const turn = Math.random() * 6.283, up = -.15 + Math.random() * 1.15, r = Math.sqrt(1 - Math.min(1, up * up)), b = .4 + Math.random() ** 4 * .6; at.set([Math.cos(turn) * r * 90, up * 90, Math.sin(turn) * r * 90], i * 3); col.set([b * .92, b * .95, b], i * 3); }
    g.setAttribute('position', new THREE.BufferAttribute(at, 3)); g.setAttribute('color', new THREE.BufferAttribute(col, 3)); const o = new THREE.Points(g, new THREE.PointsMaterial({ size: 2.6, sizeAttenuation: false, vertexColors: true, transparent: true, opacity: 0, depthWrite: false, fog: false, map: softDot(), toneMapped: false })); o.position.copy(this.camera.position); o.frustumCulled = false; this.scene.add(o); return o;
  }
  /** How far the world is gone, 0 to 1. */
  get deep() { const n = this.now; if (!n) return 0; const end = n.writes + n.reads + n.leaves; return Math.max(0, Math.min(1, n.t / .5, (end + .3 - n.t) / .8)); }
  /** Goes to the end of the reading, when he does not want to wait. */
  hurry() { const n = this.now; if (n && n.t > n.writes * .8) n.t = Math.max(n.t, n.writes + n.reads); }

  step(dt, clock, player) {
    const shine = .82 + .18 * Math.sin(clock * 1.4), near = this.carved.map(o => [Math.hypot(o.at.x - player.x, o.at.z - player.z), o]).sort((a, b) => a[0] - b[0])[0];
    this.carved.forEach((o, i) => { o.hot = Math.max(0, (o.hot ?? 0) - dt / 2.2); o.mesh.material.color.setScalar((this.calm ? .9 : .82 + .14 * Math.sin(clock * 1.3 + i * 2)) + o.hot * 1.1); });
    for (const o of this.days.children) { o.material.color.setScalar((.3 + .6 * UNI.uPow.value) * o.userData.tone); o.material.opacity = this.now ? .22 : 1; }   // the marks step back while a verse is in the air
    const n = this.now;
    if (!n) { this.light.intensity = near && near[0] < 7 ? .5 * (this.calm ? 1 : shine) : 0; this.light.distance = 3.2; if (near) this.light.position.copy(near[1].at); return; }
    n.t += dt; const smooth = k => { k = Math.max(0, Math.min(1, k)); return k * k * (3 - 2 * k); }, k = Math.min(1, n.t / n.writes), out = (n.t - n.writes - n.reads) / n.leaves, e = smooth(out), u = n.letters.material.uniforms;
    u.k.value = this.calm ? 1.5 : k * 1.1; u.t.value = n.t; u.fade.value = (this.calm ? smooth(k) : 1) * (n.to ? 1 - smooth((out - .75) / .25) : 1 - e);
    if (n.dust) { const v = n.dust.material.uniforms; v.k.value = k * 1.1; v.t.value = n.t; v.size.value = 15 * n.from.s / .5 * innerHeight / 850; v.fade.value = n.to ? 1 - smooth((out - .6) / .4) : 1 - e; }
    if (n.to && out > 0) { n.g.position.lerpVectors(n.from.p, n.to.p, e); n.g.quaternion.copy(n.from.q).slerp(n.to.q, e); n.g.scale.setScalar(n.from.s + (n.to.s - n.from.s) * e); } else if (!this.calm) { n.g.position.copy(n.from.p); n.g.position.y += (Math.sin(n.t * .9) * .018 + (n.to ? 0 : Math.max(0, out) * .25)) * n.from.s; }
    for (const o of n.around) { const q = o.userData, rise = this.calm ? 0 : (n.t - q.wait) * .035; o.position.set(q.x, q.y + rise, -FLOATS_AT * 1.05).multiplyScalar(q.near).applyQuaternion(this.camera.quaternion).add(this.camera.position); o.material.uniforms.t.value = n.t; o.material.uniforms.fade.value = .5 * smooth((n.t - q.wait) / 1.5) * (1 - e); }
    if (n.sky) n.sky.material.opacity = smooth(n.t / 3);
    this.light.position.copy(n.g.position).lerp(this.camera.position, .25); this.light.distance = 6; this.light.intensity = 1.5 * smooth(k) * (1 - e * .6);
    if (n.to && !n.carved && out > .7) { n.carved = this.carve(n.verse, n.place); n.carved.hot = 1; this.onCarve?.(); }
    if (out >= 1) this.end();
  }
  /** It is over, now or in the middle. The verse stays in the stone in any case. */
  end(quiet) {
    const n = this.now; if (!n) return; this.now = null; if (n.to && !n.carved) this.carve(n.verse, n.place);
    this.scene.remove(n.g, ...n.around); if (n.sky) { this.scene.remove(n.sky); n.sky.material.map.dispose(); } for (const o of [n.letters, n.dust, n.sky, ...n.around]) if (o) { o.geometry.dispose(); o.material.dispose(); } n.d.map.dispose(); n.around.forEach(o => o.userData.d.map.dispose());
    if (!quiet) n.then?.();
  }
}
const FLOATS_AT = 2.2;                         // meters from his eyes. Closer when a wall is closer, and then also smaller
const FAR_WALL = 4.5, CUT_WIDE = 1.25, CUT_TALL = .56, CUT_HEIGHTS = [1.62, 1.02], COUNT_HEIGHT = 1.55, HAND_HEIGHT = 1.02, OLD_BLOOD = .6;   // blood that dried long ago is dark
const VERSE_HOLDS = 1.8;                       // meters: this close to a verse in the stone the hope does not fall
