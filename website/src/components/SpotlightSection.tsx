import { Check, ChefHat, GitBranch, Layers, Receipt, ShoppingCart } from 'lucide-react';
import { useState } from 'react';
import { Lang } from '../data/content';

interface SpotlightSectionProps {
  lang: Lang;
}

type PillarId = 'pos' | 'kitchen' | 'bom' | 'hq';

export function SpotlightSection({ lang }: SpotlightSectionProps) {
  const [active, setActive] = useState<PillarId>('pos');

  const pillars: {
    id: PillarId;
    icon: typeof ShoppingCart;
    title: Record<Lang, string>;
    desc: Record<Lang, string>;
    bullets: Record<Lang, string[]>;
  }[] = [
    {
      id: 'pos',
      icon: ShoppingCart,
      title: { ar: 'نقطة البيع والصالة والسكاشن', en: 'POS, Floor Sections & Tables' },
      desc: {
        ar: 'صممنا شاشة كاشير سريعة جداً باللمس واختصارات الكيبورد لتعمل في أوقات الذروة بدون أي تأخير، مع إدارة كاملة للسكاشن والطاولات.',
        en: 'Ultra-fast touch & shortcut checkout engineered for peak hours, with full dining sections and table management.',
      },
      bullets: {
        ar: [
          'تيك أواي + صالة + دليفري في شاشة واحدة',
          'إرسال الإضافات الجديدة فقط للمطبخ (Delta Print)',
          'طباعة نسختين للفاتورة للويتر والعميل تلقائياً',
          'تعليقات مخصصة لكل صنف (بدون كاتشب / زيادة جبنة)',
        ],
        en: [
          'Takeaway + Dine-In + Delivery in one screen',
          'Delta-only kitchen printing for new table additions',
          'Auto dual-receipt printing on table settlement',
          'Item-level kitchen notes (e.g. No ketchup)',
        ],
      },
    },
    {
      id: 'kitchen',
      icon: ChefHat,
      title: { ar: 'توجيه طابعات المطبخ والديسباتش', en: 'Kitchen Routing & Driver Dispatch' },
      desc: {
        ar: 'وجّه كل صنف أو تصنيف لطابعته تلقائياً، وتابع الطيارين المتاحين وفي الخارج مع طباعة عهدة الطيار.',
        en: 'Route every category or item automatically to its kitchen printer, and track available vs out delivery drivers.',
      },
      bullets: {
        ar: [
          'توجيه على مستوى المطبخ أو التصنيف أو الصنف',
          'إيصال تجميع (Backup Receipt) لمسؤول التحضير',
          'وقت التحضير المستهدف على كل تذكرة مطبخ',
          'شاشة ديسباتش تفصل الطيارين المتاحين عن في الخارج',
        ],
        en: [
          'Route by kitchen, category, or individual item',
          'Expeditor Backup Receipt at cashier station',
          'Target prep minutes printed on kitchen tickets',
          'Live driver dispatch separating available vs out',
        ],
      },
    },
    {
      id: 'bom',
      icon: Layers,
      title: { ar: 'الوصفات (BOM) والمخزون والتكلفة', en: 'Recipes (BOM), Stock & Costing' },
      desc: {
        ar: 'اربط كل وجبة بمكوناتها المخزنية ليخصم النظام الخامات تلقائياً عند كل بيعة ويحسب لك هامش الربح الفعلي.',
        en: 'Link every menu item to raw ingredients so each sale auto-deducts stock and computes real profit margins.',
      },
      bullets: {
        ar: [
          'سحب تلقائي للمكونات والعبوات مع كل فاتورة',
          'حساب تكلفة الصنف وهامش الربح بالظبط',
          'أوامر شراء واعتماد واستلام جزئي ومرتجع',
          'منع البيع بالسالب أو التنبيه عند الحد الأدنى',
        ],
        en: [
          'Auto ingredient & packaging deduction per sale',
          'Exact item cost and profit margin calculation',
          'Purchase orders, approvals & partial receiving',
          'Negative stock guard & low-stock alerts',
        ],
      },
    },
    {
      id: 'hq',
      icon: GitBranch,
      title: { ar: 'المركز الرئيسي (HQ) وتقارير الأرباح', en: 'Central HQ & Profit Analytics' },
      desc: {
        ar: 'أدِر المنيو والمستخدمين و4 مستويات أسعار من مكان واحد، بينما يعمل كل فرع أوفلاين بقاعدة بياناته المستقلة.',
        en: 'Manage catalog, users, and 4 price tiers centrally while every branch runs offline on its own database.',
      },
      bullets: {
        ar: [
          '4 مستويات أسعار مختلفة حسب الفرع (الساحل، التجمع...)',
          'نظام الورديات أو فتح وإغلاق يوم العمل الكامل',
          'تقارير مخصصة للفويد الجزئي والمرتجعات والأرباح',
          'تصدير Excel وPDF وCSV بالعربي بضغطة زر',
        ],
        en: [
          'Up to 4 price tiers per branch',
          'Shifts mode or full Daily-Close business day mode',
          'Dedicated partial void, return & profit reports',
          'Arabic-ready Excel, PDF & CSV exports',
        ],
      },
    },
  ];

  const current = pillars.find((p) => p.id === active)!;

  return (
    <section id="spotlight" className="scroll-mt-24 py-20">
      <div className="mx-auto max-w-7xl px-5 sm:px-8">
        <div className="mx-auto max-w-3xl text-center">
          <span className="text-xs font-extrabold tracking-widest text-[#F07863] uppercase">
            {lang === 'ar' ? 'جولة داخل النظام' : 'PLATFORM SPOTLIGHT'}
          </span>
          <h2 className="mt-3 text-3xl font-black leading-snug text-[#202A44] sm:text-4xl">
            {lang === 'ar'
              ? 'منظومة متكاملة بتفاصيل مصممة لسرعة التشغيل اليومي'
              : 'Every Detail Engineered for Real Daily Operations'}
          </h2>
          <div className="mx-auto mt-4 h-1 w-12 rounded-full bg-[#F07863]" aria-hidden="true" />
        </div>

        <div className="mt-10 flex flex-wrap justify-center gap-2.5">
          {pillars.map((p) => {
            const Icon = p.icon;
            const isActive = p.id === active;
            return (
              <button
                key={p.id}
                type="button"
                onClick={() => setActive(p.id)}
                className={`inline-flex items-center gap-2 rounded-2xl px-4 py-3 text-xs font-extrabold transition sm:text-sm ${
                  isActive
                    ? 'bg-[#202A44] text-white shadow-lg shadow-[#202A44]/20'
                    : 'border border-[#E8DAC6] bg-white text-[#202A44] hover:bg-[#F2E8D8]/60'
                }`}
              >
                <Icon className={`h-4 w-4 ${isActive ? 'text-[#F07863]' : 'text-[#4D8CA7]'}`} />
                <span>{p.title[lang]}</span>
              </button>
            );
          })}
        </div>

        <div className="brand-card mt-8 grid items-center gap-8 rounded-3xl p-6 sm:p-10 lg:grid-cols-12">
          <div className="lg:col-span-5">
            <h3 className="text-2xl font-black text-[#202A44]">{current.title[lang]}</h3>
            <p className="mt-3 text-sm leading-7 text-slate-600 sm:text-base">{current.desc[lang]}</p>
            <ul className="mt-6 space-y-3">
              {current.bullets[lang].map((b, idx) => (
                <li key={idx} className="flex items-start gap-2.5 text-sm font-semibold text-[#202A44]">
                  <span className="mt-0.5 flex h-5 w-5 shrink-0 items-center justify-center rounded-full bg-[#F07863]/15 text-[#F07863]">
                    <Check className="h-3.5 w-3.5" />
                  </span>
                  <span>{b}</span>
                </li>
              ))}
            </ul>
          </div>

          <div className="lg:col-span-7">
            <div className="rounded-2xl border border-[#E8DAC6] bg-[#FAF9F6] p-5">
              {active === 'pos' && (
                <div className="space-y-4">
                  <div className="flex flex-wrap items-center justify-between gap-2 border-b border-[#E8DAC6] pb-3">
                    <span className="text-xs font-black text-[#202A44]">{lang === 'ar' ? 'سكاشن الصالة' : 'Dining Sections'}</span>
                    <div className="flex gap-1.5 text-[11px] font-bold">
                      <span className="rounded-lg bg-[#202A44] px-2.5 py-1 text-white">{lang === 'ar' ? 'الدور الأول' : '1st Floor'}</span>
                      <span className="rounded-lg bg-white px-2.5 py-1 text-slate-600 border border-[#E8DAC6]">{lang === 'ar' ? 'الجاردن' : 'Garden'}</span>
                      <span className="rounded-lg bg-white px-2.5 py-1 text-slate-600 border border-[#E8DAC6]">VIP</span>
                    </div>
                  </div>
                  <div className="grid grid-cols-3 gap-3 sm:grid-cols-4">
                    {[
                      ['T-01', true],
                      ['T-02', false],
                      ['T-03', true],
                      ['T-04', false],
                    ].map(([code, busy]) => (
                      <div
                        key={String(code)}
                        className={`rounded-xl border p-3 text-center ${
                          busy
                            ? 'border-[#F07863] bg-[#F07863]/10 text-[#202A44]'
                            : 'border-emerald-200 bg-white text-[#202A44]'
                        }`}
                      >
                        <p className="text-sm font-black">{code}</p>
                        <p className={`mt-1 text-[10px] font-bold ${busy ? 'text-[#F07863]' : 'text-emerald-700'}`}>
                          {busy ? (lang === 'ar' ? 'مشغولة' : 'Busy') : (lang === 'ar' ? 'متاحة' : 'Available')}
                        </p>
                      </div>
                    ))}
                  </div>
                </div>
              )}

              {active === 'kitchen' && (
                <div className="grid gap-3 sm:grid-cols-3">
                  {[
                    [lang === 'ar' ? 'مطبخ المشويات' : 'Grill Station', '192.168.1.50', lang === 'ar' ? '1× كيلو كفتة' : '1x 1kg Kofta'],
                    [lang === 'ar' ? 'مطبخ البيتزا' : 'Pizza Station', '192.168.1.51', lang === 'ar' ? '1× بيتزا مارجريتا' : '1x Margherita'],
                    [lang === 'ar' ? 'باكاب التجميع' : 'Backup Expeditor', 'Cashier USB', lang === 'ar' ? 'كل أصناف #104' : 'All items #104'],
                  ].map(([title, target, item], i) => (
                    <div key={i} className="rounded-xl border border-[#E8DAC6] bg-white p-3.5">
                      <p className="text-xs font-black text-[#202A44]">{title}</p>
                      <p dir="ltr" className="mt-0.5 text-[10px] font-semibold text-[#4D8CA7]">{target}</p>
                      <p className="mt-3 rounded-lg bg-[#FAF9F6] px-2.5 py-2 text-xs font-bold text-slate-700">{item}</p>
                    </div>
                  ))}
                </div>
              )}

              {active === 'bom' && (
                <div className="rounded-xl border border-[#E8DAC6] bg-white p-4">
                  <div className="flex items-center justify-between border-b border-slate-100 pb-3">
                    <div>
                      <p className="text-sm font-black text-[#202A44]">{lang === 'ar' ? 'وصفة: فرخة مشوية كاملة' : 'Recipe: Whole Grilled Chicken'}</p>
                      <p className="text-xs text-slate-500">{lang === 'ar' ? 'سعر البيع: 260 ج.م · التكلفة: 142 ج.م' : 'Price: 260 EGP · Cost: 142 EGP'}</p>
                    </div>
                    <span className="rounded-full bg-emerald-100 px-3 py-1 text-xs font-black text-emerald-800">
                      {lang === 'ar' ? 'الربح: 45%' : 'Margin: 45%'}
                    </span>
                  </div>
                  <div className="mt-3 space-y-2 text-xs text-slate-700">
                    <div className="flex justify-between"><span>{lang === 'ar' ? 'فرخة نية (مخزن)' : 'Raw Chicken'}</span><span className="font-bold">1 × 130 ج.م</span></div>
                    <div className="flex justify-between"><span>{lang === 'ar' ? 'توابل وكزبرة (100 جم)' : 'Spices & Herbs (100g)'}</span><span className="font-bold">10 ج.م</span></div>
                    <div className="flex justify-between"><span>{lang === 'ar' ? 'علبة حرارية + كيس' : 'Packaging Box + Bag'}</span><span className="font-bold">2 ج.م</span></div>
                  </div>
                </div>
              )}

              {active === 'hq' && (
                <div className="space-y-3">
                  <div className="flex items-center justify-between rounded-xl border border-[#E8DAC6] bg-white p-3.5">
                    <div className="flex items-center gap-2.5">
                      <Receipt className="h-4 w-4 text-[#F07863]" />
                      <span className="text-xs font-black text-[#202A44]">{lang === 'ar' ? 'فرع الساحل (BR-SAHEL)' : 'Sahel Branch (BR-SAHEL)'}</span>
                    </div>
                    <span className="rounded-full bg-[#F2E8D8] px-2.5 py-1 text-[11px] font-bold text-[#202A44]">{lang === 'ar' ? 'السعر الثاني · أوفلاين' : 'Tier 2 · Offline Ready'}</span>
                  </div>
                  <div className="flex items-center justify-between rounded-xl border border-[#E8DAC6] bg-white p-3.5">
                    <div className="flex items-center gap-2.5">
                      <Receipt className="h-4 w-4 text-[#4D8CA7]" />
                      <span className="text-xs font-black text-[#202A44]">{lang === 'ar' ? 'فرع التجمع (BR-TAGAMOA)' : 'Tagamoa Branch (BR-TAGAMOA)'}</span>
                    </div>
                    <span className="rounded-full bg-[#9CC7DB]/30 px-2.5 py-1 text-[11px] font-bold text-[#202A44]">{lang === 'ar' ? 'السعر الأول · متزامن' : 'Tier 1 · Synced'}</span>
                  </div>
                </div>
              )}
            </div>
          </div>
        </div>
      </div>
    </section>
  );
}
