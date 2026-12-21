<div dir="rtl" lang="he">

# Light in the Tunnel — מטלה 8: כניסה, שמירה בענן ובדיקות עם שחקנים

מאגר של מטלה 8 בקורס פיתוח משחקי מחשב (5787) באוניברסיטת אריאל. כאן המשחק "אור במנהרה", **בתלת-ממד ובגוף ראשון**, עם כל ארבע הרמות: שלב הלימוד, הרמה הקלה, הבינונית והקשה, והסוף.

המאגר ממשיך את [מטלה 7](https://github.com/Game-development-Ariel/EX7). במטלה 8 נוספו [כניסה עם שם ושמירה בענן](#כניסה-ושמירה-בענן-מטלה-8).

מטלה 7 המשיכה את [מטלה 6](https://github.com/Game-development-Ariel/ex6), שבה נבנו תהליך הפתיחה, שלב הלימוד והמפות של שלוש הרמות. במטלה 7 נבנה המשחק עצמו בתוך הרמות (משימות, תקווה, חפירה, הפצצות, בדיקת התא והסוף), ותוקנו התקלות שהתגלו.

* **לשחק בדפדפן:** https://game-dev-ariel.itch.io/ex8-light-in-the-tunnel
* מסמך העיצוב של המשחק: [dramatic-elements.md](https://github.com/Game-development-Ariel/ex5/blob/main/dramatic-elements.md)
* הרכיבים הרשמיים (מטלה 4), עם חוויית השחקן והגבולות: [docs/formal-elements.md](docs/formal-elements.md)
* שאלות ה-playtest, המדידות של הבוטים והתשובות (חלקים ב ו-ג): [docs/playtest-questions.md](docs/playtest-questions.md)
* דוח השימוש בבינה מלאכותית: [AI_REPORT.md](AI_REPORT.md)

## מצב העבודה

| רמה | מה עושים בה | מצב |
|---|---|---|
| **שלב הלימוד** (יום 1) | סרט הפתיחה, הימים הקפואים, ואז: לפתוח את הדלת, להביא מים ולחזור למזרן בלי להיתפס | בנוי. בסופו Enter ממשיך לרמה הקלה |
| **קלה** (יום 23) | למצוא את סימני הספירה של הקודמים, לגלות את קיר השקים, ולהביא אוכל ומים למזרן | בנוי |
| **בינונית** (יום 140) | לבנות מנורה משני כבלים ונורה, להזיז את השקים ולחפור שלושה מטרים. באמצע: נקודת השבירה. הפצצות מפילות את החשמל | בנוי |
| **קשה** (הלילה) | לחפור את שבעת המטרים האחרונים ואת השורש, בכמה גיחות: שומר בודק את התא בערך כל שתי דקות, ולמנורה יש סוללה | בנוי |
| **הסוף** | הידיים באדמה, כוכבים, הספירה עד יום 738 והזריחה | בנוי |

פירוט בפרק [המשחק ברמות](#המשחק-ברמות-מטלה-7), ורשימת התקלות שתוקנו בפרק [תקלות שתוקנו](#תקלות-שתוקנו).

## תהליך הפתיחה: מה רואים

**למה סרט, ולא שליטה מהשנייה הראשונה.** חוויית השחקן שתכננו היא המעבר מהשמחה של המסיבה לאימה של השבי, ובסוף חוסר אונים: השחקן "רק צופה", כמו הגיבור, שאין לו שליטה על מה שקורה לו. לכן החלטנו שהפתיחה היא סרט. מי שרוצה לשחק מיד יכול לדלג עליו ב-Enter כבר מהשנייה הראשונה, וההנחיה לזה כתובה על המסך כל הסרט. אחרי הסרט, הימים הקפואים מלמדים מה מעלה ומוריד תקווה. בשלב הלימוד חץ זז ותיבת מקשים מראים בכל רגע מה עושים.

0. **התפריט הראשי.** שם המשחק על מסך שחור, עם אור חלש שמהבהב כמו נורה רחוקה. "Begin" מתחיל את הסרט ושלב הלימוד. מתחתיו יש כפתור לכל אחת משלוש הרמות, ו-"How to play" פותח דף עם המקשים. הכפתורים עובדים בעכבר, וגם בחצים וב-Enter.
1. **סרט הפתיחה** (55 שניות, בלי שליטה, לפי "הפתיחה, שנייה אחרי שנייה" במסמך העיצוב). הסרט הוא סצנה מונפשת בשכבות:

| שנייה | מה רואים | מה שומעים |
|---|---|---|
| 0 עד 3 | מסך שחור: "Play with headphones, in the dark." | שקט |
| 3 עד 15 | המסיבה לפני הזריחה: צלליות בלי פנים קופצות בקצב, ואלומות אור צבעוניות סורקות את השמיים. השמיים מתבהרים לאט | המוזיקה |
| 15 עד 18 | השמש עולה, ויד מורמת אל השמיים עם הצמיד מהפסטיבל, שזוהר בצבעי המסיבה | המוזיקה בשיא |
| 18 | הכול קופא לשנייה | המוזיקה נקטעת |
| 19 עד 30 | שובלי רקטות בשמיים, הצלליות רצות לכל הכיוונים, עשן עולה, הצבעים דוהים והתמונה רועדת | דופק |
| 30 עד 40 | הנפילה: התמונה נוטה, והשוליים משחירים | נשימה |
| 40 עד 45 | ידיים נכנסות משני צדי המסך, ואז שחור | נשימה |
| 50 עד 55 | "The seventh of October." | שקט |

   לא רואים פנים, לא רואים מי יורה ולא רואים אף אחד נפגע. Enter מדלג על הסרט, כבר בפעם הראשונה (אפשר לכבות את זה ב-Inspector של OpeningFilm, בשדה Can Skip First Viewing).

2. **ההתעוררות.** העיניים נפתחות לאט, נעצמות שוב, ונפתחות. הגיבור שוכב ליד המזרן ומסתכל על דלת התא.

   **הימים הקפואים (ימים 1 עד 5).** כמו במסמך העיצוב: חמישה ימים הגיבור לא מסוגל לזוז מפחד. בכל יום קורה דבר אחד, ולשחקן יש פעולה אחת עם E. הדבר היחיד שמשתנה הוא מד התקווה, והסיבה לכל שינוי נכתבת לידו. כשהתקווה נמוכה שדה הראייה צר וחשוך, והוא נפתח כשהיא עולה. כך השחקן לומד מה מוריד תקווה ומה מעלה אותה לפני שעשה צעד, ומבין למה שלב הלימוד מתחיל ביום 5.

   | יום | מה קורה | מה E עושה | התקווה |
   |---|---|---|---|
   | 1 | צעדים מתקרבים ומתרחקים, וצחוק מאחורי הדלת | לעצום עיניים | 15, ויורדת ל-10 |
   | 2 | מגש על הרצפה: חצי פיתה ומים מלוחים | לאכול ולשתות | 15 |
   | 3 | המגש שוב | לאכול, ולחרוט קו בקיר | 20 |
   | 4 | המגש, ושומר שעובר במסדרון | לאכול, ולהקשיב | 25 |
   | 5 | אין מגש. הפה יבש | להסתכל על הצמיד | 30, והגיבור קם |

   מי שמנסה ללכת רואה את המחשבה של אותו יום ("No. Not now."). מי שמדלג על הסרט מדלג גם על הימים, ומתחיל עם אותה תקווה (30).
3. **שלב הלימוד (הבור, יום 5).** כל צעד מציג מחשבה של הגיבור ואת המקשים בתיבה למטה. חץ זוהר מרחף מעל היעד, וסמן על המסך מראה את הכיוון ואת המרחק אליו גם כשהוא מאחורי קיר:

| צעד | מה השחקן לומד | מתי הצעד נגמר |
|---|---|---|
| 1 | להסתכל סביב עם העכבר | כשהסתובב 120 מעלות |
| 2 | ללכת עם WASD, אל היומן שליד הקיר | כשהגיע ליומן |
| 3 | לפתוח את דלת התא עם E | כשהדלת נפתחה |
| 4 | להביא את בקבוק המים בלי להיכנס לאור הפנס של השומר | כשהרים את הבקבוק |
| 5 | לחזור עם המים למזרן | כשהגיע למזרן. השלב נגמר, ו-Enter מתחיל אותו מחדש |

### העולם

המנהרה בנויה מבטון יצוק: במסדרונות יש תקרה מקושתת, ובחדרים ובצמתים תקרה שטוחה. לאורך המסדרונות עוברים צינור וכבל, ונורות חלשות תלויות על חוט ומהבהבות. בתא יש מזרן, דלי, יומן וקיר הספירה עם הקווים של מי שהיה כאן קודם. המים עומדים על ארגזי סיוע בגומחה בצד הרחוק.

השומר מסייר במסדרון שמקיף את התא. שומעים את הצעדים שלו בתלת-ממד (מאיזה כיוון ובאיזה מרחק), ורואים את אלומת הפנס שלו באוויר ואת האור שלה על הקירות. **אור הוא להיראות:** מי שעומד באלומה נחשף. החשיפה מתמלאת מהר יותר ככל שהשומר קרוב, ומתרוקנת כשיוצאים מהאור. בזמן הזה שולי המסך מתכהים והדופק מתגבר, כך שיש רגע לברוח. חשיפה מלאה היא היתפסות: יורדות 5 נקודות תקווה, הבקבוק חוזר למקומו, והגיבור חוזר לתא. שתי הגומחות הקטנות שבצדי המסדרון הן מקום להסתתר בו עד שהשומר עובר.

בשלב הזה התקווה לא יורדת מתחת ל-25, כך שאי אפשר להפסיד בשלב הלימוד. **תקווה היא כוח:** ככל שיש יותר תקווה, האור החלש סביב הגיבור מגיע רחוק יותר.

## איך משחקים

* **עכבר:** מבט. הלחיצה הראשונה תופסת את העכבר, ו-Esc משחרר אותו.
* **WASD או חצים:** הליכה.
* **E:** להשתמש במה שמולך: לפתוח דלת, לקחת חפץ, לגעת בסימנים. בדברים שלוקחים זמן (לחפור, להזיז שקים, להתפלל) **מחזיקים** את E עד שהפס מתמלא. מה שנעשה עד עכשיו נשמר גם אם עוזבים באמצע.
* **R:** לאכול או לשתות (ביום 23): ממה שביד, ועל המזרן גם ממה ששמור מתחתיו. תמיד נשאר חלק למשימה.
* **F:** להדליק ולכבות את המנורה (מיום 140, אחרי שבונים אותה). במנהרה שהגיבור חופר אין אור אחר.
* **Shift שמאלי (בעמידה):** להקשיב. כל עוד מקשיבים רואים סימן קטן בכיוון של כל שומר קרוב, גם מאחורי קיר.
* **Esc או P:** חלון עצירה, עם הגדרות מהירות (עוצמת קול, מהירות עכבר, בהירות), Restart ו-Main menu.
* **Enter או רווח:** דילוג על הפתיחה. Enter גם ממשיך לרמה הבאה אחרי סוף רמה.

**החוקים בקצרה:** התקווה (הפס למעלה) יורדת לאט עם הזמן, ויורדת הרבה כשנתפסים. משימה שהושלמה, מטר שנחפר ותפילה במקום שקט מעלים אותה. תקווה נמוכה מאטה את ההליכה ואת החפירה, אבל אף פעם לא עוצרת אותן. מי שנתפס חוזר למזרן ומאבד את מה שהחזיק בידיים (החפצים חוזרים למקומם). על המזרן הגיבור בטוח: שם הוא אמור להיות. כשהתקווה מגיעה לאפס הוא אומר "שמע ישראל" ומקבל כוח פעם אחת. בפעם השנייה היום אבוד, והרמה מתחילה מחדש.

## המחלקות

### הפתיחה

| מחלקה | מה היא עושה |
|---|---|
| [MainMenu](Assets/Scripts/UI/MainMenu.cs), [ImageFlicker](Assets/Scripts/UI/ImageFlicker.cs) | התפריט הראשי: שני דפים, דעיכה ביציאה, והרמת GameStarted. ImageFlicker הוא האור שמהבהב מאחורי הכותרת |
| [PauseMenu](Assets/Scripts/UI/PauseMenu.cs) | החלון שנפתח ב-Esc: עוצר את הזמן ואת הצליל, ומציע הגדרות מהירות, Restart (ישר לשלב, בלי התפריט והסרט) ו-Main menu. בדפדפן ה-Esc הראשון רק משחרר את העכבר, ולכן החלון נפתח גם כשהעכבר משתחרר |
| [GameSettings](Assets/Scripts/Game/GameSettings.cs), [RestartNote](Assets/Scripts/Game/RestartNote.cs) | ההגדרות של השחקן: נשמרות ב-PlayerPrefs ומופעלות על הצליל, על העכבר ועל חשיפת התמונה. RestartNote הוא הפתק "להתחיל ישר בשלב": נכתב ב-PlayerPrefs לפני הטעינה מחדש של הסצנה, ונמחק מיד כשקוראים אותו |
| [DefaultKeys](Assets/Scripts/Game/DefaultKeys.cs), [SceneNumbers](Assets/Scripts/Game/SceneNumbers.cs) | קבועים במקום אחד: המקשים של ברירת המחדל לכל הפעולות, והמספר של סצנת התפריט |
| [OpeningTimeline](Assets/Scripts/Opening/OpeningTimeline.cs), [OpeningBeat](Assets/Scripts/Opening/OpeningBeat.cs) | הסרט כנתונים: רשימת חלקים, ולכל חלק זמן התחלה, כיתוב, המראה הרצוי, מהירות המעבר וצליל. משנים אותם ב-Inspector, בנכס [OpeningTimeline](Assets/Data/OpeningTimeline.asset) |
| [OpeningLook](Assets/Scripts/Opening/OpeningLook.cs) | המראה של התמונה ברגע אחד: צבעי השמיים, ועוצמה מ-0 עד 1 לכל שכבה (ריקוד, אלומות, צמיד, בהלה, רקטות, עשן, נפילה, ידיים, שוליים, רעידה) |
| [OpeningFilm](Assets/Scripts/Opening/OpeningFilm.cs) | מחכה ל-GameStarted מהתפריט, מנגן את ציר הזמן, מקרב את המראה שעל המסך למראה של החלק הנוכחי, מטפל בדילוג ובקפיאה, ובסוף מרים את OpeningFinished |
| [OpeningSky](Assets/Scripts/UI/OpeningSky.cs), [OpeningBeams](Assets/Scripts/UI/OpeningBeams.cs), [OpeningCrowd](Assets/Scripts/UI/OpeningCrowd.cs), [OpeningRockets](Assets/Scripts/UI/OpeningRockets.cs), [OpeningSmoke](Assets/Scripts/UI/OpeningSmoke.cs), [OpeningBracelet](Assets/Scripts/UI/OpeningBracelet.cs), [OpeningHands](Assets/Scripts/UI/OpeningHands.cs) | שכבה אחת של התמונה כל אחת. כל שכבה קוראת את הערך שלה מ-OpeningFilm.Look ומציירת אותו |
| [OpeningCamera](Assets/Scripts/UI/OpeningCamera.cs) | ה"מצלמה" של הסרט: רעידה, התקרבות לצמיד, והנפילה |
| [OpeningScreen](Assets/Scripts/UI/OpeningScreen.cs) | הכיתוב, השוליים הכהים ורמז הדילוג |
| [OpeningAudio](Assets/Scripts/Audio/OpeningAudio.cs) | המוזיקה של המסיבה והצליל של כל חלק |
| [RocketAlarm](Assets/Scripts/Audio/RocketAlarm.cs) | האזעקה ו"צבע אדום" בזמן ההתקפה: נשמעים לפי כמות הרקטות, הסירנה חלשה ברקע והקול בולט מעליה |
| [EyesOpening](Assets/Scripts/UI/EyesOpening.cs) | העיניים שנפתחות. בסוף מורם EyesOpen, והימים הקפואים מתחילים. גם המסך השחור של היתפסות ושל סוף השלב. אחרי היתפסות העיניים נשארות סגורות כל זמן שנשמעות המכות, ואז מורם HeroRecovered |

### שלב הלימוד

| מחלקה | מה היא עושה |
|---|---|
| [FrozenDays](Assets/Scripts/FrozenDays/FrozenDays.cs), [FrozenDay](Assets/Scripts/FrozenDays/FrozenDay.cs), [FrozenDaysPlan](Assets/Scripts/FrozenDays/FrozenDaysPlan.cs) | הימים הקפואים: רשימת הימים היא נכס ([FrozenDays.asset](Assets/Data/FrozenDays.asset)), והרכיב עובר עליהם לפי הסדר, משנה את התקווה, ובסוף מקים את הגיבור ומרים את HeroAwake |
| [FrozenDaysView](Assets/Scripts/UI/FrozenDaysView.cs), [TunnelVision](Assets/Scripts/UI/TunnelVision.cs) | התצוגה של הימים (כותרת היום על שחור, מחשבות, הסיבה ליד מד התקווה, הפעולה של היום), ושדה הראייה שנפתח עם התקווה |
| [TutorialDirector](Assets/Scripts/Tutorial/TutorialDirector.cs) | מריץ את צעדי ההדרכה אחד אחרי השני. אם צעד שהושלם בוטל (הגיבור נתפס עם המים והם חזרו לארגזים), הוא חוזר אליו, והחץ מצביע שוב על המים |
| [TutorialStep](Assets/Scripts/Tutorial/TutorialStep.cs) | צעד אחד: מחשבה, מקשים, יעד לחץ, ו"מתי נגמר" |
| [LookAroundStep](Assets/Scripts/Tutorial/LookAroundStep.cs), [ReachStep](Assets/Scripts/Tutorial/ReachStep.cs), [EventStep](Assets/Scripts/Tutorial/EventStep.cs) | שלושת סוגי הצעדים: הסתובב מספיק, הגיע למקום, או שאירוע הורם |
| [GuideArrow](Assets/Scripts/Tutorial/GuideArrow.cs) | החץ התלת-ממדי שמרחף מעל היעד של הצעד |
| [ScreenEdge](Assets/Scripts/UI/ScreenEdge.cs) | החשבון של הסמן: איפה הוא על המסך, ולאן החץ שלו פונה כשהיעד בצד או מאחור |
| [TargetIndicator](Assets/Scripts/UI/TargetIndicator.cs) | הסמן על המסך: על היעד כשהוא בשדה הראייה, ובשולי המסך עם חץ לכיוון שלו כשהוא בצד או מאחור. מציג גם מרחק |
| [TutorialHint](Assets/Scripts/UI/TutorialHint.cs) | תיבת המקשים והמחשבה של הצעד |

### הגיבור

| מחלקה | מה היא עושה |
|---|---|
| [FirstPersonMovement](Assets/Scripts/Player/FirstPersonMovement.cs) | הליכה בתלת-ממד עם CharacterController, האצה רכה וכוח משיכה |
| [MouseLook](Assets/Scripts/Player/MouseLook.cs) | מבט עם העכבר: הגוף מסתובב לצדדים, והראש נוטה למעלה ולמטה |
| [MouseCatcher](Assets/Scripts/Player/MouseCatcher.cs) | תופס את העכבר בלחיצה ומשחרר אותו ב-Esc. PlayerFreeze מכבה אותו כשאין שליטה |
| [HeadBob](Assets/Scripts/Player/HeadBob.cs), [HeroSteps](Assets/Scripts/Audio/HeroSteps.cs) | הראש עולה ויורד בהליכה, וצליל צעד נשמע בדיוק כשהרגל נוחתת |
| [TurnMeter](Assets/Scripts/Player/TurnMeter.cs) | סופר כמה מעלות הגיבור הסתובב (לצעד הראשון) |
| [Hope](Assets/Scripts/Player/Hope.cs), [HopeLight](Assets/Scripts/Player/HopeLight.cs) | התקווה (עם רצפה), והאור סביב הגיבור שגדל איתה |
| [BottleCarrier](Assets/Scripts/Player/BottleCarrier.cs), [HeldBottle](Assets/Scripts/Player/HeldBottle.cs) | האם הגיבור נושא את הבקבוק, והבקבוק שנראה ביד |
| [PlayerFreeze](Assets/Scripts/Player/PlayerFreeze.cs), [PlayerRespawn](Assets/Scripts/Player/PlayerRespawn.cs) | אין שליטה בזמן הסרט, בזמן שהעיניים סגורות אחרי היתפסות ואחרי סוף השלב, והחזרה לתא אחרי היתפסות |
| [SlowZone](Assets/Scripts/Level/SlowZone.cs) | ההריסות במסדרון שקרס: בתוכן הגיבור הולך בחצי מהירות |

### השומר והסכנה

| מחלקה | מה היא עושה |
|---|---|
| [GuardWalk](Assets/Scripts/Guard/GuardWalk.cs) | השומר הולך בין נקודות המסלול, ועומד בכל נקודה כמה שניות שהמסלול קובע. הוא מתחיל ללכת רק כשסרט הפתיחה נגמר, כדי שהצעדים שלו לא יישמעו בזמן הסרט |
| [CameraSweep](Assets/Scripts/Guard/CameraSweep.cs) | מצלמת אבטחה מסתובבת מצד לצד בגל סינוס ([החשבון](Assets/Scripts/Guard/CameraSweep.cs#L44)). כל מצלמה מתחילה בנקודה אחרת בסיבוב, בצעדים של יחס הזהב ([ההפרש](Assets/Scripts/Guard/CameraSweep.cs#L54)), כדי שהמצלמות לא יסתובבו יחד. העיניים שלה הן GuardVision רגיל, כי גם אצלה **אור הוא להיראות** |
| [GuardBody](Assets/Scripts/Guard/GuardBody.cs) | הרגליים והיד מתנדנדות לפי המרחק שהוא באמת עבר, כך שהרגליים לא מחליקות |
| [GuardVision](Assets/Scripts/Guard/GuardVision.cs) | רואה רק את מה שבתוך אור הפנס (מרחק, זווית, ו-Linecast שבודק שאין קיר באמצע), וממלא את החשיפה. מחפש את כל הגוף: ראש, חזה וברכיים, ומספיק שאחד מהם באור ([הבדיקה](Assets/Scripts/Guard/GuardVision.cs#L90)). רואה רק עד 70% מטווח האור, כי הקצה של האור חלש מכדי לראות בו מישהו |
| [GuardSight](Assets/Scripts/Guard/GuardSight.cs) | החשבון של העיניים, בלי אובייקטים של יוניטי כדי שאפשר לבדוק אותו: האם מקום בתוך החרוט של הפנס, ואיך החשיפה מתמלאת ומתרוקנת |
| [DangerMeter](Assets/Scripts/Game/DangerMeter.cs) | הסכנה כרגע, מ-0 עד 1: החשיפה הגבוהה ביותר מכל השומרים והמצלמות |
| [DangerVignette](Assets/Scripts/UI/DangerVignette.cs), [Heartbeat](Assets/Scripts/Audio/Heartbeat.cs) | שולי המסך מתכהים, ובשלב הלימוד הדופק מתגבר לפי הסכנה |

### העולם, החוקים והשאר

| מחלקה | מה היא עושה |
|---|---|
| [LevelLayout](Assets/Scripts/Level/LevelLayout.cs) | המפה של רמה כטקסט, תו לכל משבצת, עם [המקרא המשותף](Assets/Scripts/Level/LevelLayout.cs#L60) ורשימת השומרים. יודעת לבדוק את עצמה: [תווים לא מוכרים](Assets/Scripts/Level/LevelLayout.cs#L243), [התא](Assets/Scripts/Level/LevelLayout.cs#L277) (מילוי מהמזרן עד הדלת), [מרחק בצעדים](Assets/Scripts/Level/LevelLayout.cs#L307) (חיפוש לרוחב) ו[הליכה בקו ישר](Assets/Scripts/Level/LevelLayout.cs#L332) |
| [GuardRoute](Assets/Scripts/Level/GuardRoute.cs) | המסלול של שומר אחד: עצירות (משבצת ושניות) ומהירות. [בודק](Assets/Scripts/Level/GuardRoute.cs#L34) שכל קטע הוא קו ישר על רצפה, כדי ששומר לא יעבור דרך סלע |
| [LevelSettings](Assets/Scripts/Level/LevelSettings.cs) | רמה אחת: המפה, השם בתפריט, הכיתוב, המצלמות (רוחב החרוט, זווית הסיבוב וקצב), וכל המספרים של המשחק ברמה: אילו משימות יש, התקווה, התפילות, החפירה, המנורה, ההפצצות ובדיקת התא |
| [LevelDressing](Assets/Scripts/Level/LevelDressing.cs) | התפאורה של כל הרמות: צבע הרצפה והחפצים של כל אזור, [שכבות האדמה](Assets/Scripts/Level/LevelDressing.cs#L106) במנהרה שהוא חופר, והאור הרך שמסמן מקום שקט |
| [LevelZones](Assets/Scripts/Level/LevelZones.cs) | מחלקת את המפה לאזורים (תא, מסדרון, חדר השומרים, מחסן, חדר החשמל, המנהרה), ו[בוחרת](Assets/Scripts/Level/LevelZones.cs#L104) איפה כל חפץ עומד. חפץ על הרצפה לא עומד במעבר צר, בפתח או בדרך של שומר, ו[הפיזור](Assets/Scripts/Level/LevelZones.cs#L161) קבוע, בלי אקראיות |
| [LevelStart](Assets/Scripts/Game/LevelStart.cs) | מתחיל רמה בלי סרט: מעלה את האירוע של סוף הסרט, וכשהעיניים נפתחות נותן שליטה |
| [LoadSceneButton](Assets/Scripts/UI/LoadSceneButton.cs) | כפתור בתפריט שפותח סצנה של רמה |
| [Door](Assets/Scripts/Level/Door.cs) | דלת התא, שנפתחת על ציר כשמשתמשים בה (היא [Interactable](Assets/Scripts/Interaction/Interactable.cs)) |
| [WaterBottle](Assets/Scripts/Items/WaterBottle.cs), [MattressGoal](Assets/Scripts/Items/MattressGoal.cs) | הבקבוק והמזרן |
| [LightFlicker](Assets/Scripts/Effects/LightFlicker.cs), [Billboard](Assets/Scripts/Effects/Billboard.cs) | נורה שמהבהבת, והילה שפונה תמיד למצלמה |
| [Waves](Assets/Scripts/Effects/Waves.cs) | החשבון המשותף לכל מה שזז בדפוס חוזר: קצב המוזיקה, גלי סינוס, רעש חלק, ומעבר על רשימה שחוזרת על עצמה. מספרים שחוזרים בהרבה מקומות (שניות בדקה, סיבוב שלם) מקבלים כאן שם אחד |
| [TutorialRound](Assets/Scripts/Game/TutorialRound.cs), [NextSceneKey](Assets/Scripts/Game/NextSceneKey.cs) | החוקים של שלב הלימוד (מחיר ההיתפסות, הניצחון), והמעבר לסצנה הבאה אחרי ניצחון: Enter, או לבד אחרי כמה שניות |
| [GameEvent](Assets/Scripts/Events/GameEvent.cs) | אירוע כנכס: השולח והמאזינים לא מכירים זה את זה |
| [ThoughtLine](Assets/Scripts/UI/ThoughtLine.cs), [ThoughtOnEvent](Assets/Scripts/UI/ThoughtOnEvent.cs), [HopeBar](Assets/Scripts/UI/HopeBar.cs), [SoundOnEvent](Assets/Scripts/Audio/SoundOnEvent.cs), [LoopOnEvent](Assets/Scripts/Audio/LoopOnEvent.cs), [WalkingSteps](Assets/Scripts/Audio/WalkingSteps.cs) | המחשבות, מד התקווה והצלילים |

### כלי העורך: הכול נבנה מקוד

אין במאגר אף מודל או ציור שנעשה בתוכנה חיצונית. הסצנה, הרשתות (meshes), הטקסטורות והציורים של הסרט נבנים מקוד, ולכן כל שינוי הוא שינוי בקוד שרואים ב-git.

| מחלקה | מה היא בונה |
|---|---|
| [SceneBuilder](Assets/Scripts/Editor/SceneBuilder.cs) | את כל הסצנה של שלב הלימוד: מבקש את החלקים משאר הבונים ומחבר אותם |
| [LevelSceneBuilder](Assets/Scripts/Editor/LevelSceneBuilder.cs) | את הסצנה של כל רמה מהנכס שלה ([הבנייה](Assets/Scripts/Editor/LevelSceneBuilder.cs#L76)). לפני הבנייה [בודק את המפה](Assets/Scripts/Editor/LevelSceneBuilder.cs#L44) וכותב כל בעיה |
| [LevelDefaults](Assets/Scripts/Editor/LevelDefaults.cs) | את הערכים הראשונים של נכסי הרמות: [המפות מהחזון](Assets/Scripts/Editor/LevelDefaults.cs#L59), [המסלולים](Assets/Scripts/Editor/LevelDefaults.cs#L141) מהטקסט שמתחת לכל מפה, ו[התפאורה](Assets/Scripts/Editor/LevelDefaults.cs#L210) מנושא 8. רץ רק כשנכס חסר |
| [LevelPropBuilder](Assets/Scripts/Editor/LevelPropBuilder.cs) | את החפצים של הרמות: [מסתורים](Assets/Scripts/Editor/LevelPropBuilder.cs#L353), [שקי חול](Assets/Scripts/Editor/LevelPropBuilder.cs#L389), [הריסות](Assets/Scripts/Editor/LevelPropBuilder.cs#L513), [אדמה שעוד לא נחפרה](Assets/Scripts/Editor/DigPropBuilder.cs#L149), ו[התפאורה של כל אזור](Assets/Scripts/Editor/LevelPropBuilder.cs#L220) |
| [CameraBuilder](Assets/Scripts/Editor/CameraBuilder.cs), [HeroBuilder](Assets/Scripts/Editor/HeroBuilder.cs) | את מצלמת האבטחה (גוף, עדשה, חרוט אור וזמזום), ואת הגיבור שמשותף לכל הסצנות |
| [TunnelBuilder](Assets/Scripts/Editor/TunnelBuilder.cs), [MeshParts](Assets/Scripts/Editor/MeshParts.cs) | את הקירות, הרצפה והתקרה מהמפה. משבצת עם קירות משני הצדדים היא מסדרון ומקבלת תקרה מקושתת |
| [TextureFactory](Assets/Scripts/Editor/TextureFactory.cs) | את הטקסטורות (בטון, אדמה, מתכת, עץ, בד, שק, דגל פלסטין, דגל חמאס, מפה) ואת מפות הנורמלים שלהן, מרעש שחוזר על עצמו בלי תפר |
| [WhiteSandbagBuilder](Assets/Scripts/Editor/WhiteSandbagBuilder.cs) | את השק הלבן של הלילה האחרון, עם המילה "חטוף" שהגיבור כותב עליו |
| [PropBuilder](Assets/Scripts/Editor/PropBuilder.cs) | את החפצים: נורות, מזרן, דלי, יומן, קיר הספירה, דלת, ארגזים, שלולית, צינורות וכבלים |
| [GuardBuilder](Assets/Scripts/Editor/GuardBuilder.cs) | את השומר ואת אלומת הפנס שלו |
| [PostFxBuilder](Assets/Scripts/Editor/PostFxBuilder.cs) | את מראה התמונה: זוהר (bloom), שוליים כהים, גרעיניות וצבעים דהויים וחמים |
| [PauseMenuBuilder](Assets/Scripts/Editor/PauseMenuBuilder.cs) | את חלון העצירה ואת שלושת המחוונים שלו |
| [MenuBuilder](Assets/Scripts/Editor/MenuBuilder.cs) | את התפריט הראשי, עם [כפתור לכל רמה](Assets/Scripts/Editor/MenuBuilder.cs#L67), ואת ה-EventSystem שמעביר לו עכבר ומקלדת |
| [OpeningBuilder](Assets/Scripts/Editor/OpeningBuilder.cs), [OpeningArtFactory](Assets/Scripts/Editor/OpeningArtFactory.cs) | את שכבות הסרט, ואת הציורים שלו (הרוקדים, היד, הצמיד, האלומות, שובלי הרקטות) |
| [HudBuilder](Assets/Scripts/Editor/HudBuilder.cs), [GameAssets](Assets/Scripts/Editor/GameAssets.cs), [SetupTools](Assets/Scripts/Editor/SetupTools.cs), [ProjectBuilder](Assets/Scripts/Editor/ProjectBuilder.cs) | את הממשק, את הנכסים והחומרים, ואת הגרסה לדפדפן |

כל המספרים (מהירויות, זמנים, טווחים, טקסטים) הם שדות ב-Inspector או נכסים ב-`Assets/Data`, ולא קבועים בקוד המשחק.

### סדר האירועים

<div dir="ltr">

```mermaid
flowchart LR
    MainMenu ==> GameStarted([GameStarted]) ==> OpeningFilm
    OpeningFilm ==> OpeningFinished([OpeningFinished])
    OpeningFinished ==> EyesOpening
    OpeningFinished ==> OpeningScreen
    EyesOpening ==> EyesOpen([EyesOpen]) ==> FrozenDays
    FrozenDays -. DayStarted, Thought, HopeChangedBecause, ActionOffered .-> FrozenDaysView
    FrozenDays ==> HeroAwake([HeroAwake])
    HeroAwake ==> PlayerFreeze
    HeroAwake ==> TutorialDirector
    HeroAwake ==> GuardVision
    TutorialDirector -. StepStarted .-> TutorialHint
    TutorialDirector -. StepStarted .-> GuideArrow
    TutorialDirector -. StepStarted .-> TargetIndicator
    Door ==> DoorOpened([DoorOpened]) ==> EventStep
    GuardVision -- Exposure --> DangerMeter
    DangerMeter -- Danger --> DangerVignette
    DangerMeter -- Danger --> Heartbeat
    GuardVision ==> PlayerCaught([PlayerCaught])
    PlayerCaught ==> TutorialRound
    PlayerCaught ==> PlayerRespawn
    PlayerCaught ==> BottleCarrier
    PlayerCaught ==> EyesOpening
    PlayerCaught ==> PlayerFreeze
    EyesOpening ==> HeroRecovered([HeroRecovered]) ==> PlayerFreeze
    BottleCarrier ==> BottlePicked([BottlePicked]) ==> EventStep
    BottleCarrier ==> BottleDelivered([BottleDelivered]) ==> TutorialRound
    TutorialRound ==> LevelWon([LevelWon])
    LevelWon ==> PlayerFreeze
    LevelWon ==> EyesOpening
    LevelWon ==> RestartKey
```

</div>

### המפה של שלב הלימוד

המפה היא טקסט בנכס [TutorialLayout](Assets/Data/TutorialLayout.asset), עם אותו מקרא של כל הרמות (בפרק הבא). `#` קיר, `.` רצפה, `@` הגיבור, `S` המזרן, `N` היומן, `K` הדלי, `D` הדלת, `W` המים, `L` נורה, `P` שלולית. שתי המשבצות הבודדות מצפון ומדרום לטבעת הן גומחות המסתור. המסלול של השומר הוא רשימה בנכס, ולא ספרות על המפה: ארבע הפינות של הטבעת, (6,2), (16,2), (16,6) ו-(6,6), ועמידה של שנייה וחצי בכל אחת.

<div dir="ltr">

```
#######################
###########.###########
#S@L.#...........######
#....#.#########.######
#N...D.#########L.W####
#K...#.#########.######
#....#..P..L.....######
###########.###########
#######################
```

</div>

## שלוש הרמות והתפריט (א2)

שלוש הרמות הן השלבים 2, 3 ו-4 בחזון של המשחק (`story-and-levels.md`), ו"מפת המשחק" ב[מסמך העיצוב](https://github.com/Game-development-Ariel/ex5/blob/main/dramatic-elements.md). התפאורה לקוחה מנושא 8 שם (בניית עולם), ורוחב החרוט של המצלמות מנושא 1.2. המפות של הבינונית והקשה הועתקו כמו שהן מהתרשימים, והמסלולים של השומרים מהטקסט שמתחת לכל תרשים. המפה של הקלה השתנתה במטלה 8, ראו [יום 23 אחרי הבדיקה הראשונה](#יום-23-אחרי-הבדיקה-הראשונה-מטלה-8). כל רמה היא סצנה נפרדת, ובתפריט הראשי יש כפתור לכל אחת. בחלון העצירה (Esc), "Main menu" חוזר לתפריט.

| רמה | בחזון | מה יש במפה | שומרים | מצלמות |
|---|---|---|---|---|
| **קלה** | שלב 2, "יום 23" | התא, ארבע דרכים למחסן, חדר השומרים, קיר של שקי חול, סימני ספירה של הקודמים ושני זיכרונות | שניים: אחד מקיף את המפה פעם לכל כיוון, ואחד יושב 20 שניות בחדר השומרים והולך במעבר האמצעי | אחת, חרוט של 30 מעלות |
| **בינונית** | שלב 3, "יום 140" | אותה מנהרה שתי שורות נמוך יותר, ועוד חדר החשמל (עם כבל ושומר יושב) והמסדרון שקרס (הריסות שעוברים בהן בחצי מהירות, וכבל שני) | שניים: המסייר, ושומר שיושב 20 שניות בחדר החשמל ואז הולך עד הפנייה וחוזר | שתיים, 30 מעלות |
| **קשה** | שלב 4, "הלילה" | הכול, ועוד המנהרה שהוא חופר: שלושה מטרים חפורים מאחורי השקים (שהוזזו הצידה), ואחריהם אדמה בשלוש שכבות (חול, חומה ולחה, כהה), השורש והיציאה. המזרן הוא המקום השקט היחיד | שלושה: השניים מהבינונית, ושומר שיוצא מחדר השומרים כל שתי דקות בערך ובודק את דלת התא | שתיים, 30 מעלות, מסתובבות מהר יותר |

**מה חי ברמות:** השומרים הולכים במסלולים שלהם, המצלמות מסתובבות, ושניהם תופסים עם אותו GuardVision של שלב הלימוד. מי שנתפס חוזר למזרן. המשחק עצמו (משימות, תקווה, חפירה, הפצצות) מתואר בפרק [המשחק ברמות](#המשחק-ברמות-מטלה-7).

**התפאורה לפי נושא 8:** לכל אזור צבע רצפה משלו וחפצים משלו. בחדר השומרים יש אור חזק, כיסאות פלסטיק, תה, רדיו, מאוורר, נשק, מזרנים, חטיפים, דגלים ומפה. במחסן יש ארגזי סיוע, בקבוקי מים ושקי קמח, ובחדר החשמל לוחות חשמל ומנורה שבורה. במסדרונות יש נורות תלויות, דגלי פלסטין ודגלי חמאס. ארגזים, כיסאות ושקי חול חוסמים מעבר, ושאר החפצים לא. מקום שקט (המזרן וכל `Q`) מסומן באור חם ועמום. את כל זה משנים בנכס [LevelDressing](Assets/Data/Levels/LevelDressing.asset), בלי קוד.

**המקרא המשותף** (ב-[LevelLayout](Assets/Scripts/Level/LevelLayout.cs)): `#` סלע, `C` `V` מצלמה על הקיר, `T` סימני ספירה על הקיר. רצפה: `.` (תא או מסדרון), `r` חדר השומרים, `s` מחסן, `e` חדר החשמל. על הרצפה: `@` הגיבור (בלעדיו הוא מתחיל על המזרן), `S` מזרן, `N` יומן, `D` דלת התא, `d` דלת חדר החשמל, `W` מים, `F` אוכל, `L` נורה, `M` מנורה שבורה, `K` דלי, `P` שלולית, `H` מסתור, `Q` פינה שקטה, `B` שקי חול, `c` כבל, `g` כיסא של שומר, `x` הריסות. המנהרה שהוא חופר: `=` חפור, `~` אדמה, `Y` השורש, `O` היציאה. שני תווים שונים מהתרשימים בחזון, כי המקרא כבר השתמש בהם: הכבלים (שם `1` ו-`2`) הם כאן `c`, והמנורה השבורה (שם `L`) היא כאן `M`.

**מה מתכווננים מהעורך:** כל רמה היא שני נכסים ב-`Assets/Data/Levels`: המפה (`EasyLayout`, עם רשימת השומרים, העצירות והשניות) וההגדרות (`EasyLevel`, עם השם בתפריט, הכיתוב והמצלמות). אחרי שינוי מריצים `Tools > Tunnel > Build All Scenes`.

**איך המפות עומדות בתכנון הקודם.** [חוויית השחקן](docs/formal-elements.md#מהות-המשחק) שתכננו היא "כמעט הכול שחור, ורק אלומה של פנס או סדק של אור חושפים לרגע חלק מהחדר", ובלי נשק. כך גם ברמות: המנהרה חשוכה, האור הוא של השומרים ושל המצלמות, ומי שבתוכו נתפס. סעיף [הגבולות](docs/formal-elements.md#7-גבולות) מהרכיבים הרשמיים, מול מה שבנוי:

| בסעיף "גבולות" | ברמות |
|---|---|
| העולם סגור: מערכת מנהרות עם יציאה אחת | המנהרה סגורה מכל הצדדים. ברמה הקשה יש יציאה אחת (`O`), מאחורי השורש |
| הגבולות נראים כקירות בטון וחול, ומנהרות שנגמרות בקריסה או בדלת נעולה | קירות בטון, המנהרה שהוא חופר עם קירות אדמה, המסדרון שקרס ברמה הבינונית, ודלת התא |
| משמעות: כל אזור שונה, ולכל אחד יש תפקיד | תא, מחסן (אוכל ומים), חדר השומרים, חדר החשמל (הכבלים) והמנהרה. לכל אזור צבע רצפה וחפצים משלו |
| התמצאות: סימני זיהוי במנהרות | צינורות וכבלים לאורך המסדרונות, דגלים, קיר שקי החול וסימני הספירה בפנייה |
| עניין: מסתורים | גומחות וערימות ארגזים (`H`), ופינות שקטות שמסומנות באור עמום |
| ניידות: קיצורי דרך שנפתחים בהמשך | כל רמה פותחת חלק חדש מאותה מנהרה: חדר החשמל והמסדרון שקרס ביום 140, והמנהרה החפורה בלילה |
| הכוונה: רוח וסדקי אור מכיוון היציאה. מנהרות בכמה מפלסים עם פירים | **עוד לא.** ליד היציאה יש רק אור קר וחלש, והמפות במפלס אחד |

**הבדלים מהחזון, בכוונה או לבינתיים:**
* הסיבוב של השומר המסייר לוקח כ-50 שניות ולא 30, כי בתלת-ממד הוא הולך במהירות של אדם. המהירות היא שדה במסלול.
* בחזון שומר 2 הולך "מחדר החשמל עד הפנייה". כאן הוא יוצא דרך הדלת של החדר, ולכן היא פתוחה תמיד.
* במסתור שבתוך המסדרון יש ערימת ארגזים לעמוד מאחוריה. מסתור בקצה סגור הוא גומחה, והסלע עצמו מסתיר.
* כתובות בערבית עוד אין, כי לפי מסמך העיצוב כל כיתוב בערבית נבדק קודם עם דובר ערבית. בדגל חמאס הכתב מצויר כקווים לבנים.
* רוחב המצלמות (45, 60, 75 מעלות) לקוח מנושא 1.2, שם אלה שלוש רמות קושי של אותו שלב. כאן החרוט הוא 30 מעלות בכל הרמות, והקושי עולה בדרך אחרת: יותר שומרים ומצלמות, סיבוב רחב ומהיר יותר ובדיקת התא. ברמה הקשה שתי המצלמות מסתובבות מהר (בנושא 1.2 רק אחת). אחרי הבדיקות עם הבוטים (חלק ג) הקלנו: החרוט צר יותר והסיבוב איטי יותר. הפרטים ב-[docs/playtest-questions.md](docs/playtest-questions.md).

## המשחק ברמות (מטלה 7)

כל רמה היא יום אחד מהסיפור, לפי השלבים 2 עד 4 ב-`story-and-levels.md` ולפי "מפת המשחק" ב[מסמך העיצוב](https://github.com/Game-development-Ariel/ex5/blob/main/dramatic-elements.md). ברשימה בצד ימין למעלה רואים את המשימות של היום. כשכולן נעשו חוזרים למזרן, והיום נגמר.

| | קלה, יום 23 | בינונית, יום 140 | קשה, הלילה |
|---|---|---|---|
| **המשימות** | למצוא את סימני הספירה, לגעת בקיר השקים, להביא אוכל ומים למזרן | לקחת שני כבלים ונורה ולבנות מנורה ליד המזרן, להזיז את השקים, למצוא את הכף, לחפור 3 מטרים. אוכל: רשות | לקחת את הכף מהמנהרה, לחפור 7 מטרים ואת השורש. אוכל, ולכתוב "חטוף" על שק: רשות |
| **איך נגמר** | חוזרים למזרן | חוזרים למזרן | השורש נשבר, ועוברים לסוף |
| **תקווה בהתחלה / תקרה** | 50 / 90 | 50 / 75 | 50 / 60 |
| **מחיר היתפסות** | 5 | 8 | 15 |
| **חרוט המצלמה / שניות לסיבוב** | 30° / 12 | 30° / 12 | 30° / 10 |
| **עזרה על המסך** | סמן, ושורת הסבר מתחת למשימה הבאה | כמו בקלה, וכיתוב על השקים כל עוד אין מנורה | כמו בקלה |
| **מה חדש** | תפילה, הקשבה | מנורה עם סוללה, חפירה עם כף, צעדים ליד המנהרה, הפצצות, נקודת השבירה | בדיקת התא |

**תקווה.** ארבעה מצבים, כמו במסמך העיצוב: ייאוש (מתחת ל-25), שבור (עד 50), מחזיק מעמד (עד 75) ואמונה. ככל שהתקווה נמוכה ההליכה איטית יותר והחפירה ארוכה יותר ([HopeStates](Assets/Scripts/Player/HopeStates.cs)). ליד הפס מופיעה לרגע הסיבה של כל שינוי, עם המספר.

**תפילה.** במקום שקט (המזרן, וכל פינה שמסומנת באור חם) מחזיקים E. התפילה הראשונה ברמה נותנת את כל התקווה שלה, השנייה חצי, והשלישית כלום: "פסוק שחוזרים עליו נחלש". אי אפשר להתפלל כששומר קרוב, וצריך לחכות בין תפילה לתפילה. לכל רמה הפסוקים שלה.

**הפסוקים בעברית.** הפסוקים (התפילות, "שמע ישראל", הפסוק שאחרי המטר הראשון והפסוק שבסוף) כתובים בעברית, בלשון המקרא ובלי ניקוד, בגופן David Libre. רכיב ה-Text הישן של Unity מצייר אותיות רק משמאל לימין, ולכן [HebrewLine](Assets/Scripts/UI/HebrewLine.cs) הופך כל שורה עברית רגע לפני שהיא מוצגת. בקוד וב-Inspector הפסוק נשאר כתוב כרגיל, והשורות נשברות ביד כי ה-Text לא יודע לשבור שורה עברית.

**חפצים.** לוקחים ב-E, ואפשר להחזיק כמה. כשמגיעים למזרן הם נשמרים במחבוא ([Stash](Assets/Scripts/Items/Stash.cs)) ושם הם בטוחים. מי שנתפס בדרך מאבד את מה שבידיים, והחפצים חוזרים למקום שממנו נלקחו.

**חפירה.** ביום 140 קודם בונים את המנורה, ורק אז אפשר להזיז את השקים. השקים נגררים הצידה לערימה, ומאחוריהם תלוי בד כהה ומרופט שמסתיר את פתח המנהרה. הוא נאסף הצידה כשהגיבור מתקרב, ונסגר מאחוריו כשהוא נכנס ([TunnelCloth](Assets/Scripts/Digging/TunnelCloth.cs)). מאחוריו חושך מוחלט: בלי המנורה לא רואים שם כלום. את המנורה מדליקים ומכבים במקש F, והשחקן מחליט מתי. בערימת עפר קטנה נעוצה כף כפופה, באור חלש, שהשאירו מי שחפרו כאן קודם, ובלי הכף אי אפשר לחפור (זו משימה בפני עצמה). מחזיקים E מול האדמה, והגיבור חופר מכה אחרי מכה: היד עם הכף נכנסת לאדמה, פירורים נופלים, פני האדמה נסוגים בצורה לא אחידה, והוא מתקדם אחריהם. מטר לוקח 6 שניות (7 מכות), יותר כשהתקווה נמוכה, ופי שלושה בחושך. בכל מטר שני יש אבן: הכף לא עוברת אותה, ומשחררים אותה ב-4 לחיצות קצרות על E. כל מטר שנחפר משאיר ערימת עפר בצד, מעלה מעט תקווה ומביא מחשבה חדשה. אפשר לעזוב באמצע מטר ולחזור: מה שנחפר נשאר.

**מישהו בא.** הבד מסתיר את הגיבור מהעיניים של השומרים, אבל לא את האור של המנורה ולא את הרעש של הכף. כששומר מתקרב לפתח שומעים את הצעדים שלו מתחזקים, ואז מופיעה מחשבה קצרה. בפעם הראשונה היא מסבירה את כל הכלל, ואחר כך היא רק "Steps. Close.". מי שממשיך לחפור או משאיר את המנורה דולקת כששומר נמצא פחות מ-3 מטרים מהפתח, נתפס אחרי שתי שניות. בשתי השניות האלה המסך מתכהה והלב דופק, כמו מול פנס, ומי שמפסיק בזמן ניצל. מה שצריך לעשות: להפסיק לחפור, לכבות את האור ולחכות בחושך עד שהצעדים מתרחקים ("Gone. Back to work."). כך המנורה היא החלטה: אור כדי לעבוד, חושך כדי להסתתר. הכלל נמצא ב-[GuardHearing](Assets/Scripts/Guard/GuardHearing.cs), והחשבון שלו ב-[HearingRules](Assets/Scripts/Guard/HearingRules.cs).

**נקודת השבירה (יום 140).** רגע קבוע בסיפור: כשהוא לוקח את הנורה בחדר השומרים הוא שומע אותם אומרים ששכחו אותו בבית. התקווה נופלת ל-15, והוא בקושי הולך. כשהוא מגיע למזרן היומן נפתח על דף של מי שהיו כאן לפניו, והתקווה חוזרת ל-40.

**הפצצות (בינונית וקשה).** כל דקה וחצי בערך פיצוץ רחוק מרעיד את המנהרה, והחשמל נופל לכמה שניות: המצלמות עיוורות והנורות כבות. זו הזדמנות לעבור, לא חובה.

**בדיקת התא (קשה).** השומר השלישי יוצא מחדר השומרים בערך כל שתי דקות ומסתכל לתוך התא. כמה שניות לפני כן הגיבור שומע כיסא נגרר, ומופיעה אזהרה במחשבות שלו. מי שלא על המזרן כשהשומר מגיע לדלת נתפס, בכל מקום שהוא נמצא. לכן חופרים בגיחות קצרות. 

**הסוללה של המנורה (בינונית וקשה).** 60 שניות ביום 140 ו-80 בלילה. המצב שלה מופיע על המסך מהרגע שיש מנורה. הסוללה מתרוקנת רק כשהמנורה דולקת, ולכן כדאי לכבות אותה כשלא חופרים. כשהיא נגמרת חופרים בחושך, וכל מטר לוקח פי שלושה.

**היום אבוד.** תקווה אפס בפעם השנייה: העיניים נסגרות, והיום מתחיל מחדש. אין "Game Over": לפי מסמך העיצוב הגיבור לא מת, הוא מנסה שוב.

**הסוף.** אחרי השורש: ידיים באדמה, אוויר קר, שמיים עם כוכבים, והמונה שרץ מיום 141 (היום שאחרי הרמה הבינונית) עד יום 738 על קיר של סימני ספירה. בסוף זריחה ושורה אחת. Enter חוזר לתפריט.

**איך נשמרת האפשרות לנצח.** שלושה כללים בקוד, כדי שרמה לא תיתקע: תקווה נמוכה רק מאטה (יש [רצפה למהירות](Assets/Scripts/Player/FirstPersonMovement.cs)), חפץ שאבד חוזר תמיד למקומו, ומה שכבר נעשה (משימה, מטר, חפץ במחבוא) לא הולך לאיבוד כשנתפסים.

### המחלקות של המשחק ברמות

כל מחלקה עושה דבר אחד, והן מדברות באירועים ([GameEvent](Assets/Scripts/Events/GameEvent.cs)) או דרך שדות שהבונה מחבר.

| מחלקה | מה היא עושה |
|---|---|
| [Interactable](Assets/Scripts/Interaction/Interactable.cs) | דבר שאפשר להשתמש בו: הכיתוב, המרחק, כמה שניות מחזיקים, והאם הוא עובד פעם אחת. מעלה `Used` כשהשתמשו בו |
| [Interactor](Assets/Scripts/Interaction/Interactor.cs) | על הגיבור: מבין הדברים שבהישג יד בוחר את זה שהוא מסתכל עליו הכי ישר, ומעביר לו את ההחזקה של E. את הרשימה של הדברים בסצנה הוא מקבל מהבנאי, בשדה `things` |
| [ShownWhenUsed](Assets/Scripts/Interaction/ShownWhenUsed.cs) | מראה אובייקט כשהשתמשו בדבר (הכתובת על השק) |
| [UsableAfterEvent](Assets/Scripts/Interaction/UsableAfterEvent.cs) | דבר שאפשר להשתמש בו רק אחרי שקרה משהו אחר: את השקים של יום 140 מזיזים רק אחרי שהמנורה נבנתה. עד אז הדבר נעול, והכיתוב שלו אומר מה חסר |
| [Pickup](Assets/Scripts/Items/Pickup.cs), [ItemKind](Assets/Scripts/Items/ItemKind.cs) | חפץ שלוקחים (אוכל, מים, כבל, נורה), שיודע לחזור למקומו |
| [Carrier](Assets/Scripts/Player/Carrier.cs) | מה שהגיבור מחזיק. כשנתפסים הכול חוזר למקום |
| [Mattress](Assets/Scripts/Items/Mattress.cs), [Stash](Assets/Scripts/Items/Stash.cs) | האם הגיבור על המזרן, והמחבוא שלידו: מה שמביאים נשמר שם |
| [LevelTask](Assets/Scripts/Tasks/LevelTask.cs) | משימה אחת: כותרת, מחשבה ותקווה כשהיא נעשית, והאם היא רשות. שלושה סוגים: [UseTask](Assets/Scripts/Tasks/UseTask.cs) (להשתמש בדבר), [StashTask](Assets/Scripts/Tasks/StashTask.cs) (להביא חפצים למחבוא, לפי [ItemNeed](Assets/Scripts/Tasks/ItemNeed.cs)) ו-[DigTask](Assets/Scripts/Tasks/DigTask.cs) (לחפור מספר מטרים) |
| [LevelTasks](Assets/Scripts/Tasks/LevelTasks.cs) | רשימת המשימות של הרמה: שמה לב כשמשימה נעשית, נותנת את התקווה ואומרת את המחשבה |
| [LevelRound](Assets/Scripts/Game/LevelRound.cs) | החוקים של רמה: מחיר ההיתפסות (היתפסות אחת נספרת פעם אחת, גם אם שני שומרים ראו), והניצחון: כל המשימות, המזרן, וכמה שניות של שקט |
| [StopOnEvent](Assets/Scripts/Game/StopOnEvent.cs) | מכבה סקריפטים כשאירוע עולה. ברמות: כשהיום נגמר (ניצחון או יום אבוד) השומרים והמצלמות מפסיקים לתפוס |
| [Hope](Assets/Scripts/Player/Hope.cs), [HopeStates](Assets/Scripts/Player/HopeStates.cs), [HopeSpeed](Assets/Scripts/Player/HopeSpeed.cs) | התקווה (עם תקרה לכל רמה וסיבה לכל שינוי), ארבעת המצבים שלה, והשפעתה על מהירות ההליכה |
| [HopeDrain](Assets/Scripts/Game/HopeDrain.cs), [LastPrayer](Assets/Scripts/Game/LastPrayer.cs), [DayEnd](Assets/Scripts/Game/DayEnd.cs) | התקווה שיורדת עם הזמן, "שמע ישראל" באפס הראשון, והיום שמתחיל מחדש באפס השני |
| [Prayer](Assets/Scripts/Player/Prayer.cs), [PrayerRules](Assets/Scripts/Player/PrayerRules.cs), [QuietPlace](Assets/Scripts/Level/QuietPlace.cs) | התפילה: הכללים (כמה נותנת כל תפילה, כמה מחכים), והמקום שמפעיל אותה: המזרן או מסתור, נעול כל עוד שומר קרוב |
| [HebrewLine](Assets/Scripts/UI/HebrewLine.cs) | מחלקה סטטית בלי מצב: הופכת כל שורה עברית לסדר שה-Text הישן צריך, ומשאירה מספרים ומילים באנגלית בסדר שלהן. [ThoughtLine](Assets/Scripts/UI/ThoughtLine.cs) קורא לה ועובר לגופן העברי כשהמחשבה היא פסוק. נבדקת ב-[HebrewLineTests](Assets/Tests/EditMode/HebrewLineTests.cs) |
| [Lamp](Assets/Scripts/Player/Lamp.cs) | המנורה של הגיבור: נבנית כשהמשימה נעשית, נדלקת ונכבית במקש F, נכבית כשנתפסים, ויש לה סוללה שמתרוקנת רק כשהיא דולקת |
| [Listening](Assets/Scripts/Player/Listening.cs) | מקש ההקשבה: עובד רק בעמידה |
| [DigSite](Assets/Scripts/Digging/DigSite.cs), [SandbagWall](Assets/Scripts/Digging/SandbagWall.cs), [DigThoughts](Assets/Scripts/Digging/DigThoughts.cs) | החפירה: מטר אחרי מטר, רק עם הכף, לאט יותר בחושך ובתקווה נמוכה, ועוצרת כשיש אבן בדרך. קיר השקים שמזיזים, והמחשבות לפי המטרים |
| [EarthBlock](Assets/Scripts/Digging/EarthBlock.cs), [DigStone](Assets/Scripts/Digging/DigStone.cs), [DigTool](Assets/Scripts/Digging/DigTool.cs) | מטר אחד של אדמה (פני האדמה בנויים מחתיכות שנסוגות בצורה לא אחידה, עמוק יותר במקום שהכף פוגעת), האבן שמשחררים בכמה לחיצות, והכף שמוצאים על האדמה |
| [DigStrokes](Assets/Scripts/Digging/DigStrokes.cs), [StrokeRules](Assets/Scripts/Digging/StrokeRules.cs) | קצב החפירה: מחלק את המטר למכות, מודיע כשמכה פוגעת (`StrokeLanded`), ואומר איפה הכף בתנופה. החשבון נמצא ב-StrokeRules, בלי אובייקטים של Unity |
| [DigTunnel](Assets/Scripts/Digging/DigTunnel.cs), [TunnelRules](Assets/Scripts/Digging/TunnelRules.cs), [TunnelDarkness](Assets/Scripts/Digging/TunnelDarkness.cs) | המנהרה כמקום: האם הגיבור בתוכה, והחושך שבה (האור הכללי והאור החלש שסביבו כבים בפנים, כך שרק המנורה מאירה) |
| [GuardHearing](Assets/Scripts/Guard/GuardHearing.cs), [HearingRules](Assets/Scripts/Guard/HearingRules.cs) | האוזניים של השומרים ליד פתח המנהרה: אזהרה כששומר מתקרב, חשד שמתמלא כשיש אור או רעש, והיתפסות כשהוא מלא. החשבון נמצא ב-HearingRules |
| [DigHints](Assets/Scripts/Digging/DigHints.cs) | המחשבות שמלמדות את החוקים של המנהרה: החושך הראשון, הצעדים, "הוא הלך", למה נתפסתי, והסוללה שנגמרה |
| [DigHands](Assets/Scripts/Player/DigHands.cs), [DigNod](Assets/Scripts/Player/DigNod.cs), [DigCrawl](Assets/Scripts/Player/DigCrawl.cs) | מה שהשחקן רואה כשהוא חופר: היד עם הכף שנעה עם כל מכה, הראש שנוטה קדימה, וההתקדמות אחרי האדמה שנסוגה |
| [DigDebris](Assets/Scripts/Effects/DigDebris.cs) | הפירורים שנופלים והאבק שנשאר באור המנורה אחרי כל מכה |
| [Bombing](Assets/Scripts/Game/Bombing.cs), [PowerCut](Assets/Scripts/Game/PowerCut.cs), [Tremor](Assets/Scripts/Effects/Tremor.cs) | ההפצצה שמפילה את החשמל, מה שנכבה בזמן הזה (מצלמה, נורה), והרעד של הראש |
| [BreakingPoint](Assets/Scripts/Game/BreakingPoint.cs) | נקודת השבירה של יום 140 |
| [CellCheck](Assets/Scripts/Guard/CellCheck.cs) | בדיקת התא ברמה הקשה: אזהרה, ואז מי שלא על המזרן נתפס |
| [TaskList](Assets/Scripts/UI/TaskList.cs), [TaskMarker](Assets/Scripts/UI/TaskMarker.cs), [InteractionPrompt](Assets/Scripts/UI/InteractionPrompt.cs), [HopeReason](Assets/Scripts/UI/HopeReason.cs), [BatteryBar](Assets/Scripts/UI/BatteryBar.cs), [ListenMarkers](Assets/Scripts/UI/ListenMarkers.cs) | המסך: רשימת המשימות, הסמן למשימה הבאה, הכיתוב "E ..." עם פס ההחזקה, הסיבה לשינוי בתקווה, מצב המנורה (דולקת, כבויה או ריקה, וכמה שניות נשארו בסוללה), וסימני השומרים בזמן הקשבה |
| [HeroEars](Assets/Scripts/Audio/HeroEars.cs), [MusicLayers](Assets/Scripts/Audio/MusicLayers.cs), [MusicMix](Assets/Scripts/Audio/MusicMix.cs) | המוזיקה של הרמות: שכבות שמתחילות יחד ולא נעצרות (מנהרה, שומר קרוב, מרדף, תפילה, נשימה בייאוש), ורק העוצמה שלהן משתנה. HeroEars אוסף מה קורה עכשיו, ו-MusicMix הוא החוקים, בלי אובייקטים של Unity, ולכן יש לו בדיקות |
| [HeartBeats](Assets/Scripts/Audio/HeartBeats.cs), [HeartRules](Assets/Scripts/Audio/HeartRules.cs), [ChaseSting](Assets/Scripts/Audio/ChaseSting.cs), [CameraHum](Assets/Scripts/Audio/CameraHum.cs) | הדופק ברמות (כל פעימה היא צליל אחד, 56 עד 148 בדקה), המכה ברגע שמתחיל מרדף, וזמזום המצלמה |
| [GuardStepSounds](Assets/Scripts/Audio/GuardStepSounds.cs), [SoundFalloff](Assets/Scripts/Audio/SoundFalloff.cs) | צעדי השומרים ברמות: לפי המרחק, חזק יותר בריצה, ועמום כשיש קיר באמצע |
| [StrokeSounds](Assets/Scripts/Audio/StrokeSounds.cs), [StrokeRhythm](Assets/Scripts/Audio/StrokeRhythm.cs), [WallWorkSound](Assets/Scripts/Audio/WallWorkSound.cs), [DiggingSound](Assets/Scripts/Audio/DiggingSound.cs) | העבודה של הידיים, על האבנים בתא ובחפירה: צליל אחד לכל מכה, ומדי כמה מכות עפר שנופל או נשימה, אף פעם לא שניהם |
| [MealSounds](Assets/Scripts/Audio/MealSounds.cs), [FindingSounds](Assets/Scripts/Audio/FindingSounds.cs), [JournalRustle](Assets/Scripts/Audio/JournalRustle.cs), [SoundSetOnEvent](Assets/Scripts/Audio/SoundSetOnEvent.cs) | אכילה ושתייה, מה שלוקחים ומוצאים, דפי היומן, וצליל אחד לכל אירוע |
| [SoundSet](Assets/Scripts/Audio/SoundSet.cs), [Voices](Assets/Scripts/Audio/Voices.cs) | SoundSet בוחר בכל פעם הקלטה אחרת מהקבוצה ומשנה מעט את הגובה. Voices הם כמה מקורות שמתחלפים, כדי שצליל חדש לא יחתוך את הקודם |
| [EndingFilm](Assets/Scripts/Ending/EndingFilm.cs), [DayCounter](Assets/Scripts/Ending/DayCounter.cs), [StarSky](Assets/Scripts/Ending/StarSky.cs), [EndingHands](Assets/Scripts/Ending/EndingHands.cs), [TallyWall](Assets/Scripts/Ending/TallyWall.cs), [EndingLine](Assets/Scripts/Ending/EndingLine.cs), [Sunrise](Assets/Scripts/Ending/Sunrise.cs) | הסוף: לוח הזמנים של הסצנה, המונה עד 738 (מאיץ ואז מאט), הכוכבים, הידיים, קיר הסימנים, שורות הטקסט והזריחה |

בצד העורך: [LevelGameBuilder](Assets/Scripts/Editor/LevelGameBuilder.cs) בונה את המשחק של רמה מעל המפה (חפצים, משימות, חפירה, חוקים) לפי הדגלים ב-LevelSettings, [DigBuilder](Assets/Scripts/Editor/DigBuilder.cs) בונה את החפירה עצמה (האדמה, האבנים, הכף, הבד, האוזניים של השומרים והיד) מהצורות של [DigPropBuilder](Assets/Scripts/Editor/DigPropBuilder.cs), [HudBuilder](Assets/Scripts/Editor/HudBuilder.cs) בונה את המסך, [LevelSoundBuilder](Assets/Scripts/Editor/LevelSoundBuilder.cs) את כל הסאונד של הרמה, ו-[EndingBuilder](Assets/Scripts/Editor/EndingBuilder.cs) את סצנת הסוף. הערכים של כל רמה נמצאים ב-[LevelDefaults](Assets/Scripts/Editor/LevelDefaults.cs), ואפשר לשנות אותם בנכס של הרמה בלי קוד.

### הבדלים מהחזון במספרים

* התקווה יורדת 3 נקודות בדקה בכל הרמות, ולא 5, 7 ו-10 כמו בניחוש הראשון בחזון. עם המספרים ההם שחקן זהיר איבד את היום לפני שהספיק לסיים. החזון עצמו אומר שהמספרים האלה מתכווננים אחרי משחק.
* בחזון אי אפשר לחפור כשהתקווה מתחת ל-25. כאן החפירה רק איטית פי שניים, כדי שלא יהיה מצב בלי מוצא.
* ההפצצה מגיעה לפי שעון קבוע, ולא באקראי, כדי שאפשר יהיה ללמוד אותה.

## כניסה ושמירה בענן (מטלה 8)

בתחילת המשחק נפתח הדף "Who is playing?". השחקן מקליד שם ובוחר: שחקן חדש (New player), שחקן שכבר היה כאן (I played before), או משחק בלי שמירה (Play without saving). ההתקדמות נשמרת ב-Unity Cloud, ואפשר להמשיך ממנה גם במחשב אחר. מי שסיים שלב רואה בתפריט את הכפתור Continue, שפותח את השלב הבא.

**שם בלי סיסמה.** השחקן מקליד רק שם, והסיסמה קבועה בקוד, כמו שהמטלה מתירה. לכן כל מי שיודע שם של שחקן יכול להיכנס בשמו, ולא שומרים שום דבר פרטי. בדף כתוב לשחקן שכינוי מספיק.

**מה נשמר** (ב-Cloud Save, תחת המפתח `progress` של כל שחקן):

| שדה | מה הוא אומר |
|---|---|
| `playerName` | השם שהשחקן בחר |
| `stagesDone` | כמה שלבים הוא סיים. עולה בלבד: מי שחוזר לשלב מוקדם לא מאבד התקדמות |
| `stages` | לכל שלב: ניסיונות (`tries`), תפיסות (`catches`), ימים שאבדו (`daysLost`), ניצחונות (`wins`), זמן משחק בשניות (`secondsPlayed`) והניצחון המהיר ביותר (`fastestWinSeconds`) |

**מתי נשמר:** כשהגיבור מתעורר, בכל תפיסה, כשהיום אבד, כשהשלב נגמר, כשיוצאים מהשלב, וכל דקה של משחק. כך יש נתונים גם על מי שהפסיק באמצע. לא שומרים את המקום של הגיבור בתוך השלב: כל שלב הוא יום אחד קצר, שמתחיל תמיד מאותו מצב.

| הרשמה | אחרי כניסה חוזרת |
|---|---|
| ![דף הכניסה עם שם שהוקלד](docs/images/sign-up.png) | ![התפריט עם Continue ועם שם השחקן](docs/images/signed-in.png) |

**איך בודקים שזה עובד:**
1. מקלידים שם חדש ובוחרים New player. מסיימים שלב.
2. מרעננים את הדף, מקלידים את אותו שם ובוחרים I played before. בתפריט מופיע Continue עם השלב הבא.
3. ב-[Unity Cloud](https://cloud.unity.com), בפרויקט Light in the tunnel, רואים תחת Cloud Save את המפתח `progress` של השחקן.

**אם אין חיבור** המשחק ממשיך כרגיל, והשמירה הבאה שולחת הכול. אם אי אפשר לקרוא שמירה קיימת, השחקן לא נכנס, כדי ששמירה ריקה לא תדרוס את האמיתית.

| מחלקה | התפקיד שלה |
|---|---|
| [PlayerSave](Assets/Scripts/Cloud/PlayerSave.cs), [StageRecord](Assets/Scripts/Cloud/StageRecord.cs) | הנתונים שנשמרים, והכללים שלהם |
| [PlayerSession](Assets/Scripts/Cloud/PlayerSession.cs) | מי משחק עכשיו. חי יותר מסצנה אחת, ושולח שמירה אחת בכל פעם |
| [IPlayerAccount](Assets/Scripts/Cloud/IPlayerAccount.cs), [EntryResult](Assets/Scripts/Cloud/EntryResult.cs) | מה המשחק צריך מהענן, ואיך נגמר ניסיון כניסה |
| [UnityAccount](Assets/Scripts/Cloud/UnityAccount.cs) | הקוד היחיד שמכיר את Unity Cloud. מבוסס על [הדוגמה של הקורס](https://github.com/gamedev-at-ariel/test-cloud-save) |
| [PlayerNameRules](Assets/Scripts/Cloud/PlayerNameRules.cs) | אילו שמות מותרים |
| [StageRecorder](Assets/Scripts/Cloud/StageRecorder.cs) | מקשיב לאירועים של השלב ורושם אותם |
| [LoginPage](Assets/Scripts/UI/LoginPage.cs), [LoginPageBuilder](Assets/Scripts/Editor/LoginPageBuilder.cs) | דף הכניסה, והקוד שבונה אותו |

הבדיקות משתמשות בענן מדומה ([FakeAccount](Assets/Tests/EditMode/FakeAccount.cs)), ולכן רצות בלי אינטרנט.

## יום 23 אחרי הבדיקה הראשונה (מטלה 8)

ההערות של עומרי מהמשחק ברמה הקלה, ומה עשינו עם כל אחת:

| מה הפריע | מה השתנה | איפה בקוד |
|---|---|---|
| יש רק דרך אחת, היא גם הדרך של השומר, וכל יציאה עוברת מול אותה מצלמה | ארבע דרכים למחסן, ולכל אחת סכנה אחרת: מצלמה, שומר, חדר השומרים, או פיר צר ואיטי. שומר אחד מקיף את המפה פעם לכל כיוון, והשני הולך באמצע | [LevelDefaults](Assets/Scripts/Editor/LevelDefaults.cs), `EasyLayout` |
| אחרי הרבה היתפסויות זוחלים, ועדיף להתחיל מחדש | אחרי 4 היתפסויות היום מתחיל מחדש. המספר מהחזון: 100 חיים, 25 לכל היתפסות | [LevelRound](Assets/Scripts/Game/LevelRound.cs) |
| אין דרך מעניינת להחזיר תקווה | שני זיכרונות בפינות צדדיות (15 תקווה כל אחד), ופסוק חדש ליד סימני הספירה, שמחזיר לתפילה את מלוא הכוח | [HopeMemory](Assets/Scripts/Items/HopeMemory.cs), [VerseOnTheWall](Assets/Scripts/Player/VerseOnTheWall.cs), [Prayer](Assets/Scripts/Player/Prayer.cs) |
| האוכל לא מרגיש חשוב | מד אוכל ומים. מתחילים מ-30, ומתחת ל-25 התקווה יורדת פי שניים. לוקחים לחם או מים עם E, ובוחרים מתי לאכול ולשתות עם R: בדרך, או מאוחר יותר ממה ששמור במזרן. המד עולה עם כל ביס ולגימה | [Hunger](Assets/Scripts/Game/Hunger.cs), [Eating](Assets/Scripts/Player/Eating.cs), [Meal](Assets/Scripts/Items/Meal.cs), [MealInHand](Assets/Scripts/Player/MealInHand.cs), [HungerRules](Assets/Scripts/Game/HungerRules.cs), [HungerBar](Assets/Scripts/UI/HungerBar.cs) |
| עומדים צמוד לקיר ליד השומר והוא לא רואה | השומר מרגיש מי שקרוב אליו (עד 1.6 מטר), לפניו או לצידו. לא מאחוריו, ולא בגומחת מסתור | [GuardVision](Assets/Scripts/Guard/GuardVision.cs), [HidingPlaces](Assets/Scripts/Guard/HidingPlaces.cs) |
| אפשר להתפלל סתם באמצע המפה, בלי שום סימן | מתפללים רק על המזרן ובמקומות המסתור (ברמה הקשה: רק על המזרן, כמו בחזון). בכל מקום כזה חרוטים על הקיר מגן דוד והמילים "כאן שקט", עם אור חם. כששומר קרוב כתוב "someone is too close to pray" | [QuietPlace](Assets/Scripts/Level/QuietPlace.cs), [LevelPropBuilder](Assets/Scripts/Editor/LevelPropBuilder.cs), `PrayerSigns` |
| לא ברור למה נתפסתי | ליד פס התקווה כתובה הסיבה, למשל "caught 2 of 4: a camera saw me". הסיבה מופיעה בכל שלוש הרמות | [LastCatch](Assets/Scripts/Game/LastCatch.cs) |

המספרים נמצאים בהגדרות של כל רמה ([LevelSettings](Assets/Scripts/Level/LevelSettings.cs)), והערך 0 מכבה את הכלל. לכן הבינונית והקשה נשארו כמו שהיו, חוץ מהסיבה להיתפסות ומהמקומות שבהם מתפללים.

## תקלות שתוקנו

| התקלה | התיקון |
|---|---|
| ברמות לא היה משחק: אי אפשר היה לנצח או להפסיד, רק ללכת | נבנו המשימות, התקווה, החפירה והניצחון לכל רמה |
| שלב הלימוד נגמר ב"התחל מחדש", ולא היה מעבר בין הרמות | אחרי כל רמה Enter ממשיך לבאה: לימוד, קלה, בינונית, קשה, סוף |
| השומרים תפסו את הגיבור גם כשהוא שכב על המזרן, המקום שבו הוא אמור להיות | [GuardVision](Assets/Scripts/Guard/GuardVision.cs) מכיר "מקום בטוח": מי שעל המזרן לא נתפס |
| הדלת הקשיבה למקש E בעצמה, עם מרחק משלה, ולכל דבר חדש היה צריך לכתוב את זה שוב | מחלקה אחת, [Interactable](Assets/Scripts/Interaction/Interactable.cs), לכל מה שמשתמשים בו. הדלת, החפצים, השקים והחפירה משתמשים בה |
| מצלמה שכבתה באמצע (למשל בהפצצה) הייתה זוכרת כמה היא כבר ראתה, ותופסת מיד כשנדלקה | החשיפה מתאפסת כשהעיניים כבות |
| השומר השלישי ברמה הקשה רק הגיע לדלת, בלי לבדוק | [CellCheck](Assets/Scripts/Guard/CellCheck.cs): בדיקה אמיתית, עם אזהרה לפניה |
| במפה של הרמה הבינונית לא הייתה אדמה מאחורי השקים, ולא היה איפה לחפור | נוספו שלוש משבצות אדמה מערבה מהשקים |
| הפינה השקטה סומנה באור, אבל לא עשתה כלום | במקום שקט אפשר להתפלל |
| ברמות, דלת התא נפתחה פנימה ועמדה בתוך התא, בדיוק בדרך מהמזרן אל הפתח | ברמות הדלת נפתחת החוצה ונשכבת על קיר המסדרון |
| רשימת המשימות על המסך הייתה קטנה וחיוורת מדי לקריאה | אותיות גדולות יותר, עם קו מתאר כהה |
| שני שומרים (או שומר ומצלמה) שראו את הגיבור יחד תפסו אותו פעמיים, והתקווה ירדה פעמיים | אחרי היתפסות כל העיניים עיוורות לרגע, ו-[LevelRound](Assets/Scripts/Game/LevelRound.cs) סופר היתפסות אחת |
| בלחיצה על E נבחר תמיד הדבר הקרוב ביותר, גם כשהגיבור הסתכל על דבר אחר שלידו (השקים ליד הפינה השקטה) | נבחר הדבר שהוא מסתכל עליו |
| בזמן עצירה (Esc) המקשים E ו-Enter המשיכו לעבוד | הידיים והמעבר לרמה הבאה לא פועלים כשהמשחק עצור |
| בסרט הפתיחה הבונה חיפש שתי הקלטות אזעקה שלא קיימות בפרויקט, ורשם שגיאה בכל בנייה | הבונה מדלג עליהן עד שיהיו הקלטות |
| ברמה הבינונית והקשה שחקן לא ידע מה לעשות ולאן ללכת | הסמן מופיע בכל הרמות ומצביע על החפץ הבא שעוד לא נלקח. מתחת למשימה הבאה כתוב איך עושים אותה |
| בזמן החפירה הסמן הצביע אחורה, על תחילת המנהרה | [DigTask](Assets/Scripts/Tasks/DigTask.cs) מצביע על המטר שחופרים עכשיו |
| על השק הלבן לא הייתה כתובת, והוא נראה כמו לבנה | שק מבד רך, והמילה "חטוף" כתובה עליו |
| השקים של יום 140 לא הגיבו עד שהמנורה נבנתה, וזה נראה כמו תקלה | כל עוד אין מנורה כתוב עליהם מה חסר |
| ברמה הבינונית לא היה מספיק זמן לעבור את הצומת: הבוט הזהיר לא השלים אף משימה ב-10 דקות | חרוט המצלמה 30 מעלות, ויותר זמן בין בדיקות התא ברמה הקשה. הבוט מסיים את שתי הרמות |

## בדיקות יחידה

ב-[Assets/Tests/EditMode](Assets/Tests/EditMode), מ-Window > General > Test Runner:

| קובץ | מה נבדק |
|---|---|
| [OpeningTimelineTests](Assets/Tests/EditMode/OpeningTimelineTests.cs) | איזה חלק של הסרט מתנגן בכל שנייה |
| [TurnMeterTests](Assets/Tests/EditMode/TurnMeterTests.cs) | הסיבוב מצטבר לשני הכיוונים, ומעבר דרך 360 נספר נכון |
| [LevelLayoutTests](Assets/Tests/EditMode/LevelLayoutTests.cs) | קריאת המפה: קירות (גם מצלמה על קיר), דלתות, אדמה שלא נחפרה, איפה הגיבור מתחיל, תווים לא מוכרים ושורות באורך שונה, מעברים צרים, התא, מרחק בצעדים והליכה בקו ישר |
| [FrozenDaysPlanTests](Assets/Tests/EditMode/FrozenDaysPlanTests.cs) | סך השינוי בתקווה בימים הקפואים, כדי שמי שמדלג יגיע לאותה תקווה (30) |
| [OpeningLookTests](Assets/Tests/EditMode/OpeningLookTests.cs) | המראה של הסרט מתקרב ליעד בלי לעבור אותו, לשני הכיוונים |
| [GuardSightTests](Assets/Tests/EditMode/GuardSightTests.cs) | מה בתוך החרוט של הפנס (קרוב, רחוק מדי, בצד, מאחור), ולמה בודקים את כל הגוף (הראש יכול להיות מעל החרוט כשהחזה בתוכו), והחשיפה: מתמלאת מהר יותר מקרוב, מתרוקנת, ונשארת בין 0 ל-1 |
| [ScreenEdgeTests](Assets/Tests/EditMode/ScreenEdgeTests.cs) | הסמן: נשאר על היעד כשהוא בשדה הראייה, נדחף לשוליים כשהוא בצד או מאחור, והחץ פונה לכיוון הנכון |
| [MusicMixTests](Assets/Tests/EditMode/MusicMixTests.cs), [HeartRulesTests](Assets/Tests/EditMode/HeartRulesTests.cs), [StepAndStrokeSoundTests](Assets/Tests/EditMode/StepAndStrokeSoundTests.cs) | הסאונד של הרמות: העוצמה של כל שכבת מוזיקה בכל מצב, הדופק, ההחלשה עם המרחק, והקצב של מכות הידיים |
| [WavesTests](Assets/Tests/EditMode/WavesTests.cs) | קצב המוזיקה, גלי הסינוס, הפיזור על רשימה, הרעש, והמעבר על רשימה שחוזרת (כולל רשימה ריקה) |
| [GuardRouteTests](Assets/Tests/EditMode/GuardRouteTests.cs) | מסלול סביב טבעת תקין, קטע דרך סלע או באלכסון הוא בעיה (גם הקטע שחוזר להתחלה), ואילו משבצות השומר דורך עליהן |
| [LevelZonesTests](Assets/Tests/EditMode/LevelZonesTests.cs) | התא והמסדרון נבדלים בדלת, חפץ שייך לאזור שסביבו, אין חפצים בפתח, במעבר צר או בדרך של שומר, הפיזור השווה, ושכבות האדמה |
| [CameraSweepTests](Assets/Tests/EditMode/CameraSweepTests.cs) | המצלמה מתחילה באמצע, מגיעה לשני הקצוות ברבע ובשלושה רבעים, וחוזרת אחרי סיבוב שלם, בלי לעבור את הקצוות. גם בין 10 מצלמות אין שתיים שמסתובבות כמעט יחד |
| [LevelAssetsTests](Assets/Tests/EditMode/LevelAssetsTests.cs) | הנכסים האמיתיים: כל מפה מלבן של תווים מהמקרא, עם מזרן ודלת אחת. כל שומר יכול ללכת במסלול שלו. כל רמה קשה מהקודמת (יותר שומרים ומצלמות, וחרוט שלא צר יותר) |
| [HopeStatesTests](Assets/Tests/EditMode/HopeStatesTests.cs) | הגבולות של ארבעת מצבי התקווה, ושיותר תקווה אף פעם לא מאטה את ההליכה או מאריכה את העבודה. גם בייאוש הוא עדיין הולך ועובד |
| [PrayerRulesTests](Assets/Tests/EditMode/PrayerRulesTests.cs) | תפילה ראשונה נותנת הכול, שנייה חצי, שלישית כלום, וההמתנה בין תפילות |
| [StrokeRulesTests](Assets/Tests/EditMode/StrokeRulesTests.cs) | מכות החפירה: כמה מכות במטר, מתי מכה פוגעת, כמה אדמה נעלמה אחרי כל מכה, ואיפה הכף בכל רגע של התנופה |
| [HearingRulesTests](Assets/Tests/EditMode/HearingRulesTests.cs) | האוזניים של השומרים: חושך ושקט בטוחים, אור או רעש מסגירים, מחוץ למנהרה הכלל לא חל, מתי שומר "מתקרב", והחשד שמתמלא ומתרוקן |
| [ClothRulesTests](Assets/Tests/EditMode/ClothRulesTests.cs) | הבד שעל פתח המנהרה: מתי הוא נפתח לפי המרחק של הגיבור ([ClothRules](Assets/Scripts/Digging/ClothRules.cs)) |
| [TunnelRulesTests](Assets/Tests/EditMode/TunnelRulesTests.cs) | האם מקום נמצא בתוך המנהרה: אמצע משבצת, קצה, מחוץ לה, והגובה לא נחשב |
| [PlayerSaveTests](Assets/Tests/EditMode/PlayerSaveTests.cs) | ההתקדמות רק עולה, לכל שלב רשומה אחת, הניצחון המהיר נשמר, ושום דבר לא אובד במעבר לטקסט ובחזרה |
| [PlayerSessionTests](Assets/Tests/EditMode/PlayerSessionTests.cs) | הרשמה, כניסה ושמירה מול ענן מדומה: ההתקדמות חוזרת, שם תפוס, שם לא קיים, אורח, ונפילת חיבור שלא הורסת שמירה |
| [PlayerNameRulesTests](Assets/Tests/EditMode/PlayerNameRulesTests.cs) | אילו שמות מותרים |
| [DayCounterTests](Assets/Tests/EditMode/DayCounterTests.cs) | המונה של הסוף: מתחיל ביום 1, נגמר בדיוק ב-738, אף פעם לא הולך אחורה ולא מדלג על היום האחרון |

בדיקות המשחק (PlayMode), שבהן בוט משחק בסצנות האמיתיות, נמצאות ב-[Assets/Tests/PlayMode](Assets/Tests/PlayMode) ומפורטות בפרק הבא:

| קובץ | מה נבדק |
|---|---|
| [LevelBotTests](Assets/Tests/PlayMode/LevelBotTests.cs) | אפשר לסיים את שלב הלימוד. הבוט החכם מסיים את הרמה הקלה, הבינונית והקשה עם ערכי ברירת המחדל (הבינונית והקשה משלוש נקודות התחלה). הבוט החכם נתפס פחות מהבוט הפשוט. אפשר לנצח גם אחרי תפיסה. התקווה נשארת בין 0 לתקרה. יום שאבד לא מנוצח אחר כך, ואחרי ניצחון אין תפיסה ואין הפסד |
| [TestMenuTests](Assets/Tests/PlayMode/TestMenuTests.cs) | תפריט הבדיקה: אפשר לסיים איתו כל משימה, ולהגיע לכל חפץ בכל רמה. ובעזרתו: הסמן מצביע על המטר שחופרים עכשיו, והמילה מופיעה על השק הלבן רק אחרי שהגיבור כתב אותה |
| [SavingTests](Assets/Tests/PlayMode/SavingTests.cs) | מה כל שלב רושם על ניצחון, תפיסה ויום שאבד, ודף הכניסה וכפתור Continue בתפריט |
| [PlaytestExperiments](Assets/Tests/PlayMode/PlaytestExperiments.cs) | הניסויים של שאלות בדיקת המשחק (קטגוריה Experiment). לא רצים עם הבדיקות הרגילות |

## בדיקות משחק ובוטים (מטלה 7, חלקים ב ו-ג)

השאלות שרצינו לבדוק במשחק, הערכים שניסינו, הטבלאות שנמדדו והתשובות: [docs/playtest-questions.md](docs/playtest-questions.md).

הבדיקות נמצאות ב-[Assets/Tests/PlayMode](Assets/Tests/PlayMode). בוט משחק בסצנה האמיתית דרך מקלדת ועכבר מדומים (Input System), והשעון רץ מהר ובלי קול.

| קובץ | מה הוא עושה |
|---|---|
| [SimpleBot](Assets/Tests/PlayMode/SimpleBot.cs) | הבוט הפשוט: הולך בדרך הקצרה למשימה הבאה ומתעלם מהשומרים. במנהרה הוא חופר עם אור ולא מקשיב לצעדים. מודד כמה עולה חוסר זהירות |
| [SmartBot](Assets/Tests/PlayMode/SmartBot.cs) | הבוט החכם: שחקן זהיר. מחכה מאחורי פינה, חוצה כשהמצלמה מסתכלת הצידה או כשהחשמל נופל, חוזר למזרן לפני בדיקת התא, ומתפלל כשהתקווה נמוכה. במנהרה הוא מדליק את המנורה כדי לחפור, וכשצעדים מתקרבים הוא מפסיק, מכבה ומחכה |
| [OneMistakeBot](Assets/Tests/PlayMode/OneMistakeBot.cs) | משחק כמו הבוט הפשוט עד התפיסה הראשונה, ומאז כמו הבוט החכם |
| [TutorialBot](Assets/Tests/PlayMode/TutorialBot.cs) | משחק בשלב הלימוד: הולך לאן שהחץ של השלב הנוכחי מצביע |
| [LevelBot](Assets/Tests/PlayMode/LevelBot.cs), [IBot](Assets/Tests/PlayMode/IBot.cs) | הבסיס של הבוטים: העולם שהבוט רואה, המפה, הידיים והמטרות |
| [BotBody](Assets/Tests/PlayMode/BotBody.cs), [FakeInput](Assets/Tests/PlayMode/FakeInput.cs) | הידיים של הבוט: מקש W, מקש E, מקש F של המנורה ותזוזות עכבר, דרך מקלדת ועכבר מדומים. הבוט לא מזיז את הגיבור ישירות |
| [BotGoals](Assets/Tests/PlayMode/BotGoals.cs) | מה החפץ הבא שצריך להגיע אליו, לפי רשימת המשימות של הרמה |
| [LevelMap](Assets/Tests/PlayMode/LevelMap.cs), [LevelWorld](Assets/Tests/PlayMode/LevelWorld.cs) | המפה כפי שהבוט זוכר אותה (דלת שנפתחה, אדמה שנחפרה), והרכיבים של הסצנה שהבוט מסתכל עליהם |
| [CarefulWalker](Assets/Tests/PlayMode/CarefulWalker.cs) | ההליכה הזהירה: מתכנן דרך שנשארת בחושך, הולך לפיה בזמן, ומתכנן מחדש כשהעולם משתנה |
| [DangerForecast](Assets/Tests/PlayMode/DangerForecast.cs) | התחזית: לכל רגע בדקה הקרובה ולכל נקודה, האם אור של שומר או מצלמה ייפול עליה |
| [GuardForecast](Assets/Tests/PlayMode/GuardForecast.cs), [CameraForecast](Assets/Tests/PlayMode/CameraForecast.cs), [IWatcherForecast](Assets/Tests/PlayMode/IWatcherForecast.cs), [EyePose](Assets/Tests/PlayMode/EyePose.cs) | איפה כל שומר וכל מצלמה יהיו ולאן יסתכלו. נלמד ממה שרואים: המקום, הכיוון והקצב |
| [TimePlanner](Assets/Tests/PlayMode/TimePlanner.cs), [TimePlan](Assets/Tests/PlayMode/TimePlan.cs) | חיפוש דרך במרחב ובזמן: באיזו משבצת להיות בכל רגע |
| [PowerWatch](Assets/Tests/PlayMode/PowerWatch.cs), [CellCheckWatch](Assets/Tests/PlayMode/CellCheckWatch.cs) | מקשיבים לאירועי החשמל ולאזהרה של בדיקת התא |
| [LevelRun](Assets/Tests/PlayMode/LevelRun.cs) | ריצה אחת של בוט ברמה, מטעינת הסצנה עד סוף היום |
| [RunRecorder](Assets/Tests/PlayMode/RunRecorder.cs), [RunResult](Assets/Tests/PlayMode/RunResult.cs) | רושמים מה קרה בריצה, מתוך האירועים של המשחק: תפיסות, תקווה, תפילות, משימות, מטרים |
| [ResultsTable](Assets/Tests/PlayMode/ResultsTable.cs) | כותב את טבלת התוצאות של ניסוי לתיקייה `PlaytestResults` (מחוץ ל-Assets) |
| [SceneTuning](Assets/Tests/PlayMode/SceneTuning.cs) | משנה מספר של הרמה לניסוי אחד, על הרכיבים של הסצנה הטעונה. קובצי הסצנה והרמה לא משתנים |
| [FastClock](Assets/Tests/PlayMode/FastClock.cs), [GameFiles](Assets/Tests/PlayMode/GameFiles.cs) | השעון המהיר והשקט של הבדיקות, והטעינה של נכסי האירועים והרמות |

**איך מריצים.** ב-Unity: Window > General > Test Runner, לשונית PlayMode, ואז Run All. הבדיקות הרגילות רצות כמה דקות. הניסויים מסומנים `[Explicit]` ובקטגוריה `Experiment`, ולכן לא רצים עם Run All: בוחרים את הקטגוריה Experiment ברשימת הקטגוריות (או מסמנים ניסוי אחד) ומריצים. משורת הפקודה:

```
Unity -batchmode -projectPath <התיקייה> -runTests -testPlatform PlayMode -testResults results.xml
Unity -batchmode -projectPath <התיקייה> -runTests -testPlatform PlayMode -testCategory Experiment -testResults experiments.xml
```

כל ניסוי כותב טבלה לקובץ בתיקייה `PlaytestResults` ליד `Assets`, וגם ליומן הבדיקה.

**הכלל של הארכיטקטורה.** קוד המשחק לא מכיר את הבדיקות: אין בו שום התייחסות לבוטים, ואין בו ענף שקיים רק בשביל בדיקה. הקשר הוא לכיוון אחד. הבוט פועל רק דרך קלט מדומה של שחקן, ורואה רק מה ששחקן רואה ושומע: המקום והכיוון של השומרים והמצלמות, רשימת המשימות, והאירועים של המשחק (נכסי ה-GameEvent כמו PlayerCaught, PowerOut ו-CellCheckComing, ואירועי C# כמו `Interactable.Used`). הבדיקות נרשמות לאירועים האלה ומתנתקות מהם בסוף הריצה. גם בניסויים המשחק לא יודע שמשנים לו מספר: `SceneTuning` כותב לשדות של הרכיבים בסצנה הטעונה, אותם שדות שרואים ב-Inspector.

## מה עוד לא בנוי

| במסמך העיצוב | בגרסה הזאת |
|---|---|
| אזהרת תוכן לפני הפתיחה, שצריך לאשר | שורת אזהרה בתחתית התפריט הראשי, בלי אישור |
| בפתיחה: יריות, צעקות, אזעקה ומנוע של רכב | אין הקלטות כאלה. שומעים מוזיקה, דופק ונשימה |
| בימים הקפואים: המגש, הצחוק, החבל והצמיד נראים ונשמעים | הימים בנויים, אבל האירועים מסופרים במחשבות של הגיבור בלבד. אין עדיין מגש, חבל או צליל צחוק |
| שומרים שמדברים מאחורי הדלת | השומר שותק |
| להשתחרר מהחבל, דפי היומן | אין עדיין. היומן הוא שורות של מחשבה |
| מצלמת אבטחה, מקש ההאזנה, משימות, חפירה, תקווה, הפצצות | **בנוי במטלה 7** |
| חוק החלון ברמה הקשה (לחזור לפני שהשומר מסתכל) | בנוי כבדיקת התא. הזמן שנשאר לא מוצג כמספר, רק אזהרה |

השומר והחפצים בנויים מצורות פשוטות (גלילים, כדורים, קוביות). השומר מוחזק כהה בכוונה, כדי שייראה כצללית מול האור של הפנס שלו.

## איך מריצים

1. אחרי `git clone` מריצים `git lfs pull`, כי התמונות והצלילים שמורים ב-Git LFS.
2. ב-Unity Hub פותחים את התיקייה של המאגר, בגרסה 6000.3.25f1.
3. פותחים את הסצנה `Assets/Scenes/Tutorial` ולוחצים Play. מהתפריט אפשר לבחור את שלב הלימוד או כל אחת מהרמות. מי שמנצח רמה ממשיך ב-Enter לרמה הבאה, עד הסוף.

הסצנות נבנות מקוד. אחרי שינוי במפה, בנכס של רמה או בכלי העורך מריצים `Tools > Tunnel > Build All Scenes` (או רק `Build Tutorial Scene` / `Build Level Scenes`). את הטקסטורות ואת ציורי הסרט צובעים מחדש ב-`Tools > Tunnel > Paint Textures` וב-`Tools > Tunnel > Paint Opening Pictures`.

**בדפדפן:** לכל הפלטפורמות יש נכס רינדור אחד (`Assets/Settings/Mobile_RPAsset`), עם צללים לאורות נקודתיים. בלי זה כל המשטחים המוארים יוצאים שחורים ב-WebGL, אז לא לכבות שם את Additional Lights > Cast Shadows. בנייה לדפדפן: `Tools > Tunnel > Build WebGL` (יוצאת לתיקייה `../ex8-webgl-build`, מחוץ למאגר).

**תפריט בדיקה, רק בשבילנו:** בעורך, ובבנייה נפרדת (`Tools > Tunnel > Build Test WebGL`, לתיקייה `../ex8-webgl-build-test`), המקש T פותח תפריט שקופץ לכל שלב, מסיים את המשימה הבאה, שם את הגיבור ליד כל חפץ ומפעיל הפצצה, בדיקת תא או את נקודת השבירה. בוחרים בחיצים ומפעילים ב-Enter. הקוד ([TestMenu](Assets/Testing/TestMenu.cs) ו-[TestActions](Assets/Testing/TestActions.cs)) נמצא ב-[Assets/Testing](Assets/Testing), ב-assembly נפרד שלא נכנס לבנייה הרגילה, וקוד המשחק לא מכיר אותו.

## קרדיטים

צלילי החפירה (`DigScrape`, `DigFall`, `DigClink`, `DigKnock`, `DigThud`, `DigBreath`, `DigRoot`, `DigRootCrack`), הצעדים של השומרים (`GuardStep`) וצליל הפיצוץ הרחוק (`Rumble.wav`) נוצרו בקוד, מרעש מסונן, בלי הקלטות. גם צלצול המפתחות (`KeysJingle`), ידית החשמל (`LeverClunk`) ורשרוש הדפים (`PageRustle`) נוצרו בקוד. לכל צליל חפירה יש כמה גרסאות, כדי שהעבודה לא תישמע כמו לולאה.

הצלילים של הרמות נמצאים ב-`Assets/Resources/Audio/Level`, והם הצלילים של סימולציית המפה. ההד של המנהרה וההחלשה מאחורי קיר כבר בתוך הקבצים, כי בדפדפן Unity לא יכול להוסיף אותם תוך כדי משחק: `GuardStepWall` הוא `GuardStep` דרך קיר, `Crawl` הוא `DigFall` לאט, `Carve` הוא `DigKnock` לאט ועם יותר הד, ו-`Muffled` הוא אותה מוזיקה מרחוק.

המוזיקה של הרמות (`MusicTunnel`, `MusicHunted`, `MusicChase`, `MusicPrayer`) והמכה כשמתחיל מרדף (`Seen`) נוצרו בקוד עם Claude.

הקלטות ברישיון CC0 (שימוש חופשי, בלי חובת קרדיט):

- הנגיסות (`Crunch`): [7 Eating Crunches](https://opengameart.org/content/7-eating-crunches) של StarNinjas.
- הבליעות ופתיחת הבקבוק (`Swallow`, `BottleOpen`): [Liquid Bottle Drink Set](https://opengameart.org/content/liquid-bottle-drink-set) של qubodup.
- הנגיעה בארגז (`CrateTouch`): [Impact Sounds](https://kenney.nl/assets/impact-sounds) של Kenney.

צליל המכות כשנתפסים (`Beating.wav`) נבנה משני צלילים חינמיים של [Mixkit](https://mixkit.co/free-sound-effects/punch/), ברישיון Mixkit (בלי חובת קרדיט): "Strong punches to the body" ו-"Body cutting impact".

</div>
