import { cpSync, existsSync, readFileSync, rmSync, writeFileSync } from 'node:fs';
import { join } from 'node:path';
import { expect, type Page, test } from '@playwright/test';

/** Models from another server, with the page in the folder `external-model`. */
const server = 'http://127.0.0.1:4180';

/** Nothing listens there. */
const stoppedServer = 'http://127.0.0.1:4181';

const external = { name: 'External', year: '1980s', url: `${server}/`, width: 300, height: 400, startHeight: 500 };
const silent = { ...external, name: 'Silent', url: `${server}/?silent` };
const stopped = { ...external, name: 'Stopped', url: `${stoppedServer}/` };
const datamath = 'TI-Datamath';

const menuButton = (page: Page) => page.getByRole('button', { name: 'Menu' });
const entry = (page: Page, name: string) => page.getByRole('listitem').getByRole('button', { name });
const models = (page: Page) => page.locator('li button[aria-current]');
const frame = (page: Page) => page.frameLocator('iframe');
const display = (page: Page) => frame(page).locator('#display');
const messages = (page: Page) => frame(page).locator('#messages');
const key = (page: Page, name: string) => frame(page).locator(`[data-key="${name}"]`);
const notice = (page: Page) => page.getByRole('dialog');
const alert = (page: Page) => page.getByRole('alert');

/**
 * Opens the site with a list in the place of the shipped one, so the HP-35 is missing. The Datamath is the last model if
 * the test stored no other one. The server of the test page counts as one of the owner unless a test says otherwise.
 */
async function open(page: Page, entries: unknown[], ownServers: string[] = [server, stoppedServer], path = '/'): Promise<void> {
  await page.addInitScript((name) => {
    try {
      if (window === top && !localStorage.getItem('calcseum.last-model')) {
        localStorage.setItem('calcseum.last-model', name);
      }
    } catch {
      // The test refuses the storage.
    }
  }, datamath);
  await page.route('**/models.json', (route) => route.fulfill({ json: { ownServers, models: entries } }));
  await page.goto(path);
  await expect(page.locator('footer strong')).toBeVisible();
}

async function choose(page: Page, name: string): Promise<void> {
  await menuButton(page).click();
  await entry(page, name).click();
}

async function openExternal(page: Page): Promise<void> {
  await open(page, [external]);
  await choose(page, external.name);
  await expect(display(page)).toBeVisible();
}

/** The texts on the label that end with "…". */
const findCutTexts = (page: Page) =>
  page.locator('.label p > *').evaluateAll((parts) =>
    parts.filter((part) => part.scrollWidth > part.clientWidth).map((part) => part.textContent));

/** The code of the external model itself: the frame in the page. */
const findCode = (page: Page) => page.frames().find((frame) => frame.parentFrame() === page.mainFrame())!;

/** REQ-32: only the file changes, as on the web server. */
test('an entry in the list of the built site adds a model, and its removal takes it away', async ({ page }, { project }) => {
  const web = join(import.meta.dirname, '..');
  const site = join(web, '.test-sites', `list-${project.name}`);
  const list = join(site, 'models.json');
  rmSync(site, { recursive: true, force: true });
  cpSync(join(web, 'dist'), site, { recursive: true });
  const before = JSON.parse(readFileSync(list, 'utf8'));
  const shipped: string[] = before.models.map(({ name }: { name: string }) => name);
  const expectModels = async (...added: string[]) => {
    await page.goto(`/list-${project.name}/`);
    await menuButton(page).click();
    await expect(models(page)).toHaveText([...shipped, datamath, ...added].sort());
  };

  expect(shipped).toContain('HP-35');
  await expectModels();
  writeFileSync(list, JSON.stringify({ ...before, models: [...before.models, external] }));
  await expectModels(external.name);
  writeFileSync(list, JSON.stringify(before));
  await expectModels();
});

/** REQ-33 */
test.describe('without a list, the built-in models remain', () => {
  const lists: [string, Parameters<Page['route']>[1]][] = [
    ['404', (route) => route.fulfill({ status: 404 })],
    ['no JSON', (route) => route.fulfill({ body: '<!doctype html>' })],
    ['wrong form', (route) => route.fulfill({ json: { models: 'External' } })],
    ['no answer', () => {}],
  ];
  for (const [name, answer] of lists) {
    test(name, async ({ page }) => {
      await page.route('**/models.json', answer);
      await page.goto('/');
      await expect(page.locator('footer strong')).toHaveText(datamath, { timeout: 10_000 });
      await expect(page.getByRole('group')).toBeVisible();
      await expect(alert(page)).toHaveCount(0);
      await menuButton(page).click();
      await expect(models(page)).toHaveText([datamath]);
    });
  }
});

/** REQ-33 */
test('only the faulty entries are missing', async ({ page, baseURL }) => {
  await open(page, [
    { ...external, name: undefined },
    { ...external, name: 'Plain HTTP', url: 'http://models.test/' },
    { ...external, name: 'Own origin', url: `${baseURL}with-second-model/` },
    { ...external, name: 'ti-datamath' },
    external,
    { ...external, name: 'EXTERNAL', year: '1990s' },
  ]);
  await menuButton(page).click();
  await expect(models(page)).toHaveText(['External', datamath]);
  await expect(alert(page)).toHaveCount(0);
});

/** REQ-34 */
test('the menu names the author of the list, and the label the one of the model', async ({ page }) => {
  await open(page, [{ ...external, author: 'Ada' }, { ...external, name: 'Without' }]);
  await menuButton(page).click();
  await expect(models(page)).toHaveText(['External by Ada', datamath, 'Without']);
  await entry(page, 'External').click();
  await expect(page.locator('footer')).toContainText('Model by Grace');
  await expect(page.locator('footer')).not.toContainText('Ada');
  await choose(page, 'Without');
  await expect(page.locator('footer')).toContainText('Model by Grace');
});

/** REQ-46: the page of the model also sends addresses of its own. */
test('the label names author, version, and the address of the list', async ({ page }) => {
  await openExternal(page);
  await expect(page.locator('.label p')).toHaveText(['External 1980s', 'Model by Grace Version 2.1', `${server}/`]);

  await choose(page, datamath);
  await expect(page.locator('footer')).not.toContainText('Grace');
  await expect(page.locator('footer')).not.toContainText(server);
});

/** REQ-47 */
for (const query of ['?no-author', '?no-version', '?blank-version']) {
  test(`a model that reports with ${query} is not shown`, async ({ page }) => {
    await open(page, [external, { ...external, name: 'Faulty', url: `${server}/${query}` }]);
    await choose(page, 'Faulty');

    // At once, and not only after the 10 seconds for a model that does not answer.
    await expect(alert(page)).toHaveText('The Faulty could not be loaded. Reload the page or choose another model.');
    await expect(page.locator('iframe')).toHaveCount(0);
    await expect(page.locator('.label p')).toHaveText(['Faulty 1980s', `${server}/${query}`]);

    await choose(page, external.name);
    await expect(display(page)).toBeVisible();
    await expect(alert(page)).toHaveCount(0);
  });
}

test('long texts of others stay in a small window', async ({ page }) => {
  await page.setViewportSize({ width: 360, height: 640 });
  const long = 'A very long name '.repeat(6).trim();
  await open(page, [{ ...external, name: long, author: long, url: `${server}/?long` }]);
  await menuButton(page).click();
  await expect(entry(page, long)).toBeInViewport({ ratio: 1 });
  await entry(page, long).click();
  await expect(display(page)).toBeVisible();
  await expect(page.locator('.label')).toBeInViewport({ ratio: 1 });
  expect(await page.evaluate(() => document.documentElement.scrollWidth)).toBe(360);
  expect(await findCutTexts(page)).toEqual([long, `Model by ${'A very long author '.repeat(6).trim()}`]);
});

/** REQ-46 */
for (const [width, height] of [[360, 640], [1920, 1080]] as const) {
  test(`a version that is longer than the author is whole at ${width} × ${height}`, async ({ page }) => {
    await page.setViewportSize({ width, height });
    await open(page, [{ ...external, url: `${server}/?beta` }]);
    await choose(page, external.name);
    await expect(page.locator('.origin')).toHaveText('Model by Ada Version 1.0.0-beta.1');
    expect(await findCutTexts(page)).toEqual([]);
  });
}

/** REQ-35 */
test.describe('the server of another operator', () => {
  /** Counts the requests to it. */
  function count(page: Page): () => number {
    let requests = 0;
    page.on('request', (request) => (requests += request.url().startsWith(server) ? 1 : 0));
    return () => requests;
  }

  const refuse: [string, (page: Page) => Promise<void>][] = [
    ['button', (page) => notice(page).getByRole('button', { name: 'Cancel' }).click()],
    ['Escape', (page) => page.keyboard.press('Escape')],
  ];
  for (const [name, answer] of refuse) {
    test(`is asked for nothing after a refusal by ${name}, and the model before stays`, async ({ page }) => {
      const requests = count(page);
      await open(page, [external], []);
      await choose(page, datamath);
      await expect(page.getByRole('group', { name: datamath })).toBeVisible();
      await page.keyboard.type('7');
      const number = page.getByRole('img');
      await expect(number).toHaveAttribute('aria-label', '7.');

      for (let time = 0; time < 2; time++) {
        await choose(page, external.name);
        await expect(notice(page)).toContainText('External comes from another server: 127.0.0.1:4180.');
        await page.keyboard.press('5'); // Belongs to the notice.
        await answer(page);
        await expect(notice(page)).toHaveCount(0);
        await expect(page.locator('footer strong')).toHaveText(datamath);
      }

      await page.keyboard.press('8');
      await expect(number).toHaveAttribute('aria-label', '78.');
      expect(requests()).toBe(0);
      await page.reload();
      await expect(page.locator('footer strong')).toHaveText(datamath);
    });
  }

  test('is asked after the agreement, which counts for the whole server and after a reload', async ({ page }) => {
    const requests = count(page);
    await open(page, [external, { ...external, name: 'Neighbour' }], []);
    await choose(page, external.name);
    await expect(notice(page)).toBeVisible();
    expect(requests()).toBe(0);
    await notice(page).getByRole('button', { name: 'Load' }).click();
    await expect(display(page)).toBeVisible();
    expect(requests()).toBeGreaterThan(0);

    await page.reload();
    await expect(display(page)).toBeVisible(); // The last model
    await choose(page, 'Neighbour');
    await expect(page.locator('footer strong')).toHaveText('Neighbour');
    await expect(display(page)).toBeVisible();
    await expect(notice(page)).toHaveCount(0);
  });

  test('is not asked at the start without an agreement', async ({ page }) => {
    const requests = count(page);
    await page.addInitScript(() => localStorage.setItem('calcseum.last-model', 'External'));
    await open(page, [external], []);
    await expect(page.locator('footer strong')).toHaveText(datamath);
    await expect(page.getByRole('group')).toBeVisible();
    await expect(notice(page)).toHaveCount(0);
    expect(requests()).toBe(0);
  });

  test('is agreed to until the reload if the browser refuses to store data', async ({ page }) => {
    await page.addInitScript(() => {
      Storage.prototype.getItem = Storage.prototype.setItem = () => {
        throw new DOMException('refused', 'QuotaExceededError');
      };
    });
    await open(page, [external], []);
    await choose(page, external.name);
    await notice(page).getByRole('button', { name: 'Load' }).click();
    await expect(display(page)).toBeVisible();
    await choose(page, datamath);
    await choose(page, external.name);
    await expect(display(page)).toBeVisible();
    await expect(notice(page)).toHaveCount(0);

    await page.reload();
    await choose(page, external.name);
    await expect(notice(page)).toBeVisible();
  });
});

/** REQ-45 */
test('a model on the server of the owner loads without a notice, also at the start', async ({ page }) => {
  await openExternal(page);
  await expect(notice(page)).toHaveCount(0);
  await page.reload();
  await expect(display(page)).toBeVisible();
});

/** REQ-36 */
for (const [width, height] of [[360, 640], [1920, 1080]] as const) {
  test(`the calculator is whole at ${width} × ${height}`, async ({ page }) => {
    await page.setViewportSize({ width, height });
    await openExternal(page);
    const calculator = page.locator('iframe');
    await expect(calculator).toBeInViewport({ ratio: 1 });
    const box = (await calculator.boundingBox())!;
    expect(box.width / box.height).toBeCloseTo(0.75, 2);
    expect(box.height).toBeLessThanOrEqual(500.5);
    expect(box.height).toBeGreaterThan(width === 360 ? 400 : 499);
  });
}

/** REQ-30 */
for (const [width, height] of [[360, 640], [1920, 1080]] as const) {
  test(`a long address is readable at ${width} × ${height}`, async ({ page }) => {
    await page.setViewportSize({ width, height });
    const url = `${server}/?`.padEnd(60, 'long-');
    await open(page, [{ ...external, url }]);
    await choose(page, external.name);
    await expect(display(page)).toBeVisible();

    const address = page.locator('.address');
    await expect(address).toHaveText(url);
    await expect(address).toBeInViewport({ ratio: 1 });
    expect(await address.evaluate((element) => element.scrollWidth <= element.clientWidth)).toBe(true);
    const calculator = page.locator('iframe');
    await expect(calculator).toBeInViewport({ ratio: 1 });
    const box = (await calculator.boundingBox())!;
    const label = (await page.locator('.label').boundingBox())!;
    expect(box.width / box.height).toBeCloseTo(0.75, 2);
    expect(box.y + box.height).toBeLessThanOrEqual(label.y);
    expect(label.y + label.height).toBeLessThanOrEqual(height);
  });
}

/** REQ-36 */
test.describe('12 + 3 = is 15', () => {
  test.use({ hasTouch: true });
  const keys = ['1', '2', '+', '3', '='];

  for (const way of ['click', 'tap'] as const) {
    test(`by ${way}`, async ({ page }) => {
      await openExternal(page);
      for (const name of keys) {
        await key(page, name)[way]();
      }

      await expect(display(page)).toHaveText('15');
    });
  }

  test('by keyboard with the focus in the page', async ({ page }) => {
    await openExternal(page);
    for (const name of keys) {
      await page.keyboard.press(name);
    }

    await expect(display(page)).toHaveText('15');
    await expect(messages(page)).toHaveText(/\+1 -1 \+2 -2 \+\+ -\+ \+3 -3 \+= -=$/);
    await expect(messages(page)).not.toContainText('own+');
  });

  test('by keyboard with the focus in the frame', async ({ page }) => {
    await openExternal(page);
    await display(page).click();
    for (const name of keys) {
      await page.keyboard.press(name);
    }

    await expect(display(page)).toHaveText('15');
    await expect(messages(page)).toHaveText(/own\+1 own-1 own\+2 own-2 own\+\+ own-\+ own\+3 own-3 own\+= own-=$/);
    await expect(messages(page)).not.toHaveText(/(^| )\+/);
  });
});

/** The browser would open its search with "/", or leave the page. */
test('the page keeps the keys of a calculator from the browser, but not the shortcuts', async ({ page }) => {
  await openExternal(page);
  const isLeftToBrowser = (key: string, ctrlKey = false) =>
    page.evaluate(
      (init) => document.body.dispatchEvent(new KeyboardEvent('keydown', { ...init, bubbles: true, cancelable: true })),
      { key, ctrlKey },
    );
  expect(await isLeftToBrowser('/')).toBe(false);
  expect(await isLeftToBrowser('Backspace')).toBe(false);
  expect(await isLeftToBrowser('Tab')).toBe(true);
  expect(await isLeftToBrowser('p', true)).toBe(true);
});

/** REQ-36 */
test.describe('a held key goes up', () => {
  test('when the menu opens', async ({ page }) => {
    await openExternal(page);
    await page.keyboard.down('5');
    await menuButton(page).click();
    await expect(messages(page)).toHaveText(/\+5 release$/);
  });

  test('when the window loses the focus', async ({ page }) => {
    await openExternal(page);
    await page.keyboard.down('5');
    await expect(messages(page)).toHaveText(/\+5$/);
    await page.evaluate(() => window.dispatchEvent(new Event('blur')));
    await expect(messages(page)).toHaveText(/\+5 release$/);
  });

  test('when the frame loses the focus to the menu, which then has the keys', async ({ page }) => {
    await openExternal(page);
    await display(page).click();
    await page.keyboard.down('5');
    await menuButton(page).click();
    await expect(messages(page)).toContainText('own release');
    await page.keyboard.press('6');
    await page.keyboard.press('Escape');
    await expect(page.getByRole('listitem')).toHaveCount(0);
    await page.keyboard.press('7');
    await expect(messages(page)).toHaveText(/ \+7/);
    await expect(messages(page)).not.toContainText('6'); // Neither down nor up
  });

  test('but not by a click that brings the focus into the frame', async ({ page }) => {
    await openExternal(page);
    await page.locator('header').click({ position: { x: 300, y: 20 } });
    await key(page, '1').click();
    await expect(display(page)).toHaveText('1');
    await page.waitForTimeout(200); // A message would arrive now.
    const text = (await messages(page).innerText()).split(' ');
    expect(text.at(-1)).not.toBe('release');
  });
});

/** REQ-36, REQ-17 */
test('the menu shows the line and the entries of the model and reports the choice', async ({ page }) => {
  await openExternal(page);
  await menuButton(page).click();
  const items = page.getByRole('listitem');
  await expect(items).toHaveText(['External', datamath, 'Test engine', 'Mark', 'Licences']);
  await expect(entry(page, 'Mark')).toHaveAttribute('aria-pressed', 'false');

  await entry(page, 'Mark').click();
  await expect(items).toHaveCount(0);
  await expect(messages(page)).toHaveText(/choose:mark$/);

  await menuButton(page).click();
  await expect(items).toHaveText(['External', datamath, 'Changed engine', 'Mark', 'Licences']);
  await expect(entry(page, 'Mark')).toHaveAttribute('aria-pressed', 'true');

  await entry(page, datamath).click();
  await menuButton(page).click();
  await expect(items).toHaveText(['External', datamath, 'Simulator', 'Licences']);
});

/** REQ-48, REQ-49, REQ-15, and REQ-31, REQ-32 of epic-hp-48gx */
test.describe('a file for a model', () => {
  const reader = { ...external, name: 'Reader', url: `${server}/?file` };
  const second = { ...external, name: 'Second', url: `${server}/?file-second` };

  /** Creates or changes a file on the disk. */
  function write(content: string, name = 'numbers.txt'): string {
    const path = test.info().outputPath(name);
    writeFileSync(path, content);
    return path;
  }

  async function openReader(page: Page): Promise<void> {
    await open(page, [reader, second]);
    await choose(page, reader.name);
    await expect(display(page)).toBeVisible();
  }

  /** Without a path, the file selection is closed without a file. */
  async function select(page: Page, path?: string, name = 'Open file'): Promise<void> {
    const opened = page.waitForEvent('filechooser');
    await choose(page, name);
    const chooser = await opened;
    expect(chooser.isMultiple()).toBe(false);
    await chooser.setFiles(path ?? []);
  }

  async function leaveAndReturn(page: Page): Promise<void> {
    await choose(page, datamath);
    await expect(page.getByRole('group', { name: datamath })).toBeVisible();
    await choose(page, reader.name);
    await expect(display(page)).toBeVisible();
  }

  /** The model has answered, so a kept file would be on its way. */
  async function expectReady(page: Page): Promise<void> {
    await expect(display(page)).toBeVisible();
    await menuButton(page).click();
    await expect(entry(page, 'Open file')).toBeVisible();
    await page.keyboard.press('Escape');
  }

  /** The copies in the storage of the site, as "address id:name:content". */
  const findKeptCopies = (page: Page) =>
    page.evaluate(() =>
      new Promise<string[]>((resolve, reject) => {
        const request = indexedDB.open('calcseum');
        request.onupgradeneeded = () => request.result.createObjectStore('files');
        request.onerror = () => reject(request.error);
        request.onsuccess = () => {
          const database = request.result;
          const transaction = database.transaction('files');
          const keys = transaction.objectStore('files').getAllKeys();
          const values = transaction.objectStore('files').getAll();
          transaction.oncomplete = () => {
            database.close();
            resolve(values.result.map(({ id, name, content }, index) =>
              `${String(keys.result[index])} ${id}:${name}:${new TextDecoder().decode(content)}`));
          };
        };
      }));

  /** What the model has heard of files and choices, after a pause in which a further message would arrive. */
  async function findHeard(page: Page): Promise<string[]> {
    await page.waitForTimeout(300);
    return (await messages(page).innerText()).split(' ').filter((text) => /^(file|choose):/.test(text));
  }

  test('reaches it with the id of the entry, and without the message "choose"', async ({ page }) => {
    await openReader(page);
    await select(page, write('first'));
    await expect(messages(page)).toContainText('file:open:numbers.txt:first');
    await select(page, write('second', 'more.txt'), 'Other file');
    await expect(messages(page)).toContainText('file:other:more.txt:second');
    expect(await findHeard(page)).toEqual(['file:open:numbers.txt:first', 'file:other:more.txt:second']);

    await leaveAndReturn(page);
    await expect(messages(page)).toContainText('file:');
    expect(await findHeard(page)).toEqual(['file:other:more.txt:second']); // Only the last one.
  });

  test('is not asked for by an entry without the mark', async ({ page }) => {
    await openReader(page);
    let selections = 0;
    page.on('filechooser', () => selections++);
    await choose(page, 'Mark');
    await expect(messages(page)).toContainText('choose:mark');
    await choose(page, 'Wrong flag');
    await expect(messages(page)).toContainText('choose:faulty');
    expect(await findHeard(page)).toEqual(['choose:mark', 'choose:faulty']);
    expect(selections).toBe(0);
  });

  test('stays when the next selection is cancelled', async ({ page }) => {
    await openReader(page);
    await select(page);
    expect(await findHeard(page)).toEqual([]);

    await select(page, write('kept'));
    await expect(messages(page)).toContainText('file:');
    await select(page);
    expect(await findHeard(page)).toEqual(['file:open:numbers.txt:kept']);
    await leaveAndReturn(page);
    await expect(messages(page)).toContainText('file:open:numbers.txt:kept');
  });

  test('comes with its new content when it is selected again', async ({ page }) => {
    await openReader(page);
    await select(page, write('old'));
    await expect(messages(page)).toContainText('file:open:numbers.txt:old');
    await select(page, write('changed'));
    await expect(messages(page)).toContainText('file:open:numbers.txt:changed');
  });

  test('that cannot be copied is passed as it is', async ({ page }) => {
    const path = write('gone');
    await page.exposeFunction('deleteFile', () => rmSync(path));
    await page.addInitScript(() => {
      const read = File.prototype.arrayBuffer;
      File.prototype.arrayBuffer = async function () {
        await (window as unknown as { deleteFile(): Promise<void> }).deleteFile();
        return read.call(this);
      };
    });
    await openReader(page);
    await select(page, path);
    await expect(messages(page)).toContainText('file:open:numbers.txt:unreadable');
    expect(existsSync(path)).toBe(false);
    await expect(alert(page)).toHaveCount(0);
  });

  test.describe('whose copying takes long', () => {
    /** The copy of the file `slow.txt` ends only after `finishCopy`. */
    async function openWithSlowCopy(page: Page): Promise<void> {
      await page.addInitScript(() => {
        const read = File.prototype.arrayBuffer;
        const finished = new Promise((resolve) => addEventListener('finish-copy', resolve));
        File.prototype.arrayBuffer = async function () {
          if (this.name === 'slow.txt') {
            await finished;
          }

          return read.call(this);
        };
      });
      await openReader(page);
    }

    const finishCopy = (page: Page) => page.evaluate(() => { dispatchEvent(new Event('finish-copy')); });

    test('does not come after a file that was selected later', async ({ page }) => {
      await openWithSlowCopy(page);
      await select(page, write('first', 'slow.txt'));
      await select(page, write('last'));
      await expect(messages(page)).toContainText('file:open:numbers.txt:last');
      await finishCopy(page);
      expect(await findHeard(page)).toEqual(['file:open:numbers.txt:last']);
    });

    test('comes once if the user left the model and returned meanwhile', async ({ page }) => {
      await openWithSlowCopy(page);
      await select(page, write('late', 'slow.txt'));
      await leaveAndReturn(page);
      expect(await findHeard(page)).toEqual([]);
      await finishCopy(page);
      await expect(messages(page)).toContainText('file:open:slow.txt:late');
      expect(await findHeard(page)).toEqual(['file:open:slow.txt:late']);
    });
  });

  /** REQ-31, INV-6 */
  test('comes again after another model and after a reload, and is sent nowhere', async ({ page }) => {
    const requests: string[] = [];
    page.on('request', (request) => requests.push(`${request.method()} ${request.url()} ${request.postData() ?? ''}`));
    const findStored = () =>
      page.evaluate(async () => [
        { ...localStorage }, { ...sessionStorage }, document.cookie,
        (await indexedDB.databases()).map(({ name }) => name).sort(), await caches.keys(),
      ]);
    await openReader(page);
    const stored = await findStored();

    const path = write('secret');
    await select(page, path);
    await expect(messages(page)).toContainText('file:open:numbers.txt:secret');
    rmSync(path);
    await leaveAndReturn(page);
    await expect(messages(page)).toContainText('file:open:numbers.txt:secret');
    expect(await findHeard(page)).toEqual(['file:open:numbers.txt:secret']);

    // Only the own storage of the site has the copy.
    await expect.poll(() => findKeptCopies(page)).toEqual([`${reader.url} open:numbers.txt:secret`]);
    expect(await findStored()).toEqual(stored);
    await page.reload();
    await expect(messages(page)).toContainText('file:open:numbers.txt:secret');
    expect(requests.length).toBeGreaterThan(0);
    expect(requests.filter((request) => !request.startsWith('GET ') || /secret|numbers/.test(request))).toEqual([]);
  });

  test('comes once more after the page in the frame has loaded again, but not after a second answer', async ({ page }) => {
    await openReader(page);
    await select(page, write('kept'));
    await expect(messages(page)).toContainText('file:');
    await findCode(page).evaluate(() => { location.reload(); });
    await expect(messages(page)).toHaveText(/^\s*file:open:numbers\.txt:kept$/);
    await findCode(page).evaluate(() =>
      parent.postMessage({ calcseum: 1, type: 'ready', author: 'Grace', version: '2.1' }, '*'));
    expect(await findHeard(page)).toEqual(['file:open:numbers.txt:kept']);
  });

  /** REQ-32 */
  test('does not come again after the model dropped it, also not after a reload', async ({ page }) => {
    await openReader(page);
    await select(page, write('dropped'));
    await expect(messages(page)).toContainText('file:');
    await expect.poll(() => findKeptCopies(page)).toHaveLength(1);
    await choose(page, 'Drop file');
    await expect(messages(page)).toContainText('choose:drop');
    await leaveAndReturn(page);
    expect(await findHeard(page)).toEqual([]);

    await expect.poll(() => findKeptCopies(page)).toEqual([]);
    await page.reload();
    await expectReady(page);
    expect(await findHeard(page)).toEqual([]);
  });

  test('does not reach a second model on the same server', async ({ page }) => {
    await openReader(page);
    await select(page, write('private'));
    await expect(messages(page)).toContainText('file:');
    await choose(page, second.name);
    await expect(page.locator('footer strong')).toHaveText(second.name);
    await expect(display(page)).toBeVisible();
    await menuButton(page).click();
    await expect(entry(page, 'Open file')).toBeVisible(); // It is ready.
    await page.keyboard.press('Escape');
    expect(await findHeard(page)).toEqual([]);
  });

  /** REQ-31 */
  test('is kept when the page is loaded again, and after it was closed', async ({ page, context }) => {
    await openReader(page);
    const path = write('kept');
    await select(page, path, 'Other file');
    await expect(messages(page)).toContainText('file:other:numbers.txt:kept');
    rmSync(path);
    await expect.poll(() => findKeptCopies(page)).toHaveLength(1);
    await page.reload();
    await expect(messages(page)).toContainText('file:');
    expect(await findHeard(page)).toEqual(['file:other:numbers.txt:kept']);

    await page.close();
    const next = await context.newPage();
    await open(next, [reader, second]);
    await expect(messages(next)).toContainText('file:');
    expect(await findHeard(next)).toEqual(['file:other:numbers.txt:kept']);
  });

  /** REQ-31 */
  test('is kept only as the last selection', async ({ page }) => {
    await openReader(page);
    await select(page, write('first'));
    await expect(messages(page)).toContainText('file:open:numbers.txt:first');
    await select(page, write('second', 'more.txt'), 'Other file');
    await expect(messages(page)).toContainText('file:other:more.txt:second');
    await expect.poll(() => findKeptCopies(page)).toEqual([`${reader.url} other:more.txt:second`]);
    await page.reload();
    await expect(messages(page)).toContainText('file:');
    expect(await findHeard(page)).toEqual(['file:other:more.txt:second']);
  });

  /** REQ-31 */
  test('is kept only for its own model', async ({ page }) => {
    await openReader(page);
    await select(page, write('private'));
    await expect.poll(() => findKeptCopies(page)).toHaveLength(1);
    await page.reload();
    await expect(messages(page)).toContainText('file:open:numbers.txt:private');
    await choose(page, second.name);
    await expect(page.locator('footer strong')).toHaveText(second.name);
    await expectReady(page);
    expect(await findHeard(page)).toEqual([]);
  });

  /** REQ-31 */
  test('of a model on the server of another operator is forgotten when the page is loaded again', async ({ page }) => {
    await open(page, [reader, second], []);
    await choose(page, reader.name);
    await notice(page).getByRole('button', { name: 'Load' }).click();
    await expect(display(page)).toBeVisible();
    await select(page, write('foreign'));
    await expect(messages(page)).toContainText('file:open:numbers.txt:foreign');
    await leaveAndReturn(page);
    await expect(messages(page)).toContainText('file:open:numbers.txt:foreign');

    await page.reload();
    await expect(page.locator('footer strong')).toHaveText(reader.name); // The last model, agreed to before.
    await expectReady(page);
    expect(await findHeard(page)).toEqual([]);
    expect(await findKeptCopies(page)).toEqual([]);
  });

  /** REQ-31 */
  test.describe('without the storage of the browser', () => {
    const storages: [string, () => void][] = [
      ['refused', () => {
        IDBFactory.prototype.open = () => {
          throw new DOMException('refused', 'SecurityError');
        };
      }],
      ['no answer', () => {
        IDBFactory.prototype.open = () => ({}) as IDBOpenDBRequest;
      }],
    ];
    for (const [name, refuse] of storages) {
      test(`is kept until the page is closed, silently: ${name}`, async ({ page }) => {
        await page.addInitScript(refuse);
        await openReader(page);
        await select(page, write('memory'));
        await expect(messages(page)).toContainText('file:open:numbers.txt:memory');
        await leaveAndReturn(page);
        await expect(messages(page)).toContainText('file:open:numbers.txt:memory');
        await expect(alert(page)).toHaveCount(0);

        await page.reload();
        await expectReady(page);
        expect(await findHeard(page)).toEqual([]);
        await expect(alert(page)).toHaveCount(0);
      });
    }
  });

  /** REQ-27 of epic-hp-48gx */
  test.describe('for once', () => {
    /** The page in the frame loads again, and answers only after about 2 seconds. */
    async function loadLate(page: Page): Promise<void> {
      const url = `${server}/?file-late`;
      await findCode(page).evaluate((url) => { location.href = url; }, url);
      await expect.poll(() => findCode(page).url()).toBe(url);
      await findCode(page).waitForLoadState();
    }

    test('comes one time, and later only the kept one', async ({ page }) => {
      const requests: string[] = [];
      page.on('request', (request) => requests.push(`${request.method()} ${request.url()} ${request.postData() ?? ''}`));
      await openReader(page);
      await select(page, write('kept'));
      await expect(messages(page)).toContainText('file:open:numbers.txt:kept');
      await select(page, write('single', 'object.hp'), 'Load once');
      await expect(messages(page)).toContainText('file:once:object.hp:single');
      expect(await findHeard(page)).toEqual(['file:open:numbers.txt:kept', 'file:once:object.hp:single']);
      expect(await findKeptCopies(page)).toEqual([`${reader.url} open:numbers.txt:kept`]);

      await leaveAndReturn(page);
      await expect(messages(page)).toContainText('file:');
      expect(await findHeard(page)).toEqual(['file:open:numbers.txt:kept']);
      await page.reload();
      await expect(messages(page)).toContainText('file:');
      expect(await findHeard(page)).toEqual(['file:open:numbers.txt:kept']);
      expect(await findKeptCopies(page)).toEqual([`${reader.url} open:numbers.txt:kept`]);
      expect(requests.filter((request) => !request.startsWith('GET ') || /single|object/.test(request))).toEqual([]);
    });

    test('does not come again without a kept one either', async ({ page }) => {
      await openReader(page);
      await select(page, write('single'), 'Load once');
      await expect(messages(page)).toContainText('file:once:numbers.txt:single');
      expect(await findKeptCopies(page)).toEqual([]);
      await leaveAndReturn(page);
      await expectReady(page);
      expect(await findHeard(page)).toEqual([]);
    });

    test('does not save the kept one from being dropped', async ({ page }) => {
      await openReader(page);
      await select(page, write('kept'));
      await expect.poll(() => findKeptCopies(page)).toHaveLength(1);
      await select(page, write('single', 'object.hp'), 'Load once');
      await expect(messages(page)).toContainText('file:once:');
      await choose(page, 'Drop file');
      await expect.poll(() => findKeptCopies(page)).toEqual([]);
      await page.reload();
      await expectReady(page);
      expect(await findHeard(page)).toEqual([]);
    });

    test('waits for the answer of a page that is loading, and comes one time', async ({ page }) => {
      await openReader(page);
      await select(page, write('kept'));
      await expect(messages(page)).toContainText('file:');
      await loadLate(page);
      await select(page, write('single', 'object.hp'), 'Load once');
      expect(await findHeard(page)).toEqual([]);
      await expect(messages(page)).toContainText('file:once:object.hp:single');
      await findCode(page).evaluate(() =>
        parent.postMessage({ calcseum: 1, type: 'ready', author: 'Grace', version: '2.1' }, '*'));
      expect((await findHeard(page)).sort()).toEqual(['file:once:object.hp:single', 'file:open:numbers.txt:kept']);
    });

    test('that cannot be read is passed as it is', async ({ page }) => {
      await openReader(page);
      await loadLate(page);
      const path = write('gone');
      await select(page, path, 'Load once');
      rmSync(path);
      await expect(messages(page)).toContainText('file:once:numbers.txt:unreadable');
      await expect(alert(page)).toHaveCount(0);
    });
  });

  /** INV-7 */
  test('does not reach a page of another origin in the frame', async ({ page }) => {
    await openReader(page);
    const url = `${server.replace('127.0.0.1', 'localhost')}/?file`;
    await findCode(page).evaluate((url) => { location.href = url; }, url);
    await expect.poll(() => findCode(page).url()).toBe(url);
    await expect(display(page)).toBeVisible();
    await findCode(page).evaluate(() =>
      addEventListener('message', ({ data }) => { document.getElementById('messages')!.textContent += ` file:${data.type}`; }));
    await select(page, write('private'));
    expect(await findHeard(page)).toEqual([]);

    // The model itself still gets it when it is back.
    await findCode(page).evaluate((url) => { location.href = url; }, reader.url);
    await expect(messages(page)).toContainText('file:open:numbers.txt:private');
  });
});

/** REQ-28 of epic-hp-48gx */
test.describe('a file from a model', () => {
  /** Opens the model and collects the names of the downloads. */
  async function openSaver(page: Page): Promise<string[]> {
    const downloads: string[] = [];
    page.on('download', (download) => downloads.push(download.suggestedFilename()));
    await open(page, [{ ...external, url: `${server}/?file` }]);
    await choose(page, external.name);
    await expect(display(page)).toBeVisible();
    return downloads;
  }

  /** The model sends the files, one message for each. */
  const send = (page: Page, ...names: string[]) =>
    findCode(page).evaluate((names) => {
      for (const name of names) {
        parent.postMessage({ calcseum: 1, type: 'save', file: new File(['content'], name) }, '*');
      }
    }, names);

  /** An entry whose choice the model does not answer with a file by itself. */
  async function chooseMark(page: Page): Promise<void> {
    await choose(page, 'Mark');
    await expect(messages(page)).toContainText('choose:mark');
  }

  /** After a pause in which a further download would start. */
  async function expectDownloads(page: Page, downloads: string[], expected: string[]): Promise<void> {
    await expect.poll(() => downloads.length).toBeGreaterThanOrEqual(expected.length);
    await page.waitForTimeout(500);
    expect(downloads).toEqual(expected);
  }

  test('is saved with its name and bytes after a choice, and is sent nowhere', async ({ page }) => {
    const requests: string[] = [];
    page.on('request', (request) => requests.push(`${request.method()} ${request.url()}`));
    const downloads = await openSaver(page);
    const before = requests.length;
    const started = page.waitForEvent('download');
    await choose(page, 'Save now');
    const download = await started;
    expect(download.suggestedFilename()).toBe('Größe 1.hp');
    expect([...readFileSync(await download.path())]).toEqual([0, 255, 13, 10, 128]);
    await expectDownloads(page, downloads, ['Größe 1.hp']);
    expect(requests.slice(before).filter((request) => !request.startsWith('GET blob:'))).toEqual([]);
  });

  test('is ignored without a choice, also after the selection of a file', async ({ page }) => {
    const downloads = await openSaver(page);
    await send(page, 'early.txt');
    await expectDownloads(page, downloads, []);

    const opened = page.waitForEvent('filechooser');
    await choose(page, 'Load once');
    await (await opened).setFiles({ name: 'a.txt', mimeType: 'text/plain', buffer: Buffer.from('a') });
    await expect(messages(page)).toContainText('file:once:a.txt:a');
    await send(page, 'answer.txt');
    await expectDownloads(page, downloads, []);
  });

  test('is saved once for each choice', async ({ page }) => {
    const downloads = await openSaver(page);
    await chooseMark(page);
    await send(page, 'first.txt', 'second.txt');
    await expectDownloads(page, downloads, ['first.txt']);

    await chooseMark(page);
    await send(page, 'third.txt');
    await expectDownloads(page, downloads, ['first.txt', 'third.txt']);
  });

  test('is ignored later than 5 seconds after the choice', async ({ page }) => {
    const downloads = await openSaver(page);
    await chooseMark(page);
    await page.waitForTimeout(5_100);
    await send(page, 'late.txt');
    await expectDownloads(page, downloads, []);
  });

  test('that is faulty is ignored, and the choice still counts', async ({ page }) => {
    const downloads = await openSaver(page);
    await chooseMark(page);
    await findCode(page).evaluate(() => {
      for (const file of [undefined, 'text', { name: 'a.txt' }, new Blob(['a']), new File(['a'], ''), new File(['a'], ' ')]) {
        parent.postMessage({ calcseum: 1, type: 'save', file }, '*');
      }
    });
    await send(page, 'good.txt');
    await expectDownloads(page, downloads, ['good.txt']);
    await expect(alert(page)).toHaveCount(0);
  });

  test('is saved and not shown if it is a page', async ({ page, context }) => {
    const downloads = await openSaver(page);
    const address = page.url();
    await chooseMark(page);
    const started = page.waitForEvent('download');
    await findCode(page).evaluate(() => {
      const file = new File(['<title>Foreign</title>'], 'page.html', { type: 'text/html' });
      parent.postMessage({ calcseum: 1, type: 'save', file }, '*');
    });
    expect(readFileSync(await (await started).path(), 'utf8')).toBe('<title>Foreign</title>');
    await expectDownloads(page, downloads, ['page.html']);
    expect(page.url()).toBe(address);
    expect(context.pages()).toHaveLength(1);
    await expect(display(page)).toBeVisible();
  });

  test('is ignored after the user has left the model, also after the return', async ({ page }) => {
    const downloads = await openSaver(page);
    await choose(page, 'Save late');
    await choose(page, datamath);
    await expect(page.getByRole('group', { name: datamath })).toBeVisible();
    await page.waitForTimeout(1_000); // The model would send the file now.
    await expectDownloads(page, downloads, []);
    await choose(page, external.name);
    await expect(display(page)).toBeVisible();
    await send(page, 'returned.txt');
    await expectDownloads(page, downloads, []);
  });
});

/** REQ-37 */
test.describe('a model that does not answer', () => {
  for (const model of [silent, stopped]) {
    test(`leads to the message after 10 seconds: ${model.name}`, async ({ page }) => {
      await open(page, [external, model]);
      await choose(page, model.name);
      await expect(page.locator('iframe')).toBeHidden();
      await page.waitForTimeout(8_000);
      await expect(alert(page)).toHaveCount(0);
      await expect(page.locator('iframe')).toBeHidden();
      await expect(alert(page)).toHaveText(`The ${model.name} could not be loaded. Reload the page or choose another model.`);
      await expect(page.locator('iframe')).toHaveCount(0);

      await choose(page, model.name);
      await expect(alert(page)).toHaveCount(0); // It is tried again.
      await expect(page.locator('iframe')).toBeAttached();
      await choose(page, external.name);
      await expect(display(page)).toBeVisible();
    });
  }

  test('is asked again, because it can begin to listen late', async ({ page }) => {
    await open(page, [{ ...external, url: `${server}/?late` }]);
    await choose(page, external.name);
    await expect(display(page)).toBeVisible();
    await expect(alert(page)).toHaveCount(0);
  });

  test('does not disturb a model chosen meanwhile', async ({ page }) => {
    await open(page, [silent]);
    await choose(page, silent.name);
    await expect(page.locator('iframe')).toBeAttached();
    await choose(page, datamath);
    await expect(page.getByRole('group', { name: datamath })).toBeVisible();
    await page.keyboard.press('7');
    await page.waitForTimeout(11_000);
    await expect(alert(page)).toHaveCount(0);
    await expect(page.getByRole('img')).toHaveAttribute('aria-label', '7.');
  });
});

/** REQ-20, INV-7: the model may play sound, and gets no other right. */
test('the frame allows sound, scripts, and its own storage', async ({ page }) => {
  await openExternal(page);
  await expect(page.locator('iframe')).toHaveAttribute('allow', 'autoplay');
  await expect(page.locator('iframe')).toHaveAttribute('sandbox', 'allow-scripts allow-same-origin');
});

/** INV-7 */
test('the browser keeps the code of the model away from Calcseum', async ({ page }) => {
  await openExternal(page);
  const address = page.url();
  const attempts = await findCode(page).evaluate(() =>
    [
      () => parent.document.body.innerHTML,
      () => parent.localStorage.getItem('calcseum.last-model'),
      () => { top!.location.href = 'about:blank'; },
    ].map((attempt) => {
      try {
        attempt();
        return 'allowed';
      } catch (error) {
        return (error as Error).name;
      }
    }),
  );
  expect(attempts.slice(0, 2)).toEqual(['SecurityError', 'SecurityError']);

  await page.waitForTimeout(300); // Not each browser throws for the third one, but none may follow it.
  expect(page.url()).toBe(address);
  await expect(display(page)).toBeVisible();
  expect(await findCode(page).evaluate(() => localStorage.getItem('calcseum.last-model'))).toBeNull();
});

/** INV-7 */
test.describe('a foreign message is ignored', () => {
  async function expectUnchanged(page: Page): Promise<void> {
    await page.waitForTimeout(300); // The message arrives.
    await menuButton(page).click();
    await expect(page.locator('.engine')).toHaveText('Test engine');
  }

  test('from another window of the same origin', async ({ page }) => {
    await openExternal(page);
    await findCode(page).evaluate(
      (url) =>
        new Promise((resolve) => {
          const nested = document.createElement('iframe');
          nested.onload = resolve;
          nested.src = url;
          document.body.append(nested);
        }),
      `${server}/?nested`,
    );
    await expectUnchanged(page);
  });

  test('from another origin in the same frame', async ({ page }) => {
    await openExternal(page);
    const url = `${server.replace('127.0.0.1', 'localhost')}/?nested`;
    await findCode(page).evaluate((url) => { location.href = url; }, url);
    await expect.poll(() => findCode(page).url()).toBe(url);
    await expectUnchanged(page);
  });

  test('with a wrong version or form', async ({ page }) => {
    await openExternal(page);
    await findCode(page).evaluate(() => {
      for (const message of [
        null, 'ready', { type: 'update', engineLine: 'Wrong' }, { calcseum: 2, type: 'update', engineLine: 'Wrong' },
        { calcseum: 1, type: 'unknown', engineLine: 'Wrong' },
      ]) {
        parent.postMessage(message, '*');
      }
    });
    await expectUnchanged(page);
  });
});
