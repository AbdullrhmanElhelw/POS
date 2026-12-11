import { expect, test } from '@playwright/test';
import { ADMIN, go, login, logout } from './helpers';

test('anonymous visitors are sent to the login page', async ({ page }) => {
  await go(page, '/products');
  await expect(page).toHaveURL(/\/login/);
});

test('a wrong password shows an error and stays on the login page', async ({ page }) => {
  await go(page, '/login');
  await page.locator('#username').fill(ADMIN.user);
  await page.locator('#password').fill('definitely-wrong');
  await page.locator('button[type=submit]').click();
  await expect(page.locator('[role=alert]')).toBeVisible();
  await expect(page).toHaveURL(/\/login/);
});

test('admin can sign in, see the dashboard and sign out', async ({ page }) => {
  await login(page);
  await go(page, '/dashboard');
  await expect(page.locator('main')).toBeVisible();
  await logout(page);
});

test('the app is Arabic and right-to-left by default', async ({ page }) => {
  await go(page, '/login');
  await expect(page.locator('html')).toHaveAttribute('dir', 'rtl');
  await expect(page.locator('html')).toHaveAttribute('lang', /ar/);
});
