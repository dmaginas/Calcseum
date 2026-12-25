import { expect, test } from '@playwright/test';
import { DatamathCalculator } from './calculator';
import { type DatamathKey, datamathKeys } from './key';
import { click, drawing, expectDisplay, findKey, label, locate, type Modifiers, open, powerSwitch, sendKey, startWithDatamath } from './page';

/** What the engine shows after these keys; its own tests check it with the shared cases. */
function calculate(...keys: DatamathKey[]): string {
  const calculator = new DatamathCalculator();
  keys.forEach((key) => calculator.press(key));
  return calculator.display.trim();
}

test('the model appears switched on, with its label and marked in the menu', async ({ page }) => {
  await open(page);
  await expect(powerSwitch(page)).toHaveAttribute('aria-checked', 'true');
  await expect(label(page)).toHaveText(/TI-Datamath\s*1974/);

  await page.getByRole('button', { name: 'Menu' }).click();
  await expect(page.getByRole('listitem')).toContainText(['TI-Datamath', 'Simulator', 'Licences']);
  await expect(page.getByRole('button', { name: 'TI-Datamath' })).toHaveAttribute('aria-current', 'true');
});

/** REQ-02 */
test('the code of the model is a file of its own, requested after the app started', async ({ page }) => {
  let release = () => {};
  const released = new Promise<void>((resolve) => (release = resolve));
  await page.route('**/datamath-*.js', async (route) => {
    await released;
    await route.continue();
  });
  await startWithDatamath(page);
  await page.goto('/');
  await expect(label(page)).toContainText('TI-Datamath'); // The app runs without the model.
  await expect(drawing(page)).toHaveCount(0);

  release();
  await expectDisplay(page, '0.');
});

/** REQ-29, INV-6 */
for (const path of ['/', '/products/calcseum/']) {
  test(`calculates in ${path} without a request`, async ({ page }) => {
    const hosts = new Set<string>();
    let requests = 0;
    page.on('request', (request) => {
      hosts.add(new URL(request.url()).host);
      requests++;
    });
    await open(page, path);
    await page.waitForLoadState('networkidle');
    const before = requests;

    await click(page, '2', '0', '÷', '3', '=');
    await page.keyboard.type('+1=');

    await expectDisplay(page, calculate('2', '0', '÷', '3', '=', '+', '1', '='));
    expect(requests).toBe(before);
    expect(hosts.size).toBe(1);
  });
}

/** REQ-09: our own choice, datamath-behaviour.md, Computer keyboard. */
test('each key counts once when the mouse goes down', async ({ page }) => {
  await open(page);
  for (const key of datamathKeys) {
    await click(page, 'C', '8', '-', '2');
    await findKey(page, key).hover();
    await page.mouse.down();
    await expect(findKey(page, key)).toHaveAttribute('data-down', 'true');
    await expectDisplay(page, calculate('8', '-', '2', key));

    await page.mouse.up();
    await expect(page.locator('[data-down=true]')).toHaveCount(0);
    await click(page, '3', '=');
    await expectDisplay(page, calculate('8', '-', '2', key, '3', '='));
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
  await findKey(page, '5').click({ button: 'right' });
  await powerSwitch(page).click({ button: 'right' });
  await expectDisplay(page, '0.');
});

test.describe('touch', () => {
  test.use({ hasTouch: true, viewport: { width: 360, height: 640 } });

  test('each key counts once', async ({ page }) => {
    await open(page);
    for (const key of datamathKeys) {
      for (const next of ['C', '8', '-', '2', key] as const) {
        await findKey(page, next).tap();
      }

      await expectDisplay(page, calculate('8', '-', '2', key));
      await findKey(page, '3').tap();
      await findKey(page, '=').tap();
      await expectDisplay(page, calculate('8', '-', '2', key, '3', '='));
      await expect(page.locator('[data-down=true]')).toHaveCount(0);
    }
  });

  test('each key counts when the finger goes down, and is drawn down', async ({ page, browserName }) => {
    test.skip(browserName !== 'chromium', 'Playwright can hold a finger down only in Chromium');
    await open(page);
    const client = await page.context().newCDPSession(page);
    for (const key of datamathKeys) {
      await click(page, 'C', '8', '-', '2');
      const box = (await findKey(page, key).boundingBox())!;
      const finger = { x: box.x + box.width / 2, y: box.y + box.height / 2 };
      await client.send('Input.dispatchTouchEvent', { type: 'touchStart', touchPoints: [finger] });
      await expect(findKey(page, key)).toHaveAttribute('data-down', 'true');
      await expectDisplay(page, calculate('8', '-', '2', key));

      await client.send('Input.dispatchTouchEvent', { type: 'touchEnd', touchPoints: [] });
      await expect(findKey(page, key)).toHaveAttribute('data-down', 'false');
    }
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

  /** REQ-09: 44 pixels around the middle of the slot; pressing a key would light the display again. */
  test('the switch takes touches on 44 pixels', async ({ page }) => {
    await open(page);
    const middle = await locate(page, 78, 170);
    let isOn = true;
    for (const [dx, dy] of [[-22, 0], [22, 0], [0, -22], [0, 22]] as const) {
      await page.touchscreen.tap(middle.x + dx, middle.y + dy);
      isOn = !isOn;
      await expect(powerSwitch(page)).toHaveAttribute('aria-checked', String(isOn));
      await expectDisplay(page, isOn ? '0.' : '');
    }
  });
});

/** datamath-look.md, Switch: the wide area is only for touch. */
for (const [x, y, isHit] of [
  [66, 170, true], [100, 115, true], [100, 225, true], [112, 170, false], [100, 240, false], [57, 112, false],
] as const) {
  test(`a click at ${x}, ${y} ${isHit ? 'moves' : 'does not move'} the switch`, async ({ page }) => {
    await open(page);
    const place = await locate(page, x, y);
    await page.mouse.click(place.x, place.y);
    await expect(powerSwitch(page)).toHaveAttribute('aria-checked', String(!isHit));
  });
}

/** REQ-12; `0.` after switching on: T. */
test('switching off clears the calculation and ignores all keys', async ({ page }) => {
  await open(page);
  await click(page, '5', '+');
  await powerSwitch(page).click();
  await expectDisplay(page, '');

  await click(page, '7');
  await page.keyboard.press('7');
  await expectDisplay(page, '');

  await powerSwitch(page).click();
  await expectDisplay(page, '0.');
  await click(page, '3', '=');
  await expectDisplay(page, '3.');
});

/** The sign of a division by zero: T. */
test('switching off ends an overflow', async ({ page }) => {
  await open(page);
  await click(page, '1', '÷', '0', '=');
  await expectDisplay(page, 'C       0.');
  await powerSwitch(page).click();
  await powerSwitch(page).click();
  await expectDisplay(page, '0.');
});

const shift = { shiftKey: true };

/** datamath-behaviour.md, Computer keyboard: key, place on the keyboard, calculator key. */
const computerKeys: [key: string, code: string, expected: DatamathKey, init?: Modifiers][] = [
  ...Array.from('0123456789', (digit) => [digit, `Digit${digit}`, digit] as [string, string, DatamathKey]),
  ...Array.from('0123456789', (digit) => [digit, `Numpad${digit}`, digit] as [string, string, DatamathKey]),
  ['.', 'Period', '.'],
  [',', 'Comma', '.'],
  [',', 'NumpadDecimal', '.'], // German keyboard
  ['+', 'BracketRight', '+'], // German keyboard
  ['-', 'Slash', '-'], // German keyboard
  ['*', 'BracketRight', '×', shift], // German keyboard
  ['/', 'Digit7', '÷', shift], // German keyboard
  ['=', 'Digit0', '=', shift], // German keyboard
  ['%', 'Digit5', '%', shift],
  ['*', 'Digit8', '×', shift], // US keyboard
  ['+', 'Equal', '+', shift], // US keyboard
  ['=', 'Equal', '='], // US keyboard
  ['/', 'Slash', '÷'], // US keyboard
  ['+', 'NumpadAdd', '+'],
  ['-', 'NumpadSubtract', '-'],
  ['*', 'NumpadMultiply', '×'],
  ['/', 'NumpadDivide', '÷'],
  ['Enter', 'Enter', '='],
  ['Enter', 'NumpadEnter', '='],
  ['Backspace', 'Backspace', 'CE'],
  ['Delete', 'Delete', 'C'],
];

test('each computer key presses its calculator key', async ({ page }) => {
  await open(page);
  for (const [key, code, expected, init] of computerKeys) {
    await test.step(`${key} ${code}`, async () => {
      await click(page, 'C', '8', '-', '2');

      expect(await sendKey(page, 'keydown', key, code, init)).toBe(false); // For example the search of Firefox with /
      await expect(findKey(page, expected)).toHaveAttribute('data-down', 'true');
      await expectDisplay(page, calculate('8', '-', '2', expected));

      await sendKey(page, 'keyup', key, code);
      await expect(findKey(page, expected)).toHaveAttribute('data-down', 'false');
      await click(page, '3', '=');
      await expectDisplay(page, calculate('8', '-', '2', expected, '3', '='));
    });
  }
});

test('other computer keys and shortcuts do nothing', async ({ page }) => {
  await open(page);
  await click(page, '7');
  const others: [string, string, Modifiers?][] = [
    ['q', 'KeyQ'], ['c', 'KeyC'], ['Escape', 'Escape'], [' ', 'Space'], ['Tab', 'Tab'],
    ['5', 'Digit5', { ctrlKey: true }], ['5', 'Digit5', { altKey: true }], ['5', 'Digit5', { metaKey: true }],
    ['+', 'NumpadAdd', { ctrlKey: true }], ['Enter', 'Enter', { altKey: true }],
  ];
  for (const [key, code, init] of others) {
    expect(await sendKey(page, 'keydown', key, code, init)).toBe(true);
    await expect(page.locator('[data-down=true]')).toHaveCount(0);
    await sendKey(page, 'keyup', key, code, init);
    await expectDisplay(page, '7.');
  }
});

/** Our own choice, datamath-behaviour.md, Computer keyboard. */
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

test('a held computer key goes up when the window loses the focus, and a repetition does not press it again', async ({ page }) => {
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

test('Enter presses = after the menu was opened and closed by its button', async ({ page }) => {
  await open(page);
  await click(page, '2', '+', '3');
  const menu = page.getByRole('button', { name: 'Menu' });
  await menu.click();
  await menu.click();
  await page.keyboard.press('Enter');
  await expectDisplay(page, '5.');
  await expect(page.getByRole('listitem')).toHaveCount(0);
});
