import { expect, Page } from '@playwright/test';

const adminPassword = process.env.ADMIN_PASSWORD;
if (!adminPassword) {
  throw new Error('Set ADMIN_PASSWORD to the test administrator password before running the Playwright suite.');
}

export const ADMIN = { user: process.env.ADMIN_USER ?? 'admin', password: adminPassword };

/** Opens a page and waits for its server-rendered shell; the live Blazor circuit never becomes network-idle. */
export async function go(page: Page, path: string) {
  await page.goto(path, { waitUntil: 'domcontentloaded' });
  await page.locator('body').waitFor({ state: 'visible' });
  await page.waitForTimeout(400);
}

export async function login(page: Page, user = ADMIN.user, password = ADMIN.password) {
  await go(page, '/login');
  await page.locator('#username').fill(user);
  await page.locator('#password').fill(password);
  await page.locator('button[type=submit]').click();
  await expect(page).not.toHaveURL(/\/login/);
  await page.waitForLoadState('domcontentloaded');
}

export async function logout(page: Page) {
  await page.locator('#user-menu').evaluate((d: HTMLDetailsElement) => { d.open = true; });
  await page.locator('form[action="/account/logout"] button').evaluate((b: HTMLElement) => b.click());
  await expect(page).toHaveURL(/\/login/);
}

/** Types a number into a Blazor input and blurs it so the value binds. */
export async function fillNumber(page: Page, selector: string, value: string | number) {
  const input = page.locator(selector);
  await input.fill(String(value));
  await input.blur();
}

export const unique = (prefix: string) => `${prefix}${Date.now().toString().slice(-7)}`;

/** Clicks the confirm button of the confirmation dialog (the last button in the dialog). */
export async function confirmDialog(page: Page) {
  const dialog = page.locator('[role=dialog]');
  await expect(dialog).toBeVisible();
  await dialog.locator('button').last().click();
  await page.waitForTimeout(1200);
}
