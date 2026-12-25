import { createReadStream, statSync } from 'node:fs';
import { createServer } from 'node:http';
import { extname, join, normalize, sep } from 'node:path';

/** Serves the built sites as they are, like a simple web server. The first folder that fits counts. */
const web = join(import.meta.dirname, '..');
const sites: [path: string, folder: string][] = [
  ['/products/calcseum/', join(web, 'dist')],
  ...['with-second-model', 'without-second-model', 'with-hp-35-display', 'without-hp-35'].map(
    (name): [string, string] => [`/${name}/`, join(web, '.test-sites/web', name)],
  ),
  ['/', join(web, 'dist')],
];

const types: Record<string, string> = {
  '.css': 'text/css',
  '.html': 'text/html',
  '.js': 'text/javascript',
  '.png': 'image/png',
  '.txt': 'text/plain; charset=utf-8',
};

createServer((request, response) => {
  const path = decodeURIComponent(new URL(request.url ?? '/', 'http://localhost').pathname);
  const [start, folder] = sites.find(([start]) => path.startsWith(start))!;
  const file = normalize(join(folder, path.slice(start.length) || 'index.html'));
  if (!file.startsWith(folder + sep) || !statSync(file, { throwIfNoEntry: false })?.isFile()) {
    response.writeHead(404).end();
    return;
  }

  response.writeHead(200, { 'Content-Type': types[extname(file)] ?? 'application/octet-stream' });
  createReadStream(file).pipe(response);
}).listen(Number(process.argv[2]), '127.0.0.1');
