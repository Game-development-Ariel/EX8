// How the guards behave. On today's map they follow a rail; on the new map every guard decides where to go next.
const rand = (a, b) => a + Math.random() * (b - a);
const VIEW_ANGLE = 28 * Math.PI / 180;   // half of the 56 degrees of the flashlight in the game
const VIEW_RANGE = 8;
const FEEL_RANGE = 1.6;                  // he feels whoever is this close, like in the game
const HEAR_RANGE = 16;
const STEPS_RANGE = 2.6;                 // meters: he hears steps this close behind him
const NICHE_RANGE = 4.5;                 // meters: a hiding place does not help against a light that points into it from this close
const LAMP_RANGE = 1.4;                  // a lamp in the player's hand is seen from this much further
const RUN = 3.5;                          // clearly faster than the player (2.6): once seen, only a hiding place or the shaft helps
const CALM_DOWN = 70;                    // seconds until a guard forgets that something was wrong
const turnTo = (from, to) => { let d = (to - from) % (2 * Math.PI); if (d > Math.PI) d -= 2 * Math.PI; if (d < -Math.PI) d += 2 * Math.PI; return d; };

/** The shortest way between two tiles. Every trip gets its own random costs, so the same trip takes different ways. */
function findPath(m, from, to, variety) {
  const key = (x, y) => y * m.w + x, cost = new Map(), back = new Map(), open = [[0, from[0], from[1]]], salt = Math.random() * 1000;
  const extra = (x, y) => variety * Math.abs(Math.sin((Math.floor(x / 4) * 12.9 + Math.floor(y / 4) * 78.2 + salt) * 43.7));
  cost.set(key(...from), 0);
  while (open.length) {
    let b = 0; for (let i = 1; i < open.length; i++) if (open[i][0] < open[b][0]) b = i;
    const [, x, y] = open.splice(b, 1)[0];
    if (x === to[0] && y === to[1]) break;
    for (const [dx, dy] of [[0, -1], [1, 0], [0, 1], [-1, 0]]) {
      const nx = x + dx, ny = y + dy, a = areaAt(m, nx, ny);
      if (!canWalk(m, nx, ny) || a === 'shaft' || a === 'dig') continue;
      const c = cost.get(key(x, y)) + 1 + extra(nx, ny) + (a === 'cave' ? 2 : 0);
      if (c < (cost.get(key(nx, ny)) ?? Infinity)) { cost.set(key(nx, ny), c); back.set(key(nx, ny), [x, y]); open.push([c, nx, ny]); }
    }
  }
  if (!back.has(key(...to)) && key(...from) !== key(...to)) return [];
  const tiles = [to]; let t = to;
  while (key(...t) !== key(...from)) { t = back.get(key(...t)); tiles.unshift(t); }
  const pts = tiles.map(([x, y]) => ({ x: x * TILE, z: y * TILE }));
  // Pull the string: cut corners wherever there is room, so he does not walk on the lines of the grid.
  const out = [pts[0]]; let i = 0;
  while (i < pts.length - 1) {
    let j = pts.length - 1;
    while (j > i + 1 && !clearLine(m, pts[i].x, pts[i].z, pts[j].x, pts[j].z, canWalk, 0.45)) j--;
    out.push(pts[j]); i = j;
  }
  return out.slice(1);
}

class Guard {
  constructor(map, def, index) {
    Object.assign(this, { map, def, index, x: def.at[0] * TILE, z: def.at[1] * TILE, yaw: 0, look: 0, path: [], step: 0, moving: 0 });
    this.say = ''; this.mode = 'routine'; this.wait = rand(0.5, 3); this.act = null; this.seen = {}; this.suspicion = 0;
    this.nextWhim = rand(4, 9); this.chat = 0; this.chatRest = rand(15, 30); this.pace = 1; this.trail = []; this.stop = 0; this.clock = 0; this.lead = 0; this.pace2 = 0; this.alarm = 0; this.sitting = 0;
  }
  tile() { return [toTile(this.x), toTile(this.z)]; }
  go(t, variety = 3) { this.path = findPath(this.map, this.tile(), t, variety); }

  walk(dt, speed) {
    this.moving = 0;
    const p = this.path[0];
    if (!p) return true;
    const dx = p.x - this.x, dz = p.z - this.z, d = Math.hypot(dx, dz), want = Math.atan2(dx, -dz), off = turnTo(this.yaw, want);
    // The head turns first and the body follows.
    if (!this.def.route) this.lead += (Math.max(-1, Math.min(1, off * 1.1)) - this.lead) * Math.min(1, dt * 7);
    this.yaw += this.def.route ? off * Math.min(1, dt * 12) : off * Math.min(1, dt * 3.4);
    // He slows down in a turn, like a person.
    this.pace2 += (speed - this.pace2) * Math.min(1, dt * 2.5);   // he starts to walk slowly, and does not jump to full speed
    const s = this.def.route ? speed : Math.max(0.2, this.pace2) * Math.max(0.15, Math.cos(Math.min(1.4, Math.abs(off))));
    const move = Math.min(d, s * dt);
    if (d > 0.001) { this.x += dx / d * move; this.z += dz / d * move; }
    this.moving = s; this.step += move;
    if (d - move < 0.06) this.path.shift();
    return !this.path.length;
  }

  update(dt, world) {
    this.clock += dt;
    this.look *= 1 - Math.min(1, dt * 3); this.lead *= 1 - Math.min(1, dt * 2); this.alarm = Math.max(0, this.alarm - dt / CALM_DOWN);
    if (!this.moving) this.pace2 = 0;
    const rests = this.mode === 'routine' && this.arrived && this.act?.seat && this.stop <= 0;
    this.sitting += ((rests ? 1 : 0) - this.sitting) * Math.min(1, dt * 3);
    if (this.def.route) this.onRail(dt); else this.think(dt, world);
    const last = this.trail[this.trail.length - 1];
    if (!last || Math.hypot(last.x - this.x, last.z - this.z) > 0.4) { this.trail.push({ x: this.x, z: this.z }); if (this.trail.length > 400) this.trail.shift(); }
  }

  onRail(dt) {
    if (this.wait > 0) { this.wait -= dt; this.moving = 0; this.say = 'עומד'; return; }
    this.say = 'הולך במסלול';
    if (!this.path.length) {
      this.stopAt = ((this.stopAt ?? 0) + 1) % this.def.route.length;
      const [x, y] = this.def.route[this.stopAt];
      this.path = [{ x: x * TILE, z: y * TILE }];
    }
    if (this.walk(dt, this.def.speed)) this.wait = this.def.route[this.stopAt][2];
  }

  /** Picks what to do next: what he likes, what he has not done lately, and a little luck. */
  choose(world) {
    let best = null, top = -1;
    if (this.def.habit && this.alarm < 0.3) { this.turnNow = ((this.turnNow ?? -1) + 1) % this.def.habit.length; best = this.map.acts.find(a => a.id === this.def.habit[this.turnNow]); this.act = best; this.arrived = false; this.pace = rand(0.9, 1.05); this.go(best.t, 0); return; }
    for (const a of this.map.acts) {
      if (a === this.act || world.guards.some(g => g !== this && g.act === a)) continue;
      const since = Math.min(1, (this.clock - (this.seen[a.id] ?? -90)) / 90);
      const far = Math.hypot(a.t[0] * TILE - this.x, a.t[1] * TILE - this.z);
      // A guard who is worried does not sit down. He goes to look.
      const mood = a.seat || a.pose === 'smoke' ? 1 - this.alarm : 1 + this.alarm * 2;
      const score = mood * (this.def.likes[a.id] ?? 1) * (0.1 + since) / (1 + far / 30) * rand(0.3, 1);
      if (score > top) { top = score; best = a; }
    }
    this.act = best; this.arrived = false; this.pace = rand(0.8, 1.15);
    this.go(best.t);
  }

  /** Something is wrong at this point. worry is how much it alarms him, and run is for when he already knows who is there. */
  hear(x, z, why, worry = 0.4, run = false) {
    if (this.errand && !run) return;
    if (this.def.route || (this.mode === 'chase' && this.lost < 2.5)) return;
    this.alarm = Math.min(1, this.alarm + worry); this.running = run;
    this.mode = 'check'; this.stop = (run ? 0.5 : rand(0.8, 1.4)) + (this.sitting > 0.5 ? 1 : 0); this.say = why; this.chat = 0;
    this.target = [toTile(x), toTile(z)]; this.searchLeft = 3; this.path = [];
    this.turnAt = Math.atan2(x - this.x, -(z - this.z));
  }

  /** Sends him to do one thing in one place. If he is interrupted by the player, he goes back to it later. */
  send(errand) { if (this.errand?.check && !errand.check) { this.later = errand; return; } if (this.errand && !this.errand.check) this.later = this.errand; this.errand = errand; this.errandPath = false; this.chat = 0; if (this.mode !== 'chase') { this.mode = 'errand'; this.stop = 0.8 + (this.sitting > 0.5 ? 1.2 : 0); this.say = 'קם'; this.path = []; } }

  /** Back to what he was sent to do before, if there was such a thing, and to his routine if not. */
  nextErrand() { this.errand = this.later ?? null; this.later = null; this.errandPath = false; this.mode = 'routine'; this.act = null; }

  doErrand(dt) {
    const e = this.errand;
    if (!this.errandPath) { this.go(e.t, 0); this.errandPath = true; this.wait = e.sec; }
    if (!this.walk(dt, e.run ? RUN * 0.8 : 1.9)) { this.say = e.way; return; }
    this.say = e.say; this.moving = 0; this.yaw += turnTo(this.yaw, e.face) * Math.min(1, dt * 4); this.look = Math.sin(this.clock * 1.5) * 0.3;
    if ((this.wait -= dt) > 0) return;
    this.nextErrand(); e.done();
  }

  sees(p) {
    const dx = p.x - this.x, dz = p.z - this.z, d = Math.hypot(dx, dz);
    if (!clearLine(this.map, this.x, this.z, p.x, p.z, seeThrough)) return false;
    const off = Math.abs(turnTo(this.yaw + this.look + this.lead, Math.atan2(dx, -dz)));
    if (this.sitting > 0.5 && this.act?.pose === 'lie') return false;   // asleep
    const range = VIEW_RANGE * (this.def.range ?? 1) * (this.sitting > 0.5 ? 0.6 : 0.9 + 0.25 * this.alarm) * (p.lit ? LAMP_RANGE : 1);
    return (d < range && off < VIEW_ANGLE) || (d < FEEL_RANGE && off < 1.75);
  }

  think(dt, world) {
    this.world = world;
    const p = world.player;
    const d = Math.hypot(p.x - this.x, p.z - this.z);
    if ((p.visible || (p.hidden && d < NICHE_RANGE)) && this.sees(p)) {
      this.suspicion = Math.min(1, this.suspicion + dt * (d < 3 ? 2.6 : 1.1));
      if (this.suspicion >= 1 && this.mode !== 'chase') { this.mode = 'chase'; this.lost = 0; this.goal = [toTile(p.x), toTile(p.z)]; this.stop = 0.35; this.alarm = 1; this.say = 'ראה אותך!'; world.spotted?.(this); }
      else if (this.suspicion > 0.35 && this.mode === 'routine') { this.hear(p.x, p.z, 'מי שם?', 0.25); this.sawSomeone = true; }
    } else {
      this.suspicion = Math.max(0, this.suspicion - dt * 0.25);
      if (p.visible && p.steps && this.mode === 'routine' && !(this.sitting > 0.5 && this.act?.pose === 'lie') && d < STEPS_RANGE && clearLine(this.map, this.x, this.z, p.x, p.z, seeThrough)) this.hear(p.x, p.z, 'צעדים מאחוריי?', 0.3);
    }

    if (this.stop > 0) {           // a short stop: the sign that something is about to change
      this.stop -= dt; this.moving = 0;
      if (this.turnAt != null) this.yaw += turnTo(this.yaw, this.turnAt) * Math.min(1, dt * 4);
      if (this.stop <= 0) this.turnAt = null;
      return;
    }
    if (this.mode === 'chase') return this.chase(dt, world);
    if (this.mode === 'routine' && this.errand) { this.mode = 'errand'; this.errandPath = false; }
    if (this.mode === 'errand') return this.doErrand(dt);
    if (this.mode === 'check') return this.check(dt);
    if (this.chat > 0) {
      this.chat -= dt; this.moving = 0; this.say = 'מדבר עם השומר השני';
      this.yaw += turnTo(this.yaw, Math.atan2(this.friend.x - this.x, -(this.friend.z - this.z))) * Math.min(1, dt * 4);
      return;
    }
    this.routine(dt, world);
  }

  routine(dt, world) {
    if (!this.act) this.choose(world);
    const quietLife = !!this.def.habit;
    if (this.arrived) {
      this.moving = 0; this.wait -= dt; this.say = this.act.say;
      this.yaw += turnTo(this.yaw, this.act.face) * Math.min(1, dt * 3);
      if (this.act.pose === 'sweep') this.look = Math.sin(this.clock * 1.3) * 0.8;
      if (this.act.pose === 'listen') this.look = Math.sin(this.clock * 0.6) * 1.2;
      if (this.wait <= 0) { this.seen[this.act.id] = this.clock; this.choose(world); }
      return;
    }
    this.say = 'בדרך: ' + this.act.say;
    this.chatRest -= dt;
    if (this.chatRest < 0) for (const g of world.guards) {
      if (g !== this && !g.def.route && g.mode === 'routine' && g.chatRest < 10 && Math.hypot(g.x - this.x, g.z - this.z) < 3 && clearLine(this.map, this.x, this.z, g.x, g.z, seeThrough)) {
        const t = rand(4, 9); this.chat = g.chat = t; this.friend = g; g.friend = this; this.chatRest = rand(40, 80); g.chatRest = rand(40, 80); return;
      }
    }
    this.nextWhim -= dt * this.def.stops;
    if (this.nextWhim < 0) {
      this.nextWhim = rand(5, 13);
      const luck = Math.random();
      if (luck < 0.4) { this.stop = rand(1, 2.4); this.say = 'נעצר ומקשיב'; return; }
      if (luck < 0.7 && !quietLife) { this.stop = rand(1.2, 2); this.turnAt = this.yaw + Math.PI * (Math.random() < 0.5 ? 1 : -1) * rand(0.7, 1); this.say = 'מסתכל אחורה'; return; }
      if (luck < 0.85 && !quietLife) { this.stop = 1; this.say = 'שינה את דעתו'; this.choose(world); return; }
      this.pace = rand(0.65, 1.3);
    }
    this.look = Math.sin(this.clock * 0.9 + this.index) * 0.28;
    if (this.walk(dt, this.def.speed * this.pace * (1 + 0.25 * this.alarm))) { this.arrived = true; this.wait = rand(...this.act.sec); }
  }

  check(dt) {
    if (this.target) { this.go(this.nearest(this.target), 0); this.target = null; this.wait = rand(2, 4); }
    if (!this.walk(dt, this.running ? RUN : 2.1)) { this.say = this.running ? 'רץ לבדוק' : 'הולך לבדוק'; this.look = Math.sin(this.clock * 2) * 0.35; return; }
    this.running = false; this.say = 'מחפש'; this.look = Math.sin(this.clock * 1.8) * 1.1; this.wait -= dt;
    if (this.wait > 0) return;
    if (--this.searchLeft <= 0) { this.mode = 'routine'; this.act = null; if (this.sawSomeone) { this.sawSomeone = false; this.world?.halfSeen?.(this); } return; }
    const [x, y] = this.tile();
    for (let i = 0; i < 20; i++) {
      const t = [x + Math.round(rand(-4, 4)), y + Math.round(rand(-4, 4))];
      if (canWalk(this.map, ...t) && !['shaft', 'dig', 'cell'].includes(areaAt(this.map, ...t))) { this.target = t; break; }
    }
    if (!this.target) this.mode = 'routine';
  }

  chase(dt, world) {
    const p = world.player;
    // Whoever slips into a hiding place in front of his eyes is not hidden.
    // The cell does not help either: he saw him outside, and follows him in.
    const found = this.sure || p.visible || (p.hidden && this.lost < 1) || p.inCell;
    if (this.sure || (found && this.sees(p))) { this.lost = 0; this.goal = [toTile(p.x), toTile(p.z)]; } else this.lost += dt;
    this.say = 'רודף אחריך';
    if (this.lost > 2.5 && world.lostHim?.(this)) { this.mode = 'routine'; this.act = null; this.path = []; this.moving = 0; return; }
    if (this.lost > 2.5) { this.hear(this.goal[0] * TILE, this.goal[1] * TILE, 'לאן הוא נעלם?', 0, true); return; }
    this.rethink = (this.rethink ?? 0) - dt;
    if (this.rethink <= 0) { this.rethink = 0.35; this.go(this.nearest(this.goal), 0); }
    const there = this.walk(dt, RUN);
    if (found && (Math.hypot(p.x - this.x, p.z - this.z) < 1 || (this.sure && there))) { this.sure = false; this.mode = 'routine'; this.act = null; this.suspicion = 0; world.caught(this); }
  }

  /** The cell is empty, so he is outside: from here the guard runs until he has him. */
  runDown(p) { this.sure = true; this.mode = 'chase'; this.lost = 0; this.stop = 0; this.goal = [toTile(p.x), toTile(p.z)]; this.rethink = 0; }

  /** The closest tile a guard can reach: he does not crawl into the shaft. */
  nearest(t) {
    let best = this.tile(), d = Infinity;
    for (let y = 0; y < this.map.h; y++) for (let x = 0; x < this.map.w; x++) {
      const a = areaAt(this.map, x, y), n = Math.hypot(x - t[0], y - t[1]);
      if (n < d && canWalk(this.map, x, y) && a !== 'shaft' && a !== 'dig') { d = n; best = [x, y]; }
    }
    return best;
  }
}
