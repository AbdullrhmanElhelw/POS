import { expect, test } from '@playwright/test';
import { go, login, logout, unique } from './helpers';

test('a cashier can see the POS but cannot open roles, users or settings', async ({ page }) => {
  const username = unique('cashier');
  const password = 'Cashier@12345';

  await login(page);
  await go(page, '/users/new');
  await page.locator('#username').fill(username);
  await page.locator('#fullname').fill('كاشير اختبار');
  await page.locator('#password').fill(password);
  await page.locator('#role').selectOption({ label: 'Cashier' });
  await page.locator('main button[type=submit]').click();
  await page.waitForURL(/\/users$/);
  await logout(page);

  await login(page, username, password);
  await go(page, '/pos');
  await expect(page).toHaveURL(/\/pos/);
  await expect(page.locator('main, body').first()).toBeVisible();
  await go(page, '/dashboard');
  await expect(page.locator('aside a[href="pos"]')).toBeVisible();
  for (const hidden of ['roles', 'users', 'settings']) {
    await expect(page.locator(`aside a[href="${hidden}"]`)).toHaveCount(0);
  }

  for (const path of ['/roles', '/users', '/settings', '/audit']) {
    await go(page, path);
    await expect(page, path).not.toHaveURL(new RegExp(`${path}$`));
  }
});

test('the roles page lists the three built-in roles', async ({ page }) => {
  await login(page);
  await go(page, '/roles');
  for (const role of ['Admin', 'Cashier', 'Manager']) {
    await expect(page.locator('main')).toContainText(role);
  }
});
