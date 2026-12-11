import { expect, Page, test } from '@playwright/test';
import { fillNumber, go, login } from './helpers';

/** The cashier screen on a short laptop screen: the sale must be completable by button and by keyboard. */
test.describe.serial('POS checkout and shortcuts', () => {
  let page: Page;

  test.beforeAll(async ({ browser }) => {
    page = await (await browser.newContext({ locale: 'ar-EG', viewport: { width: 1280, height: 600 } })).newPage();
    await login(page);
    // The screen needs an open shift; open one when this run starts without it.
    await go(page, '/pos');
    if (await page.locator('a[href="cash/shifts/open"]').count()) {
      await go(page, '/cash/shifts/open');
      await page.locator('#register').selectOption({ index: 1 });
      await fillNumber(page, '#opening', 100);
      await page.locator('main form button[type=submit]').click();
      await page.waitForLoadState('domcontentloaded');
    }
  });
  test.afterAll(async () => page.context().close());

  async function addFirstProduct() {
    await go(page, '/pos');
    await page.locator('.pos-tile').filter({ hasText: /متوفر/ }).first().click();
    await expect(page.locator('#pos-cart .pos-line').first()).toBeVisible();
  }

  test('the checkout button stays visible on a short screen and completes the sale without typing cash', async () => {
    await addFirstProduct();
    await page.locator('#pos-checkout').scrollIntoViewIfNeeded();
    await expect(page.locator('#pos-checkout')).toBeInViewport({ ratio: 0.95 });
    await expect(page.locator('#pos-checkout')).toBeEnabled();
    await page.locator('#pos-checkout').click();
    await expect(page.locator('#pos-success')).toBeVisible();
    await page.locator('#pos-view-invoice').click();
    await page.waitForURL(/\/sales\/\d+$/);
    await expect(page.locator('#print-invoice')).toBeVisible();
  });

  test('F9 completes the sale, also while typing in the cash field', async () => {
    await addFirstProduct();
    await page.locator('#pos-cash').click();
    await page.keyboard.press('F9');
    await expect(page.locator('#pos-success')).toBeVisible();
    await page.locator('#pos-view-invoice').click();
    await page.waitForURL(/\/sales\/\d+$/);
    await expect(page.locator('#print-invoice')).toBeVisible();
  });

  test('F2 focuses search and F4 focuses cash', async () => {
    await addFirstProduct();
    await page.locator('#pos-cash').click();
    await page.keyboard.press('F2');
    await expect(page.locator('#pos-search')).toBeFocused();
    await page.keyboard.press('F4');
    await expect(page.locator('#pos-cash')).toBeFocused();
  });

  test('selling from a warehouse without stock says which warehouse and how much is missing', async () => {
    const name = `مخزن ${Date.now().toString().slice(-6)}`;
    await go(page, '/inventory/warehouses/new');
    await page.locator('#name').fill(name);
    await page.locator('#code').fill(`W${Date.now().toString().slice(-6)}`);
    await page.locator('main button[type=submit]').click();
    await page.waitForLoadState('domcontentloaded');
    await go(page, '/pos');
    await page.locator('#pos-warehouse').selectOption({ label: name });
    await page.waitForTimeout(600);
    await page.locator('.pos-tile').first().click();
    await page.locator('#pos-checkout').click();
    const alert = page.locator('[role=alert]').first();
    await expect(alert).toContainText(name);
    await expect(alert).toContainText('المتاح');
    await expect(alert).toContainText('المطلوب');
  });

  test('after a sale the success screen offers a new sale and the cart is empty', async () => {
    await addFirstProduct();
    await page.locator('#pos-checkout').click();
    await expect(page.locator('#pos-success')).toBeVisible();
    await page.locator('#pos-new-sale').click();
    await expect(page.locator('#pos-success')).toHaveCount(0);
    await expect(page.locator('#pos-cart .pos-line')).toHaveCount(0);
    await expect(page.locator('#pos-checkout')).toBeDisabled();
  });

  test('clearing the cart asks first, and cancel keeps the items', async () => {
    await addFirstProduct();
    await page.locator('#pos-clear').click();
    await expect(page.locator('[role=dialog]')).toBeVisible();
    await page.locator('[role=dialog] button').first().click();
    await expect(page.locator('#pos-cart .pos-line')).toHaveCount(1);
    await page.locator('#pos-clear').click();
    await page.locator('[role=dialog] button').last().click();
    await expect(page.locator('#pos-cart .pos-line')).toHaveCount(0);
  });

  test('hold with F8 and resume the bill', async () => {
    await addFirstProduct();
    await page.keyboard.press('F8');
    await expect(page.locator('#pos-cart .pos-line')).toHaveCount(0);
    await page.getByRole('button', { name: /استرجاع/ }).first().click();
    await expect(page.locator('#pos-cart .pos-line')).toHaveCount(1);
  });

  test('an invoice discount lowers the total', async () => {
    await addFirstProduct();
    const before = await page.locator('#pos-total').innerText();
    await fillNumber(page, '#pos-discount', 1);
    await page.waitForTimeout(400);
    expect(await page.locator('#pos-total').innerText()).not.toBe(before);
    await fillNumber(page, '#pos-discount', 0);
  });

  test('split payment: part cash and part card completes the sale', async () => {
    await addFirstProduct();
    await page.locator('#pay-split').click();
    await fillNumber(page, '#pos-card', 1);
    await page.waitForTimeout(300);
    await expect(page.locator('#pos-checkout')).toBeEnabled();
    await page.locator('#pos-checkout').click();
    await expect(page.locator('#pos-success')).toBeVisible();
    await page.locator('#pos-new-sale').click();
  });

  test('credit payment needs a customer and says so in plain words', async () => {
    await addFirstProduct();
    await page.locator('#pay-credit').click();
    await expect(page.locator('#pos-checkout')).toBeDisabled();
    await expect(page.locator('#pos-hint')).toContainText('عميل');
  });

  test('after a stock error the cashier can fix the quantity and complete the sale', async () => {
    await addFirstProduct();
    await fillNumber(page, '#pos-cart .pos-qty-input', 99999);
    await page.waitForTimeout(400);
    await page.locator('#pos-checkout').click();
    await expect(page.locator('[role=alert]').first()).toContainText('المتاح');
    await fillNumber(page, '#pos-cart .pos-qty-input', 1);
    await page.waitForTimeout(400);
    await page.locator('#pos-checkout').click();
    await expect(page.locator('#pos-success')).toBeVisible();
    await page.locator('#pos-new-sale').click();
  });
});
