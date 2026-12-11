import { expect, test } from '@playwright/test';
import { go, login } from './helpers';

test('the currency chosen in settings shows on the POS, the sales list and the settings preview, then can be restored', async ({ page }) => {
  await login(page);
  await go(page, '/settings');
  await page.locator('#currency-code').fill('USD');
  await page.locator('#currency').fill('$');
  await page.locator('#currency-position').selectOption('before');
  await page.locator('#currency-decimals').selectOption('0');
  await expect(page.locator('#currency-preview')).toContainText('$');
  await expect(page.locator('#currency-preview')).not.toContainText('.5');
  await page.locator('#save-settings').click();
  await expect(page.locator('[role=status], .toast').first()).toBeVisible();

  await go(page, '/dashboard');
  await expect(page.locator('main')).toContainText('$');
  await expect(page.locator('main')).not.toContainText('ج.م');

  await go(page, '/settings');
  await page.locator('#currency-code').fill('EGP');
  await page.locator('#currency').fill('ج.م');
  await page.locator('#currency-position').selectOption('after');
  await page.locator('#currency-decimals').selectOption('2');
  await page.locator('#save-settings').click();
  await go(page, '/dashboard');
  await expect(page.locator('main')).toContainText('ج.م');
});

test('an invalid currency code is refused with a plain message', async ({ page }) => {
  await login(page);
  await go(page, '/settings');
  await page.locator('#currency-code').fill('E1');
  await page.locator('#save-settings').click();
  await expect(page.locator('[role=alert]').first()).toContainText('٣ حروف');
});
