// The ears of the game. One place for every sound: single sounds that come from a point in the tunnel, loops, and music in layers that follows what happens.
// The numbers of the heart are the game's (Heartbeat.cs): it rises fast and calms down slowly.
const LOOP_EDGE = .25;                                // seconds of the end before the start of every loop, and of the start after its end, so nothing is heard at the seam
const HEART_RISES = 3, HEART_CALMS = .4, SLOW_HEART = 56, FAST_HEART = 148;   // beats in a minute
// The rule of the sound: one quiet bed, one leading voice at a time, and one sound for every thing he does.
const LAYERS = { tunnel: 0, hunted: 0, chase: 0, prayer: 0, Breathing: 0 };
const FADE = { tunnel: 2, hunted: 1.8, chase: .4, prayer: 1.4, Breathing: 1.5 };   // how long, in seconds, a layer needs to follow
const pickOne = list => list[Math.floor(Math.random() * list.length)];

class Ears {
  constructor() { Object.assign(this, { ctx: null, bank: {}, on: true, level: 0, beat: 0, layers: {}, chased: 0, log: null }); }
  /** A browser gives sound only after a click or a key, so this is called on every one of them. */
  wake() {
    if (this.ctx) { if (this.ctx.state !== 'running') this.ctx.resume?.(); return; }
    const C = window.AudioContext ?? window.webkitAudioContext; if (!C) return;
    const c = this.ctx = new C(), gain = (v, to) => { const g = c.createGain(); g.gain.value = v; g.connect(to); return g; };
    const press = c.createDynamicsCompressor(); press.threshold.value = -14; press.ratio.value = 5; press.connect(c.destination);
    this.master = gain(this.on ? 1 : 0, press); this.muffle = c.createBiquadFilter(); this.muffle.type = 'lowpass'; this.muffle.frequency.value = 18000; this.muffle.connect(this.master);
    this.music = gain(.8, this.muffle); this.world = gain(1, this.muffle); this.body = gain(1, this.master);   // body: his heart, his breath and the blows. They are never muffled
    // The tunnel answers every sound: an echo of concrete, one second and a half long.
    const n = Math.floor(c.sampleRate * 1.5), ir = c.createBuffer(2, n, c.sampleRate); for (let k = 0; k < 2; k++) { const d = ir.getChannelData(k); let low = 0; for (let i = 0; i < n; i++) { low += (Math.random() * 2 - 1 - low) * .35; d[i] = low * Math.exp(-i / n * 6.5) * (i < 400 ? i / 400 : 1); } }
    this.echo = c.createConvolver(); this.echo.buffer = ir; this.echo.connect(gain(.32, this.world));
    this.ready = Promise.all(Object.entries(SOUNDS).map(async ([name, uri]) => { const raw = atob(uri.slice(uri.indexOf(',') + 1)), bytes = new Uint8Array(raw.length); for (let i = 0; i < raw.length; i++) bytes[i] = raw.charCodeAt(i); this.bank[name] = await new Promise((ok, no) => c.decodeAudioData(bytes.buffer, ok, no)); })).then(() => this.startLoops());
  }
  mute(v) { this.on = !v; if (this.ctx) this.master.gain.setTargetAtTime(v ? 0 : 1, this.ctx.currentTime, .05); }
  loop(name, to, at, player) { const b = this.bank[name], s = this.ctx.createBufferSource(), g = this.ctx.createGain(); s.buffer = b; s.loop = true; s.loopStart = LOOP_EDGE; s.loopEnd = b.duration - LOOP_EDGE; g.gain.value = 0; s.connect(g).connect(to); s.start(at, LOOP_EDGE); return { s, g, want: 0 }; }
  /** All the layers of the music start in the same moment and never stop. Only how loud they are changes, so they always fit. */
  startLoops() { const at = this.ctx.currentTime + .1; for (const name in LAYERS) this.layers[name] = this.loop(name, name === 'Breathing' ? this.body : this.music, at); this.hum = this.ctx.createPanner(); this.setPoint(this.hum, { x: 0, y: 2, z: 0 }, 1.2, 1.6); this.hum.connect(this.world); this.layers.CameraHum = this.loop('CameraHum', this.hum, at); }
  setPoint(p, at, near, fall) { p.panningModel = 'HRTF'; p.distanceModel = 'inverse'; p.refDistance = near; p.rolloffFactor = fall; p.maxDistance = 60; this.move(p, at); }
  move(p, at) { if (p.positionX) { p.positionX.value = at.x; p.positionY.value = at.y ?? 1; p.positionZ.value = at.z; } else p.setPosition(at.x, at.y ?? 1, at.z); }
  /** Plays one sound, or one of a list. at: where in the tunnel. walls: something stands between, so only the low part comes through. */
  play(name, { vol = 1, rate = 1, at, wet = .3, delay = 0, walls = false, near = 1.6, fall = 1.1, body = false, music = false } = {}) {
    if (Array.isArray(name)) name = pickOne(name); this.log?.push(name); const c = this.ctx, b = this.bank[name]; if (!c || !b || !this.on || c.state !== 'running') return null;
    const s = c.createBufferSource(), g = c.createGain(); s.buffer = b; s.playbackRate.value = rate; g.gain.value = vol; let end = s;
    if (walls) { const f = c.createBiquadFilter(); f.type = 'lowpass'; f.frequency.value = 520; end = end.connect(f); } end = end.connect(g);
    if (at) { const p = c.createPanner(); this.setPoint(p, at, near, fall); end = end.connect(p); }
    end.connect(music ? this.music : body ? this.body : this.world); if (wet && !body && !music) { const w = c.createGain(); w.gain.value = walls ? wet * 1.6 : wet; end.connect(w).connect(this.echo); }
    s.start(c.currentTime + delay); return s;
  }
  /** Where his head is and where it looks. */
  listen(p, yaw) { const l = this.ctx.listener, x = Math.sin(yaw), z = -Math.cos(yaw); if (l.positionX) { l.positionX.value = p.x; l.positionY.value = p.eye; l.positionZ.value = p.z; l.forwardX.value = x; l.forwardY.value = 0; l.forwardZ.value = z; l.upX.value = 0; l.upY.value = 1; l.upZ.value = 0; } else { l.setPosition(p.x, p.eye, p.z); l.setOrientation(x, 0, z, 0, 1, 0); } }

  /**
   * Follows the game. danger: 0 to 1, from how close a guard is and what he knows. chase: somebody runs after him. praying and verse: the quiet.
   * beaten: the blows, when all the music is gone. away: he reads the journal or looks at the map.
   */
  follow(dt, { danger = 0, chase = false, praying = false, verse = false, beaten = false, away = false, still = false, hope = 100, power = true, out = false }) {
    this.level += Math.max(-HEART_CALMS * dt, Math.min(HEART_RISES * dt, (verse || beaten ? 0 : danger) - this.level)); this.chased = chase && !beaten ? 1 : Math.max(0, this.chased - dt / 2.5);
    const near = Math.max(0, Math.min(1, (this.level - .2) / .5)), silent = beaten || out ? 0 : 1, far = away ? .4 : this.listens ? .15 : 1, calm = 1 - this.chased, prays = verse || praying, w = this.want = {
      tunnel: .42 * calm * (1 - .5 * near) * (prays ? .15 : 1) * silent * far, hunted: near * calm * .6 * (prays ? 0 : 1) * silent * far, chase: this.chased * .7 * (verse ? 0 : 1) * silent * far,
      prayer: (verse ? .85 : praying ? .3 : 0) * silent, CameraHum: power && silent && !still && !prays ? .22 * calm : 0,
      Breathing: silent && !still && !prays && hope < 25 ? .25 * calm * (1 - near) : 0 };   // his breath is heard only when the hope is almost gone and nobody is near
    const c = this.ctx; if (!c || !this.layers.tunnel) return; for (const k in w) this.layers[k]?.g.gain.setTargetAtTime(w[k], c.currentTime, beaten ? .03 : (FADE[k] ?? .5) / 2.5);
    this.muffle.frequency.setTargetAtTime(away ? 480 : verse ? 2600 : 18000, c.currentTime, .15);
    // The heart: every beat is one sound, so its speed can follow him from beat to beat. Without hope it is always heard a little.
    // In a chase the drums are the heart, so it is silent there.
    const heart = still || this.chased > .5 ? 0 : this.level; if (heart > .15 && !beaten && !verse) { this.beat -= dt; if (this.beat <= 0) { this.beat = 60 / (SLOW_HEART + (FAST_HEART - SLOW_HEART) * heart); this.play('Heartbeat', { vol: .5 * (heart - .1), rate: 1 + .25 * heart, body: true }); } } else this.beat = 0;
  }

  // ---- what his hands do
  bottle(opens) { if (opens) this.play('bottleopen', { vol: .3, body: true }); }
  bite(kind, i = 0) { const rate = .95 + Math.random() * .08; if (kind === 'water') this.play(many('swallow', 3), { vol: .5, rate, body: true }); else this.play(BITES_OF[i % BITES_OF.length], { vol: .35, rate: rate * .86, body: true }); }
  /** One stroke is one sound. The earth that falls is heard once in a few strokes, and so is his breath, never both. */
  stroke(what, tired) {
    const rate = .94 + Math.random() * .12, n = this.strokes = (this.strokes ?? 0) + 1, every = tired ? 4 : 6; this.play(what === 'stone' ? many('DigKnock', 3) : what === 'root' ? many('DigRoot', 3) : many('DigScrape', 6), { vol: .5, rate, wet: .2 });
    if (n % every === 0) this.play(many('DigBreath', 3), { vol: .4, delay: .4, body: true }); else if (n % 3 === 0) this.play(many('DigFall', 4), { vol: .3, rate, delay: .16, wet: .2 });
  }
}
const many = (name, n) => name + (1 + Math.floor(Math.random() * n));
const BITES_OF = ['crunch2', 'crunch4', 'crunch3'];
