import { expect, test } from '@playwright/test';
import { fillNumber, go, login, unique } from './helpers';

test.describe.serial('product pack, tax flag and approvals setting', () => {
  const sku = unique('PK');

  test('a product with a pack converts packs to units on a purchase line', async ({ page }) => {
    await login(page);
    await go(page, '/products/new');
    await page.locator('#name').fill(`عبوة ${sku}`);
    await page.locator('#sku').fill(sku);
    await page.locator('#category').selectOption({ index: 1 });
    await page.locator('#unit').selectOption({ index: 1 });
    await fillNumber(page, '#cost', 5);
    await fillNumber(page, '#price', 9);
    await page.locator('#pack-name').fill('كرتونة');
    await fillNumber(page, '#pack-size', 12);
    await page.locator('main button[type=submit]').click();
    await page.waitForURL(/\/products$/);

    await go(page, '/purchases/new');
    await page.locator('#product-search').fill(sku);
    await page.waitForTimeout(900);
    await page.locator('#product').selectOption({ index: 1 });
    await expect(page.locator('#in-packs')).toBeAttached();
    await page.locator('label.toggle', { has: page.locator('#in-packs') }).click();
    await page.waitForTimeout(400);
    await fillNumber(page, '#quantity', 2);
    await fillNumber(page, '#unit-cost', 60);
    await page.locator('#add-line').click();
    // 2 cartons x 12 = 24 units, cost 60 / 12 = 5 each
    const row = page.locator('tbody tr', { hasText: sku });
    await expect(row).toContainText(/(24|٢٤)/);
    await expect(row).toContainText(/(5|٥)[.٫](00|٠٠)/);
  });

  test('the expense approval toggle is saved', async ({ page }) => {
    await login(page);
    await go(page, '/settings');
    await page.locator('label.toggle', { has: page.locator('#expense-approval') }).click();
    await page.locator('#save-settings').click();
    await page.waitForTimeout(1200);
    await go(page, '/settings');
    await expect(page.locator('#expense-approval')).toBeChecked();
    await page.locator('label.toggle', { has: page.locator('#expense-approval') }).click();
    await page.locator('#save-settings').click();
    await page.waitForTimeout(1200);
  });
});
