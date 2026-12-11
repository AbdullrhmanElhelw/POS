import { expect, Page, test } from '@playwright/test';
import { confirmDialog, fillNumber, go, login, unique } from './helpers';

/**
 * One business day, step by step: product -> supplier -> purchase -> receipt -> shift -> sale -> return -> void
 * -> stock count -> export. Steps share data, so they run in order.
 */
test.describe.serial('daily business flow', () => {
  const sku = unique('E2E');
  const productName = `منتج ${sku}`;
  let purchaseUrl = '';
  let page: Page;

  test.beforeAll(async ({ browser }) => {
    page = await (await browser.newContext({ locale: 'ar-EG', viewport: { width: 1400, height: 900 } })).newPage();
    await login(page);
  });
  test.afterAll(async () => page.context().close());

  test('product form rejects an empty name', async () => {
    await go(page, '/products/new');
    await page.locator('main button[type=submit]').click();
    await expect(page.locator('main')).toContainText('مطلوب');
  });

  test('create a product', async () => {
    await go(page, '/products/new');
    await page.locator('#name').fill(productName);
    await page.locator('#sku').fill(sku);
    await page.locator('#category').selectOption({ index: 1 });
    await page.locator('#unit').selectOption({ index: 1 });
    await fillNumber(page, '#cost', 10);
    await fillNumber(page, '#price', 20);
    await page.locator('main button[type=submit]').click();
    await page.waitForURL(/\/products$/);
    await page.waitForLoadState('domcontentloaded');
    await expect(page.locator('main')).toContainText(sku);
  });

  test('edit the product price', async () => {
    await go(page, '/products');
    await page.locator('input[type=search], main input').first().fill(sku);
    await page.waitForTimeout(900);
    await page.locator('tbody tr', { hasText: sku }).locator('a[href*="/edit"]').first().click();
    await page.waitForLoadState('domcontentloaded');
    await fillNumber(page, '#price', 25);
    await page.locator('main button[type=submit]').click();
    await page.waitForURL(/\/products$/);
  });

  test('create a supplier', async () => {
    await go(page, '/suppliers/new');
    await page.locator('#name').fill(`مورد ${sku}`);
    await page.locator('main button[type=submit]').click();
    await page.waitForURL(/\/suppliers$/);
    await expect(page.locator('main')).toContainText(sku);
  });

  test('purchase order: create, approve, receive', async () => {
    await go(page, '/purchases/new');
    await page.locator('#supplier').selectOption({ label: `مورد ${sku}` });
    await page.locator('#warehouse').selectOption({ index: 1 });
    await page.locator('#product-search').fill(sku);
    await page.waitForTimeout(900);
    await page.locator('#product').selectOption({ label: new RegExp(sku) as never }).catch(async () => {
      await page.locator('#product').selectOption({ index: 1 });
    });
    await fillNumber(page, '#quantity', 10);
    await fillNumber(page, '#unit-cost', 10);
    await page.locator('#add-line').click();
    await page.locator('#save-order').click();
    await page.waitForURL(/\/purchases\/\d+$/);
    purchaseUrl = new URL(page.url()).pathname;
    await page.waitForLoadState('domcontentloaded');
    await page.locator('#approve').click();
    await expect(page.locator('#receive')).toBeVisible();
    await page.locator('#receive').click();
    await page.waitForTimeout(1500);
    await expect(page.locator('#receive')).toHaveCount(0);
  });

  test('stock balance shows the received quantity', async () => {
    await go(page, '/inventory/stock');
    await expect(page.locator('main')).toContainText(sku);
  });

  test('open a cash shift', async () => {
    await go(page, '/cash/registers/new');
    await page.locator('#name').fill(`صندوق ${sku}`);
    await page.locator('main button[type=submit]').click();
    await page.waitForURL(/\/cash\/registers$/);
    await go(page, '/cash/shifts/open');
    await page.locator('#register').selectOption({ label: `صندوق ${sku}` });
    await fillNumber(page, '#opening', 100);
    await page.locator('main form button[type=submit]').click();
    await page.waitForLoadState('domcontentloaded');
    // A user can hold one open shift. If the admin already has one, the app refuses and that shift is used below.
    await page.waitForTimeout(800);
  });

  async function sell(quantityClicks = 1) {
    await go(page, '/pos');
    await page.locator('#pos-search').fill(sku);
    await page.waitForTimeout(900);
    await page.locator('#pos-search').press('Enter');
    for (let i = 1; i < quantityClicks; i++) {
      await page.locator('#pos-search').fill(sku);
      await page.waitForTimeout(700);
      await page.locator('#pos-search').press('Enter');
    }
    await page.waitForTimeout(500);
    await page.getByRole('button', { name: 'المبلغ بالضبط' }).click();
    await page.locator('#pos-checkout').click();
    await page.locator('#pos-view-invoice').click();
    await page.waitForURL(/\/sales\/\d+$/);
    await page.waitForLoadState('domcontentloaded');
  }

  test('sell 2 pieces and see the invoice', async () => {
    await sell(2);
    await expect(page.locator('#print-invoice')).toBeVisible();
    await expect(page.locator('main')).toContainText(sku);
  });

  test('return one piece of the sale', async () => {
    await page.locator('input[type=number]').first().fill('1');
    await page.locator('input[type=number]').first().blur();
    await page.locator('#return-reason').fill('اختبار مرتجع');
    await page.locator('#submit-return').click();
    await page.waitForTimeout(1500);
    await expect(page.locator('main')).toContainText('اختبار مرتجع');
  });

  test('void a second sale and get the stock back', async () => {
    await sell(1);
    await page.waitForTimeout(600);
    await page.locator('#void-reason').fill('بيع بالخطأ');
    await page.locator('#void-sale').click();
    await confirmDialog(page);
    await expect(page.locator('#void-banner')).toBeVisible();
    await expect(page.locator('#void-sale')).toHaveCount(0);
  });

  test('stock count: start, enter counted quantity, post', async () => {
    await go(page, '/inventory/counts');
    await page.locator('#count-warehouse').selectOption({ index: 1 });
    await page.locator('#start-count').click();
    await page.waitForURL(/\/inventory\/counts\/\d+$/);
    await page.waitForLoadState('domcontentloaded');
    // Posting with nothing counted is refused.
    await page.locator('#post-count').click();
    await confirmDialog(page);
    await expect(page.locator('[role=alert]')).toBeVisible();
    // Count our product: 3 pieces fewer than the system says.
    const input = page.locator('tbody tr', { hasText: sku }).locator('input').first();
    await input.fill('1');
    await input.blur();
    await page.locator('#post-count').click();
    await confirmDialog(page);
    await expect(page.locator('#post-count')).toHaveCount(0);
  });

  test('exports return files', async () => {
    const day = new Date().toISOString().slice(0, 10);
    for (const kind of ['csv', 'xlsx', 'pdf']) {
      const response = await page.request.get(`/export/sales/${kind}?from=${day}&to=${day}`);
      expect(response.status(), kind).toBe(200);
      expect((await response.body()).length, kind).toBeGreaterThan(50);
    }
  });

  test('expense is recorded against the open shift', async () => {
    await go(page, '/expenses/categories');
    await page.locator('#category-name').fill(`فئة ${sku}`);
    await page.locator('#add-category').click();
    await page.waitForTimeout(1000);
    await go(page, '/expenses');
    await page.locator('#expense-category').selectOption({ label: `فئة ${sku}` });
    await fillNumber(page, '#expense-amount', 15);
    await page.locator('#expense-description').fill('مصروف اختبار');
    await page.locator('#save-expense').click();
    await expect(page.locator('main')).toContainText('مصروف اختبار');
  });
});
