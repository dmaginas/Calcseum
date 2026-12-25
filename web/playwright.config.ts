import { defineConfig, devices } from '@playwright/test';

const port = 4179;

/** The browser tests run on the built site, so `npm run build` comes first. */
export default defineConfig({
  testDir: '.',
  testMatch: ['**/tests/*.e2e.ts', '**/models/*/*.e2e.ts'],
  testIgnore: '**/.test-sites/**',
  globalSetup: './tests/build-sites.ts',
  timeout: 120_000, // Some tests press many keys, and Firefox needs longest for a click.
  fullyParallel: true,
  forbidOnly: true,
  reporter: 'list',
  use: { baseURL: `http://127.0.0.1:${port}/` },
  webServer: { command: `node tests/server.ts ${port}`, port, reuseExistingServer: false },
  projects: [
    { name: 'chromium', use: { ...devices['Desktop Chrome'] } },
    { name: 'firefox', use: { ...devices['Desktop Firefox'] } },
    { name: 'webkit', use: { ...devices['Desktop Safari'] } },
  ],
});
