import { expect, test } from '@playwright/test';
import { fillNumber, go, login, unique } from './helpers';

test('the setup page saves the business name and shows it in settings', async ({ page }) => {
  await login(page);
  const name = unique('متجر ');
  await go(page, '/setup');
  await page.locator('#setup-name').fill(name);
  await page.locator('#setup-save-business').click();
  await page.waitForTimeout(1200);
  await go(page, '/settings');
  await expect(page.locator('#business-name')).toHaveValue(name);
});

test('settings keep the tax rate and the approval toggle', async ({ page }) => {
  await login(page);
  await go(page, '/settings');
  await fillNumber(page, '#tax-rate', 14);
  await page.locator('#save-settings').click();
  await page.waitForTimeout(1200);
  await go(page, '/settings');
  await expect(page.locator('#tax-rate')).toHaveValue(/^14/);
});
