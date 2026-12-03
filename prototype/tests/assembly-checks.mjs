#!/usr/bin/env node
// Automated DOM checks for prototype/assembly.html — the rebuild.
//
// Structural and behavioural, not a screen-reader test: what the page refuses
// and why, what the machine reports when something is missing, and that every
// placement is reachable from the keyboard.
//
//   npm test

import { createServer } from 'node:http';
import { readFile } from 'node:fs/promises';
import { existsSync } from 'node:fs';
import { extname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import puppeteer from 'puppeteer-core';

const here = fileURLToPath(new URL('.', import.meta.url));
const root = resolve(here, '..');

const MIME = {
  '.html': 'text/html; charset=utf-8',
  '.js': 'text/javascript; charset=utf-8',
  '.css': 'text/css; charset=utf-8',
};

const candidates = [
  process.env.CHROMIUM_PATH,
  '/usr/bin/chromium',
  '/usr/bin/chromium-browser',
  '/usr/bin/google-chrome',
  '/Applications/Google Chrome.app/Contents/MacOS/Google Chrome',
  'C:\\Program Files\\Google\\Chrome\\Application\\chrome.exe',
  'C:\\Program Files (x86)\\Microsoft\\Edge\\Application\\msedge.exe',
].filter(Boolean);

const executablePath = candidates.find((path) => existsSync(path));
if (!executablePath) {
  console.error('No Chromium or Chrome found. Set CHROMIUM_PATH to the browser executable.');
  process.exit(2);
}

let failures = 0;

function check(label, ok, detail = '') {
  if (!ok) failures += 1;
  console.log(`${ok ? 'PASS' : 'FAIL'}  ${label}${!ok && detail ? ' — ' + detail : ''}`);
}

const sleep = (ms) => new Promise((done) => setTimeout(done, ms));

function serve() {
  const server = createServer(async (request, response) => {
    const url = new URL(request.url, 'http://localhost');
    if (url.pathname === '/favicon.ico') {
      response.writeHead(204).end();
      return;
    }

    const path = join(root, decodeURIComponent(url.pathname));
    if (!path.startsWith(root)) {
      response.writeHead(403).end();
      return;
    }

    try {
      const body = await readFile(path);
      response.writeHead(200, { 'content-type': MIME[extname(path)] || 'application/octet-stream' });
      response.end(body);
    } catch {
      response.writeHead(404).end();
    }
  });

  return new Promise((done) => server.listen(0, '127.0.0.1', () => done(server)));
}

const server = await serve();
const base = `http://127.0.0.1:${server.address().port}`;
const browser = await puppeteer.launch({
  executablePath,
  headless: 'new',
  args: ['--no-sandbox', '--disable-dev-shm-usage', '--disable-gpu'],
});

try {
  const page = await browser.newPage();
  const consoleErrors = [];
  page.on('console', (message) => {
    if (message.type() === 'error') consoleErrors.push(message.text());
  });
  page.on('pageerror', (error) => consoleErrors.push('pageerror: ' + error.message));

  const mara = () => page.$eval('#mara', (el) => el.textContent.replace(/\s+/g, ' ').trim());
  const alertRegion = () => page.$eval('#alert-announcer', (el) => el.textContent.trim());
  const resultText = () => page.$eval('#result-text', (el) => el.textContent.trim());

  await page.goto(`${base}/assembly.html`, { waitUntil: 'load' });
  await sleep(900);

  const shape = await page.evaluate(() => {
    const items = Array.from(document.querySelectorAll('.item'));
    const slots = Array.from(document.querySelectorAll('.slot'));
    const named = (el) => (el.textContent || '').replace(/\s+/g, ' ').trim().length > 0;
    return {
      items: items.length,
      slots: slots.length,
      itemsNamed: items.every(named),
      slotsNamed: slots.every(named),
      unnamedControls: Array.from(document.querySelectorAll('button, a[href]')).filter((el) => !named(el)).length,
      simulation: document.getElementById('simulation-flag').textContent.trim(),
      linkToLesson: Boolean(document.querySelector('a[href="lesson-1.html"]')),
    };
  });

  check('Twelve things on the bench', shape.items === 12, String(shape.items));
  check('Thirteen places for them', shape.slots === 13, String(shape.slots));
  check('Every item and place is named', shape.itemsNamed && shape.slotsNamed);
  check('Every control has an accessible name', shape.unnamedControls === 0, String(shape.unnamedControls));
  check('The page says it is simulated', /Simulated workbench/.test(shape.simulation));
  check('The build links back to the lesson', shape.linkToLesson);

  const pictures = await page.evaluate(() => {
    const items = Array.from(document.querySelectorAll('.item'));
    return {
      drawn: items.filter((item) => item.querySelector('svg')).length,
      total: items.length,
      decorative: items.every((item) => {
        const svg = item.querySelector('svg');
        return !svg || svg.getAttribute('aria-hidden') === 'true';
      }),
      named: items.every((item) => (item.textContent || '').trim().length > 2),
    };
  });

  check('Every part on the bench is drawn', pictures.drawn === pictures.total, `${pictures.drawn}/${pictures.total}`);
  check('The drawings are decorative, so nothing has to be interpreted', pictures.decorative);
  check('Every part still has a name in text', pictures.named);

  async function pick(itemId) {
    await page.focus('.item[data-item="' + itemId + '"]');
    await page.keyboard.press('Enter');
    await sleep(50);
  }

  async function put(targetId) {
    await page.focus('.slot[data-target="' + targetId + '"]');
    await page.keyboard.press('Enter');
    await sleep(60);
  }

  async function place(itemId, targetId) {
    await pick(itemId);
    await put(targetId);
  }

  async function press(id) {
    await page.focus('#' + id);
    await page.keyboard.press('Enter');
    await sleep(120);
  }

  const filled = (targetId) =>
    page.$eval('.slot[data-target="' + targetId + '"]', (el) =>
      /Fitted:/.test(el.textContent) ? el.textContent.replace(/\s+/g, ' ').trim() : ''
    );

  const slotText = (targetId) =>
    page.$eval('.slot[data-target="' + targetId + '"]', (el) => el.textContent.replace(/\s+/g, ' ').trim());
  const focusedAttr = () =>
    page.evaluate(() => document.activeElement.getAttribute('data-target') || document.activeElement.getAttribute('data-item') || document.activeElement.id);
  const escape = async () => { await page.keyboard.press('Escape'); await sleep(60); };

  // ---- three regions; picking up lights the places that fit -------------

  const regions = await page.evaluate(() => ({
    caseSlots: document.querySelectorAll('.region.case .slot').length,
    rearSlots: document.querySelectorAll('#region-rear .slot').length,
    benchItems: document.querySelectorAll('.region.bench .item').length,
    headings: ['case-heading', 'rear-heading', 'bench-heading'].map((id) => document.getElementById(id).textContent.trim()),
  }));
  check('Ten places in the case, three at the rear, twelve parts on the bench',
    regions.caseSlots === 10 && regions.rearSlots === 3 && regions.benchItems === 12, JSON.stringify(regions));
  check('The regions are named', regions.headings.join('|') === 'Inside the case|Rear of the case|On the bench', regions.headings.join('|'));

  // ---- picking up must not give the answer away --------------------------

  await pick('cpu');
  const revealed = await page.evaluate(() => ({
    marked: document.querySelectorAll('.slot.fits, .slot.waits, .slot.dim').length,
    stateText: Array.from(document.querySelectorAll('.slot-state')).filter((el) => el.textContent.trim()).length,
    anyFitsWord: Array.from(document.querySelectorAll('.slot')).some((el) => /\bfits\b|does not take/i.test(el.textContent)),
  }));

  check('No place is marked as fitting until the player tries it', revealed.marked === 0 && revealed.stateText === 0);
  check('No place says in words that it fits or does not', revealed.anyFitsWord === false);
  check('The held part is marked pressed', await page.$eval('.item[data-item="cpu"]', (el) => el.getAttribute('aria-pressed') === 'true'));

  // A refusal must correct the attempt without naming the right place.
  await put('memory-slots');
  const refusal = await page.$eval('#mara', (el) => el.textContent.replace(/\s+/g, ' ').trim());
  check('A wrong place is refused', /does not fit there/i.test(refusal), refusal);
  check('The refusal does not name the right place', !/cpu socket/i.test(refusal), refusal);

  await escape();
  check('Escape puts the part back and focus returns to it', (await focusedAttr()) === 'cpu', await focusedAttr());

  // ---- a hint on demand, and no penalty for asking -----------------------

  await page.focus('#hint');
  await page.keyboard.press('Enter');
  await sleep(120);
  const firstHint = await page.$eval('#mara', (el) => el.textContent.replace(/\s+/g, ' ').trim());
  check('Asking for a hint names what has not gone in yet', /has not gone in yet/i.test(firstHint), firstHint);

  await page.keyboard.press('Enter');
  await sleep(120);
  const secondHint = await page.$eval('#mara', (el) => el.textContent.replace(/\s+/g, ' ').trim());
  check('Asking twice is allowed and says the same thing', secondHint === firstHint, secondHint);
  check('A hint does not fit anything for the player', (await filled('cpu-socket')) === '');

  await pick('cpu');
  await page.keyboard.press('Enter');
  await sleep(100);
  check('Enter on the focused place puts the part in', Boolean(await filled('cpu-socket')), await slotText('cpu-socket'));
  check('Focus moves on to the next part on the bench', (await focusedAttr()) === 'ram', await focusedAttr());
  await put('cpu-socket');
  check('Pressing a filled place takes the part back off', (await filled('cpu-socket')) === '');

  const dragged = await page.evaluate(() => {
    const transfer = new DataTransfer();
    const fire = (el, type) => el.dispatchEvent(new DragEvent(type, { bubbles: true, cancelable: true, dataTransfer: transfer }));
    const item = document.querySelector('.item[data-item="cpu"]');
    const slot = document.querySelector('.slot[data-target="cpu-socket"]');
    fire(item, 'dragstart');
    const lit = slot.classList.contains('fits');
    fire(slot, 'dragover');
    fire(slot, 'drop');
    fire(item, 'dragend');
    return { lit, filled: /Fitted:/.test(slot.textContent) };
  });
  check('Dragging a part onto a place puts it in', dragged.filled, JSON.stringify(dragged));
  check('Dragging does not light places up first', dragged.lit === false, JSON.stringify(dragged));
  await put('cpu-socket');

  const dropBack = await page.evaluate(() => {
    const transfer = new DataTransfer();
    const fire = (el, type) => el.dispatchEvent(new DragEvent(type, { bubbles: true, cancelable: true, dataTransfer: transfer }));
    fire(document.querySelector('.item[data-item="ram"]'), 'dragstart');
    fire(document.querySelector('.region.bench'), 'drop');
    return document.querySelectorAll('.slot.fits, .slot.waits, .slot.dim').length;
  });
  check('Dropping a dragged part back on the bench puts it back', dropBack === 0, String(dropBack));

  // ---- 950 px wide at 124% text -----------------------------------------

  await page.setViewport({ width: 950, height: 700 });
  await page.click('#text-larger');
  await page.click('#text-larger');
  await sleep(100);
  await pick('board');
  const overflow = await page.evaluate(() => ({
    scale: document.documentElement.style.fontSize,
    wide: document.documentElement.scrollWidth - document.documentElement.clientWidth,
    clipped: Array.from(document.querySelectorAll('.slot, .item')).filter((el) => el.scrollWidth > el.clientWidth + 1).length,
  }));
  check('No overflow at 950 px and 124% text', overflow.scale === '124%' && overflow.wide <= 0 && overflow.clipped === 0, JSON.stringify(overflow));
  await escape();
  await page.click('#text-smaller');
  await page.click('#text-smaller');
  await page.setViewport({ width: 800, height: 600 });

  // ---- what the machine refuses, and why -------------------------------

  await place('cooler', 'cpu-top');
  const notYet = await mara();
  check('A cooler cannot go on an empty socket', /cannot go there yet/i.test(notYet), notYet);
  check(
    '"Cannot go there yet" is distinct from "does not fit there"',
    !/does not fit there/i.test(notYet),
    notYet
  );
  check('The refusal reaches the assertive region', /cannot go there yet/i.test(await alertRegion()), await alertRegion());
  check('The refused part stays on the bench', (await filled('cpu-top')) === '');
  await escape();

  await place('cpu', 'memory-slots');
  const wrongPlace = await mara();
  check('A processor on the memory slots is refused', /does not fit there/i.test(wrongPlace), wrongPlace);
  check('The refusal leaves the player to work out where it goes', !/cpu socket/i.test(wrongPlace), wrongPlace);
  await escape();

  await place('board', 'standoffs');
  const boardRefusal = await mara();
  check('The board will not go in until it is ready', /not ready/i.test(boardRefusal), boardRefusal);
  check('And does not list the parts for the player', !/processor|memory|cooler/i.test(boardRefusal), boardRefusal);
  await escape();

  // ---- a full build, with the monitor in the wrong port ----------------

  await place('cpu', 'cpu-socket');
  await place('ram', 'memory-slots');
  await press('clips');
  await place('cooler', 'cpu-top');
  await place('fan', 'fan-header');
  await place('board', 'standoffs');
  await place('ssd', 'm2-slot');
  await place('psu', 'psu-bay');
  await place('atx', 'board-power');
  await place('eps', 'cpu-power');
  await place('gpu', 'pcie-slot');
  await place('monitor', 'board-video');
  await place('desk', 'desk');

  await press('power');
  check('With the switch off, pressing the button does nothing', /Nothing happens/.test(await resultText()), await resultText());
  check('The result is read where focus lands, and only once', await page.evaluate(() => document.activeElement.id === 'result'));

  await press('switch');
  await press('power');
  check(
    'The monitor on the board port gives no signal',
    /NO SIGNAL/.test(await resultText()),
    await resultText()
  );
  check(
    'Mara explains the disabled onboard video',
    /motherboard port/i.test(await page.$eval('#result-mara', (el) => el.textContent)),
    await page.$eval('#result-mara', (el) => el.textContent)
  );

  // ---- the same machine, cable moved to the card -----------------------

  // Moving a cable means unplugging it first: a placed item has left the bench.
  await put('board-video');
  await place('monitor', 'gpu-port');
  await press('power');

  const success = await resultText();
  check('Moving the cable to the card gives POST and boot', /POWER: ON/.test(success) && /POST: COMPLETE/.test(success), success);
  check('The result reports storage and memory', /STORAGE: DETECTED/.test(success) && /MEMORY: DETECTED/.test(success), success);
  check('Windows starts', /WINDOWS: STARTING/.test(success), success);
  check('Windows finishes starting', /WINDOWS: STARTED/.test(success), success);
  check(
    'The Workshop application is not responding',
    /WORKSHOP APPLICATION: NOT RESPONDING/.test(success),
    success
  );

  const beat = await page.evaluate(() => ({
    flicker: document.getElementById('epilogue').hidden === false
      ? document.getElementById('epilogue').textContent.replace(/\s+/g, ' ').trim()
      : '',
    linksShown: document.getElementById('epilogue-links').hidden === false,
    linkBack: Boolean(document.querySelector('#epilogue-links a[href="lesson-1.html"]')),
    named: /finch/i.test(document.body.textContent),
  }));

  check('Something flickers in the room, described in text', /flickers/i.test(beat.flicker), beat.flicker);
  check('The figure is not named yet', beat.named === false);
  check('The lesson does not end on a dead end', beat.linksShown && beat.linkBack);

  const hiddenResult = await page.$eval('#result', (el) => el.hidden);
  check('The result panel is shown, not hidden', hiddenResult === false);

  // ---- the other two diagnostics, from clean builds ---------------------

  await press('reset');
  const clearedState = await page.evaluate(() => ({
    hidden: document.getElementById('result').hidden,
    emptySlots: Array.from(document.querySelectorAll('.slot')).filter((slot) => /Empty/.test(slot.textContent)).length,
    itemsBack: Array.from(document.querySelectorAll('.item')).filter((item) => !item.classList.contains('used')).length,
  }));
  check(
    'Resetting clears the board',
    clearedState.hidden && clearedState.emptySlots === 13 && clearedState.itemsBack === 12,
    JSON.stringify(clearedState)
  );

  for (const [itemId, targetId] of [
    ['cpu', 'cpu-socket'],
    ['ram', 'memory-slots'],
    ['cooler', 'cpu-top'],
    ['fan', 'fan-header'],
    ['board', 'standoffs'],
    ['ssd', 'm2-slot'],
    ['psu', 'psu-bay'],
    ['atx', 'board-power'],
    ['gpu', 'pcie-slot'],
    ['monitor', 'gpu-port'],
    ['desk', 'desk'],
  ]) {
    await place(itemId, targetId);
  }

  await press('clips');
  await press('switch');
  await press('power');
  check(
    'Without the CPU power cable the fans blip and nothing else',
    /fans start for a second/i.test(await resultText()),
    await resultText()
  );

  await place('eps', 'cpu-power');
  await press('power');
  check('Adding the CPU power cable clears that fault', /WINDOWS: STARTING/.test(await resultText()), await resultText());

  // ---- the clips -------------------------------------------------------

  await press('reset');

  for (const [itemId, targetId] of [
    ['cpu', 'cpu-socket'],
    ['ram', 'memory-slots'],
    ['cooler', 'cpu-top'],
    ['fan', 'fan-header'],
    ['board', 'standoffs'],
    ['ssd', 'm2-slot'],
    ['psu', 'psu-bay'],
    ['atx', 'board-power'],
    ['eps', 'cpu-power'],
    ['gpu', 'pcie-slot'],
    ['monitor', 'gpu-port'],
    ['desk', 'desk'],
  ]) {
    await place(itemId, targetId);
  }

  await press('switch');
  await press('power');
  check(
    'Memory with the clips open is a detection error',
    /memory detection error/i.test(await resultText()),
    await resultText()
  );

  await press('clips');
  await press('power');
  check('Closing the clips clears it', /WINDOWS: STARTING/.test(await resultText()), await resultText());

  const beatAgain = await page.evaluate(() => document.getElementById('epilogue').hidden);
  check('The story beat is still shown after a rebuild', beatAgain === false);

  // ---- the lesson still links to this page -----------------------------

  await page.goto(`${base}/lesson-1.html`, { waitUntil: 'load' });
  await sleep(700);
  const lessonLinks = await page.evaluate(() =>
    Array.from(document.querySelectorAll('a[href]')).map((a) => a.getAttribute('href'))
  );
  check('The lesson links to the build', lessonLinks.includes('assembly.html'), lessonLinks.join(', '));

  check('No console or page errors during the run', consoleErrors.length === 0, consoleErrors.join(' | '));
} finally {
  await browser.close();
  server.close();
}

console.log('');
console.log(failures === 0 ? 'all assembly checks passed' : failures + ' assembly check(s) failed');
process.exit(failures === 0 ? 0 : 1);
