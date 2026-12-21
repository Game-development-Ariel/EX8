// The story of the map. Every place is here because of a step: the player always knows what to do and why.
// at is the point to stand near, in tiles. hold is how many seconds to hold E, and tap is one press of E. after lists the steps that must come first.
// A step with noise can be heard by a guard who is close. prop is the thing that is taken: [column, height in meters, row].
const DEAD_END = [21, 8];
const BOX = [5.4, 2.8], BOX_AT = [5.4, 3.7];   // the box in the cell, and where to stand next to it
const STORY = {
  23: {
    title: 'יום 23: לשרוד, ולפתוח דרך',
    opening: 'יום 23. היום אין מגש. אם לא אצא, לא אוכל. וביומן כתוב: ״גם אנחנו ספרנו. תמצא אותנו.״',
    steps: [
      { id: 'wind', text: 'לבדוק את האבנים בקיר התא', why: 'נושבת משם רוח. מאיפה היא באה?', at: [4, 7], hold: 1, say: 'יש חלל מאחורי האבנים. בידיים זה לא יזוז, צריך כלי.' },
      { id: 'marks', text: 'למצוא את סימני הספירה', why: 'ביומן כתוב: ״גם אנחנו ספרנו. תמצא אותנו.״ הם במעבר שנגמר בקיר. שומר בא להאיר לשם, ואין משם יציאה אחרת. לא להתעכב.', at: DEAD_END, hold: 1, verse: true, hope: 10, say: 'קווים בקיר. מישהו ספר כאן את הימים.' },
      { id: 'bread', text: 'לקחת לחם מהמחסן', why: 'אתה רעב, ורעב מפיל את התקווה פי שניים מהר.', at: [17, 25.6], tap: true, after: ['wind'], prop: ['bread', 17, .55, 26.15], say: 'לחם. R לאכול עכשיו, או לשמור לקופסה שבתא.' },
      { id: 'water', text: 'לקחת מים מהמחסן', why: 'מים לא מלוחים. גם הם נשמרים בקופסה.', at: [19, 25.6], tap: true, after: ['wind'], prop: ['water', 19, .55, 26.15], say: 'מים. R לשתות עכשיו, או לשמור לקופסה שבתא.' },
      { id: 'spade', text: 'למצוא את חפירה במנהרה', why: 'במעבר הצר בין האולם למחסן חפרו פעם. אולי נשאר שם כלי. בלעדיו האבנים בתא לא יזוזו.', at: [11, 21.4], tap: true, after: ['wind'], prop: ['spade', 11.24, 0, 21.4], say: 'את חפירה מתקפלת. מי שחפר כאן השאיר אותה. עכשיו יש במה לפתוח את הקיר.' },
      { id: 'keep', text: 'לשים את הלחם והמים בקופסה שבתא', why: 'מה שבקופסה נשמר, ואפשר לאכול ולשתות ממנו אחר כך.', at: BOX_AT, tap: true, after: ['bread', 'water'], hope: 10, say: 'לחם ומים בקופסה. לאט לאט, שיספיק. לידה: R לאכול ולשתות.' },
      { id: 'open', text: 'לפתוח את הפיר בתא', why: 'להזיז אבנים מרעיש ומשאיר סימנים. שומר מתקרב? להפסיק, ולהסתיר בשמיכה (Q) לפני שהוא רואה.', at: [4, 7], hold: 12, after: ['keep', 'spade'], noise: true, opens: '4,8', say: 'הפיר פתוח. עכשיו צריך להסתיר אותו: אם שומר יראה פתח בקיר, הוא יסתום אותו.' },
      { id: 'bags', text: 'לזחול בפיר ולראות לאן הוא מגיע', why: 'הרוח באה מהצד השני.', at: [5, 19.8], hold: 1.5, after: ['open'], hope: 5, say: 'שקי חול, והאדמה מאחוריהם רכה.' },
    ],
    end: 'מצאת מקום לחפור בו, ואף שומר לא יודע עליו. אבל בחושך אי אפשר לחפור. צריך אור.',
  },
  140: {
    title: 'יום 140: להשיג אור',
    opening: 'יום 140. אני חלש יותר. אבל יש לי תוכנית: שני כבלים ונורה, ואז שקי החול.',
    steps: [
      { id: 'power', text: 'למשוך למטה את ידית החשמל', why: 'הכבל שצריך לאור מחובר לזרם. חייבים לכבות לפני שנוגעים בו.', at: [28, 12.6], hold: 0.9, pull: true, say: 'חושך. המצלמה כבויה, ושומר בדרך לתקן. מהר!' },
      { id: 'cable', text: 'לנתק את הכבל מהשנאי', why: 'חלק ראשון של האור.', at: [30, 14], hold: 2, needsDark: true, prop: ['cable', 29.75, .75, 14], say: 'יש כבל. לברוח מכאן לפני שהשומר מגיע.' },
      { id: 'bulb', text: 'לקחת נורה מחדר השומרים', why: 'בלי נורה אין אור. כשהחשמל נופל, השומר יוצא לתקן והחדר מתרוקן.', at: [32, 3], tap: true, prop: ['bulb', 32.2, .72, 2.7], say: 'יש נורה.' },
      { id: 'cable2', text: 'למצוא כבל שבור בחלק שקרס', why: 'הקריסה קרעה את הכבלים שם. חסר עוד חלק אחד.', at: [7, 18], tap: true, prop: ['cable', 7.4, .2, 18.4], say: 'הכבל השני אצלך.' },
      { id: 'build', text: 'לבנות את האור על המזרן', why: 'התא הוא המקום היחיד שבו אפשר לשבת בשקט.', at: [3.6, 4.4], hold: 3, after: ['cable', 'bulb', 'cable2'], hope: 25, say: 'הידיים זוכרות איך. האור הראשון כאן שהוא שלי. F מדליק, והסוללה מספיקה לדקה.' },
      { id: 'sacks', text: 'להזיז את שקי החול', why: 'החול שם רך. מאחוריהם אפשר לחפור.', at: [5, 19.8], hold: 3, after: ['build'], say: 'מאחורי השקים יש חור קטן. מישהו התחיל לחפור כאן לפניי.' },
      { id: 'dig', text: 'לחפור שלושה מטרים מאחורי שקי החול', why: 'החפירה נשמעת. כשיש צעדים: לעזוב את E, לכבות את האור (F) ולחכות. לפני בדיקה: לחזור ולהסתיר.', hold: 6, after: ['sacks'], noise: true, dig: 3 },
      { id: 'home', text: 'לחזור לתא ולהסתיר את הפיר', why: 'שומר שייכנס לבדוק צריך לראות תא רגיל.', at: [4, 6], hold: 0, needsCover: true, after: ['dig'] },
    ],
    end: 'יום 140. שלושה מטרים. האור מחזיק. מספיק להיום.',
  },
  738: {
    title: 'הלילה: לברוח',
    opening: 'הלילה. שבעה מטרים, ואני בחוץ. הוא מסתכל לתוך התא כל שתי דקות, ואני חייב להיות שם כשהוא בא.',
    steps: [
      { id: 'dig', text: 'לחפור שבעה מטרים', why: 'חופרים קצת וחוזרים. מפתחות מצלצלים? שומר יוצא לבדוק את התא. מי שנתפס לא מספיק לתמוך את הבור, והאדמה מתמוטטת. F מדליק ומכבה את האור: הסוללה מספיקה ל-80 שניות.', hold: 6, noise: true, dig: 7 },
      { id: 'root', text: 'לשבור את השורש', why: 'המטר האחרון.', at: [1, 26.2], hold: 5, after: ['dig'], noise: true, opens: '1,27', say: 'מרגישים אוויר קר.' },
      { id: 'out', text: 'לצאת', why: 'השמיים.', at: [1, 28], hold: 0, after: ['root'] },
    ],
    end: 'השקט של המנהרה מתחלף ברוח קרירה. מעליך שמיים של לילה, וכוכבים.',
  },
};
const DIG_WAY = [[5, 21], [5, 22], [5, 23], [5, 24], [5, 25], [5, 26], [4, 26], [3, 26], [2, 26], [1, 26]];
const HEARS_DIGGING = 6.5;       // meters: a guard this close hears the work itself
const DIG_CALLS_FROM = 22;       // meters: from here he only thinks he heard something, and comes to look
const SEES_INTO_TUNNEL = 5;      // meters from the sandbags: a guard this close sees a light in the tunnel and hears work in it
const TUNNEL_MOUTH = [5, 20];
const NOISE_CARRIES = 3.5;       // seconds of moving stones until a far guard hears it. It fades at half the speed
const DIG_CALL_REST = 14;        // seconds between two such times
const SECONDS_TO_HEAR = 2;       // the player's time to stop
const CELL_CHECK_EVERY = { 140: 75, 738: 120 };   // seconds. The night's number is the game's. On day 140 the check is only here: he takes things there, and they notice
const FIRST_NIGHT_CHECK = 40;
const REPAIR_SECONDS = 8;
// Hope, food, light and bombings: the numbers of the game, from Assets/Data/Levels and HopeStates.cs, HungerRules.cs, PrayerRules.cs.
// caught is the price of a catch, and catches is how many of them lose the day (0: never). bombs is the seconds between two bombings, and out is how long the power falls.
const HOPE = {
  23:  { start: 50, most: 90, caught: 5,  catches: 4, whisper: 4, wait: 60,  quiet: true,  battery: 0,  bombs: 0,  out: 0 },
  140: { start: 50, most: 75, caught: 8,  catches: 0, whisper: 5, wait: 90,  quiet: true,  battery: 60, bombs: 90, out: 5 },
  738: { start: 50, most: 60, caught: 15, catches: 0, whisper: 6, wait: 120, quiet: false, battery: 80, bombs: 70, out: 6 },
};
const HOPE_PER_MINUTE = 3, HUNGER_HURRIES = 2;       // a hungry man loses hope this many times faster
const FOOD_AT_START = 30, FOOD_PER_MINUTE = 5, HUNGRY = 25;
const VERSE_HOPE = [20, 10, 0];      // the first prayer of a day, the second, and from then on. A new verse starts it again
const DESPAIR = 25, BROKEN = 50, FAITH = 75;
const PACE = { despair: 0.6, broken: 0.8, holding: 0.92, faith: 1 };
const WORK_TIME = { despair: 2, broken: 1.5, holding: 1, faith: 1 };   // how many times longer his hands work
const IN_THE_DARK = 3;               // and without a light in the tunnel
const METRE_HOPE = 3, SHEMA_HOPE = 25;
// Food, like in the game: he takes it with E, and chooses when to eat it with R. One press eats the whole thing, bite by bite.
const BITES = 3, BITE = 10, MEAL_SECONDS = 3.2, HAND_MOVES = 0.18;
const KIND = { bread: { take: 'לקחת לחם', eat: 'לאכול את הלחם' }, water: { take: 'לקחת מים', eat: 'לשתות את המים' } };
// Where food can be on the later days. The bread is always there, and the water is in one of the two other places: he has to look for it.
const MEALS = [
  { id: 'meal0', kind: 'bread', where: 'במחסן', at: [17, 25.6], prop: ['bread', 17, .55, 26.15] },
  { id: 'meal1', kind: 'water', where: 'על השולחן של השומרים', at: [28.5, 5], prop: ['water', 28.5, .78, 4.1] },
  { id: 'meal2', kind: 'water', where: 'בפינת האולם', at: [22.6, 17.6], prop: ['water', 23, .1, 18] },
];
// The breaking point of day 140. The words and the numbers are from the game (BreakingPoint.cs).
const GUARDS_SAY = ['קול מאחורי הקיר: ״בבית שלו כבר לא מדברים עליו.״', '״אף אחד לא בא בשבילך.״'];
const PAGE = 'שני דפים ביומן, דבוקים זה לזה: ״גם לי אמרו את זה. זה הכלי שלהם, לא האמת. בבית לא שוכחים.״';
const BEFORE_THEY_SPEAK = 2, SECONDS_PER_LINE = 5, HOPE_WHEN_BROKEN = 15, HOPE_AFTER_PAGE = 40, PAGE_SECONDS = 12;
const GUARDS_ARE_BUSY = 45;          // seconds: while they talk and laugh nobody goes to check, so a broken man can reach the cell
const SACK = [7, 18.4], SACK_HOPE = 30, SECONDS_TO_WRITE = 4;
const QUIET_FROM_GUARD = 7.5;        // meters: five tiles
const MATTRESS = [3.6, 4.4], REACH = 1.5;
// What he can find besides the tasks. On day 23 every place has one thing: the dead end has the marks and their verse, the first niche is for a prayer,
// the niche behind the hall has an empty chair, and the corner of the hall a note.
const CHAIR = [12, 21];
const FINDS = {
  23: [
    { id: 'chair', at: CHAIR, text: 'להסתכל על הכיסא הריק', hope: 15, say: 'ערב שבת. כולם סביב השולחן. הם שומרים לי את הכיסא.' },
    { id: 'note', at: [22.6, 17.6], prop: ['note', 23, .5, 18], text: 'לקרוא את הפתק', hope: 15, say: 'פתק עם השמות של המשפחה שלי. קראתי אותם אחד אחד, בלי קול.' },
  ],
  140: [{ id: 'page', at: DEAD_END, text: 'לקרוא את הדף', hope: 5, say: 'דף של מי שהיה כאן לפניך: ״כאן שקט״. אפשר להתפלל כאן.' }],
  738: [{ id: 'page', at: DEAD_END, text: 'לקרוא את הדף', hope: 5, say: '״אם אתה קורא את זה, תמשיך לחפור מהמקום שבו אני הפסקתי.״' }],
};
const PRAYS_NOT = { 23: [DEAD_END, CHAIR] };   // niches that have something else
// What a guard understands. He remembers what he saw and heard, so stopping in front of him does not help.
const SECONDS_TO_UNDERSTAND = 0.35;  // from the moment he sees the work, or a sign that it was done
const SAME_ROOM = 7;                 // meters: noise this close, with nothing between them, is as good as seeing
const DOUBT_LASTS = 90;              // seconds: a second noise in this time makes him search
const LISTENS_FOR = [10, 20];        // seconds he stays and listens after the first noise and after the next ones
const SECONDS_TO_HIDE = 1;           // covering the loose stones
const WALL = { x: 4 * TILE, z: 7.2 * TILE };
const KEYS_BEFORE = 14;              // seconds: at night the keys are heard this long before the guard goes to check
const HOLE = '4,8';                // the way into the shaft, in the wall of the cell
const BLANKET = 7.38, ARM = 0.8;    // tiles: where the blanket hangs, and how far from it he can still reach it (1.2 m)
const SECONDS_TO_COVER = 1.5, SECONDS_TO_UNCOVER = 0.6, SECONDS_TO_REOPEN = 8;

/** The state of one day: what was done, what is held, and how far the work got. No drawing here, so it can be tested alone. */
class Story {
  constructor(map, sim) { Object.assign(this, { map, sim, day: STORY[map.day], done: new Set(), work: {}, dug: 0, heard: 0, rest: 0, dark: false, near: null, steps: false, ended: false, toCheck: CELL_CHECK_EVERY[map.day], checking: false, checksOn: map.day === 738, carried: [], fresh: 0 });
    if (map.day === 738) this.toCheck = FIRST_NIGHT_CHECK;
    if (map.day > 23) map.blocked.add(HOLE);
    Object.assign(this, { found: map.day > 23, covered: map.day > 23, sealed: false, rules: HOPE[map.day], hope: HOPE[map.day].start, food: FOOD_AT_START, battery: HOPE[map.day].battery, toBlast: HOPE[map.day].bombs || Infinity, blast: 0, catches: 0, lost: '', prayers: 0, prayWait: 0, shema: false, finds: new Set(), meals: (map.day === 23 ? this.day.steps.filter(s => KIND[s.id]).map(s => ({ id: s.id, kind: s.id, step: true })) : [MEALS[0], MEALS[1 + Math.floor(Math.random() * 2)]]).map(m => ({ ...m, left: BITES })), bag: [], stash: [], meal: null, hadR: false, broke: -1, isBroken: false, wrote: false, rushing: null, doubts: 0, doubtLeft: 0, hideWork: 0, carries: 0, noticed: new Set(), side: null, sideWork: 0, letGo: false, wanted: null }); }
  open() { return this.day.steps.filter(s => !this.done.has(s.id) && (s.after ?? []).every(a => this.done.has(a))); }
  nextDig() { return DIG_WAY.find(t => this.map.blocked.has(t.join())); }
  /** Where to stand for a step: a digging step moves on with the digging. */
  spot(s) { if (!s.dig) return s.at; const t = this.nextDig(), i = DIG_WAY.indexOf(t); if (!t) return DIG_WAY[DIG_WAY.length - 1]; const from = i ? DIG_WAY[i - 1] : [5, 20]; return [from[0] + (t[0] - from[0]) * .2, from[1] + (t[1] - from[1]) * .2]; }

  update(dt, holds, hides, eats) {
    const tapped = holds && !this.hadE; this.hadE = holds; this.tapped = tapped;
    const { sim, map } = this, p = sim.player, off = s => { const [x, y] = this.spot(s); return Math.hypot(p.x - x * TILE, p.z - y * TILE); };
    this.near = this.open().filter(s => off(s) < 1.6).sort((a, b) => off(a) - off(b))[0] ?? null;
    if (this.near?.needsCover && !this.covered) this.near = null;
    this.live(dt); this.bombing(dt); this.eating(dt, eats);
    const s = this.near; p.working = false;
    this.blockedBy = s?.needsDark && !this.powerless() ? 'יש בו זרם! קודם למשוך את ידית החשמל' : '';
    // What he brings to the cell is his. Until then, a guard who catches him takes it.
    if ((this.carried.length || this.fresh) && this.area() === 'cell') { sim.note(this.fresh ? 'חזרת בזמן ומה שחפרת נשמר. להסתיר את הפיר!' : 'הגעת לתא. מה שהבאת מוחבא מתחת למזרן.'); this.carried = []; this.fresh = 0; }
    this.breaking(dt);
    if (s?.id === 'open' && this.covered && holds) this.covered = false;
    this.hideWork = s?.id === 'open' && this.loose() && hides ? this.hideWork + dt : 0;
    if (this.hideWork > SECONDS_TO_HIDE) { this.covered = true; sim.note('השמיכה מסתירה את האבנים שהזזת.'); }
    if (s?.pull && !holds) this.work[s.id] = 0;   // a lever that is let go jumps back up
    if (s?.tap) { if (tapped) this.finish(s); }
    else if (s && !this.blockedBy && !this.hideWork && (holds || s.hold === 0)) {
      p.working = true; this.work[s.id] = (this.work[s.id] ?? 0) + dt / this.slow(s);
      if (this.work[s.id] >= s.hold) this.finish(s);
    }
    this.hole(dt, holds, hides);
    this.listen(dt, p.working && (s ?? this.side)?.noise);
    this.understand(dt);
    if (this.checksOn) this.cellCheck(dt);
  }

  /** Stones that were moved before the way was open. */
  loose() { return !this.found && this.work.open > 0 && !this.covered; }
  /** What a guard can see on the wall of the cell without touching anything. */
  evidence() { return this.loose() || (this.found && !this.covered && !this.sealed); }

  /** A guard who sees the work, or what is left of it, knows. From then on he does not need to see it again. */
  understand(dt) {
    const p = this.sim.player, act = this.near?.id === 'open' ? this.near : this.side, atWall = p.working && this.area() === 'cell' && act && act.text !== 'להתפלל', sign = this.evidence();
    if ((this.doubtLeft -= dt) < 0) this.doubts = 0;
    for (const g of this.sim.guards) {
      if (g.mode === 'chase' || (g.sitting > .5 && g.act?.pose === 'lie')) continue;
      this.missing(g);
      const near = act?.noise && Math.hypot(g.x - p.x, g.z - p.z) < SAME_ROOM && clearLine(this.map, g.x, g.z, p.x, p.z, seeThrough);
      const work = atWall && (near || g.sees(p) || (Math.hypot(g.x - p.x, g.z - p.z) < STEPS_RANGE && clearLine(this.map, g.x, g.z, p.x, p.z, seeThrough))), saw = work || (sign && g.sees(WALL));
      g.witness = saw ? (g.witness ?? 0) + dt : 0;
      if (g.witness < SECONDS_TO_UNDERSTAND) continue;
      g.witness = 0; this.sim.cause = work ? `${g.def.n} הבין מה אתה עושה בקיר. ` : `${g.def.n} ראה שמישהו הזיז את האבנים בקיר. `;
      this.sim.note(this.sim.cause + 'להפסיק כבר לא יעזור!'); g.runDown(p);
    }
  }

  /** Hope falls with time, and twice as fast when he is hungry. At zero he says Shema by himself, once a day. */
  live(dt) {
    this.prayWait -= dt; this.food = Math.max(0, this.food - FOOD_PER_MINUTE * dt / 60);
    if (!this.sim.verseHolds()) this.hope = Math.max(0, this.hope - HOPE_PER_MINUTE * (this.food < HUNGRY ? HUNGER_HURRIES : 1) * dt / 60);
    if (this.hope > 0) return;
    if (!this.shema) { this.shema = true; this.hope = SHEMA_HOPE; this.sim.verse(SHEMA, { stays: false }); }
    else this.lost ||= 'התקווה נגמרה, והעיניים נסגרו. היום אבוד. מנסים שוב.';
  }
  /** The power is out: he brought the switch down, or a bombing did. The cameras are blind then. */
  powerless() { return this.dark || this.blast > 0; }
  /** Every minute and a half or so a far explosion shakes the tunnel, and the power falls for a few seconds. */
  bombing(dt) {
    this.blast = Math.max(0, this.blast - dt);
    if ((this.toBlast -= dt) > 0) return;
    this.toBlast = this.rules.bombs; this.blast = this.rules.out; this.sim.blast(); this.sim.note('הפצצה רחוקה. החשמל נפל לכמה שניות, והמצלמה עיוורת.');
  }
  /** The light burns the battery only while it is on. True if there is something left. */
  burn(dt) { if (!this.rules.battery) return true; this.battery = Math.max(0, this.battery - dt); return this.battery > 0; }

  atBox() { const p = this.sim.player; return Math.hypot(p.x - BOX_AT[0] * TILE, p.z - BOX_AT[1] * TILE) < REACH; }
  /** What he can eat now: what he carries, and next to the box also what is in it. */
  next() { return this.bag.find(m => m.left > 0) ?? (this.atBox() ? this.stash.find(m => m.left > 0) : undefined); }
  /** One press of R eats the whole thing: the hand goes up, a bite after a bite, and down. He can walk while he eats. */
  eating(dt, eats) {
    const pressed = eats && !this.hadR; this.hadR = eats;
    if (!this.meal) { const m = pressed && this.next(); if (m?.kind === 'water') this.sim.bottle(true); if (m) this.meal = { m, part: 0, count: m.left, taken: 0 }; return; }
    const e = this.meal; e.part = Math.min(1, e.part + dt / MEAL_SECONDS);
    const should = Math.min(e.count, Math.max(0, Math.floor((e.part - HAND_MOVES) / (1 - 2 * HAND_MOVES) * (e.count + 1))));
    for (; e.taken < should; e.taken++) { e.m.left--; this.food = Math.min(100, this.food + BITE); this.sim.bite(e.m.kind); }
    if (e.part >= 1) { if (e.m.kind === 'water') this.sim.bottle(false); this.meal = null; this.finished(); }
  }
  /** What was eaten is gone. On day 23 he may eat all of it on the way: then nothing is left for the box, and the hope of bringing it is lost. */
  finished() {
    this.bag = this.bag.filter(m => m.left > 0); this.stash = this.stash.filter(m => m.left > 0);
    if (this.map.day !== 23 || this.done.has('keep') || this.bag.length || !this.meals.every(m => this.done.has(m.id))) return;
    this.done.add('keep'); this.sim.note(this.stash.length ? 'מה שנשאר שמור בקופסה.' : 'אכלת ושתית הכול בדרך. לא נשאר מה לשמור לאחר כך.');
  }
  /** Puts what he brought in the box. There it is safe, and he can eat it later. */
  store() { this.stash.push(...this.bag); this.bag = []; }

  /** The breaking point: in the guards' room he hears that at home they forgot him. Only the page in the cell lifts him again. */
  breaking(dt) {
    if (this.broke < 0) return;
    const was = this.broke, now = this.broke += dt, at = i => BEFORE_THEY_SPEAK + i * SECONDS_PER_LINE, passed = t => was < t && now >= t;
    GUARDS_SAY.forEach((line, i) => { if (passed(at(i))) this.sim.note(line, SECONDS_PER_LINE); });
    if (passed(at(GUARDS_SAY.length))) { this.hope = Math.min(this.hope, HOPE_WHEN_BROKEN); this.isBroken = true; this.sim.note('רק להגיע למזרן.', SECONDS_PER_LINE); }
    const p = this.sim.player;
    if (!this.isBroken || Math.hypot(p.x - MATTRESS[0] * TILE, p.z - MATTRESS[1] * TILE) > REACH) return;
    this.isBroken = false; this.broke = -1; this.hope = Math.max(this.hope, HOPE_AFTER_PAGE); this.sim.note(PAGE, PAGE_SECONDS);
  }

  raise(n) { this.hope = Math.max(this.hope, Math.min(this.rules.most, this.hope + n)); }
  /** What the hope does to the body, like in the game. */
  mood() { return this.hope >= FAITH ? 'faith' : this.hope >= BROKEN ? 'holding' : this.hope >= DESPAIR ? 'broken' : 'despair'; }
  pace() { return PACE[this.mood()]; }
  /** How many times longer digging takes. Low hope only slows him, and never stops him. */
  slow(s) { return s.dig ? WORK_TIME[this.mood()] * (this.sim.lampOn() ? 1 : IN_THE_DARK) : 1; }

  /** What he can do for himself: pray in a quiet place, eat, and take what the dead end keeps. */
  comfort() {
    const p = this.sim.player, by = ([x, y]) => Math.hypot(p.x - x * TILE, p.z - y * TILE) < REACH, r = this.rules;
    const meal = this.meals.find(m => !m.step && !m.taken && by(m.at));
    if (meal) return { text: KIND[meal.kind].take, tap: true, run: () => { meal.taken = true; this.bag.push(meal); this.sim.taken(meal); this.sim.note(`R ${KIND[meal.kind].eat} עכשיו, או לשמור לקופסה שבתא.`); } };
    if (this.bag.length && this.atBox()) return { text: 'לשים בקופסה', tap: true, run: () => { this.store(); if (this.map.day > 23 && !this.fed && this.meals.every(m => this.stash.includes(m))) { this.fed = true; this.raise(10); } this.sim.note('בקופסה זה שמור. לידה: R לאכול ולשתות, מתי שרוצים.'); } };
    if (this.map.day === 738 && !this.wrote && by(SACK)) return { text: 'לכתוב ״חטוף״ על השק', hold: SECONDS_TO_WRITE, run: () => { this.wrote = true; this.raise(SACK_HOPE); this.sim.wrote(); this.sim.note('״חטוף״. שיידעו שאני כאן.', 7); } };
    const find = FINDS[this.map.day].find(f => !this.finds.has(f.id) && by(f.at));
    if (find) return { text: find.text, hold: 1.5, run: () => { this.finds.add(find.id); this.raise(find.hope); this.sim.taken({ id: find.id, hope: find.hope }); this.sim.note(find.say, 9); } };
    if (!by(MATTRESS) && !(r.quiet && this.area() === 'niche' && !PRAYS_NOT[this.map.day]?.some(by))) return null;
    if (this.prayWait > 0) return { text: '', wait: 'אפשר יהיה להתפלל שוב עוד מעט', hold: 0 };
    if (this.hope >= r.most - 1) return null;
    const near = this.sim.guards.some(g => Math.hypot(g.x - p.x, g.z - p.z) < QUIET_FROM_GUARD), worth = VERSE_HOPE[Math.min(2, this.prayers)];
    const pray = part => { this.prayers++; this.prayWait = r.wait; this.raise(worth * part); if (part === 1 && worth) this.sim.verse(nextVerse()); else this.sim.note(part < 1 ? 'שומר מתקרב, והתפילה נקטעה.' : 'המילים כבר לא נוגעות. צריך משהו חדש.', 7); };
    if (near && this.sideWork > 0 && this.sideKey === 'להתפלל') { this.sideWork = 0; pray(.5); return null; }
    if (near) return { text: '', wait: 'שומר קרוב מדי. לא שקט כאן', hold: 0 };
    return { text: 'להתפלל', hold: r.whisper, run: () => pray(1) };
  }

  /**
   * The hole in the wall. A blanket hides it, and he has to put it back himself, from the cell or from inside the shaft.
   * A guard who comes in and sees an open hole blocks it with stones.
   */
  hole(dt, holds, hides) {
    const p = this.sim.player, x = Math.abs(p.x / TILE - 4), y = p.z / TILE, inCell = x < .9 && y > BLANKET - ARM && y < BLANKET, inside = x < .5 && y > BLANKET && y < BLANKET + ARM;
    if (!holds && !hides) this.letGo = false;
    this.side = null; if (this.near) { this.sideWork = 0; return; }
    if (!this.found || !(inCell || inside)) this.side = this.comfort();
    else if (this.sealed) this.side = inCell ? { text: 'לפנות שוב את האבנים', hold: SECONDS_TO_REOPEN, noise: true, run: () => { this.sealed = false; this.uncover(); } } : null;
    else if (this.covered) this.side = { key: 'Q', text: 'להזיז את השמיכה', hold: SECONDS_TO_UNCOVER, run: () => this.uncover() };
    else this.side = { key: 'Q', text: inCell ? 'להסתיר את הפיר בשמיכה' : 'למשוך את השמיכה מאחוריך', hold: SECONDS_TO_COVER, run: () => { this.covered = true; this.map.blocked.add(HOLE); this.sim.note('הפיר מוסתר.'); } };
    if ((this.side?.text ?? '') !== this.sideKey) { this.sideKey = this.side?.text ?? ''; this.sideWork = 0; }
    const held = this.side?.key === 'Q' ? hides : holds;   // Q is always the blanket, and E is everything else
    if (this.side?.tap) { if (this.tapped && !this.letGo) { this.letGo = true; this.side.run(); this.side = null; } return; }
    if (!this.side?.hold || !held || this.letGo) { if (!this.side?.noise) this.sideWork = 0; return; }
    p.working = true;
    if ((this.sideWork += dt) >= this.side.hold) { this.sideWork = 0; this.letGo = true; this.side.run(); this.side = null; }
  }
  /** The blanket closes the way, but it is thin: whoever is in the shaft can crawl right up to it. */
  behindBlanket(x, y) { return x + ',' + y === HOLE && this.covered && this.found && this.area() === 'shaft'; }
  uncover() { this.covered = false; this.map.blocked.delete(HOLE); this.sim.opened(HOLE); }
  seal() { this.sealed = true; this.covered = false; this.sideWork = 0; this.map.blocked.add(HOLE); this.sim.closed([4, 8]); }

  area() { const p = this.sim.player; return areaAt(this.map, toTile(p.x), toTile(p.z)); }
  inTunnel() { return this.area() === 'dig'; }

  /**
   * Somebody saw him outside: a guard or the camera. Running to the cell does not erase that: a guard comes after him, and into the cell.
   * There he takes what was brought on this outing, even if it is already under the mattress. The time until he comes is for hiding the shaft.
   */
  hunt(who, seen) {
    if (this.wanted?.guard) return this.wanted.guard;
    const p = this.sim.player, g = who ?? this.sim.guards.filter(q => q.mode !== 'chase' && !(q.errand && !q.errand.check)).sort((a, b) => Math.hypot(a.x - p.x, a.z - p.z) - Math.hypot(b.x - p.x, b.z - p.z))[0];
    this.seenOutside(seen); this.wanted.guard = g; if (this.rushing === g) this.rushing = null;
    if (!g) return null;
    this.checking = true;
    g.alarm = 1; g.send({ check: true, run: true, t: [6, 5], face: -2.4, sec: 3, way: 'רץ לחפש אותך בתא', say: 'עושה חיפוש בתא', done: () => {
      this.checking = false; const open = this.evidence();
      if (this.area() !== 'cell') { this.sim.cause = `${seen}, מצא תא ריק ורץ לחפש. `; this.sim.note('השומר מצא תא ריק. הוא רץ לתפוס אותך!'); return g.runDown(this.sim.player); }
      this.sim.caught(g, open ? `${seen}. הוא נכנס לתא, עשה חיפוש וראה פתח בקיר.` : `${seen}, והשומר נכנס לתא ועשה חיפוש.`, true);
    } });
    return g;
  }

  /** From this moment what he carries is lost, even if he gets it to the cell. */
  seenOutside(why) { this.wanted ??= { ids: [...this.carried], meals: [...this.bag], why }; }

  /** What a catch costs. Returns the words that explain it. */
  lose() {
    const said = []; this.hope = Math.max(0, this.hope - this.rules.caught); this.meal = null;
    if (++this.catches === this.rules.catches) this.lost = `תפסו אותך ${this.catches} פעמים. היום אבוד, ומתחילים אותו מחדש.`; this.rushing = null; for (const g of this.sim.guards) g.witness = 0;
    if (this.wanted) { for (const id of this.wanted.ids) if (this.done.has(id) && !this.carried.includes(id) && !this.done.has('build')) this.carried.push(id); for (const m of this.wanted.meals) if (!this.bag.includes(m) && this.stash.includes(m)) { this.stash = this.stash.filter(q => q !== m); this.bag.push(m); } this.wanted = null; }
    // He is brought back to the cell. If the hole is open, or if he was caught inside the shaft, the guard sees it.
    // The pit stays a secret: they find him next to the sandbags, and do not look behind them.
    if (this.found && !this.sealed && (!this.covered || this.area() === 'shaft')) { this.seal(); said.push('הם גילו את הפיר וסתמו אותו באבנים.'); }
    if (this.carried.length) {
      for (const id of this.carried) { this.done.delete(id); this.noticed.delete(id); this.sim.returned(this.day.steps.find(s => s.id === id)); }
      if (!this.dark && this.carried.includes('cable')) this.done.delete('power');
      this.carried = []; said.push('השומר לקח את מה שהבאת מהיציאה הזאת.');
    }
    // The food of this trip goes back to its place, without the bites he already took.
    if (this.bag.length) {
      for (const m of this.bag.filter(q => q.left > 0)) { m.taken = false; if (m.step) { this.done.delete(m.id); this.done.delete('keep'); this.sim.returned(this.day.steps.find(s => s.id === m.id)); } else this.sim.returned(m); }
      this.bag = []; said.push('הוא לקח את האוכל שהבאת, והחזיר אותו למקום.');
    }
    // The metres of this trip were not supported yet, so the earth falls back.
    if (this.fresh) said.push(`לא הספקת לתמוך את הבור, והאדמה התמוטטה: ${this.fresh === 1 ? 'מטר אחד אבד' : this.fresh + ' מטרים אבדו'}.`);
    for (; this.fresh > 0; this.fresh--) {
      const t = DIG_WAY[this.map.day === 738 ? 2 + this.dug : this.dug - 1]; this.map.blocked.add(t.join()); this.sim.closed(t); this.dug--; this.done.delete('dig');
    }
    if (this.loose()) { this.work.open = 0; said.push('הוא החזיר את האבנים למקום.'); }
    this.heard = 0; this.checking = false; this.toCheck = CELL_CHECK_EVERY[this.map.day]; for (const g of this.sim.guards) if (g.errand?.check) g.nextErrand();
    this.checksOn ||= this.map.day > 23;
    return said.join(' ') || 'הפעם לא היה עליך כלום.';
  }

  finish(s) {
    const { sim, map } = this; this.work[s.id] = 0;
    if (s.dig) { const t = this.nextDig(); map.blocked.delete(t.join()); sim.opened(t.join()); this.dug++; this.fresh++; this.raise(METRE_HOPE); sim.note(`עוד מטר. נשארו ${s.dig - this.dug}.`); if (this.dug < s.dig) return; }
    if (s.opens === HOLE) { this.found = true; this.letGo = true; this.uncover(); } else if (s.opens) { map.blocked.delete(s.opens); sim.opened(s.opens); }
    this.done.add(s.id); sim.taken(s); const meal = this.meals.find(m => m.id === s.id); if (meal) this.bag.push(meal); else if (s.prop) this.carried.push(s.id); if (s.hope) this.raise(s.hope); if (s.verse) { this.prayers = 0; sim.verse(VALLEY); } if (s.id === 'keep') this.store(); if (this.done.has('cable') && this.done.has('bulb')) this.done.add('power'); if (s.say) sim.note(s.say);
    if (s.id === 'bulb' && !this.heardThem) { this.heardThem = true; this.broke = 0; this.toCheck = Math.max(this.toCheck, GUARDS_ARE_BUSY); }
    if (s.id === 'power') this.cut();
    if (this.day.steps.every(q => this.done.has(q.id))) { this.ended = true; sim.ended(this.day); }
  }

  /** The power stays off until a guard walks to the panel and repairs it. The guards' room is the first to notice. */
  cut() {
    this.dark = true; const [x, y] = [28, 13], home = g => areaAt(this.map, ...g.tile()) === 'guards' ? 0 : 1;
    const g = this.sim.guards.slice().sort((a, b) => home(a) - home(b) || Math.hypot(a.x - x * TILE, a.z - y * TILE) - Math.hypot(b.x - x * TILE, b.z - y * TILE))[0];
    g.send({ t: [x, y], face: 0, sec: REPAIR_SECONDS, way: 'הולך לתקן את החשמל', say: 'מתקן את הלוח', done: () => this.repaired() });
  }
  repaired() {
    this.dark = false; this.sim.note(this.checksOn ? 'השומר תיקן את החשמל.' : 'השומר תיקן את החשמל, והבין שמישהו הוריד את הידית. מעכשיו הם בודקים שאתה בתא!'); this.checksOn = true;
    if (!this.done.has('cable') || !this.done.has('bulb')) this.done.delete('power');   // he can bring it down again
  }

  listen(dt, noisy) {
    const { sim } = this, inside = this.inTunnel() || !!this.near?.dig, mouth = { x: TUNNEL_MOUTH[0] * TILE, z: TUNNEL_MOUTH[1] * TILE };
    // In the tunnel everything is heard and seen at its mouth, next to the sandbags. There the lamp gives him away like the noise.
    const p = inside ? mouth : sim.player, far = g => Math.hypot(g.x - p.x, g.z - p.z), s = this.near ?? this.side;
    const close = sim.guards.filter(g => far(g) < (inside ? SEES_INTO_TUNNEL : HEARS_DIGGING) && !(g.sitting > .5));
    this.threat = close.length > 0; const gives = noisy || (inside && sim.lampOn());
    this.steps = (inside || !!s?.noise) && sim.guards.some(g => far(g) < DIG_CALLS_FROM && g.moving);
    this.heard = Math.max(0, Math.min(1, this.heard + (gives && close.length ? dt / SECONDS_TO_HEAR : -dt / 2)));
    this.rest -= dt;
    this.carries = Math.max(0, this.carries + (noisy ? dt : -dt / 2));
    if (noisy && this.rest < 0 && (inside || this.carries > NOISE_CARRIES)) { const g = sim.guards.find(q => far(q) < DIG_CALLS_FROM); if (g) { this.rest = DIG_CALL_REST; g.hear(p.x, p.z, 'מה הרעש הזה?', .35, g.alarm > .5); } }
    this.gives = gives;
    if (this.heard >= 1) { this.heard = 0; if (!this.rushing) this.rush(close[0], inside); }
  }

  /** He saw somebody for a moment and did not find him. So he goes to see who is not in the cell. */
  lookIn(g) {
    if (this.checking || this.wanted || g.errand) return;
    this.checking = true; this.sim.note(`${g.def.n} ראה מישהו לרגע, והולך לבדוק שאתה בתא!`, 7);
    this.sendToCheck(g);
  }

  /** He knows what should be on the table. When it is gone, he goes to look for it in the cell. */
  missing(g) {
    if (this.map.day === 23 || g.errand?.check) return;
    for (const s of this.day.steps) {
      if (!s.prop || s.id === 'cable2' || (s.id === 'bulb' && this.broke >= 0) || !this.done.has(s.id) || this.noticed.has(s.id) || !g.sees({ x: s.at[0] * TILE, z: s.at[1] * TILE })) continue;
      this.noticed.add(s.id); g.alarm = 1; this.checksOn = true; this.toCheck = Math.min(this.toCheck, 12);
      this.sim.note(`${g.def.n} ראה ש${s.id === 'bulb' ? 'הנורה נעלמה' : 'הכבל נעלם'}. בודקים את התא!`, 7);
    }
  }

  /** He heard the work or saw the light. He runs there, and catches whoever did not stop until he came. */
  rush(g, inside) {
    if (g.mode === 'chase' || this.wanted?.guard === g) return;
    this.doubts++; this.doubtLeft = DOUBT_LASTS;
    this.rushing = g; g.alarm = 1; this.sim.note(`${g.def.n} ${inside ? 'שמע משהו מהבור' : 'שמע אותך'} ורץ לכאן! להפסיק${inside ? ' ולכבות את האור' : ''}!`);
    g.send({ check: true, run: true, t: inside ? [5, 19] : [6, 5], face: inside ? Math.PI : -2.4, sec: 2, way: 'רץ לבדוק רעש', say: 'מקשיב', done: () => {
      this.rushing = null; const open = !inside && this.evidence();
      if (this.gives) this.sim.caught(g, inside ? `${g.def.n} בא לבדוק, ואתה לא הפסקת.` : `${g.def.n} נכנס ומצא אותך מזיז אבנים.`);
      else if (open) this.sim.caught(g, `${g.def.n} נכנס וראה פתח בקיר.`);
      else if (!inside && this.doubts > 1 && this.covered) { this.covered = false; this.sim.caught(g, `${g.def.n} כבר שמע רעש מכאן קודם. הוא הרים את השמיכה.`); }
      else this.stay(g, inside);
    } });
  }

  /** He found nothing, but he heard something. So he does not leave: he stands close and listens. */
  stay(g, inside) {
    this.sim.note(`${g.def.n} לא מצא כלום, אבל הוא חושד. הוא נשאר ${inside ? 'ליד השקים' : 'ליד התא'} ומקשיב.`, 7);
    g.send({ check: true, t: inside ? [5, 18] : [8, 5], face: inside ? Math.PI : -Math.PI / 2, sec: LISTENS_FOR[Math.min(this.doubts, 2) - 1] ?? LISTENS_FOR[0], way: 'חושד', say: 'עומד בשקט ומקשיב', done: () => this.sim.note(`${g.def.n} הלך.`) });
  }

  cellCheck(dt) {
    if (this.checking) return;
    if ((this.toCheck -= dt) > 0) return;
    const free = this.sim.guards.filter(g => !g.errand && g.mode !== 'chase'), g = free.find(q => q === this.sim.guards[2]) ?? free.find(q => q === this.sim.guards[1]) ?? free[0];
    if (!g) return;
    this.checking = true; this.sendToCheck(g);
  }

  sendToCheck(g) {
    g.send({ check: true, t: [6, 5], face: -2.4, sec: 3, way: 'הולך לבדוק את התא', say: 'מסתכל סביב בתא', done: () => {
      this.checking = false; this.toCheck = CELL_CHECK_EVERY[this.map.day] ?? Infinity;
      if (this.area() === 'cell' && this.evidence()) this.sim.caught(g, 'השומר נכנס וראה פתח פתוח בקיר.');
      else if (this.area() === 'cell') this.sim.note('השומר ראה אותך בתא והלך. עכשיו יש לך זמן עד הבדיקה הבאה.');
      else { this.sim.cause = 'התא היה ריק. '; this.sim.note('השומר מצא תא ריק. הוא רץ לתפוס אותך!'); g.runDown(this.sim.player); }
    } });
  }
}
