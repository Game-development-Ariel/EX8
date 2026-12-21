// Old blood, on the pages of the journal and on the walls of the dead end.
/** The shapes that blood leaves. The same seed always gives the same marks. */
function bloodBrush(q, seed) {
  const rnd = (a, b) => { seed = (seed * 16807) % 2147483647; return a + (b - a) * seed / 2147483647; };   // always the same marks, so they never cover the words
  /** A drop with an uneven edge. Blood dries from the outside, so the rim is darker. */
  function drop(x, y, r, long = 1, turn = 0, alpha = .8) {
    const waves = [2, 3, 5, 8].map(n => [n, rnd(0, 6.3), rnd(.02, .3 / n)]);
    const path = k => { q.beginPath(); for (let i = 0; i <= 60; i++) { const t = i / 60 * Math.PI * 2, d = r * k * (1 + waves.reduce((s, [n, f, a]) => s + Math.sin(t * n + f) * a, 0)); q.lineTo(Math.cos(t) * d * long, Math.sin(t) * d); } q.closePath(); };
    q.save(); q.translate(x, y); q.rotate(turn); q.globalAlpha = alpha;
    const g = q.createRadialGradient(0, 0, r * .1, 0, 0, r * Math.max(1, long) * 1.1); g.addColorStop(0, '#8e1a12'); g.addColorStop(.7, '#7a130d'); g.addColorStop(1, '#4f0b08'); q.fillStyle = g; path(1); q.fill();
    if (r > 5) { q.globalAlpha = alpha * .55; q.lineWidth = Math.max(1.2, r * .07); q.strokeStyle = '#3a0705'; path(.96); q.stroke(); q.globalAlpha = alpha * .2; q.fillStyle = '#c23a24'; path(.5); q.fill(); }
    q.restore();
  }
  /** Drops fly away from the middle: the further they are, the smaller and longer. */
  function splash(x, y, r, count, reach, from = 0, to = 6.28) {
    drop(x, y, r, 1.1, rnd(0, 3), .82); drop(x + r * .5, y + r * .35, r * .6, 1.2, rnd(0, 3), .7);
    for (let i = 0; i < count; i++) { const t = rnd(from, to), k = rnd(0, 1) ** 1.6, d = r * 1.1 + k * reach; drop(x + Math.cos(t) * d, y + Math.sin(t) * d, Math.max(1, r * .2 * (1 - k * .8) * rnd(.4, 1.3)), 1 + k * rnd(.4, 2.4), t, rnd(.55, .88)); }
  }
  /** Fingers that were dragged over the page: thick where they touched it, and in thin dry lines where they left. */
  function drag(x, y, long, turn) {
    q.save(); q.translate(x, y); q.rotate(turn); q.lineCap = 'round';
    for (let f = 0; f < 3; f++) { const top = f * 34, len = long * [.82, 1, .72][f]; for (let i = 0; i < 34; i++) { const off = rnd(-12, 12), start = rnd(0, 14) + Math.abs(off) * .7, end = len * rnd(.35, 1), bend = rnd(6, 16); q.strokeStyle = ['#7d150e', '#5e0d09', '#92231a'][i % 3]; q.lineWidth = rnd(.8, 3.6); q.globalAlpha = rnd(.16, .5); q.beginPath(); q.moveTo(start, top + off); q.quadraticCurveTo(end * .5, top + off * 1.05 + bend, end, top + off * .8 + bend * .4); q.stroke(); } drop(6, top, 13, 1.25, 0, .5); }
    q.restore();
  }
  /** A thumb: the lines of the skin, stronger on one side. */
  function thumb(x, y, r, turn) {
    q.save(); q.translate(x, y); q.rotate(turn); q.scale(1, 1.35); q.beginPath(); q.arc(0, 0, r, 0, 7); q.clip(); q.fillStyle = '#8a1b13'; q.globalAlpha = .3; q.fillRect(-r, -r, r * 2, r * 2); q.strokeStyle = '#5c0d09';
    for (let k = 3; k < r * 2; k += 5.2) { q.lineWidth = rnd(1.7, 3); q.beginPath(); for (let i = 0; i <= 50; i++) { const t = i / 50 * Math.PI * 2, d = k + Math.sin(t * 3 + k * .05) * 2; q.globalAlpha = .62; if (rnd(0, 1) < .06) q.moveTo(Math.cos(t) * d, Math.sin(t) * d * .9 + r * .25); else q.lineTo(Math.cos(t) * d, Math.sin(t) * d * .9 + r * .25); } q.stroke(); }
    q.restore();
  }
  /** A drop that ran down the wall, and stopped when it dried. */
  function drip(x, y, long, wide) {
    q.save(); q.lineCap = 'round'; q.strokeStyle = '#6a110c'; let a = x; for (let i = 0; i < 24; i++) { const b = a + rnd(-1.6, 1.6); q.globalAlpha = .72 - i * .012; q.lineWidth = wide * (1 - i / 24 * .55); q.beginPath(); q.moveTo(a, y + long * i / 24); q.lineTo(b, y + long * (i + 1) / 24); q.stroke(); a = b; } q.restore();
    drop(a, y + long, wide * .85, 1.4, 1.57, .85);
  }
  /** An open hand that leaned on the wall and slid down: the print on top, and dry lines under the palm and the fingers. */
  function hand(x, y, k, slide) {
    const tips = [[-46, -78, -.32, 50], [-17, -104, -.1, 58], [14, -102, .08, 56], [43, -80, .27, 46]];
    q.save(); q.lineCap = 'round';
    for (let i = 0; i < 130; i++) { const at = rnd(-58, 58), from = rnd(0, 40), len = slide * rnd(.25, 1) * (1 - Math.abs(at) / 110); q.strokeStyle = ['#7d150e', '#5e0d09', '#92231a'][i % 3]; q.lineWidth = rnd(.8, 4.2) * k; q.globalAlpha = rnd(.12, .42); q.beginPath(); q.moveTo(x + at * k, y + from * k); q.quadraticCurveTo(x + (at + 6) * k, y + from * k + len * .5, x + (at * .86 + rnd(-3, 10)) * k, y + from * k + len); q.stroke(); }
    q.restore();
    drop(x - 20 * k, y + 14 * k, 31 * k, 1.15, 1.4, .72); drop(x + 24 * k, y + 8 * k, 29 * k, 1.2, 1.7, .7); drop(x, y - 20 * k, 27 * k, 1.8, 0, .7); drop(x + 2 * k, y + 2 * k, 38 * k, 1.1, 0, .6);
    for (const [dx, dy, turn, len] of tips) { drop(x + dx * k, y + dy * k, 11.5 * k, len / 23, 1.57 + turn, .74); drop(x + (dx - Math.sin(-turn) * len * .62) * k, y + (dy - len * .62) * k, 11 * k, 1.25, 1.57 + turn, .8); }
    drop(x + 74 * k, y - 4 * k, 13 * k, 2.3, -.75, .72);
  }
  return { drop, splash, drag, thumb, drip, hand };
}
/** On the journal. Every day keeps the marks of the days before it and adds its own: on day 23 only the thumbs that turn the page, on day 140 a splash and the drag of three fingers, and on the last night a whole hand. */
function paintBlood(canvas, day) {
  const q = canvas.getContext('2d'), w = canvas.width, h = canvas.height, { drop, splash, drag, thumb, hand } = bloodBrush(q, 7); q.clearRect(0, 0, w, h);
  thumb(w * .035, h * .4, 38, .35); thumb(w * .992, h * .52, 34, -.4); splash(w * .56, h * .06, 9, 12, 90, .2, 3); drop(w * .2, h * .84, 8, 1.2, .5, .7); drop(w * .225, h * .87, 4, 1, 0, .7);
  if (day < 140) return;
  splash(w * .3, h * .5, 40, 70, 260); drag(w * .09, h * .7, 330, -.16); splash(w * .955, h * .9, 25, 26, 150, 2.6, 5);
  if (day < 738) return;
  hand(w * .17, h * .24, 1.25, 190); splash(w * .43, h * .8, 34, 46, 170); splash(w * .06, h * .93, 22, 30, 150, 4, 6.4); thumb(w * .45, h * .33, 34, -.2);
}
