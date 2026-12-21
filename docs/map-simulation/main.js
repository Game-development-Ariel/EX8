// The page: the two views, the player, the guards' bodies and the buttons.
{
  const $ = id => document.getElementById(id), calm = matchMedia('(prefers-reduced-motion: reduce)').matches;
  const canvas = $('view'), renderer = new THREE.WebGLRenderer({ canvas, antialias: true });
  renderer.setPixelRatio(Math.min(devicePixelRatio, 1.5)); renderer.outputEncoding = THREE.sRGBEncoding; renderer.toneMapping = THREE.ACESFilmicToneMapping;
  renderer.localClippingEnabled = true; renderer.shadowMap.enabled = true;
  const scene = new THREE.Scene(); scene.background = new THREE.Color(0x0c0a09); scene.fog = new THREE.FogExp2(0x0c0a09, 0);
  const camera = new THREE.PerspectiveCamera(70, 1, 0.05, 220); camera.rotation.order = 'YXZ';
  const own = new THREE.PointLight(0xffd9b0, 0.35, 5, 2); scene.add(own);
  const COLORS = ['#ff9d3c', '#58c4dd', '#e8637a'], EYE = 1.6, CRAWL = 0.75, WALK = 2.6;

  let map, world, guards = [], bodies = [], isTop = true, isNew = true, day = 23, speed = 1, showTrails = true, story = null, plugs = {}, props = {}, time = 0, noteLeft = 0, pan = { x: 0, z: 0, zoom: 1 };
  const player = { x: 0, z: 0, yaw: 0, pitch: 0, eye: EYE, visible: false, safe: 0 }, keys = {};
  const sim = { player, get guards() { return guards; }, cause: '',
    spotted(g) { if (touring) return; note(`${g.def.n} ראה אותך ורץ אליך! גם התא לא יעזור עכשיו.`); story?.seenOutside(`${g.def.n} ראה אותך בחוץ`); const other = guards.find(o => o !== g && !o.errand && o.mode === 'routine' && !(o.sitting > .5 && o.act?.pose === 'lie')); if (story) other?.send({ check: true, run: true, t: [8, 5], face: Math.PI / 2, sec: 5, way: 'רץ לחסום את הדרך לתא', say: 'חוסם את הדרך לתא', done() {} }); guards.forEach(o => { if (o !== g) o.alarm = Math.max(o.alarm, .6); }); },
    caught(g, why, stay) { if (!story || story.ended || touring) return; stay ??= areaAt(map, toTile(player.x), toTile(player.z)) === 'cell'; note(`${why ?? `${sim.cause}${g.def.n} ראה אותך ותפס אותך.`} ${stay ? '' : 'חזרת לתא. '}${story.lose()}`, 9); sim.cause = ''; lampOn = false; guards.forEach(o => { o.suspicion = 0; o.alarm = Math.max(o.alarm, .4); o.sure = false; if (o.mode === 'chase' || o.mode === 'check') { o.mode = 'routine'; o.act = null; } }); sendToCell(); },
    lostHim: g => story && !touring ? !!story.hunt(g, `${g.def.n} ראה אותך בחוץ`) : false,
    halfSeen(g) { if (story && !touring && !story.ended) story.lookIn(g); },
    lampOn: () => lit && lampOn && (!story?.rules.battery || story.battery > 0),
    bite(kind) { if (!audio || !sound) return; const a = new Audio(SOUNDS[kind]); a.volume = .7; a.play().catch(() => {}); },
    blast() { shake = calm ? 0 : 1; rumble(); },
    returned(s) { props[s.id] ??= makeProp(s.prop); },
    closed(t) { plugs[t.join()] ??= makePlug(t); }, 
    wrote() { scene.remove(props.sack); props.sack = makeProp(['sack', SACK[0] + .3, .12, SACK[1] + .05, 'חטוף']); },
    note: (t, sec) => note(t, sec),
    opened(key) { const g = plugs[key]; if (g) scene.remove(g); delete plugs[key]; if (key === '4,8') map.rooms.forEach(q => { q.shut = false; lock(q); }); },
    taken(s) { if (props[s.id]) { scene.remove(props[s.id]); delete props[s.id]; } if (s.id === 'build') lit = true; },
    ended(d) { $('endtext').textContent = d.end; $('endtitle').textContent = d.title; $('next').textContent = day === 23 ? 'ליום 140' : day === 140 ? 'ללילה' : 'להתחיל מההתחלה'; $('end').hidden = false; $('end').classList.toggle('sky', day === 738); if (document.pointerLockElement) document.exitPointerLock(); } };
  let shake = 0, lit = false, lampOn = false, touring = false, playing = null;
  const lock = q => { for (const b of [q.el, q.chip]) if (b) b.disabled = !!q.shut; };

  // ---- the things of the story: stones and earth that block a way, and things to take
  const solid = (color, tex, glow = .12) => { const mt = new THREE.MeshPhongMaterial({ color, shininess: 8 }); if (tex) mt.map = mt.emissiveMap = texture(tex); mt.emissive.set(0xffffff).multiplyScalar(glow); return mt; };
  function makePlug([x, y]) {
    const g = new THREE.Group(), h = heightAt(map, x, y), inCell = y === 8; g.position.set(x * TILE, 0, y * TILE);
    const back = new THREE.Mesh(new THREE.BoxGeometry(TILE, h, inCell ? TILE - .3 : TILE), solid(0xc9a880, 'Earth', .1)); back.position.set(0, h / 2, inCell ? .15 : 0); g.add(back);
    if (inCell) for (let i = 0; i < 16; i++) { const s = new THREE.Mesh(new THREE.DodecahedronGeometry(.19 + (i % 3) * .035, 0), solid(0xe0c8a8, 'Earth', .42)); s.position.set(-.54 + (i % 4) * .36, .15 + Math.floor(i / 4) * .29, -TILE / 2 + .02 + (i % 2) * .08); s.rotation.set(i, i * 2, i * 3); s.userData.stone = true; g.add(s); }
    if (y === 27) for (let i = 0; i < 4; i++) { const w = new THREE.Mesh(new THREE.CylinderGeometry(.07, .1, 1.7, 7), solid(0x9a6f45, 'Wood', .3)); w.position.set(0, .3 + i * .22, -.72); w.rotation.set(.1, 0, 1.3 + (i % 2) * .5); g.add(w); }
    scene.add(g); return g;
  }
  // The bread and the bottle, the same on the floor, in the box and in the hand. glow is how much they are seen in the dark.
  const lump = (color, glow) => new THREE.MeshPhongMaterial({ color, emissive: new THREE.Color(color).multiplyScalar(glow), shininess: 30 });
  function loaf(glow) {   // a long loaf: a brown crust, and slanted cuts with the light inside of the bread showing
    const g = new THREE.Group(), mt = lump(0x9a5a22, glow), body = new THREE.Mesh(new THREE.SphereGeometry(.06, 20, 14), mt); mt.shininess = 4; body.scale.set(2, .8, 1); body.position.y = .045; g.add(body);
    for (const x of [-.066, -.022, .022, .066]) { const cut = new THREE.Mesh(new THREE.SphereGeometry(.03, 10, 6), lump(0xe3b877, glow)); cut.scale.set(.32, .14, 1.05); cut.position.set(x, .045 + .047 * Math.sqrt(1 - (x / .12) ** 2), 0); cut.rotation.set(0, .55, -x * 4, 'YXZ'); g.add(cut); }
    return g;
  }
  function bottle(glow) { const g = new THREE.Group(), part = (a, b, h, y, color) => { const o = new THREE.Mesh(new THREE.CylinderGeometry(a, b, h, 14), lump(color, glow)); o.position.y = y; g.add(o); }; part(.043, .043, .2, 0, 0x7fc4e0); part(.02, .043, .05, .125, 0x9ad4ea); part(.021, .021, .03, .165, 0xf2eee2); part(.044, .044, .06, .01, 0xe9edf0); return g; }
  function makeProp([kind, x, h, y, word]) {
    const g = new THREE.Group(), add = (geo, color, px = 0, py = 0, pz = 0, rx = 0, rz = 0, glow = .35) => { const o = new THREE.Mesh(geo, new THREE.MeshPhongMaterial({ color, emissive: new THREE.Color(color).multiplyScalar(glow), shininess: 50 })); o.position.set(px, py, pz); o.rotation.set(rx, 0, rz); g.add(o); };
    g.position.set(x * TILE, h, y * TILE);
    if (kind === 'sack') {   // the white sandbag stands against the others, facing the room. The word is drawn on it after he writes it
      const c = document.createElement('canvas'); c.width = 256; c.height = 160; const q = c.getContext('2d'); q.fillStyle = '#d9d3c2'; q.fillRect(0, 0, 256, 160);
      for (let i = 0; i < 256; i += 4) { q.fillStyle = i % 8 ? '#cdc6b4' : '#e2dccd'; q.fillRect(i, 0, 1, 160); } if (word) { q.fillStyle = '#2a1c14'; q.font = 'bold 84px "Arial Hebrew",Arial'; q.textAlign = 'center'; q.direction = 'rtl'; q.fillText(word, 128, 108); }
      const map2 = new THREE.CanvasTexture(c), mt = new THREE.MeshPhongMaterial({ map: map2, emissiveMap: map2, emissive: 0x6a6a6a, shininess: 2 }), plain = new THREE.MeshPhongMaterial({ color: 0xd9d3c2, emissive: 0x3a3832 });
      const o = new THREE.Mesh(new THREE.BoxGeometry(.95, .6, .34), [plain, plain, plain, plain, mt, plain]); o.position.y = .36; o.rotation.set(-.12, -Math.PI / 2, 0, 'YXZ'); g.add(o);
    }
    if (kind === 'bread') g.add(loaf(.35)); if (kind === 'water') { const b = bottle(.35); b.position.y = .14; g.add(b); }
    if (kind === 'spoon') { add(new THREE.BoxGeometry(.7, .6, .45), 0x7d6040, 0, -.33, 0, 0, 0, .15); add(new THREE.CylinderGeometry(.014, .014, .26, 8), 0xe8eef2, 0, .02, 0, 0, Math.PI / 2, .6); const o = new THREE.Mesh(new THREE.SphereGeometry(.055, 12, 8), g.children[1].material); o.scale.set(1.3, .35, .9); o.position.set(-.18, .02, 0); g.add(o); }
    if (kind === 'cable') for (let i = 0; i < 3; i++) add(new THREE.TorusGeometry(.17 - i * .03, .022, 7, 22), 0xe0502a, 0, .03 + i * .04, 0, Math.PI / 2, 0, .45);
    if (kind === 'bulb') { add(new THREE.BoxGeometry(.5, .68, .5), 0x7d6040, 0, -.38, 0, 0, 0, .15); add(new THREE.SphereGeometry(.075, 14, 10), 0xfff0c0, 0, .12, 0, 0, 0, .7); add(new THREE.CylinderGeometry(.035, .035, .08, 10), 0x9a9a9a, 0, .01, 0); }
    scene.add(g); return g;
  }
  /** What is not a must: the food, and the word on the sack. */
  function extras() {
    const line = (text, why, did) => { const li = document.createElement('li'), b = document.createElement('b'), i = document.createElement('span'); li.className = did ? 'did' : ''; b.textContent = 'רשות: ' + text; i.textContent = why; li.append(b); if (!did) li.append(i); return li; }, out = [];
    if (day > 23) out.push(line(`למצוא לחם ומים (${story.meals.filter(m => m.taken).length} מתוך ${story.meals.length})`, 'רעב מפיל את התקווה פי שניים מהר. יש לחם במחסן, ומים בעוד מקום אחד. אפשר לשמור בקופסה שבתא.', story.meals.every(m => m.taken)));
    if (day === 738) out.push(line('לכתוב ״חטוף״ על השק הלבן', 'הוא בחלק שקרס. שיידעו שאני כאן.', story.wrote));
    return out;
  }
  function showStory() {
    $('story').hidden = !story; if (!story) return; const open = story.open();
    $('storytitle').textContent = story.day.title;
    $('tasks').replaceChildren(...story.day.steps.filter(q => story.done.has(q.id) || open.includes(q)).map(q => { const li = document.createElement('li'), b = document.createElement('b'), i = document.createElement('span'), did = story.done.has(q.id); li.className = did ? 'did' : ''; b.textContent = q.text + (story.carried.includes(q.id) || story.bag.some(m => m.id === q.id) ? ' (עליך, להביא לתא)' : '') + (q.dig && !did ? ` (${story.dug} מתוך ${q.dig})` : ''); i.textContent = q.why; li.append(b); if (!did) li.append(i); return li; }), ...extras());
  }

  // ---- a guard's body
  function makeBody(index) {
    const g = new THREE.Group(), mats = [], mesh = (geo, color, x, y, z, parent = g) => { const mt = new THREE.MeshPhongMaterial({ color, shininess: 6 }); mt.userData.c = new THREE.Color(color); mats.push(mt); const o = new THREE.Mesh(geo, mt); o.position.set(x, y, z); o.castShadow = true; parent.add(o); return o; };
    const cyl = (a, b, h) => new THREE.CylinderGeometry(a, b, h, 10), box = (a, b, c) => new THREE.BoxGeometry(a, b, c);
    mesh(cyl(.2, .17, .62), 0x343a30, 0, 1.12, 0).scale.z = .7; mesh(box(.4, .42, .3), 0x20241d, 0, 1.17, 0);
    for (const x of [-.12, 0, .12]) mesh(box(.09, .14, .06), 0x2c3227, x, 1.02, -.17);
    const head = new THREE.Group(); head.position.set(0, 1.58, 0); g.add(head);
    mesh(new THREE.SphereGeometry(.125, 14, 10), 0x16171a, 0, 0, 0, head); mesh(cyl(.13, .13, .055), 0x1d6b3a, 0, .045, 0, head); mesh(box(.15, .035, .02), 0x9c7355, 0, .0, -.118, head);
    const limb = (x, y, len, r, color) => { const p = new THREE.Group(); p.position.set(x, y, 0); g.add(p); mesh(cyl(r, r * .8, len), color, 0, -len / 2, 0, p); return p; };
    const legs = [limb(-.1, .84, .8, .085, 0x2a2e27), limb(.1, .84, .8, .085, 0x2a2e27)]; legs.forEach(l => mesh(box(.11, .08, .24), 0x0e0e0f, 0, -.8, -.04, l));
    const arms = [limb(-.25, 1.38, .56, .055, 0x343a30), limb(.25, 1.38, .56, .055, 0x343a30)]; arms[1].rotation.x = 1.15; arms[0].rotation.x = .75; arms[0].rotation.z = .5;
    const gun = mesh(box(.05, .09, .72), 0x111214, .02, 1.08, -.24); gun.rotation.set(.35, .75, 0);
    const aim = new THREE.Group(); aim.position.set(.2, 1.2, -.42); g.add(aim);
    const spot = new THREE.SpotLight(0xffeccc, 3.4, 13, VIEW_ANGLE, .45, 1.1); spot.castShadow = true; spot.shadow.mapSize.set(512, 512); spot.shadow.bias = -.004; spot.shadow.camera.near = .1;
    spot.target.position.set(0, -.16, -1); aim.add(spot, spot.target);
    const cone = new THREE.Mesh(new THREE.CylinderGeometry(.04, 2.1, 4.6, 24, 1, true), new THREE.ShaderMaterial({ transparent: true, depthWrite: false, side: THREE.DoubleSide, blending: THREE.AdditiveBlending, vertexShader: 'varying float k;void main(){k=uv.y;gl_Position=projectionMatrix*modelViewMatrix*vec4(position,1.);}', fragmentShader: 'varying float k;void main(){gl_FragColor=vec4(1.,.9,.7,pow(k,2.6)*.16);}' }));
    cone.rotation.x = Math.PI / 2 - .12; cone.position.set(0, -.27, -2.3); aim.add(cone);
    const lens = new THREE.Mesh(new THREE.SphereGeometry(.035, 8, 6), new THREE.MeshBasicMaterial({ color: 0xfff2d8 })); aim.add(lens);
    const ring = new THREE.Mesh(new THREE.RingGeometry(.42, .52, 32), new THREE.MeshBasicMaterial({ color: COLORS[index], transparent: true, opacity: .9 })); ring.rotation.x = -Math.PI / 2; ring.position.y = .05; g.add(ring);
    const line = new THREE.Line(new THREE.BufferGeometry(), new THREE.LineBasicMaterial({ color: COLORS[index], transparent: true, opacity: .55, depthTest: false })); line.frustumCulled = false;
    line.geometry.setAttribute('position', new THREE.BufferAttribute(new Float32Array(400 * 3), 3));
    const tag = document.createElement('div'); tag.className = 'tag'; tag.style.setProperty('--c', COLORS[index]); tag.innerHTML = '<b></b><span></span>'; $('labels').append(tag);
    scene.add(g, line);
    const ember = new THREE.Mesh(new THREE.SphereGeometry(.016, 6, 5), new THREE.MeshBasicMaterial({ color: 0xff7a2a })); ember.position.set(0, -.6, -.05); arms[0].add(ember); g.rotation.order = 'YXZ';
    return { g, head, legs, arms, aim, mats, ring, line, tag, spot, cone, lens, gun, ember };
  }
  function drawBody(b, g) {
    b.g.position.set(g.x, Math.abs(Math.sin(g.step * 3.4)) * .025, g.z); b.g.rotation.set(0, -g.yaw, 0); const gaze = g.look + g.lead; b.head.rotation.y = -gaze; b.aim.rotation.y = -gaze;
    const s = Math.sin(g.step * 3.4) * (g.moving ? .5 : 0); b.legs[0].rotation.x = s; b.legs[1].rotation.x = -s; b.arms[0].rotation.x = .75 + s * .15;
    // Poses: he breathes, sits, sleeps, smokes and moves his hand when he talks. When he rests, his flashlight is off.
    const k = g.sitting, pose = g.act?.pose, breath = calm ? 0 : Math.sin(g.clock * 1.7) * .02; b.head.rotation.x = breath; b.head.rotation.z = g.say === 'נעצר ומקשיב' || (g.arrived && pose === 'listen') ? .22 : 0;
    if (k > .01 && g.act?.seat) {
      const [sx, sz] = g.act.seat; b.g.position.x += (sx * TILE - g.x) * k; b.g.position.z += (sz * TILE - g.z) * k;
      if (pose === 'lie') { b.g.rotation.x = Math.PI / 2 * k; b.g.position.y = .3 * k; b.g.position.x += .75 * k; b.arms[0].rotation.x = .1; b.arms[1].rotation.x = .1; }
      else { b.g.position.y = -.36 * k; b.legs[0].rotation.x = b.legs[1].rotation.x = 1.45 * k; b.arms[0].rotation.x = .75 + (pose === 'sit' && Math.sin(g.clock * .7) > .75 ? 1.1 : 0); }
    }
    if (!(k > .01 && pose === 'lie')) b.arms[1].rotation.x = 1.15;
    const lit2 = k < .5; b.spot.intensity = lit2 ? 3.4 : 0; b.cone.visible = b.lens.visible = b.gun.visible = lit2;
    const smokes = g.mode === 'routine' && g.arrived && pose === 'smoke'; b.ember.visible = smokes; if (smokes && Math.sin(g.clock * .9) > .2) b.arms[0].rotation.x = 2.3;
    if (g.chat > 0) { b.arms[0].rotation.x = 1.2 + Math.sin(g.clock * 5 + g.index * 2) * .45; b.head.rotation.x = Math.sin(g.clock * 3 + g.index) * .1; }
    world.light(new THREE.Vector3(g.x, 1.2, g.z), cA, cB); const lit = (isNew ? .9 : .45) * (isTop ? 1.8 : 1) * Math.max(.15, UNI.uPow.value);
    for (const mt of b.mats) mt.emissive.setRGB((cA.r + cB.r + .02) * mt.userData.c.r * lit, (cA.g + cB.g + .02) * mt.userData.c.g * lit, (cA.b + cB.b + .025) * mt.userData.c.b * lit);
    b.ring.visible = isTop; b.line.visible = isTop && showTrails;
    if (b.line.visible) { const a = b.line.geometry.attributes.position; g.trail.forEach((p, i) => a.setXYZ(i, p.x, .12, p.z)); b.line.geometry.setDrawRange(0, g.trail.length); a.needsUpdate = true; }
  }
  const cA = new THREE.Color(), cB = new THREE.Color();

  // ---- the blanket that hides the shaft, and a small crate that holds it down
  const cover = new THREE.Group(), blanket = new THREE.Mesh(new THREE.PlaneGeometry(1.4, 1.26, 28, 4), solid(0x8d95a5, 'Cloth', .3)), foot = new THREE.Mesh(new THREE.BoxGeometry(.5, .32, .3), solid(0x9a7650, 'Wood', .3)); { const a = blanket.geometry.attributes.position; for (let i = 0; i < a.count; i++) a.setZ(i, Math.sin(a.getX(i) * 17) * .025 * (1 - a.getY(i))); blanket.geometry.computeVertexNormals(); }
  blanket.material.side = THREE.DoubleSide; cover.add(blanket, foot); cover.position.set(4 * TILE, 0, 7.38 * TILE); cover.rotation.y = Math.PI; scene.add(cover); let drawn = 0;

  // ---- the security camera
  const cam = new THREE.Group(); { const m = new THREE.MeshPhongMaterial({ color: 0x9aa3a6, emissive: 0x15181a }); cam.add(new THREE.Mesh(new THREE.BoxGeometry(.16, .14, .34), m)); const led = new THREE.Mesh(new THREE.SphereGeometry(.03, 8, 6), new THREE.MeshBasicMaterial({ color: 0xff2a1a })); led.position.set(.05, .09, -.17); cam.add(led); }
  const camCone = new THREE.Mesh(new THREE.CylinderGeometry(.03, 1.5, 5, 24, 1, true), new THREE.MeshBasicMaterial({ color: 0xff5a44, transparent: true, opacity: .07, blending: THREE.AdditiveBlending, depthWrite: false, side: THREE.DoubleSide })); camCone.rotation.x = Math.PI / 2; camCone.position.z = -2.5; cam.add(camCone); cam.rotation.order = 'YXZ'; scene.add(cam);
  let camAlarm = 0, camSees = 0;

  // ---- loading a map
  function load() {
    if (world) { scene.remove(world.group); world.group.traverse(o => { o.geometry?.dispose(); if (o.material && o.material !== capMaterial) o.material.dispose(); }); }
    for (const b of bodies) { scene.remove(b.g, b.line); b.tag.remove(); }
    map = isNew ? newMap(day) : todayMap(); world = buildWorld(map); scene.add(world.group);
    guards = map.guards.map((d, i) => new Guard(map, d, i)); bodies = guards.map((g, i) => makeBody(i));
    for (const q of [...Object.values(plugs), ...Object.values(props)]) scene.remove(q); plugs = {}; props = {}; $('end').hidden = true; lit = day === 738; camAlarm = 0; camSees = 0; sim.cause = ''; lampOn = false; touring = false; playing = null;
    story = isNew ? new Story(map, sim) : null; for (const t of map.plugs) plugs[t.join()] = makePlug(t); if (story) for (const q of story.day.steps) if (q.prop) props[q.id] = makeProp(q.prop); if (story) for (const q of story.meals) if (!q.step) props[q.id] = makeProp(q.prop); if (day === 738 && story) props.sack = makeProp(['sack', SACK[0] + .3, .12, SACK[1] + .05]); pan = { x: 0, z: 0, zoom: 1 };
    // Let the guards live for four minutes first, so the page opens on a tunnel in motion, with trails.
    const was = player.visible; player.visible = false; for (let i = 0; i < 2400; i++) guards.forEach(g => g.update(.1, sim)); player.visible = was;
    $('labels').querySelectorAll('.room').forEach(e => e.remove());
    map.rooms.forEach(r => { const b = document.createElement('button'); b.className = 'room'; b.textContent = r.n; b.onclick = () => enter(r); $('labels').append(b); r.el = b; });
    map.extra.forEach(r => { const b = document.createElement('div'); b.className = 'room small'; b.textContent = r.n; $('labels').append(b); r.el = b; });
    $('rooms').replaceChildren(...map.rooms.map(r => { const b = document.createElement('button'); b.textContent = r.n; b.onclick = () => enter(r); r.chip = b; return b; }));
    map.rooms.forEach(q => { q.shut = isNew && day === 23 && q.n === 'החלק שקרס'; lock(q); });
    $('size').textContent = `${world.tiles} משבצות · ${guards.length} שומרים`;
    $('days').hidden = !isNew; $('play').hidden = !isNew;
    noteLeft = 0; shown = null; $('tips').hidden = !isNew;
    sendToCell(); view(isTop); if (story && !isTop) { playing = { x: player.x, z: player.z, yaw: player.yaw }; note(story.day.opening, 9); } window.simReady = true;
  }
  const sendToCell = () => { Object.assign(player, { x: map.start[0] * TILE, z: map.start[1] * TILE, yaw: 1.57, pitch: 0, safe: 3, eye: EYE }); };
  // A room button is a tour: nobody catches him and the story waits. The play button goes back to where he was.
  function enter(r) { if (!touring && playing) playing = { x: player.x, z: player.z, yaw: player.yaw, pitch: 0 }; touring = true; Object.assign(player, { x: r.view[0] * TILE, z: r.view[1] * TILE, yaw: r.view[2], pitch: r.pitch ?? 0, safe: 4 }); view(false); note('סיור · ' + r.n + (r.text ? ': ' + r.text : '')); }
  function view(top) {
    isTop = top; player.visible = !top; CUT.constant = top ? CUT_HEIGHT : 100; world.ceilings.visible = !top; world.caps.visible = top; world.motes.visible = !top; world.moving.forEach(o => o.topHide.visible = !top);
    scene.fog.density = top ? 0 : .035; UNI.uGain.value = isNew ? (top ? 4.2 : 2.7) : (top ? 2.2 : 1.2); own.visible = true; document.body.classList.toggle('inside', !top); document.body.classList.toggle('playing', !top && !touring && isNew);
    press('views', top ? 'top' : 'in'); if (top && document.pointerLockElement) document.exitPointerLock();
  }
  const press = (id, v) => $(id).querySelectorAll('button').forEach(b => b.setAttribute('aria-pressed', b.dataset.v === v));
  function note(t, sec = 5) { $('note').textContent = t; $('note').classList.add('on'); noteLeft = sec; }
  function noise(x, z, range = HEAR_RANGE, text = 'רעש! השומרים שקרובים באים לבדוק.') { note(text); guards.forEach(g => { if (Math.hypot(g.x - x, g.z - z) < range) g.hear(x, z, 'מה זה היה?'); }); ping.userData.r = range; ping.position.set(x, .1, z); ping.userData.t = 0; }
  const ping = new THREE.Mesh(new THREE.RingGeometry(.9, 1, 48), new THREE.MeshBasicMaterial({ color: 0xffffff, transparent: true, side: THREE.DoubleSide, depthTest: false })); ping.rotation.x = -Math.PI / 2; ping.userData.t = 9; scene.add(ping);

  // ---- buttons and keys
  const choose = (id, fn) => $(id).addEventListener('click', e => { const v = e.target.closest('button')?.dataset.v; if (v) { press(id, v); fn(v); } });
  choose('maps', v => { isNew = v === 'new'; load(); }); choose('views', v => view(v === 'top')); choose('days', v => { day = +v; load(); }); choose('speeds', v => speed = +v);
  $('trails').onclick = () => { showTrails = !showTrails; $('trails').setAttribute('aria-pressed', showTrails); };
  $('sound').onclick = () => { sound = !sound; $('sound').setAttribute('aria-pressed', sound); };
  $('play').onclick = () => { audio ??= window.AudioContext ? new AudioContext() : null; audio?.resume?.(); const back = playing; touring = false; if (back) Object.assign(player, back, { safe: 0 }); else { sendToCell(); player.pitch = -.1; note(story.day.opening, 9); } playing = back ?? { x: player.x, z: player.z, yaw: player.yaw }; view(false); document.activeElement?.blur(); };
  $('next').onclick = () => { day = day === 23 ? 140 : day === 140 ? 738 : 23; press('days', String(day)); load(); $('play').onclick(); };
  addEventListener('keydown', e => { keys[e.code] = true; if (isTop || e.repeat) return; if (e.code === 'Space') e.preventDefault(); if (e.code === 'KeyM') { if (playing && !touring) playing = { x: player.x, z: player.z, yaw: player.yaw }; view(true); if (playing) note('המשחק מחכה לך: גם השומרים עצרו. בחירת יום מתחילה אותו מחדש.', 7); } if (e.code === 'KeyF' && lit) { lampOn = !lampOn; if (lampOn && !sim.lampOn()) note('הסוללה נגמרה. אפשר לחפור גם בחושך, לאט פי שלושה.'); } });
  addEventListener('keyup', e => keys[e.code] = false); addEventListener('blur', () => { for (const k in keys) keys[k] = false; });
  let drag = null, moved = 0;
  canvas.addEventListener('pointerdown', e => { drag = { x: e.clientX, y: e.clientY }; moved = 0; canvas.setPointerCapture(e.pointerId); });
  canvas.addEventListener('pointermove', e => {
    if (document.pointerLockElement === canvas) return turn(e.movementX, e.movementY);
    if (!drag) return; const dx = e.clientX - drag.x, dy = e.clientY - drag.y; drag = { x: e.clientX, y: e.clientY }; moved += Math.abs(dx) + Math.abs(dy);
    if (isTop) { const k = .05 / pan.zoom; pan.x -= dx * k; pan.z -= dy * k; } else turn(-dx * 1.6, -dy * 1.6);
  });
  canvas.addEventListener('pointerup', e => {
    drag = null; if (moved > 6 || document.pointerLockElement) return;
    if (!isTop) { canvas.requestPointerLock?.()?.catch?.(() => {}); return; }
    if (!isNew) return; // a click on the floor in the view from above makes a noise there
    const r = canvas.getBoundingClientRect(), ray = new THREE.Raycaster(); ray.setFromCamera({ x: (e.clientX - r.left) / r.width * 2 - 1, y: 1 - (e.clientY - r.top) / r.height * 2 }, camera);
    const p = ray.ray.intersectPlane(new THREE.Plane(new THREE.Vector3(0, 1, 0), 0), new THREE.Vector3()); if (p && canWalk(map, toTile(p.x), toTile(p.z))) noise(p.x, p.z);
  });
  canvas.addEventListener('wheel', e => { if (isTop) { e.preventDefault(); pan.zoom = Math.min(4, Math.max(.8, pan.zoom * Math.exp(-e.deltaY * .0012))); } }, { passive: false });
  const turn = (dx, dy) => { player.yaw += dx * .0024; player.pitch = Math.max(-1.2, Math.min(1.2, player.pitch - dy * .0024)); };

  // ---- every frame
  const LOW_EYE = 0.95, BEND_FROM = 0.95;   // meters: he may enter a low passage only below this height, and starts to bend this far before it
  const isLow = (x, y) => ['shaft', 'dig'].includes(areaAt(map, x, y)) && canWalk(map, x, y);
  /** How far the player is from the closest open low passage, in meters. */
  function toLow() {
    let best = Infinity; const cx = toTile(player.x), cy = toTile(player.z);
    for (let y = cy - 1; y <= cy + 1; y++) for (let x = cx - 1; x <= cx + 1; x++) if (isLow(x, y)) best = Math.min(best, Math.hypot(Math.max(0, Math.abs(player.x - x * TILE) - TILE / 2), Math.max(0, Math.abs(player.z - y * TILE) - TILE / 2)));
    return best;
  }
  function movePlayer(dt) {
    if (keys.ArrowLeft) player.yaw -= dt * 1.8; if (keys.ArrowRight) player.yaw += dt * 1.8;
    const busy = player.working && (story.near ?? story.side)?.hold > 0;
    const f = busy ? 0 : (keys.KeyW || keys.ArrowUp ? 1 : 0) - (keys.KeyS || keys.ArrowDown ? 1 : 0), s = busy ? 0 : (keys.KeyD ? 1 : 0) - (keys.KeyA ? 1 : 0), a = areaAt(map, toTile(player.x), toTile(player.z));
    const low = a === 'shaft' || a === 'dig', v = WALK * (story && !touring ? story.pace() : 1) * (low ? .65 : 1) * dt / (Math.hypot(f, s) || 1), dx = (Math.sin(player.yaw) * f + Math.cos(player.yaw) * s) * v, dz = (-Math.cos(player.yaw) * f + Math.sin(player.yaw) * s) * v, r = .3;
    const free = (x, z) => [[-r, -r], [r, -r], [-r, r], [r, r]].every(([i, j]) => { const a = toTile(x + i), b = toTile(z + j); return canWalk(map, a, b) && !(story && Math.abs(x + i - BOX[0] * TILE) < .34 && Math.abs(z + j - BOX[1] * TILE) < .24) && (player.eye < LOW_EYE || !isLow(a, b)); });
    if (free(player.x + dx, player.z)) player.x += dx; if (free(player.x, player.z + dz)) player.z += dz;
    player.eye += ((toLow() < BEND_FROM ? CRAWL : EYE) - player.eye) * Math.min(1, dt * 10); player.walked = (player.walked ?? 0) + (f || s ? v : 0);
    player.steps = (!!(f || s) || !!player.working) && !low; player.lit = sim.lampOn(); player.hidden = a === 'niche'; player.inCell = a === 'cell'; player.safe -= dt; player.visible = player.safe < 0 && a !== 'niche' && a !== 'shaft' && a !== 'dig' && !story?.near?.dig && (a !== 'cell' || player.working && (story.near ?? story.side)?.noise);   // in the cell he is where he should be, unless he moves the stones. Whoever digs is behind the sandbags
const q = touring ? null : story?.near ?? story?.side, inside = story?.inTunnel();
    $('hint').textContent = touring ? '' : story?.heard > .15 ? (inside ? 'שומר ליד הבור! לעזוב את E ולכבות את האור (F)' : 'שומעים אותך! לעזוב את E') : story?.carries > 2 && !inside ? 'הרעש כבר נשמע רחוק. לעצור לרגע' : story?.steps ? (inside && sim.lampOn() ? 'צעדים מתקרבים. F מכבה את האור' : 'צעדים מתקרבים') : q ? (story.near && story.blockedBy) || (q.hold ? `להחזיק ${q.key ?? 'E'}: ` + q.text + (q.id === 'open' && story.loose() ? '  ·  Q להסתיר בשמיכה' : q.dig && !sim.lampOn() ? '  ·  בחושך זה לוקח פי שלושה. F אור' : '') : q.wait ?? '') : a === 'niche' ? 'מסתור: מהצד לא רואים אותך. אור שפונה ישר פנימה כן יראה' : low ? 'זוחל' : '';
    $('hint').classList.toggle('warn', !!story && (story.heard > .15 || story.steps));
    const did = q ? (q === story.side ? story.sideWork : story.work[q.id] ?? 0) : 0; $('bar').style.width = q?.hold ? Math.min(1, did / q.hold) * 100 + '%' : '0'; $('barbox').hidden = !(did > 0);
    const c = $('check'); c.hidden = !(story?.checksOn || story?.wanted) || touring; const night = day === 738, bare = a === 'cell' && story?.found && !story.covered && !story.sealed; if (night && !story?.wanted && !story?.checking && story?.toCheck >= KEYS_BEFORE) c.hidden = !bare; if (!c.hidden) { c.textContent = story.wanted ? 'ראו אותך בחוץ: שומר בא לתא!' : story.checking ? 'השומר בדרך לתא! להיות שם לפניו' : night ? (story.toCheck < KEYS_BEFORE ? 'מפתחות מצלצלים: שומר עומד לצאת לתא' : '') : `שומר יוצא לבדוק את התא בעוד ${Math.max(0, Math.ceil(story.toCheck))}`; c.classList.toggle('warn', story.checking || story.toCheck < 20); if (bare) { c.textContent += (c.textContent ? ' · ' : '') + 'הפיר גלוי!'; c.classList.add('warn'); } }
  }
  function place(el, x, y, z) { const p = new THREE.Vector3(x, y, z).project(camera), on = p.z < 1 && Math.abs(p.x) < 1.05 && Math.abs(p.y) < 1.05; el.style.display = on ? '' : 'none'; if (on) el.style.transform = `translate(${(p.x + 1) / 2 * canvas.clientWidth}px,${(1 - p.y) / 2 * canvas.clientHeight}px) translate(-50%,-50%)`; }

  /** Hope and food. As hope falls, the dark closes in from the sides, like in the vision. */
  function showBody() {
    const on = !!story && !touring && !isTop; $('body').hidden = !on; $('dark').style.opacity = on ? Math.max(0, Math.min(1, (70 - story.hope) / 60)) : 0; if (!on) return;
    $('hope').style.width = story.hope + '%'; $('food').style.width = story.food + '%';
    $('hopeword').textContent = story.hope >= FAITH ? 'אמונה' : story.hope >= BROKEN ? 'מחזיק מעמד' : story.hope >= DESPAIR ? 'שבור: הולך וחופר לאט' : 'ייאוש: כמעט זוחל';
    $('foodword').textContent = story.food < HUNGRY ? 'רעב: התקווה נופלת מהר' : '';
    const m = story.next(), kept = story.stash.filter(q => q.left > 0).length; $('eat').textContent = story.meal ? (story.meal.m.kind === 'water' ? 'שותה…' : 'אוכל…') : m ? `R ${KIND[m.kind].eat}${story.bag.includes(m) ? '' : ' מהקופסה'}` : kept ? 'יש אוכל בקופסה שבתא' : story.food < HUNGRY ? 'אין אוכל. צריך למצוא' : '';
    $('light').hidden = !lit || !story.rules.battery; $('battery').style.width = story.battery / story.rules.battery * 100 + '%'; $('lightword').textContent = story.battery <= 0 ? 'נגמרה' : sim.lampOn() ? 'דולק' : 'כבוי'; $('food').style.background = story.food < HUNGRY ? '#d8503a' : '';
  }

  // ---- sounds: the steps of a guard who is close, and the keys before a check. Everything heard is also written.
  let audio = null, sound = true; const feet = [];
  function thud(volume) { const o = audio.createOscillator(), v = audio.createGain(), t = audio.currentTime; o.frequency.setValueAtTime(105, t); o.frequency.exponentialRampToValueAtTime(42, t + .1); v.gain.setValueAtTime(volume, t); v.gain.exponentialRampToValueAtTime(.001, t + .13); o.connect(v).connect(audio.destination); o.start(t); o.stop(t + .15); }
  function jingle() { if (!audio || !sound) return; for (let i = 0; i < 9; i++) { const o = audio.createOscillator(), v = audio.createGain(), t = audio.currentTime + i * .13 + Math.random() * .05; o.type = 'triangle'; o.frequency.value = 2600 + Math.random() * 2400; v.gain.setValueAtTime(.05, t); v.gain.exponentialRampToValueAtTime(.0005, t + .16); o.connect(v).connect(audio.destination); o.start(t); o.stop(t + .18); } }
  function rumble() { if (!audio || !sound) return; const t = audio.currentTime, n = audio.sampleRate * 2.4, buf = audio.createBuffer(1, n, audio.sampleRate), d = buf.getChannelData(0); let low = 0; for (let i = 0; i < n; i++) { low += (Math.random() * 2 - 1 - low) * .02; d[i] = low * 6 * Math.exp(-i / n * 4); } const o = audio.createBufferSource(), v = audio.createGain(); o.buffer = buf; v.gain.value = .8; o.connect(v).connect(audio.destination); o.start(t); }
  let hadKeys = false;
  function hear() {
    const keysNow = !!story?.checksOn && !story.checking && story.toCheck < KEYS_BEFORE && !story.ended; if (keysNow && !hadKeys && !isTop && !touring) jingle(); hadKeys = keysNow;
    guards.forEach((g, i) => { const n = Math.floor(g.step * 3.4 / Math.PI), d = Math.hypot(g.x - player.x, g.z - player.z); if (n !== feet[i] && audio && sound && !isTop && g.moving && d < 14) thud(.5 * (1 - d / 14) ** 2 + .01); feet[i] = n; });
  }

  let shown = null;
  /** The day is lost: it starts again from the morning. */
  function again(why) { load(); $('play').onclick(); note(why, 9); }

  // ---- what is in his hand, and the hand that eats, drinks and digs. The places are the game's (MealBuilder.cs, MealInHand.cs)
  scene.add(camera); const hand = new THREE.Group(), things = {}; camera.add(hand); hand.visible = false;
  const HELD = new THREE.Vector3(.24, -.27, -.52), DOWN = new THREE.Vector3(.2, -.62, -.45), AT_MOUTH = { bread: new THREE.Vector3(.05, -.2, -.34), water: new THREE.Vector3(.05, -.06, -.4) }, TURN = { bread: .26, water: 1.83 }, SMALLEST = .45;
  {
    const glow = .16, skin = lump(0x8f684c, glow), cloth = lump(0x56604f, glow), add = (g, geo, m, x, y, z, rx = 0, ry = 0, rz = 0) => { const o = new THREE.Mesh(geo, m); o.position.set(x, y, z); o.rotation.set(rx, ry, rz); g.add(o); return o; };
    // A fist that holds something at the middle of the group: the palm, four fingers, a thumb and a sleeve that goes down.
    const fist = (g, x, y, z) => { const f = new THREE.Group(); f.position.set(x, y, z); add(f, new THREE.SphereGeometry(.05, 16, 12), skin, .012, -.004, .02).scale.set(.95, 1, .75); for (let i = 0; i < 4; i++) add(f, new THREE.CylinderGeometry(.0105, .0105, .06, 8), skin, -.034, .032 - i * .022, 0, 0, 0, 1.4); add(f, new THREE.CylinderGeometry(.012, .012, .06, 8), skin, -.02, .055, .02, 0, 0, 1); add(f, new THREE.CylinderGeometry(.04, .055, .34, 12), cloth, .06, -.17, .12, -.6, 0, .3); g.add(f); };
    const make = (kind, fill, x = .05, y = 0, z = .03) => { const g = new THREE.Group(), inner = new THREE.Group(); fill(inner); g.add(inner); fist(g, x, y, z); g.userData.inner = inner; g.visible = false; hand.add(g); things[kind] = g; };
    make('bread', g => { const l = loaf(glow); l.rotation.y = .35; g.add(l); }, .085, .025, .03); make('water', g => { const b = bottle(glow); b.scale.setScalar(.85); g.add(b); }, .066, -.05, .015);
    make('spoon', g => { add(g, new THREE.CylinderGeometry(.006, .006, .16, 8), lump(0xc9d2d6, glow), -.01, .05, -.05, -.9); const o = add(g, new THREE.SphereGeometry(.03, 12, 8), lump(0xc9d2d6, glow), -.01, .105, -.125); o.scale.set(.6, .3, 1); o.rotation.x = .6; });
    make('cable', g => { for (let i = 0; i < 3; i++) add(g, new THREE.TorusGeometry(.085 - i * .012, .011, 7, 22), lump(0xe0502a, glow), 0, .05 + i * .01, i * .02 - .02, .3); });
    make('bulb', g => { things.glass = add(g, new THREE.SphereGeometry(.036, 14, 10), lump(0xfff0c0, .5), 0, .1, 0); add(g, new THREE.CylinderGeometry(.017, .017, .05, 10), lump(0x9a9a9a, glow), 0, .05, 0); });
  }
  let inHand = null, up = 0;
  /** What he holds now: what he eats, the spoon while he digs, the food, what he took last, and his lamp. */
  function holds() {
    if (story.meal) return story.meal.m.kind; const act = story.near ?? story.side, s = story.day.steps.find(q => q.id === story.carried[story.carried.length - 1]);
    if (player.working && act?.noise) return 'spoon';
    return story.bag[story.bag.length - 1]?.kind ?? s?.prop[0] ?? (lit && lampOn ? 'bulb' : null);
  }
  const smooth = k => k * k * (3 - 2 * k), spot = new THREE.Vector3();
  function showHand(dt) {
    const on = !!story && !isTop && !touring && !story.ended; hand.visible = on; if (!on) return;
    const want = holds(); if (want !== inHand && (up -= dt * 5) <= 0) { up = 0; if (things[inHand]) things[inHand].visible = false; inHand = want; if (things[inHand]) things[inHand].visible = true; } else if (want === inHand) up = Math.min(1, up + dt * 4);
    const t = things[inHand]; if (!t) return; const sway = calm ? 0 : Math.sin((player.walked ?? 0) * 5) * .008; spot.lerpVectors(DOWN, HELD, smooth(up)); spot.y += sway; t.rotation.set(0, 0, 0); let size = 1;
    if (story.meal) {
      const e = story.meal, k = smooth(Math.max(0, Math.min(1, e.part / HAND_MOVES, (1 - e.part) / HAND_MOVES))), push = k * .02 * Math.abs(Math.sin(e.part * (e.count + 1) * Math.PI)); spot.lerp(AT_MOUTH[inHand], k); spot.y += push; spot.z += push; t.rotation.x = TURN[inHand] * k;
    } else if (inHand === 'spoon' && player.working) { const k = (time % .86) / .86, s = k < .35 ? -k / .35 * .5 : k < .5 ? -.5 + (k - .35) / .15 * 1.5 : 1 - (k - .5) / .5; spot.set(.13, -.2, -.3); spot.y -= (1 - smooth(up)) * .3; spot.z -= s * .1; spot.y += s * .04; t.rotation.x = -s * .35; }
    const m = story.meal?.m ?? (inHand === 'bread' && story.bag[story.bag.length - 1]); if (inHand === 'bread' && m) size = SMALLEST + (1 - SMALLEST) * m.left / BITES;
    t.position.copy(spot); t.userData.inner.scale.setScalar(size); if (inHand === 'bulb') things.glass.material.emissive.setScalar(sim.lampOn() ? 1 : .15);
  }

  // ---- the box in the cell: what is kept in it is seen in it, and the lid opens when he is next to it
  const crate = new THREE.Group(), lid = new THREE.Group(), inside = []; {
    const wood = solid(0xa88458, 'Wood', .22), side = (w, h, d, x, y, z, g = crate) => { const o = new THREE.Mesh(new THREE.BoxGeometry(w, h, d), wood); o.position.set(x, y, z); g.add(o); };
    side(.62, .03, .42, 0, .02, 0); for (const z of [-.2, .2]) side(.62, .3, .025, 0, .16, z); for (const x of [-.3, .3]) side(.025, .3, .42, x, .16, 0);
    side(.64, .025, .44, 0, .012, .21, lid); lid.position.set(0, .31, -.21); crate.add(lid);
    for (const [i, x] of [-.15, .13].entries()) { const o = i ? bottle(.35) : loaf(.35); o.position.set(x, i ? .19 : .1, 0); if (i) o.rotation.z = .25; crate.add(o); inside.push([i ? 'water' : 'bread', o]); }
    crate.position.set(BOX[0] * TILE, 0, BOX[1] * TILE); scene.add(crate);
  }
  let lidUp = 0;
  function showBox(dt) {
    crate.visible = !!story; if (!story) return; lidUp += ((story.atBox() && !isTop ? 1 : 0) - lidUp) * Math.min(1, dt * 5); lid.rotation.x = -1.9 * lidUp;
    for (const [kind, o] of inside) { const m = story.stash.find(q => q.kind === kind && q.left > 0); o.visible = !!m && story.meal?.m !== m; if (m && kind === 'bread') o.scale.setScalar(SMALLEST + (1 - SMALLEST) * m.left / BITES); }
  }
  function frame(dt, quick) {
    const w = canvas.clientWidth, h = canvas.clientHeight; if (canvas.width !== Math.floor(w * renderer.getPixelRatio()) || canvas.height !== Math.floor(h * renderer.getPixelRatio())) renderer.setSize(w, h, false);
    camera.aspect = w / h; time += dt;
    if (!(playing && (isTop || touring))) for (let left = dt * (isTop ? speed : 1); left > 0; left -= .05) guards.forEach(g => g.update(Math.min(left, .05), sim));
    if (!isTop && !story?.ended) { if (touring) player.safe = 9; movePlayer(dt); if (!touring) story?.update(dt, !!keys.KeyE, !!keys.KeyQ, !!keys.KeyR); if (!touring && story && sim.lampOn() && !story.burn(dt)) note('הסוללה נגמרה.'); if (story?.lost) return again(story.lost); }
    cover.visible = !!story && (story.found || story.covered); drawn += ((story?.covered ? 0 : 1) - drawn) * Math.min(1, dt * 6); blanket.scale.x = 1 - .74 * drawn; blanket.position.set(-.53 * drawn, .67, 0); foot.position.set(-.55 * drawn, .16, .2);
    if (plugs['4,8']) { const k = story.sealed ? story.sideWork / SECONDS_TO_REOPEN : (story.work.open ?? 0) / 12, st = plugs['4,8'].children.filter(o => o.userData.stone); st.forEach((o, i) => o.visible = i < st.length * (1 - k)); }
    const now = story ? story.bag.length + '-' + [...story.done].join() + story.dug + story.open().length + story.carried.length + '/' + story.meals.filter(m => m.taken).length + story.wrote : ''; if (now !== shown) { shown = now; showStory(); }
    showBody(); hear(); showHand(dt); showBox(dt);
    const off = !!story?.powerless(); shake = Math.max(0, shake - dt / 1.6); UNI.uPow.value += ((off ? .07 : 1) - UNI.uPow.value) * Math.min(1, dt * 14);
    UNI.uFlick.value = calm ? 1 : Math.sin(time * .9) + Math.sin(time * 2.3) > 1.75 ? .45 : 1;
    for (const g of world.glows) g.material.color.copy(g.userData.c).multiplyScalar(UNI.uPow.value * (g.userData.flick ? UNI.uFlick.value : 1));
    guards.forEach((g, i) => { drawBody(bodies[i], g); bodies[i].tag.children[0].textContent = g.def.n; bodies[i].tag.children[1].textContent = g.say; });

    const c = map.camera; cam.position.set(c.at[0] * TILE, c.h, c.at[1] * TILE); cam.rotation.y = -(c.yaw + Math.sin(time * .7) * c.sweep); cam.rotation.x = -.42; camCone.visible = !off; camAlarm -= dt;
    const cx0 = player.x - cam.position.x, cz0 = player.z - cam.position.z;
    const inSight = isNew && player.visible && !off && camAlarm < 0 && Math.hypot(cx0, cz0) < 7 * (player.lit ? LAMP_RANGE : 1) && Math.abs(turnTo(-cam.rotation.y, Math.atan2(cx0, -cz0))) < .32 && clearLine(map, player.x, player.z, 12.8 * TILE, 4.3 * TILE, seeThrough);
    camSees = Math.max(0, Math.min(1, camSees + (inSight ? dt * 1.6 : -dt))); camCone.material.opacity = .07 + .2 * Math.max(camSees, camAlarm > 5 ? .5 + .5 * Math.sin(time * 12) : 0);
    if (camSees >= 1) { // the camera does not catch him: it calls the closest guard, who has to come and find him
      camAlarm = 12; camSees = 0; const g = story?.hunt(null, 'המצלמה ראתה אותך');
      sim.cause = ''; note('המצלמה ראתה אותך! ' + (g ? g.def.n + ' רץ אליך, והוא ייכנס גם לתא. אם הפיר פתוח, להסתיר אותו מהר!' : ''), 7);
    }
    if (camAlarm < -25) sim.cause = '';

    if (isTop) {
      const mw = map.w * TILE, mh = map.h * TILE, side = w > 900 ? 0 : 0; camera.fov = 32; const t = Math.tan(16 * Math.PI / 180), dist = Math.max(mh * .5 / t, mw * .53 / (t * camera.aspect)) / pan.zoom, tilt = .3;
      const cx = (map.w - 1) / 2 * TILE + pan.x + side, cz = (map.h - 1) / 2 * TILE + pan.z; camera.position.set(cx, Math.cos(tilt) * dist, cz + Math.sin(tilt) * dist); camera.lookAt(cx, 0, cz); own.position.set(player.x, 1, player.z);
    } else { camera.fov = 72; camera.position.set(player.x, player.eye + (calm ? 0 : Math.sin(player.walked * 5) * .025), player.z); camera.rotation.set(player.pitch + Math.sin(time * 47) * .012 * shake, -player.yaw + Math.sin(time * 39) * .01 * shake, 0); own.position.copy(camera.position); }
    own.intensity = !isTop && sim.lampOn() ? 1.5 : .3; own.distance = sim.lampOn() ? 8 : 4;
    camera.updateProjectionMatrix(); camera.updateMatrixWorld();
    if (ping.userData.t < 1.4) { ping.userData.t += dt; const k = ping.userData.t / 1.4; ping.scale.setScalar(1 + k * (ping.userData.r ?? HEAR_RANGE) * .6); ping.material.opacity = (1 - k) * .7; ping.visible = true; } else ping.visible = false;
    $('labels').hidden = false; map.rooms.forEach(r => r.el.hidden = !isTop);
    guards.forEach((g, i) => { const t = bodies[i].tag, mark = g.mode === 'chase' ? '!' : g.mode === 'check' || g.alarm > .3 ? '?' : ''; t.classList.toggle('mark', !isTop); if (!isTop) { t.children[0].textContent = mark; if (mark && clearLine(map, g.x, g.z, player.x, player.z, seeThrough)) place(t, g.x, 2.1, g.z); else t.style.display = 'none'; } else if (mark) t.children[0].textContent += ' ' + mark; });
    if (isTop) { for (const r of [...map.rooms, ...map.extra]) place(r.el, r.at[0] * TILE, 1.5, r.at[1] * TILE); guards.forEach((g, i) => place(bodies[i].tag, g.x, 2.6, g.z - 1.2)); }
    if ((noteLeft -= dt) < 0) $('note').classList.remove('on');
    const seen = Math.max(0, ...guards.map(g => g.mode === 'chase' ? 1 : g.suspicion)); $('danger').style.opacity = isTop ? 0 : seen;
    const goals = story && !story.ended && (isTop || day !== 738) ? story.open() : []; for (let i = 0; i < 4; i++) { const el = $('goal' + i), q = goals[i]; el.hidden = !q; if (!q) continue; const [x, y] = story.spot(q), m = Math.round(Math.hypot(player.x - x * TILE, player.z - y * TILE)); el.textContent = isTop ? q.text : `${m} מ׳`; if (story.near === q && !isTop) el.style.display = 'none'; else place(el, x * TILE, isTop ? .5 : 1.5, y * TILE); }
    if (!quick) renderer.render(scene, camera);
  }
  let last = 0, paused = false; const loop = t => { const dt = Math.min(.05, (t - last) / 1000 || 0); last = t; if (!paused) frame(dt); requestAnimationFrame(loop); };
  window.simulation = { enter: i => enter(map.rooms[i]), get rooms() { return map.rooms; }, get guards() { return guards; }, get map() { return map; }, sim, player, view, noise, keys, lamp(v) { lampOn = v; }, play: () => $('play').onclick(), get touring() { return touring; }, step: dt => frame(dt, true), get story() { return story; }, pause: v => paused = v };
  setTimeout(() => { load(); $('wait').remove(); requestAnimationFrame(loop); }, 60);
}
