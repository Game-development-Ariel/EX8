// The two maps of the simulation: the one in the game today, and the proposal.
// A tile is 1.5 m, like in the game. Tiles are [column, row], row 0 is the north side.
const TILE = 1.5;

// Every kind of area: its height in meters, the material of its walls and its floor.
const AREA = {
  cell:   { h: 2.5, wall: 'concrete', floor: 'concrete' },
  cross:  { h: 3.0, wall: 'concrete', floor: 'concrete' },
  guards: { h: 2.8, wall: 'concrete', floor: 'concrete' },
  hall:   { h: 5.2, wall: 'concrete', floor: 'concrete' },
  power:  { h: 3.2, wall: 'concrete', floor: 'metal' },
  cave:   { h: 3.3, wall: 'earth',    floor: 'earth' },
  store:  { h: 3.3, wall: 'concrete', floor: 'concrete' },
  way:    { h: 2.5, wall: 'concrete', floor: 'earth' },
  shaft:  { h: 1.2, wall: 'earth',    floor: 'earth' },
  niche:  { h: 2.0, wall: 'earth',    floor: 'earth' },
  dig:    { h: 1.3, wall: 'earth',    floor: 'earth' },
};

function emptyMap(w, h) {
  return { w, h, area: Array.from({ length: h }, () => Array(w).fill(null)), blocked: new Set(), low: new Set(), plugs: [] };
}
function carve(m, area, x, y, w = 1, h = 1) {
  for (let r = y; r < y + h; r++) for (let c = x; c < x + w; c++) m.area[r][c] = area;
}
function fill(m, x, y) { m.area[y][x] = null; }

// ---- the proposal. day: 23, 140 or 738 (the night of the escape)
function newMap(day) {
  const m = emptyMap(39, 30);
  const late = day > 23;
  carve(m, 'cell', 2, 3, 5, 5);
  carve(m, 'way', 7, 5);                                    // the cell's door
  carve(m, 'cross', 8, 4, 6, 3);
  carve(m, 'niche', 12, 3);
  carve(m, 'way', 14, 5, 6); carve(m, 'way', 19, 3, 1, 2); carve(m, 'way', 20, 3, 5);
  carve(m, 'guards', 25, 2, 9, 6); carve(m, 'guards', 34, 3, 3, 3);
  carve(m, 'way', 17, 6, 1, 5); carve(m, 'way', 18, 8, 3); carve(m, 'niche', 21, 8);
  carve(m, 'way', 10, 7, 1, 3); carve(m, 'way', 11, 9, 5); carve(m, 'way', 15, 10);
  carve(m, 'hall', 12, 11, 12, 8);
  for (const [x, y] of [[15, 13], [15, 16], [20, 13], [20, 16]]) fill(m, x, y);
  carve(m, 'way', 18, 19, 1, 3);
  carve(m, 'store', 14, 22, 11, 5);
  carve(m, 'cave', 3, 14, 7, 7);
  for (const [x, y] of [[3, 14], [9, 14], [8, 14], [3, 20], [9, 20], [3, 15]]) fill(m, x, y);
  carve(m, 'way', 11, 18, 1, 7); carve(m, 'way', 12, 24, 2); carve(m, 'niche', 12, 21);
  carve(m, 'shaft', 4, 8, 1, 6);
  if (late) {
    carve(m, 'way', 24, 14, 3);
    carve(m, 'power', 27, 12, 7, 5);
    carve(m, 'way', 30, 8, 1, 4); carve(m, 'niche', 31, 10);
    // On day 23 the collapsed part is closed on every side, and only the shaft leads to it. Later the guards cleared two ways into it.
    carve(m, 'cave', 10, 16, 2); carve(m, 'way', 8, 21, 1, 4); carve(m, 'way', 9, 24, 2);
    const last = day > 140 ? DIG_WAY.length : 3;
    DIG_WAY.slice(0, last).forEach(([x, y], i) => { carve(m, 'dig', x, y); if (day === 140 || i >= 3) { m.blocked.add(x + ',' + y); m.plugs.push([x, y]); } });
    if (day > 140) { carve(m, 'dig', 1, 27, 1, 2); m.blocked.add('1,27'); m.plugs.push([1, 27]); }
  }
  // Things nobody can walk through. The low ones can be seen over.
  for (const t of ['18,12', '13,14', '22,17', '17,15', '18,15', '16,24', '17,24', '20,24', '21,24', '23,22']) m.blocked.add(t);
  for (const t of ['28,4', '29,4', '36,3', '36,5']) { m.blocked.add(t); m.low.add(t); }
  if (!late) { m.blocked.add('4,8'); m.plugs.push([4, 8]); }   // stones: he opens the shaft himself
  if (late) for (const t of ['29,14']) m.blocked.add(t);

  m.isNew = true;
  m.day = day;
  m.start = [4, 5];
  m.rooms = [
    { n: 'התא', at: [4, 5], view: [6.1, 3.1, -2.05], text: 'המקום הבטוח. כאן מתכננים, ולכאן חוזרים.' },
    { n: 'הפיר', at: [4, 10.6], view: [4, 5.4, Math.PI], pitch: -0.35, text: '' + (late ? 'מאחורי השמיכה מסתתרת הדרך שפתחת ביום 23.' : 'סגור באבנים. נושבת משם רוח.') + '' },
    { n: 'הצומת', at: [10.5, 5], view: [8.2, 6, 1.3], text: 'המצלמה שומרת על היציאה מהתא.' },
    { n: 'חדר השומרים', at: [29, 4.3], view: [25.2, 6.6, 1.0], text: 'כאן הנורה. נכנסים רק כשהשומר יוצא.' },
    { n: 'האולם', at: [17.5, 14.4], view: [12.2, 15.2, 1.45], text: 'הדרך לכל מקום עוברת פה. מסתתרים מאחורי העמודים.' },
    { n: 'החלק שקרס', at: [6, 17], view: [9.2, 16.2, -1.7], text: 'מאחורי שקי החול האדמה רכה. כאן חופרים.' },
    { n: 'המחסן', at: [19, 24.2], view: [14.4, 22.2, 2.15], text: 'אוכל, מים וכלים.' },
  ];
  if (late) {
    m.rooms.splice(5, 0, { n: 'חדר החשמל', at: [30, 14], view: [27.2, 15.7, 0.95], text: 'כאן הכבל שצריך לאור, ויש בו זרם.' });
  }
  m.extra = [];
  m.camera = { at: [13.45, 3.7], h: 2.65, yaw: -2.2, sweep: 0.75 };

  // What a guard can do, and where. face is the direction he looks at in radians: 0 is north, PI/2 is east.
  const act = (id, t, face, sec, say, pose, seat) => ({ id, t, face, sec, say, pose, seat });
  m.acts = [
    act('tea', [27, 4], 1.57, [12, 24], 'יושב ושותה תה', 'sit', [27.4, 4.1]),
    act('tv', [31, 5], 2.2, [10, 20], 'יושב מול הטלוויזיה', 'sit', [31.5, 5.2]),
    act('bed', [35, 4], 1.57, [18, 32], 'ישן על המזרן', 'lie', [36, 3.05]),
    act('door', [9, 5], 1.57, [3, 6], 'עומד ליד דלת התא', 'listen'),
    act('listen', [11, 5], 3.14, [3, 8], 'עומד ומקשיב', 'listen'),
    act('smoke', [22, 12], -2.3, [8, 15], 'מעשן בפינה', 'smoke'),
    act('hallW', [13, 12], 2.4, [3, 7], 'מאיר בין העמודים', 'sweep'),
    act('hallS', [17, 18], 0.2, [3, 7], 'מאיר בין העמודים', 'sweep'),
    act('hallE', [22, 15], -1.57, [3, 6], 'בודק מאחורי הארגזים', 'sweep'),
    act('count', [15, 23], 1.57, [5, 11], 'סופר ארגזים', 'sweep'),
    act('snack', [22, 26], 0, [5, 9], 'לוקח משהו לאכול', 'still'),
    act('branch', [19, 8], 1.57, [2, 5], 'מאיר למבוי הסתום', 'sweep'),
  ];
  if (late) m.acts.push(
    act('panel', [28, 13], 0, [5, 10], 'בודק את הלוח', 'still'),
    act('collapse', [6, 18], 3.14, [3, 6], 'מסתכל בחלק שקרס', 'sweep'), act('back', [9, 24], -1.57, [2, 5], 'בודק את המעבר האחורי', 'sweep'));

  // The liking of every guard for every activity (1 if it is not listed). Three characters, so no two walk alike.
  m.guards = [
    { n: 'העצלן', at: [28, 5], speed: 1.05, stops: 0.5, likes: { tea: 5, tv: 4, bed: 4, snack: 3, smoke: 3, door: 0.5, collapse: 0.3 } },
    { n: 'החשדן', at: [13, 12], speed: 1.45, stops: 1.6, likes: { door: 3, listen: 3, hallW: 2, hallE: 2, hallS: 2, collapse: 2, branch: 2, tv: 0.2, bed: 0.1, tea: 0.7 } },
  ];
  if (day > 140) m.guards.push({ n: 'הצעיר', at: [22, 26], speed: 1.65, stops: 1, likes: { smoke: 3, back: 2, panel: 3, count: 2, bed: 0.3 } });
  // Guards who understand more also see less far on the first two days, so there is still a fair way through.
  if (day <= 140) for (const g of m.guards) g.range = 0.65;
  // On day 23 the second guard has a habit that can be learned: always the same places, in the same order. Only the time he stays changes.
  if (!late) Object.assign(m.guards[1], { speed: 1.25, stops: 0.5, habit: ['listen', 'hallW', 'hallS', 'branch'] });
  return m;
}

// ---- the map of day 23 as it is in the game now (EasyLayout.asset, branch day-23), with its two routes
function todayMap() {
  const rows = [
    '##########################', '#......#######m###rrrrrr##', '#.S....#######.###rrrrrr##', '#......D.H........rrrrrm##',
    '#......####.####.###.#####', '#......#xxx.####.H##.#####', '########x##.####.###.H####', '########x#B......###.#####',
    '########x##C####.###.#####', '########xxxxxssssss..T####', '#############sFWsss#######', '#############ssssss#######',
    '#############H############', '##########################'];
  const m = emptyMap(rows[0].length, rows.length);
  m.rubble = []; m.hides = [];
  rows.forEach((row, y) => [...row].forEach((ch, x) => {
    if ('#CT'.includes(ch)) return;
    const area = x < 7 ? 'cell' : 'rm'.includes(ch) && x > 17 ? 'guards' : 'sFW'.includes(ch) && x > 12 ? 'store' : 'way';
    m.area[y][x] = area;
    if (ch === 'x') m.rubble.push([x, y]);
    if (ch === 'H') m.hides.push([x, y]);
  }));
  m.isNew = false;
  m.day = 23;
  m.start = [3, 3];
  m.rooms = [
    { n: 'התא', at: [3.5, 3], view: [1.2, 5, 0.9], text: '' },
    { n: 'חדר השומרים', at: [20.5, 2], view: [18, 3, 1.2], text: '' },
    { n: 'המחסן', at: [15.5, 10], view: [13, 11, 0.9], text: '' },
    { n: 'מסדרון', at: [13, 3], view: [9, 3, 1.57], text: '' },
  ];
  m.extra = [];
  m.camera = { at: [11, 7.55], h: 2.2, yaw: 0, sweep: 0.6 };
  const a = [[20, 3, 5], [11, 3, 0], [11, 7, 0], [16, 7, 0], [16, 9, 5], [20, 9, 0], [20, 3, 5], [20, 9, 0], [16, 9, 5], [16, 7, 0], [11, 7, 0], [11, 3, 0]];
  const b = [[20, 1, 20], [20, 3, 0], [16, 3, 0], [16, 7, 0], [16, 3, 0], [20, 3, 0]];
  m.guards = [{ n: 'שומר 1', at: [20, 3], speed: 1.4, route: a }, { n: 'שומר 2', at: [20, 1], speed: 1.4, route: b }];
  m.acts = [];
  return m;
}

// ---- questions about a map
const inMap = (m, x, y) => x >= 0 && y >= 0 && x < m.w && y < m.h;
const areaAt = (m, x, y) => inMap(m, x, y) ? m.area[y][x] : null;
const canWalk = (m, x, y) => !!areaAt(m, x, y) && !m.blocked.has(x + ',' + y);
const seeThrough = (m, x, y) => !!areaAt(m, x, y) && (!m.blocked.has(x + ',' + y) || m.low.has(x + ',' + y));
const heightAt = (m, x, y) => { const a = areaAt(m, x, y); return a ? (m.isNew ? AREA[a].h : 2.5) : 0; };
const toTile = v => Math.round(v / TILE);

/** True if a straight line between two points in the world passes only over tiles that the test accepts. */
function clearLine(m, ax, az, bx, bz, test, side = 0) {
  const d = Math.hypot(bx - ax, bz - az), n = Math.max(1, Math.ceil(d / 0.2));
  const px = d ? -(bz - az) / d * side : 0, pz = d ? (bx - ax) / d * side : 0;
  for (let i = 0; i <= n; i++) {
    const x = ax + (bx - ax) * i / n, z = az + (bz - az) * i / n;
    if (!test(m, toTile(x + px), toTile(z + pz)) || (side && !test(m, toTile(x - px), toTile(z - pz)))) return false;
  }
  return true;
}
