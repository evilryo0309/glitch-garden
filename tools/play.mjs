// Plays the web build in headless Chrome with real touches on a 390 px phone, or with --keys as a computer player.
// It checks that the title explains those controls, clears levels, then plants nothing until the game is over and turns
// the phone on that screen. It fails on any console error.
//
//   node tools/play.mjs <buildDir> [--keys] [--levels 1] [--lang en] [--size 390x844] [--scale 1] [--calm]
//                       [--pictures <dir>] [--record <dir>]
//
// --record saves every frame with its time. ffmpeg turns that into a film:
//   ffmpeg -f concat -i <dir>/frames.txt -vf fps=20 play.gif
import { mkdirSync, writeFileSync } from 'node:fs';
import { join } from 'node:path';
import { parseArgs } from 'node:util';
import { filmList } from './film.mjs';
import { nextPlant } from './pilot.mjs';
import { openPage, sleep } from './web-smoke.mjs';

const LOOK_EVERY_MS = 60;
/** A player looks before each plant. */
const THINK_MS = 350;
const TRIES = 6;
const KEYS = {
  Space: [' ', 32], ArrowLeft: ['ArrowLeft', 37], ArrowUp: ['ArrowUp', 38], ArrowRight: ['ArrowRight', 39], ArrowDown: ['ArrowDown', 40],
  Digit1: ['1', 49], Digit2: ['2', 50], Digit3: ['3', 51], Digit4: ['4', 52],
};

const { positionals: [buildDir], values: options } = parseArgs({
  allowPositionals: true,
  options: {
    keys: { type: 'boolean', default: false },
    levels: { type: 'string', default: '1' },
    lang: { type: 'string', default: 'zh' },
    size: { type: 'string' },
    scale: { type: 'string', default: '1' },
    calm: { type: 'boolean', default: false },
    pictures: { type: 'string' },
    record: { type: 'string' },
  },
});
if (!buildDir) {
  console.error('usage: node tools/play.mjs <buildDir> [--keys] [--levels 1] [--pictures <dir>] [--record <dir>]');
  process.exit(2);
}

let [width, height] = (options.size ?? (options.keys ? '1440x900' : '390x844')).split('x').map(Number);
const screenNow = () => ({ width, height, deviceScaleFactor: Number(options.scale), mobile: !options.keys });
const page = await openPage(buildDir, { readyText: '[unity-web] ready', query: `?probe&lang=${options.lang}`, screen: screenNow() });

const state = async () => JSON.parse((await page.evaluate('window.gameState')) ?? 'null');
const say = (text) => console.log(text);

async function until(what, test, timeoutMs) {
  const deadline = Date.now() + timeoutMs;
  for (;;) {
    const now = await state();
    if (now && test(now)) return now;
    if (Date.now() > deadline) throw new Error(`Waited ${timeoutMs / 1000} s for ${what}. The game says ${JSON.stringify(now)}`);
    await sleep(LOOK_EVERY_MS);
  }
}

/** Where a place of the field is on the page. The game fits the field into the middle of it. */
function onPage(now, [x, y]) {
  const scale = Math.min(width / now.width, height / now.height);
  return { x: width / 2 + (x - now.width / 2) * scale, y: height / 2 + (y - now.height / 2) * scale };
}
const cardAt = ({ cards }, kind) => cards.find(([name]) => name === kind).slice(2);
const cellAt = ({ origin, lane, cell }, spot) => origin.map((from, i) => from + lane[i] * spot.lane + cell[i] * spot.cell);

const finger = {
  name: 'touch',
  explained: /Tap a plant, then tap a cell|先點植物，再點格子/,
  async press({ x, y } = { x: width / 2, y: height / 2 }) {
    await page.send('Input.dispatchTouchEvent', { type: 'touchStart', touchPoints: [{ x, y }] });
    await sleep(60);
    await page.send('Input.dispatchTouchEvent', { type: 'touchEnd', touchPoints: [] });
    await sleep(60);
  },
  async plant(now, spot) {
    if (now.hand[0] !== spot.kind) await finger.press(onPage(now, cardAt(now, spot.kind)));
    await finger.press(onPage(now, cellAt(now, spot)));
  },
};

/** A finger that lands and lifts before the next frame. Unity then runs a frame inside its touch handler. */
const quickTap = () => page.evaluate(`(() => {
  const canvas = document.querySelector('canvas')
  const finger = new Touch({ identifier: 9, target: canvas, clientX: ${width / 2}, clientY: 4 })
  const send = (type, touches) => canvas.dispatchEvent(new TouchEvent(type, { touches, targetTouches: touches, changedTouches: [finger], bubbles: true, cancelable: true }))
  send('touchstart', [finger])
  send('touchend', [])
})()`);

const keyboard = {
  name: 'the keys',
  explained: /keys: 1-4, arrows, space|用 1-4、方向鍵、空白鍵/,
  async press(code = 'Space') {
    for (const type of ['keyDown', 'keyUp']) {
      await page.send('Input.dispatchKeyEvent', { type, code, key: KEYS[code][0], windowsVirtualKeyCode: KEYS[code][1] });
      await sleep(40);
    }
  },
  async plant(now, spot) {
    const [picked, lane, cell] = now.hand;
    if (picked !== spot.kind) await keyboard.press(`Digit${now.cards.findIndex(([name]) => name === spot.kind) + 1}`);
    await keyboard.walk(now.lane, spot.lane - lane);
    await keyboard.walk(now.cell, spot.cell - cell);
    await keyboard.press();
  },
  async walk([x, y], steps) {
    const ahead = (x || y) * steps > 0;
    const arrow = x ? (ahead ? 'ArrowRight' : 'ArrowLeft') : ahead ? 'ArrowDown' : 'ArrowUp';
    for (let i = 0; i < Math.abs(steps); i++) await keyboard.press(arrow);
  },
};

const mouse = {
  async click({ x, y }) {
    for (const type of ['mouseMoved', 'mousePressed', 'mouseReleased']) {
      await page.send('Input.dispatchMouseEvent', { type, x, y, button: 'left', clickCount: 1 });
      await sleep(60);
    }
  },
  async plant(now, spot) {
    await mouse.click(onPage(now, cardAt(now, spot.kind)));
    await mouse.click(onPage(now, cellAt(now, spot)));
  },
};
const hands = options.keys ? keyboard : finger;

async function picture(name) {
  if (options.pictures) await page.screenshot(join(options.pictures, `${name}.png`));
}

const holds = (now, { kind, lane, cell }) => now.plants.some((plant) => plant.join() === [kind, lane, cell].join());

/** Plants until the level ends and gives the state it ended in. */
async function defend(level) {
  let now = await state();
  let snapped = 0;
  while (now.step === 'Playing' && now.level === level) {
    const spot = nextPlant(now);
    if (spot) {
      // A computer player reads that the mouse works too, so it places the first plant.
      await (options.keys && !now.plants.length ? mouse : hands).plant(now, spot);
      await sleep(THINK_MS);
    }
    await sleep(LOOK_EVERY_MS);
    now = await state();
    if (spot && now.plants.length === 1 && !holds(now, spot)) throw new Error(`Asked for ${JSON.stringify(spot)} and got ${JSON.stringify(now.plants)}`);
    if (options.pictures && snapped < 4 && now.plants.length >= 3 * (snapped + 1)) await picture(`level-${level + 1}-${++snapped}`);
  }
  return now;
}

async function clear(level) {
  for (let attempt = 1; attempt <= TRIES; attempt++) {
    const end = await defend(level);
    if (end.step !== 'Lost') return end;
    say(`level ${level + 1}: lost try ${attempt}, playing it again`);
    await sleep(1500);
    await hands.press();
    await until('the level to start again', (now) => now.step === 'Playing', 3000);
  }
  throw new Error(`Level ${level + 1} was not cleared in ${TRIES} tries`);
}

/** The end screen stays until the player taps, so it has to fit the page in both directions. */
async function turnThePhone(name) {
  [width, height] = [height, width];
  await page.resize(screenNow());
  await until('the end screen to fill the turned phone', (now) => now.step === 'Lost' && now.width > now.height === width > height, 2000);
  await sleep(300);
  await picture(name);
}

async function record(dir) {
  mkdirSync(dir, { recursive: true });
  const frames = [];
  page.listen((method, { data, metadata, sessionId }) => {
    if (method !== 'Page.screencastFrame') return;
    const file = `${String(frames.length).padStart(5, '0')}.png`;
    writeFileSync(join(dir, file), Buffer.from(data, 'base64'));
    frames.push({ file, at: metadata.timestamp });
    // The last frames can arrive after the page has closed.
    page.send('Page.screencastFrameAck', { sessionId }).catch(() => {});
  });
  await page.send('Page.startScreencast', { format: 'png' });
  return async () => {
    await page.send('Page.stopScreencast');
    writeFileSync(join(dir, 'frames.txt'), filmList(frames));
    say(`${frames.length} frames in ${dir}`);
  };
}

try {
  if (options.pictures) mkdirSync(options.pictures, { recursive: true });
  if (options.calm) await page.send('Emulation.setEmulatedMedia', { features: [{ name: 'prefers-reduced-motion', value: 'reduce' }] });
  if (!(await page.waitUntilReady(60_000))) throw new Error('The page never became ready');
  const { howTo } = await until('the title', (now) => now.step === 'Title', 5000);
  await sleep(1500);
  await picture('title');
  if (!hands.explained.test(howTo)) throw new Error(`The title does not explain how to play with ${hands.name}. It says "${howTo}"`);
  const stopRecording = options.record && (await record(options.record));

  await hands.press();
  await until(`${hands.name} to start the game`, (now) => now.step === 'Playing' && now.level === 0, 3000);
  say(`started by ${hands.name}, after reading "${howTo}"`);
  if (!options.keys) {
    await quickTap();
    await sleep(300);
    if (page.errors.length) throw new Error('A quick tap stopped the game');
  }

  const levels = Number(options.levels);
  let end;
  for (let level = 0; level < levels; level++) {
    end = await clear(level);
    if (!(end.score > 0)) throw new Error('The score did not move');
    say(`level ${level + 1}: cleared with ${end.score} points and ${end.lights} lights on`);
    await sleep(1400);
    await picture(`level-${level + 1}-cleared`);
    if (end.step === 'Won') break;
    await until('the next level', (now) => now.step === 'Playing' && now.level === level + 1, 6000);
  }

  if (end.step !== 'Won') {
    const from = Date.now();
    const lost = await until('an empty garden to lose', (now) => now.step === 'Lost', 90_000);
    say(`planted nothing: game over after ${((Date.now() - from) / 1000).toFixed(1)} s with ${lost.lights} lights on`);
    await sleep(1500);
    await picture('lost');
    if (!options.keys && !options.record) {
      await turnThePhone('lost-turned');
      await turnThePhone('lost-turned-back');
      say('the end screen fits the phone after each turn');
    }
  }
  if (stopRecording) await stopRecording();
  if (page.errors.length) throw new Error(`${page.errors.length} console errors`);
  say('zero console errors');
} catch (error) {
  console.error(error.message);
  for (const line of page.errors) console.error(`console error: ${line}`);
  process.exitCode = 1;
} finally {
  await page.close();
}
