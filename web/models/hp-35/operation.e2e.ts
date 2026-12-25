import { expect, type Page, test } from '@playwright/test';
import { Hp35Calculator } from './calculator';
import { type Hp35Key, hp35Keys } from './key';
import {
  click, display, drawing, expectDisplay, findKey, label, locate, measuredRows, type Modifiers, open, powerSwitch,
  recordKeys, sendKey,
} from './page';

/** What the engine shows after these keys; its own tests check it with the shared cases. */
function calculate(...keys: Hp35Key[]): string {
  const calculator = new Hp35Calculator();
  keys.forEach((key) => calculator.press(key));
  return calculator.display.trim();
}

/** Each key changes the display or the stack after these ones. */
const start: Hp35Key[] = ['CLR', '8', '↑', '2'];

/** Presses the keys of `start` on the computer keyboard, because a click takes a browser under load up to a second. */
async function pressStart(page: Page): Promise<void> {
  for (const key of ['Delete', '8', 'Enter', '2']) {
    await page.keyboard.press(key);
  }
}

/** Shows whether a key counted twice, also ENTER. */
const end: Hp35Key[] = ['R↓', 'R↓'];

test('the model appears switched on, with its label and marked in the menu', async ({ page }) => {
  await open(page);
  await expect(powerSwitch(page)).toHaveAttribute('aria-checked', 'true');
  await expect(label(page)).toHaveText(/HP-35\s*1972/);

  await page.getByRole('button', { name: 'Menu' }).click();
  await expect(page.getByRole('listitem')).toContainText(['HP-35', 'Simulator', 'Licences']);
  await expect(page.getByRole('button', { name: 'HP-35' })).toHaveAttribute('aria-current', 'true');
});

/** INV-6 */
test('calculates without a request', async ({ page }) => {
  const hosts = new Set<string>();
  let requests = 0;
  page.on('request', (request) => {
    hosts.add(new URL(request.url()).host);
    requests++;
  });
  await open(page, '/products/calcseum/');
  await page.waitForLoadState('networkidle');
  const before = requests;

  await click(page, '2', '.', '0', '2', 'ln', 'e^x');
  await expectDisplay(page, '2.02'); // hp35-behaviour.md, Examples: E

  expect(requests).toBe(before);
  expect(hosts.size).toBe(1);
});

/** REQ-09: our own choice, hp35-behaviour.md, Key press. */
test('each key counts once when the mouse goes down', async ({ page }) => {
  await open(page);
  for (const key of hp35Keys) {
    await pressStart(page);
    await findKey(page, key).hover();
    await page.mouse.down();
    await expect(findKey(page, key)).toHaveAttribute('data-down', 'true');
    await expectDisplay(page, calculate(...start, key));

    await page.mouse.up();
    await expect(page.locator('[data-down=true]')).toHaveCount(0);
    await click(page, ...end);
    await expectDisplay(page, calculate(...start, key, ...end));
  }
});

test('the key goes up although the mouse left it', async ({ page }) => {
  await open(page);
  await findKey(page, '5').hover();
  await page.mouse.down();
  await page.mouse.move(5, 300);
  await page.mouse.up();
  await expect(findKey(page, '5')).toHaveAttribute('data-down', 'false');
  await expectDisplay(page, '5.');
});

test('the right mouse button does nothing', async ({ page }) => {
  await open(page);
  const readKeys = await recordKeys(page);
  await findKey(page, '5').click({ button: 'right' });
  await powerSwitch(page).click({ button: 'right' });
  await expectDisplay(page, '0.');
  expect(await readKeys()).toEqual([]);
});

test.describe('touch', () => {
  test.use({ hasTouch: true, viewport: { width: 360, height: 640 } });

  test('each key counts once', async ({ page }) => {
    await open(page);
    for (const key of hp35Keys) {
      for (const next of [...start, key]) {
        await findKey(page, next).tap();
      }

      await expectDisplay(page, calculate(...start, key));
      for (const next of end) {
        await findKey(page, next).tap();
      }

      await expectDisplay(page, calculate(...start, key, ...end));
      await expect(page.locator('[data-down=true]')).toHaveCount(0);
    }
  });

  test('each key counts when the finger goes down, and is drawn down', async ({ page, browserName }) => {
    test.skip(browserName !== 'chromium', 'Playwright can hold a finger down only in Chromium');
    await open(page);
    const client = await page.context().newCDPSession(page);
    for (const key of hp35Keys) {
      await pressStart(page);
      const box = (await findKey(page, key).boundingBox())!;
      const finger = { x: box.x + box.width / 2, y: box.y + box.height / 2 };
      await client.send('Input.dispatchTouchEvent', { type: 'touchStart', touchPoints: [finger] });
      await expect(findKey(page, key)).toHaveAttribute('data-down', 'true');
      await expectDisplay(page, calculate(...start, key));

      await client.send('Input.dispatchTouchEvent', { type: 'touchEnd', touchPoints: [] });
      await expect(findKey(page, key)).toHaveAttribute('data-down', 'false');
    }
  });

  /** The middle of the gap on each side of each key; at the outer edges as far as inside. */
  function findGapPlaces(): { key: Hp35Key; x: number; y: number }[] {
    return measuredRows.flatMap(({ y, keys }) => {
      const gaps = keys.slice(1).map(([, x, width], i) => x - width / 2 - (keys[i]![1] + keys[i]![2] / 2));
      return keys.flatMap(([key, x, width], i) => {
        const left = x - width / 2 - (gaps[i - 1] ?? gaps[i]!) / 2;
        const right = x + width / 2 + (gaps[i] ?? gaps[i - 1]!) / 2;
        const [top, bottom] = [y - 103, y + 103]; // The rows have a distance of 206.
        return [{ key, x: left, y }, { key, x: right, y }, { key, x, y: top }, { key, x, y: bottom }];
      });
    });
  }

  function findCenter(key: Hp35Key): [number, number] {
    const row = measuredRows.find(({ keys }) => keys.some(([other]) => other === key))!;
    return [row.keys.find(([other]) => other === key)![1], row.y];
  }

  test('a touch in the gap presses the nearer key, a click there does nothing', async ({ page }) => {
    await open(page);
    const readKeys = await recordKeys(page);
    const places = findGapPlaces();
    expect(places).toHaveLength(4 * 35);
    for (const { key, x, y } of places) {
      // A whole pixel at least one before the middle, because Firefox cuts the places of touches and moves the
      // drawing by less than a pixel.
      const middle = await locate(page, x, y);
      const center = await locate(page, ...findCenter(key));
      const step = (from: number, to: number) => (to > from ? Math.ceil(from + 1) : Math.floor(from - 1));
      const place = {
        x: x === findCenter(key)[0] ? middle.x : step(middle.x, center.x),
        y: y === findCenter(key)[1] ? middle.y : step(middle.y, center.y),
      };
      await page.mouse.click(place.x, place.y);
      expect(await readKeys(), `click at ${x}, ${y}`).toEqual([]);
      await page.touchscreen.tap(place.x, place.y);
      expect(await readKeys(), `touch at ${x}, ${y}`).toEqual([key]);
    }

    await expect(powerSwitch(page)).toHaveAttribute('aria-checked', 'true');
  });

  test('the switch takes touches on 44 pixels', async ({ page }) => {
    await open(page);
    const readKeys = await recordKeys(page);
    const middle = await locate(page, 468.5, 513.5);
    let isOn = true;
    for (const dx of [-22, 22, 0, -22, 22]) {
      await page.touchscreen.tap(middle.x + dx, middle.y);
      isOn = !isOn;
      await expect(powerSwitch(page)).toHaveAttribute('aria-checked', String(isOn));
      await expectDisplay(page, isOn ? '0.' : '');
    }

    expect(await readKeys()).toEqual([]);

    await page.mouse.click(middle.x + 22, middle.y); // Only the slot itself is for the mouse.
    await expect(powerSwitch(page)).toHaveAttribute('aria-checked', String(isOn));
  });

  test('two quick taps enter two digits and do not zoom', async ({ page }) => {
    await open(page);
    const box = (await findKey(page, '5').boundingBox())!;
    const [x, y] = [box.x + box.width / 2, box.y + box.height / 2];
    await page.touchscreen.tap(x, y);
    await page.touchscreen.tap(x, y);
    await expectDisplay(page, '55.');
    expect(await page.evaluate(() => visualViewport!.scale)).toBe(1);
    expect(await drawing(page).evaluate((svg) => getComputedStyle(svg).touchAction)).toBe('manipulation');
  });
});

/** Empty stack and memory after switching on: our own decision, REQ-13 of epic-hp35-simulator. `0.`: M p. 24. */
test('switching off clears the stack and the memory and ignores all keys', async ({ page }) => {
  await open(page);
  await click(page, '1', '↑', '5', 'STO');
  await powerSwitch(page).click();
  await expectDisplay(page, '');

  const readKeys = await recordKeys(page);
  await click(page, '7');
  await page.keyboard.press('7');
  expect(await readKeys()).toEqual(['7', '7']);
  await page.waitForTimeout(100); // Longer than a key darkens the display
  await expectDisplay(page, '');

  await powerSwitch(page).click();
  await expectDisplay(page, '0.');
  await click(page, 'RCL');
  await expectDisplay(page, '0.');
  await click(page, 'R↓');
  await expectDisplay(page, '0.');
});

/** The times are measured in E, see hp35-behaviour.md, Display and Errors and range. */
test.describe('times', () => {
  const read = (page: Page) => display(page).getAttribute('aria-label');

  async function openWithStoppedClock(page: Page): Promise<void> {
    await page.clock.install({ time: 0 });
    await open(page);
    await page.clock.pauseAt(60_000);
  }

  /** The display after each step of 10 ms, joined to phases: `50 dark`. */
  async function readPhases(page: Page, time: number): Promise<string[]> {
    const phases: { text: string; time: number }[] = [];
    for (let passed = 0; passed < time; passed += 10) {
      const text = (await read(page)) || 'dark';
      if (phases.at(-1)?.text === text) {
        phases.at(-1)!.time += 10;
      } else {
        phases.push({ text, time: 10 });
      }

      await page.clock.runFor(10);
    }

    return phases.map(({ text, time }) => `${time} ${text}`);
  }

  test('each key darkens the display for 50 ms', async ({ page }) => {
    await openWithStoppedClock(page);
    for (const key of hp35Keys) {
      await pressStart(page);
      await page.clock.runFor(50);
      await click(page, key);
      expect(await readPhases(page, 100), key).toEqual(['50 dark', `50 ${calculate(...start, key)}`]);
    }
  });

  test('a second key starts the dark time again', async ({ page }) => {
    await openWithStoppedClock(page);
    await click(page, '1');
    await page.clock.runFor(30);
    await click(page, '2');
    expect(await readPhases(page, 100)).toEqual(['50 dark', '50 12.']);
  });

  test('the zero of an error blinks until the next key', async ({ page }) => {
    await openWithStoppedClock(page);
    await click(page, '1', '↑', '0', '÷');
    expect(await readPhases(page, 1000)).toEqual(['50 dark', '200 0.', '200 dark', '200 0.', '200 dark', '150 0.']);

    await click(page, 'CLx');
    expect(await readPhases(page, 1000)).toEqual(['50 dark', '950 0.']);
  });

  for (const [phase, time] of [['lit', 100], ['dark', 300]] as const) {
    test(`switching off while the zero blinks and is ${phase} leaves the display dark`, async ({ page }) => {
      await openWithStoppedClock(page);
      await click(page, '1', '↑', '0', '÷');
      await page.clock.runFor(time);
      expect(await read(page)).toBe(phase === 'lit' ? '0.' : '');

      await powerSwitch(page).click();
      expect(await readPhases(page, 500)).toEqual(['500 dark']);
      await click(page, '5');
      expect(await readPhases(page, 500)).toEqual(['500 dark']);

      await powerSwitch(page).click();
      expect(await readPhases(page, 500)).toEqual(['500 0.']);
    });
  }
});

/** The arguments of the C# speed test. The time is that of the whole key press, as the best of three. */
test('each result takes less than 100 ms', async ({ page }) => {
  await open(page);
  const functions: Hp35Key[][] = [
    ['√x'], ['1/x'], ['ln'], ['log'], ['e^x'], ['sin'], ['cos'], ['tan'], ['arc', 'sin'], ['arc', 'cos'], ['arc', 'tan'],
  ];
  const numbers: Hp35Key[][] = [
    ['1', 'EEX', 'CHS', '9', '9'],
    [...'.7071067811'] as Hp35Key[],
    [...'.9999999999'] as Hp35Key[],
    [...'3.000000001'] as Hp35Key[],
    [...'227.9559242'] as Hp35Key[],
    [...([...'9.999999999'] as Hp35Key[]), 'EEX', '9', '9'],
  ];
  const cases = [
    ...functions.flatMap((keys) => numbers.map((x) => ['CLR', ...x, ...keys])),
    ...numbers.flatMap((x) => numbers.map((y) => ['CLR', ...y, '↑', ...x, 'x^y'])),
  ];
  const times = await page.evaluate((cases) => {
    const press = (name: string) => {
      const key = document.querySelector(`[data-key="${name}"]`)!;
      const start = performance.now();
      key.dispatchEvent(new PointerEvent('pointerdown', { bubbles: true, pointerId: 1 }));
      const time = performance.now() - start;
      window.dispatchEvent(new PointerEvent('pointerup', { pointerId: 1 }));
      return time;
    };
    return cases.map((keys) => Math.min(...[1, 2, 3].map(() => keys.map(press).at(-1)!)));
  }, cases);

  expect(times).toHaveLength(66 + 36);
  cases.forEach((keys, i) => expect(times[i], keys.join(' ')).toBeLessThan(100));
  await expectDisplay(page, calculate(...(cases.at(-1) as Hp35Key[]))); // The keys arrived.
});

const shift = { shiftKey: true };

/** hp35-behaviour.md, Computer keyboard: key, place on the keyboard, calculator key. */
const computerKeys: [key: string, code: string, expected: Hp35Key, init?: Modifiers][] = [
  ...Array.from('0123456789', (digit) => [digit, `Digit${digit}`, digit] as [string, string, Hp35Key]),
  ...Array.from('0123456789', (digit) => [digit, `Numpad${digit}`, digit] as [string, string, Hp35Key]),
  ['.', 'Period', '.'],
  [',', 'Comma', '.'],
  [',', 'NumpadDecimal', '.'], // German keyboard
  ['+', 'BracketRight', '+'], // German keyboard
  ['-', 'Slash', '−'], // German keyboard
  ['*', 'BracketRight', '×', shift], // German keyboard
  ['/', 'Digit7', '÷', shift], // German keyboard
  ['*', 'Digit8', '×', shift], // US keyboard
  ['+', 'Equal', '+', shift], // US keyboard
  ['/', 'Slash', '÷'], // US keyboard
  ['+', 'NumpadAdd', '+'],
  ['-', 'NumpadSubtract', '−'],
  ['*', 'NumpadMultiply', '×'],
  ['/', 'NumpadDivide', '÷'],
  ['Enter', 'Enter', '↑'],
  ['Enter', 'NumpadEnter', '↑'],
  ['Backspace', 'Backspace', 'CLx'],
  ['Delete', 'Delete', 'CLR'],
  ['e', 'KeyE', 'EEX'],
  ['E', 'KeyE', 'EEX', shift],
  ['n', 'KeyN', 'CHS'],
  ['N', 'KeyN', 'CHS', shift],
  ['p', 'KeyP', 'π'],
  ['P', 'KeyP', 'π', shift],
];

test('each computer key presses its calculator key', async ({ page }) => {
  await open(page);
  for (const [key, code, expected, init] of computerKeys) {
    await test.step(`${key} ${code}`, async () => {
      await pressStart(page);

      expect(await sendKey(page, 'keydown', key, code, init)).toBe(false); // For example the search of Firefox with /
      await expect(findKey(page, expected)).toHaveAttribute('data-down', 'true');
      await expectDisplay(page, calculate(...start, expected));

      await sendKey(page, 'keyup', key, code);
      await expect(findKey(page, expected)).toHaveAttribute('data-down', 'false');
      await click(page, ...end);
      await expectDisplay(page, calculate(...start, expected, ...end));
    });
  }
});

test('other computer keys and shortcuts do nothing', async ({ page }) => {
  await open(page);
  await click(page, '7');
  const readKeys = await recordKeys(page);
  const others: [string, string, Modifiers?][] = [
    ['q', 'KeyQ'], ['=', 'Equal'], ['Escape', 'Escape'], [' ', 'Space'], ['Tab', 'Tab'],
    ['e', 'KeyE', { ctrlKey: true }], ['e', 'KeyE', { altKey: true }], ['e', 'KeyE', { metaKey: true }],
    ['p', 'KeyP', { ctrlKey: true }], ['Enter', 'Enter', { altKey: true }],
  ];
  for (const [key, code, init] of others) {
    expect(await sendKey(page, 'keydown', key, code, init)).toBe(true);
    await sendKey(page, 'keyup', key, code, init);
  }

  expect(await readKeys()).toEqual([]);
  await expectDisplay(page, '7.');
});

/** Our own choice, hp35-behaviour.md, Key press. */
test('a held computer key counts once', async ({ page }) => {
  await open(page);
  await page.keyboard.down('5');
  await page.keyboard.down('5'); // Playwright marks it as a repetition, as the browsers do.
  await page.keyboard.down('5');
  await expectDisplay(page, '5.');

  await page.keyboard.up('5');
  await page.keyboard.press('5');
  await expectDisplay(page, '55.');
});

test('a key is down as long as one of its computer keys', async ({ page }) => {
  await open(page);
  await sendKey(page, 'keydown', '/', 'Digit7', shift);
  await sendKey(page, 'keydown', '/', 'NumpadDivide');

  await sendKey(page, 'keyup', '7', 'Digit7'); // Shift went up first.
  await expect(findKey(page, '÷')).toHaveAttribute('data-down', 'true');

  await sendKey(page, 'keyup', '/', 'NumpadDivide');
  await expect(findKey(page, '÷')).toHaveAttribute('data-down', 'false');
});

test('a held computer key goes up when the window loses the focus', async ({ page }) => {
  await open(page);
  await sendKey(page, 'keydown', '5', 'Digit5');
  await page.evaluate(() => window.dispatchEvent(new Event('blur')));
  await expect(findKey(page, '5')).toHaveAttribute('data-down', 'false');

  await sendKey(page, 'keydown', '5', 'Digit5', { repeat: true });
  await expectDisplay(page, '5.');
  await sendKey(page, 'keyup', '5', 'Digit5');
  await sendKey(page, 'keydown', '5', 'Digit5');
  await expectDisplay(page, '55.');
});

test('after a shortcut with Meta, no key stays held', async ({ page }) => {
  await open(page);
  await sendKey(page, 'keydown', 'Meta', 'MetaLeft', { metaKey: true });
  await sendKey(page, 'keydown', '5', 'Digit5', { metaKey: true }); // macOS does not report that it goes up.
  await sendKey(page, 'keyup', 'Meta', 'MetaLeft');

  await sendKey(page, 'keydown', '5', 'Digit5');
  await expectDisplay(page, '5.');
});
