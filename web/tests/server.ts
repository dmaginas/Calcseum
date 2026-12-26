import { createReadStream, readFileSync, statSync } from 'node:fs';
import { createServer } from 'node:http';
import { basename, extname, join, normalize, sep } from 'node:path';

/**
 * Serves the built sites like a simple web server. The first folder that fits counts. The second port is the server of
 * another operator, with a model for the list `models.json`. It also answers in the place of the server of the owner, so
 * that the tests use the shipped list and load nothing from the real server.
 */
const web = join(import.meta.dirname, '..');
const [port, externalPort] = process.argv.slice(2).map(Number);
type Sites = [path: string, folder: string][];
const sites: Sites = [
  ['/products/calcseum/', join(web, 'dist')],
  ...['with-second-model', 'without-second-model'].map(
    (name): [string, string] => [`/${name}/`, join(web, '.test-sites/web', name)],
  ),
  // The tests create these copies themselves, one for each browser, and change their lists.
  ...['chromium', 'firefox', 'webkit'].map((name): [string, string] => [`/list-${name}/`, join(web, `.test-sites/list-${name}`)]),
  ['/', join(web, 'dist')],
];

const ownServer = 'https://calcseum-models.emaginasion.com';

const types: Record<string, string> = {
  '.css': 'text/css',
  '.html': 'text/html',
  '.js': 'text/javascript',
  '.json': 'application/json',
  '.png': 'image/png',
  '.txt': 'text/plain; charset=utf-8',
};

const serve = (sites: Sites, port: number | undefined) =>
  createServer((request, response) => {
    const path = decodeURIComponent(new URL(request.url ?? '/', 'http://localhost').pathname);
    const [start, folder] = sites.find(([start]) => path.startsWith(start))!;
    const file = normalize(join(folder, path.slice(start.length) || 'index.html'));
    if (!file.startsWith(folder + sep) || !statSync(file, { throwIfNoEntry: false })?.isFile()) {
      response.writeHead(404).end();
      return;
    }

    response.writeHead(200, { 'Content-Type': types[extname(file)] ?? 'application/octet-stream' });
    if (basename(file) === 'models.json') {
      response.end(readFileSync(file, 'utf8').replaceAll(ownServer, `http://127.0.0.1:${externalPort}`));
    } else {
      createReadStream(file).pipe(response);
    }
  }).listen(port, '127.0.0.1');

const externalModel = join(import.meta.dirname, 'external-model');
serve([['/hp-35/', externalModel], ['/', externalModel]], externalPort);
serve(sites, port);
