import { defineConfig } from '@playwright/test';

// BASE_URL: the running app (default http://localhost:5000). Point it at an app that uses a TEST database.
// CHROME_PATH: optional path to an installed Chrome/Chromium. Leave empty to use Playwright's own browser.
export default defineConfig({
  testDir: './tests',
  timeout: 60_000,
  workers: 1,
  fullyParallel: false,
  reporter: [['list']],
  use: {
    baseURL: process.env.BASE_URL ?? 'http://localhost:5000',
    locale: 'ar-EG',
    viewport: { width: 1400, height: 900 },
    screenshot: 'only-on-failure',
    launchOptions: process.env.CHROME_PATH ? { executablePath: process.env.CHROME_PATH, args: ['--no-sandbox'] } : {},
  },
});
