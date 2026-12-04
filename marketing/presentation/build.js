// Build script — Virtual Museum Bulgaria, NOIT 2026 defence deck (11 slides, 16:9, editable)
const pptxgen = require('pptxgenjs');
const sharp = require('sharp');
const QR = require('qrcode');
const path = require('path');
const fs = require('fs');

const ROOT = 'C:/Sticker/presentation';
const APP = ROOT + '/assets/app/';
const BR = 'C:/Sticker/marketing/';
const OUT = ROOT + '/out';
const TMP = ROOT + '/assets/prepared/';
fs.mkdirSync(OUT, { recursive: true });
fs.mkdirSync(TMP, { recursive: true });

// Brand v1.0 "Vessel"
const C = {
  green: '12302A', ink: '06120F', light: 'F8FBFA', mist: 'EFFAF7', line: 'D5E0DC',
  goldD: 'D7A841', goldL: 'A77A14', muted: '4A5955', mutedD: 'A9B8B2', white: 'FFFFFF',
};
const F_TITLE = 'Alegreya SC';
const F_TEXT = 'Alegreya';

const W = 13.333, H = 7.5, MX = 0.7;

(async () => {
  // ---- prepared images (crop only, no retouching) ----
  const crops = {
    menu: ['image1.jpeg', null],
    hub: ['image2.jpeg', null],
    h1: ['image3.jpeg', null],
    h2: ['image4.jpeg', null],
    h3: ['image5.jpeg', null],
  };
  for (const [k, [f]] of Object.entries(crops)) {
    fs.copyFileSync(APP + f, TMP + k + '.jpg');
  }
  for (const [k, f] of [['h1c', 'image3.jpeg'], ['h2c', 'image4.jpeg'], ['h3c', 'image5.jpeg']]) {
    await sharp(APP + f).extract({ left: 150, top: 0, width: 900, height: 675 }).jpeg({ quality: 95 }).toFile(TMP + k + '.jpg');
  }
  // QR codes
  const qrOpts = (dark) => ({ margin: 1, width: 600, color: { dark, light: '#00000000' } });
  await QR.toFile(TMP + 'qr-web-light.png', 'https://virtual-museum-bulgaria.vercel.app', qrOpts('#12302A'));
  await QR.toFile(TMP + 'qr-git-light.png', 'https://github.com/viktord977/bulgaria-museum-the-virtual-experience', qrOpts('#12302A'));

  const pptx = new pptxgen();
  pptx.layout = 'LAYOUT_WIDE';
  pptx.title = 'Виртуален музей на българската история';
  pptx.author = 'Виктор Деванатан, Явор Николов';
  pptx.company = 'ЧПГДН „СофтУни БУДИТЕЛ“';
  pptx.theme = { headFontFace: F_TITLE, bodyFontFace: F_TEXT };

  // ---------- helpers ----------
  const bg = (s, dark) => { s.background = { color: dark ? C.green : C.light }; };
  const title = (s, text, dark, opts = {}) => s.addText(text, {
    x: opts.x ?? MX, y: opts.y ?? 0.45, w: opts.w ?? W - 2 * MX, h: opts.h ?? 0.9,
    fontFace: F_TITLE, bold: true, fontSize: opts.size ?? 34, color: dark ? C.white : C.green,
    charSpacing: 1, margin: 0, valign: 'middle', fit: 'shrink',
  });
  const rule = (s, x, y, w, dark) => s.addShape(pptx.ShapeType.rect, { x, y, w, h: 0.045, fill: { color: dark ? C.goldD : C.goldL }, line: { type: 'none' } });
  const txt = (s, text, o) => s.addText(text, Object.assign({ fontFace: F_TEXT, margin: 0, valign: 'top' }, o));
  const pageNo = (s, n, dark) => txt(s, `${n} / 11`, { x: W - 1.7, y: H - 0.5, w: 1.0, h: 0.3, fontSize: 11, align: 'right', color: dark ? C.mutedD : C.muted });
  const img = (s, k, x, y, w, h) => s.addImage({ path: TMP + k + '.jpg', x, y, w, h, sizing: { type: 'cover', w, h } });
  const caption = (s, text, x, y, w, dark) => txt(s, text, { x, y, w, h: 0.55, fontSize: 14, italic: true, color: dark ? C.mutedD : C.muted });

  // =============== 1. Title ===============
  {
    const s = pptx.addSlide(); bg(s, true);
    s.addImage({ path: BR + 'brand/final-B/logo-bg/full-color-dark.png', x: MX, y: 0.7, w: 5.4, h: 5.4 * 142 / 1024 });
    title(s, 'Влез в българската история', true, { x: MX, y: 1.75, w: 11.9, h: 2.6, size: 84 });
    rule(s, MX, 4.55, 1.6, true);
    txt(s, 'Интерактивен виртуален музей във VR', { x: MX, y: 4.78, w: 11.9, h: 0.55, fontSize: 28, color: C.goldD, italic: true });
    txt(s, [
      { text: 'Виктор Деванатан · Явор Николов', options: { breakLine: true, bold: true } },
      { text: 'IX „Б“ клас, ЧПГДН „СофтУни БУДИТЕЛ“', options: { breakLine: true } },
      { text: 'Ръководител: Николай Палашев', options: { breakLine: true } },
      { text: 'Софтуерни приложения · VIII–X клас · разработка февруари–юни 2026' },
    ], { x: MX, y: 5.6, w: 11.9, h: 1.6, fontSize: 19, color: C.white, paraSpaceAfter: 3 });
    s.addNotes(NOTES[0]);
  }

  // =============== 2. Why ===============
  {
    const s = pptx.addSlide(); bg(s, false);
    txt(s, 'ЗАЩО', { x: MX, y: 0.9, w: 3, h: 0.4, fontFace: F_TITLE, bold: true, fontSize: 18, color: C.goldL, charSpacing: 4 });
    title(s, 'Защо създадохме виртуалния музей?', false, { y: 1.35, w: 11.9, h: 1.0, size: 46 });
    rule(s, MX, 2.65, 1.6, false);
    txt(s, 'Учебникът ни дава текст и снимки. Не ни дава усещане за пространство, мащаб и атмосфера.', { x: MX, y: 3.0, w: 9.6, h: 1.7, fontSize: 32, color: C.ink });
    txt(s, 'Можем ли да влезем в историята, вместо само да четем за нея?', { x: MX, y: 5.1, w: 9.6, h: 1.2, fontSize: 28, italic: true, bold: true, color: C.goldL });
    pageNo(s, 2, false);
    s.addNotes(NOTES[1]);
  }

  // =============== 3. Goal & impact ===============
  {
    const s = pptx.addSlide(); bg(s, false);
    txt(s, 'ЦЕЛ И ВЪЗДЕЙСТВИЕ', { x: MX, y: 0.5, w: 6, h: 0.35, fontFace: F_TITLE, bold: true, fontSize: 16, color: C.goldL, charSpacing: 4 });
    txt(s, 'Българската история – достъпна, увлекателна и съвременна чрез виртуална реалност.', { x: MX, y: 0.9, w: 11.9, h: 1.2, fontFace: F_TITLE, bold: true, fontSize: 28, color: C.green });
    const x0 = MX, cLab = 2.5, cA = 4.6, cB = 4.6, y0 = 2.45;
    txt(s, 'ВЕЧЕ ПОСТИГНАТО', { x: x0 + cLab, y: y0, w: cA, h: 0.35, fontFace: F_TITLE, bold: true, fontSize: 15, color: C.green, charSpacing: 3 });
    txt(s, 'ПОТЕНЦИАЛ', { x: x0 + cLab + cA + 0.3, y: y0, w: cB, h: 0.35, fontFace: F_TITLE, bold: true, fontSize: 15, color: C.goldL, charSpacing: 3 });
    const rows = [
      ['Образователна', 'Интерактивно допълнение към учебника', 'Ефектът върху ученето предстои да се измери'],
      ['Културна', 'Три български теми в цифрова среда', 'Нови епохи и експонати'],
      ['Достъпност', 'Интерфейс и разкази на БГ и EN', 'По-широка аудитория със съвместима техника'],
      ['Технологична', 'Unity, C#, OpenXR в образователен проект', 'Основа за други музейни сцени'],
      ['Дългосрочна', 'Всяка зала е отделна сцена', 'Музеят расте с нови изложби'],
    ];
    rows.forEach((r, i) => {
      const y = y0 + 0.5 + i * 0.84;
      s.addShape(pptx.ShapeType.line, { x: x0, y, w: cLab + cA + cB + 0.3, h: 0, line: { color: C.line, width: 1 } });
      txt(s, r[0], { x: x0, y: y + 0.12, w: cLab - 0.1, h: 0.6, fontFace: F_TITLE, bold: true, fontSize: 18, color: C.goldL, valign: 'middle' });
      txt(s, r[1], { x: x0 + cLab, y: y + 0.12, w: cA - 0.2, h: 0.6, fontSize: 18, color: C.ink, valign: 'middle' });
      txt(s, r[2], { x: x0 + cLab + cA + 0.3, y: y + 0.12, w: cB, h: 0.6, fontSize: 18, color: C.muted, italic: true, valign: 'middle' });
    });
    s.addShape(pptx.ShapeType.rect, { x: x0 + cLab + cA + 0.12, y: y0 + 0.5, w: 0.03, h: 4.2, fill: { color: C.goldL }, line: { type: 'none' } });
    pageNo(s, 3, false);
    s.addNotes(NOTES[2]);
  }

  // =============== 4. One museum, three worlds ===============
  {
    const s = pptx.addSlide(); bg(s, false);
    title(s, 'Един музей. Три исторически свята.', false, { w: 12, size: 36 });
    rule(s, MX, 1.4, 1.4, false);
    img(s, 'hub', MX, 1.8, 7.2, 4.05);
    s.addShape(pptx.ShapeType.rect, { x: MX, y: 1.8, w: 7.2, h: 4.05, fill: { type: 'none' }, line: { color: C.goldL, width: 1.5 } });
    caption(s, 'Централната зала (Hub) — кадър от приложението', MX, 5.95, 7.2, false);
    const steps = [['1', 'Главно меню', 'Език, настройки, начало'], ['2', 'Централна зала', 'Избор на зала'], ['3', 'Историческа зала', 'Една от трите'], ['4', 'Разходка и разказ', 'Движение, разкази, експонати']];
    steps.forEach((st, i) => {
      const y = 1.8 + i * 1.02;
      s.addShape(pptx.ShapeType.ellipse, { x: 8.3, y: y + 0.05, w: 0.62, h: 0.62, fill: { color: C.green }, line: { type: 'none' } });
      txt(s, st[0], { x: 8.3, y: y + 0.05, w: 0.62, h: 0.62, align: 'center', valign: 'middle', fontFace: F_TITLE, bold: true, fontSize: 20, color: C.goldD });
      txt(s, st[1], { x: 9.15, y, w: 3.5, h: 0.4, fontFace: F_TITLE, bold: true, fontSize: 19, color: C.green });
      txt(s, st[2], { x: 9.15, y: y + 0.4, w: 3.5, h: 0.4, fontSize: 15, color: C.muted });
      if (i < 3) s.addShape(pptx.ShapeType.line, { x: 8.61, y: y + 0.69, w: 0, h: 0.35, line: { color: C.goldL, width: 1.5 } });
    });
    pageNo(s, 4, false);
    s.addNotes(NOTES[3]);
  }

  // =============== 5. Three halls ===============
  {
    const s = pptx.addSlide(); bg(s, false);
    title(s, 'Три зали, три истории', false, { size: 36 });
    rule(s, MX, 1.4, 1.4, false);
    const gap = 0.4, cw5 = (W - 2 * MX - 2 * gap) / 3, ch5 = cw5 * 3 / 4, y5 = 2.3;
    const halls = [['h1c', 'ЗАЛА I', 'Шипка'], ['h2c', 'ЗАЛА II', 'Панагюрско златно съкровище'], ['h3c', 'ЗАЛА III', 'България през Втората световна война']];
    halls.forEach((h, i) => {
      const x = MX + i * (cw5 + gap);
      s.addImage({ path: TMP + h[0] + '.jpg', x, y: y5, w: cw5, h: ch5 });
      s.addShape(pptx.ShapeType.rect, { x, y: y5 + ch5, w: cw5, h: 0.04, fill: { color: C.goldL }, line: { type: 'none' } });
      txt(s, [{ text: h[1], options: { fontFace: F_TITLE, bold: true, color: C.goldL, fontSize: 14, breakLine: true } }, { text: h[2], options: { fontFace: F_TITLE, bold: true, color: C.green, fontSize: 22 } }], { x, y: y5 + ch5 + 0.2, w: cw5, h: 1.3 });
    });
    pageNo(s, 5, false);
    s.addNotes(NOTES[4]);
  }

  // =============== 6. From watching to interacting ===============
  {
    const s = pptx.addSlide(); bg(s, false);
    title(s, 'От наблюдение към взаимодействие', false, { w: 12, size: 36 });
    rule(s, MX, 1.4, 1.4, false);
    const items = [
      ['Движение', 'Разходка или телепортиране в залите'],
      ['Разказ', 'Приближаваш експонат — започва кратък разказ'],
      ['Експонат', 'Бутон за подробно обяснение; повдигане на съда'],
      ['Меню', 'Пауза, настройки, силата на звука'],
      ['Език', 'Интерфейс и разкази на български и английски'],
    ];
    items.forEach((it, i) => {
      const y = 1.8 + i * 0.98;
      txt(s, it[0], { x: MX, y, w: 2.1, h: 0.8, fontFace: F_TITLE, bold: true, fontSize: 22, color: C.goldL, valign: 'middle' });
      txt(s, it[1], { x: MX + 2.1, y, w: 4.2, h: 0.8, fontSize: 18, color: C.ink, valign: 'middle' });
      s.addShape(pptx.ShapeType.line, { x: MX, y: y + 0.9, w: 6.3, h: 0, line: { color: C.line, width: 1 } });
    });
    const rw = 4.3, rh = rw * 9 / 16, rx = W - MX - rw;
    s.addImage({ path: TMP + 'menu.jpg', x: rx, y: 1.8, w: rw, h: rh });
    s.addImage({ path: TMP + 'h3.jpg', x: rx, y: 1.8 + rh + 0.1, w: rw, h: rh });
    s.addShape(pptx.ShapeType.rect, { x: rx, y: 1.8, w: rw, h: 2 * rh + 0.1, fill: { type: 'none' }, line: { color: C.goldL, width: 1.5 } });
    pageNo(s, 6, false);
    s.addNotes(NOTES[5]);
  }

  // =============== 7. Live demo ===============
  {
    const s = pptx.addSlide(); bg(s, true);
    img(s, 'h1', 0, 0, W, H);
    s.addShape(pptx.ShapeType.rect, { x: 0, y: 5.2, w: W, h: 2.3, fill: { color: C.green, transparency: 8 }, line: { type: 'none' } });
    s.addShape(pptx.ShapeType.rect, { x: 0, y: 5.2, w: W, h: 0.06, fill: { color: C.goldD }, line: { type: 'none' } });
    title(s, 'Демонстрация на живо', true, { x: MX, y: 5.55, w: 9, h: 1.0, size: 48 });
    txt(s, 'Второ устройство · Windows PCVR', { x: MX, y: 6.55, w: 9, h: 0.5, fontSize: 18, color: C.goldD, italic: true });
    s.addNotes(NOTES[6]);
  }

  // =============== 8. Architecture ===============
  {
    const s = pptx.addSlide(); bg(s, true);
    title(s, 'Как е изграден виртуалният музей?', true, { w: 12, h: 0.8, y: 0.3, size: 32 });
    // tier 1
    s.addShape(pptx.ShapeType.roundRect, { x: MX, y: 1.3, w: W - 2 * MX, h: 0.75, rectRadius: 0.08, fill: { color: C.goldD }, line: { type: 'none' } });
    txt(s, [{ text: 'Виртуален музей', options: { fontFace: F_TITLE, bold: true, fontSize: 24 } }, { text: '   Unity 6 · C# · OpenXR · XR Interaction Toolkit', options: { fontSize: 18 } }], { x: MX, y: 1.3, w: W - 2 * MX, h: 0.75, align: 'center', valign: 'middle', color: C.ink });
    const colY = 2.7, colH = 3.55;
    const cols = [
      { x: MX, w: 5.2, head: 'СЦЕНИ' },
      { x: MX + 5.4, w: 3.1, head: 'VR СИСТЕМИ' },
      { x: MX + 8.7, w: 3.23, head: 'ОБЩИ СИСТЕМИ' },
    ];
    // tier-1 -> column connectors
    cols.forEach(c => s.addShape(pptx.ShapeType.line, { x: c.x + c.w / 2, y: 2.05, w: 0, h: 0.65, line: { color: C.goldD, width: 1.75, endArrowType: 'triangle' } }));
    cols.forEach(c => {
      s.addShape(pptx.ShapeType.roundRect, { x: c.x, y: colY, w: c.w, h: colH, rectRadius: 0.08, fill: { color: '1A3F37' }, line: { color: C.goldD, width: 1 } });
      txt(s, c.head, { x: c.x + 0.2, y: colY + 0.12, w: c.w - 0.4, h: 0.4, fontFace: F_TITLE, bold: true, fontSize: 16, color: C.goldD, charSpacing: 3 });
    });
    const box = (x, y, w, h, main, sub, o = {}) => {
      s.addShape(pptx.ShapeType.roundRect, { x, y, w, h, rectRadius: 0.06, fill: { color: o.fill || C.light }, line: { type: 'none' } });
      txt(s, [{ text: main, options: { fontFace: F_TITLE, bold: true, fontSize: o.fs || 16, color: C.green, breakLine: !!sub } }].concat(sub ? [{ text: sub, options: { fontSize: 12, color: C.muted } }] : []), { x: x + 0.1, y, w: w - 0.2, h, align: 'center', valign: 'middle' });
    };
    // scenes column
    const c0 = cols[0];
    box(c0.x + 1.1, colY + 0.65, c0.w - 2.2, 0.62, 'Главно меню', 'MainMenu');
    s.addShape(pptx.ShapeType.line, { x: c0.x + c0.w / 2, y: colY + 1.27, w: 0, h: 0.35, line: { color: C.goldD, width: 1.75, endArrowType: 'triangle' } });
    box(c0.x + 1.1, colY + 1.62, c0.w - 2.2, 0.62, 'Централна зала', 'Hub', { fill: C.mist });
    s.addShape(pptx.ShapeType.line, { x: c0.x + c0.w / 2, y: colY + 2.24, w: 0, h: 0.35, line: { color: C.goldD, width: 1.75, endArrowType: 'triangle' } });
    const hw = (c0.w - 0.4 - 0.2) / 3;
    ['Шипка', 'Панагюрско съкровище', 'Втората световна война'].forEach((n, i) => {
      box(c0.x + 0.2 + i * (hw + 0.1), colY + 2.6, hw, 0.8, n, null, { fs: 14 });
    });
    // VR column
    const c1 = cols[1];
    [['Движение', 'и телепорт'], ['Хващане', 'на експонати'], ['Зони на разказ', 'ExhibitionDetector']].forEach((b, i) => box(c1.x + 0.2, colY + 0.65 + i * 0.95, c1.w - 0.4, 0.8, b[0], b[1]));
    // shared column
    const c2 = cols[2];
    [['Локализация', 'BG / EN · LanguageManager'], ['Аудио и разкази', 'ExhibitionAudioManager'], ['Настройки и пауза', 'GameSettings · PauseSystem']].forEach((b, i) => box(c2.x + 0.2, colY + 0.65 + i * 0.95, c2.w - 0.4, 0.8, b[0], b[1]));
    txt(s, 'Нова зала = нова сцена + същите общи системи', { x: MX, y: 6.5, w: W - 2 * MX, h: 0.6, align: 'center', fontFace: F_TITLE, bold: true, fontSize: 22, color: C.goldD });
    pageNo(s, 8, true);
    s.addNotes(NOTES[7]);
  }

  // =============== 9. Challenges ===============
  {
    const s = pptx.addSlide(); bg(s, false);
    title(s, 'От идея до работещо приложение', false, { w: 12, size: 36 });
    rule(s, MX, 1.4, 1.4, false);
    txt(s, 'Unity 6 · C# · OpenXR · XR Interaction Toolkit · TextMesh Pro', { x: MX, y: 1.6, w: 12, h: 0.4, fontSize: 17, italic: true, color: C.muted });
    const cx = [MX, MX + 4.1, MX + 8.2], cw = 3.8;
    ['ПРОБЛЕМ', 'РЕШЕНИЕ', 'РЕЗУЛТАТ'].forEach((h, i) => {
      txt(s, h, { x: cx[i], y: 2.25, w: cw, h: 0.35, fontFace: F_TITLE, bold: true, fontSize: 15, color: C.goldL, charSpacing: 3 });
    });
    const rows = [
      ['Разказите се застъпват', 'Един мениджър спира останалите, преди да пусне нов разказ', 'Звучи само един разказ'],
      ['Езикът и настройките се губят между сцените', 'Общи обекти, които остават при смяна на сцена', 'Един език и една музика в целия музей'],
      ['Съдът трябва да се хваща и връща сигурно', 'Зона за достъп, витрина и автоматично връщане', 'Експонатът не се губи'],
    ];
    rows.forEach((r, i) => {
      const y = 2.7 + i * 1.35;
      s.addShape(pptx.ShapeType.line, { x: MX, y, w: 11.93, h: 0, line: { color: C.line, width: 1 } });
      r.forEach((t, j) => txt(s, t, { x: cx[j], y: y + 0.12, w: cw, h: 1.1, fontSize: j === 0 ? 20 : 18, bold: j === 0, color: j === 2 ? C.green : C.ink, fontFace: j === 0 ? F_TITLE : F_TEXT, valign: 'middle' }));
      if (j2(i)) { }
    });
    function j2() { return false; }
    [0, 1].forEach(i => txt(s, '→', { x: cx[i] + cw + 0.05, y: 2.7 + 0.12, w: 0.25, h: 1.1, fontSize: 20, color: C.goldL, align: 'center', valign: 'middle' }));
    [1, 2].forEach(r => [0, 1].forEach(i => txt(s, '→', { x: cx[i] + cw + 0.05, y: 2.7 + r * 1.35 + 0.12, w: 0.25, h: 1.1, fontSize: 20, color: C.goldL, align: 'center', valign: 'middle' })));
    pageNo(s, 9, false);
    s.addNotes(NOTES[8]);
  }

  // =============== 10. Testing ===============
  {
    const s = pptx.addSlide(); bg(s, true);
    title(s, 'Тествано в реална виртуална среда', true, { w: 12, size: 34 });
    rule(s, MX, 1.4, 1.4, true);
    txt(s, '72 FPS', { x: MX, y: 1.7, w: 6.6, h: 2.6, fontFace: F_TITLE, bold: true, fontSize: 130, color: C.goldD, valign: 'middle', margin: 0 });
    txt(s, 'стабилни', { x: MX, y: 4.25, w: 6.6, h: 0.5, fontSize: 24, italic: true, color: C.white });
    txt(s, 'Meta Quest 2  ·  Meta Quest 3S', { x: MX, y: 4.9, w: 6.6, h: 0.6, fontFace: F_TITLE, bold: true, fontSize: 26, color: C.white });
    txt(s, 'Тествано от авторите на двете устройства · Windows PCVR', { x: MX, y: 5.55, w: 6.6, h: 0.9, fontSize: 16, color: C.mutedD });
    s.addShape(pptx.ShapeType.rect, { x: 7.65, y: 1.75, w: 0.03, h: 4.7, fill: { color: C.goldD }, line: { type: 'none' } });
    txt(s, 'АВТОМАТИЗИРАНИ ТЕСТОВЕ', { x: 8.0, y: 1.75, w: 4.7, h: 0.35, fontFace: F_TITLE, bold: true, fontSize: 15, color: C.goldD, charSpacing: 2 });
    txt(s, 'PlayMode, без свързан шлем', { x: 8.0, y: 2.1, w: 4.7, h: 0.35, fontSize: 14, italic: true, color: C.mutedD });
    txt(s, [
      { text: 'Пауза — успешен', options: { breakLine: true, bold: true } },
      { text: 'Взаимодействие със съда — неуспешен на стъпка „grab“', options: { breakLine: true, bold: true } },
      { text: 'Това е отделен резултат: тестът е без шлем и не измерва реалното хващане във VR.', options: { color: C.mutedD, fontSize: 14 } },
    ], { x: 8.0, y: 2.65, w: 4.7, h: 2.2, fontSize: 18, color: C.white, paraSpaceAfter: 8 });
    txt(s, 'ОГРАНИЧЕНИЯ', { x: 8.0, y: 5.0, w: 4.7, h: 0.35, fontFace: F_TITLE, bold: true, fontSize: 15, color: C.goldD, charSpacing: 2 });
    txt(s, 'Само Windows PCVR · без структурирано тестване с потребители', { x: 8.0, y: 5.4, w: 4.7, h: 0.9, fontSize: 16, color: C.white });
    pageNo(s, 10, true);
    s.addNotes(NOTES[9]);
  }

  // =============== 11. Open source & future ===============
  {
    const s = pptx.addSlide(); bg(s, false);
    title(s, 'Отворен код и възможности за развитие', false, { w: 12, size: 34 });
    rule(s, MX, 1.4, 1.4, false);
    txt(s, 'ИНСТАЛАЦИЯ', { x: MX, y: 1.75, w: 5.6, h: 0.35, fontFace: F_TITLE, bold: true, fontSize: 15, color: C.goldL, charSpacing: 3 });
    txt(s, [
      { text: 'Install.cmd — без администраторски права', options: { breakLine: true } },
      { text: 'Uninstall.cmd — пълно премахване', options: {} },
    ], { x: MX, y: 2.15, w: 5.6, h: 1.0, fontSize: 18, color: C.ink, paraSpaceAfter: 4 });
    txt(s, 'СЛЕДВАЩИ СТЪПКИ', { x: MX, y: 3.4, w: 5.6, h: 0.35, fontFace: F_TITLE, bold: true, fontSize: 15, color: C.goldL, charSpacing: 3 });
    txt(s, [
      { text: 'Още зали и епохи, включително 1943 г.', options: { breakLine: true } },
      { text: 'Субтитри за разказите', options: { breakLine: true } },
      { text: 'Тестване с ученици и учители', options: {} },
    ], { x: MX, y: 3.8, w: 5.6, h: 1.6, fontSize: 18, color: C.ink, paraSpaceAfter: 4 });
    txt(s, 'Нашият код и оригинални материали: GNU GPL v3 или по-нова. Чуждите материали запазват своите лицензи.', { x: MX, y: 5.35, w: 5.6, h: 0.8, fontSize: 13, italic: true, color: C.muted });
    // right: QR codes + flyer
    s.addImage({ path: BR + 'flyer/v2/VMB-flyer-A4-v2.png', x: 7.1, y: 1.75, w: 2.7, h: 2.7 * 3509 / 2481, sizing: { type: 'contain', w: 2.7, h: 2.7 * 3509 / 2481 } });
    s.addShape(pptx.ShapeType.rect, { x: 7.1, y: 1.75, w: 2.7, h: 2.7 * 3509 / 2481, fill: { type: 'none' }, line: { color: C.goldL, width: 1 } });
    s.addImage({ path: TMP + 'qr-git-light.png', x: 10.2, y: 1.75, w: 1.5, h: 1.5 });
    txt(s, 'GitHub', { x: 10.2, y: 3.25, w: 1.5, h: 0.35, align: 'center', fontFace: F_TITLE, bold: true, fontSize: 15, color: C.green });
    s.addImage({ path: TMP + 'qr-web-light.png', x: 10.2, y: 3.8, w: 1.5, h: 1.5 });
    txt(s, 'Уебсайт', { x: 10.2, y: 5.3, w: 1.5, h: 0.35, align: 'center', fontFace: F_TITLE, bold: true, fontSize: 15, color: C.green });
    // closing band
    s.addShape(pptx.ShapeType.rect, { x: 0, y: 6.05, w: W, h: 1.45, fill: { color: C.green }, line: { type: 'none' } });
    s.addShape(pptx.ShapeType.rect, { x: 0, y: 6.05, w: W, h: 0.05, fill: { color: C.goldD }, line: { type: 'none' } });
    txt(s, '„Създадохме не просто виртуален музей, а основа за един нов начин да представяме и изследваме българската история.“', { x: MX, y: 6.15, w: W - 2 * MX, h: 1.25, align: 'center', valign: 'middle', fontFace: F_TITLE, bold: true, fontSize: 22, color: C.white });
    s.addNotes(NOTES[10]);
  }

  await pptx.writeFile({ fileName: OUT + '/Virtual-Museum-Bulgaria-NOIT-2026.pptx' });
  console.log('written');
})();

var NOTES = require('./notes.js');
