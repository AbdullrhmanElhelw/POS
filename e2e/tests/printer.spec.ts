import { expect, test } from '@playwright/test';
import { go, login } from './helpers';

test('printer settings: an unreachable printer shows a clear error, the browser mode hides the options', async ({ page }) => {
  await login(page);
  await go(page, '/settings');
  await expect(page.locator('#test-print')).toHaveCount(0);

  await page.locator('#printer-mode').selectOption('Network');
  await expect(page.locator('#printer-target')).toBeVisible();
  await page.locator('#printer-target').fill('127.0.0.1:1');
  await page.locator('#test-print').click();
  await expect(page.locator('#test-print-result')).toBeVisible({ timeout: 15_000 });
  await expect(page.locator('#test-print-result')).toHaveClass(/text-red-700/);

  // Back to the browser print dialog so the other tests are not affected.
  await page.locator('#printer-mode').selectOption('Browser');
  await page.locator('#save-settings').click();
  await page.waitForTimeout(1200);
  await go(page, '/settings');
  await expect(page.locator('#test-print')).toHaveCount(0);
});

test('an invalid network address is rejected on save', async ({ page }) => {
  await login(page);
  await go(page, '/settings');
  await page.locator('#printer-mode').selectOption('Network');
  await page.locator('#printer-target').fill('not an address');
  await page.locator('#save-settings').click();
  await expect(page.locator('[role=alert]')).toBeVisible();
  await go(page, '/settings');
  await expect(page.locator('#test-print')).toHaveCount(0);
});
