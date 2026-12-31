export type Lang = 'ar' | 'en';

export type ServiceCategoryId = 'all' | 'pos' | 'delivery' | 'kitchen' | 'inventory' | 'branches';

export const WHATSAPP_NUMBER = '201149160105';

export interface ServiceItem {
  id: string;
  category: Exclude<ServiceCategoryId, 'all'>;
  icon: 'cart' | 'utensils' | 'truck' | 'printer' | 'layers' | 'gitbranch' | 'shield' | 'barChart' | 'receipt';
  title: Record<Lang, string>;
  desc: Record<Lang, string>;
  highlights: Record<Lang, string[]>;
}

export interface PricingPlan {
  id: string;
  popular?: boolean;
  name: Record<Lang, string>;
  tagline: Record<Lang, string>;
  monthlyPrice: Record<Lang, string>;
  annualPrice: Record<Lang, string>;
  features: Record<Lang, string[]>;
}

export const COPY = {
  brand: {
    name: { ar: 'مبيع', en: 'Mabeeh' },
    tagline: { ar: 'نظام إدارة المطاعم ونقاط البيع', en: 'Restaurant & POS Platform' },
  },
  nav: {
    services: { ar: 'الخدمات والمميزات', en: 'Services' },
    workflow: { ar: 'كيف نبدأ', en: 'How It Works' },
    pricing: { ar: 'الباقات', en: 'Pricing' },
    demo: { ar: 'اطلب ديمو', en: 'Request Demo' },
    cta: { ar: 'احجز تجربة مجانية', en: 'Book Free Demo' },
  },
  hero: {
    badge: {
      ar: 'تركيب محلي أوفلاين في مقر مطعمك · بدون اشتراك إنترنت إجباري',
      en: 'On-Premise Offline Installation · Zero Internet Dependency',
    },
    title: {
      ar: 'أدِر مطعمك وفروعك بسرعة وأمان.. بتركيب محلي أوفلاين 100% في مكانك',
      en: 'Run Your Restaurant & Branches at Full Speed.. 100% Offline On-Premise',
    },
    subtitle: {
      ar: 'نظام نقاط بيع متكامل نركّبه على أجهزتك داخل المطعم ليعمل بأقصى سرعة دون توقف لو الإنترنت قطع — يجمع الصالة والسكاشن، توجيه طابعات المطبخ، الدليفري والطيارين، الوصفات، ومزامنة الفروع.',
      en: 'An all-in-one POS installed locally on your hardware so your cashier never stops if the internet drops — uniting dine-in tables, kitchen routing, delivery dispatch, recipes (BOM), and branch sync.',
    },
    primaryCta: { ar: 'احجز معاينة وتركيب تجريبي', en: 'Book On-Site Demo & Setup' },
    secondaryCta: { ar: 'استكشف جميع الخدمات', en: 'Explore All Services' },
    trust: [
      { ar: 'تركيب محلي في مطعمك (أوفلاين 100%)', en: 'On-Site Local Installation (100% Offline)' },
      { ar: 'توجيه تلقائي لطابعات المطبخ والبار', en: 'Auto Kitchen & Bar Printer Routing' },
      { ar: 'بياناتك على جهازك بأمان ونسخ احتياطي', en: 'Your Data Stays On-Site + Auto Backups' },
      { ar: 'تركيب وتدريب فعلي في مقر العميل', en: 'In-Person Setup & Staff Training' },
    ],
  },
  services: {
    eyebrow: { ar: 'خدمات وموديولات النظام', en: 'PLATFORM MODULES' },
    title: { ar: 'كل ما يحتاجه نشاطك في منظومة واحدة مترابطة', en: 'Everything Your Business Needs in One Connected System' },
    subtitle: {
      ar: 'تصفح الموديولات حسب احتياجك من الصالة والمطبخ وحتى المخازن والإدارة المركزية.',
      en: 'Filter capabilities by department — from front-of-house POS to kitchen routing and HQ.',
    },
    tabs: [
      { id: 'all' as ServiceCategoryId, label: { ar: 'الكل', en: 'All Modules' } },
      { id: 'pos' as ServiceCategoryId, label: { ar: 'نقطة البيع والصالة', en: 'POS & Dine-In' } },
      { id: 'delivery' as ServiceCategoryId, label: { ar: 'الدليفري والطيارين', en: 'Delivery Dispatch' } },
      { id: 'kitchen' as ServiceCategoryId, label: { ar: 'المطبخ والطابعات', en: 'Kitchen & Printers' } },
      { id: 'inventory' as ServiceCategoryId, label: { ar: 'المخزن والوصفات', en: 'Stock & Recipes' } },
      { id: 'branches' as ServiceCategoryId, label: { ar: 'الفروع والتقارير', en: 'Branches & Reports' } },
    ],
  },
  workflow: {
    eyebrow: { ar: 'خطوات البدء', en: 'ONBOARDING' },
    title: { ar: 'انطلق بنظامك خلال 3 خطوات بسيطة', en: 'Go Live in 3 Simple Steps' },
    steps: [
      {
        num: '01',
        title: { ar: 'تجهيز المنيو والأسعار', en: 'Setup Menu & Pricing' },
        text: {
          ar: 'استيراد الأصناف والتصنيفات والوصفات وربط حتى 4 مستويات أسعار حسب الفرع.',
          en: 'Import items, categories, and recipes, and configure up to 4 price tiers per branch.',
        },
      },
      {
        num: '02',
        title: { ar: 'ربط الطابعات والصالة', en: 'Connect Printers & Tables' },
        text: {
          ar: 'تعريف سكاشن الصالة والطاولات وتوجيه طابعات المطبخ والبار والريسيت مرة واحدة.',
          en: 'Configure dining sections, tables, and route kitchen/bar/receipt printers once.',
        },
      },
      {
        num: '03',
        title: { ar: 'البيع والمتابعة اللحظية', en: 'Sell & Track Live' },
        text: {
          ar: 'تشغيل الكاشير والديسباتش ومراقبة المبيعات والأرباح والورديات من أي مكان.',
          en: 'Run cashier & dispatch smoothly and monitor sales, profits, and shifts anywhere.',
        },
      },
    ],
  },
  pricing: {
    eyebrow: { ar: 'باقات التركيب والتراخيص', en: 'LICENSING PLANS' },
    title: { ar: 'باقات مرنة للتركيب المحلي وإدارة الفروع', en: 'Flexible On-Premise & Multi-Branch Licensing' },
    monthly: { ar: 'ترخيص سنوي', en: 'Annual License' },
    annual: { ar: 'ترخيص دائم (مدى الحياة)', en: 'Lifetime License' },
    perMonth: { ar: '/ للفرع', en: '/ branch' },
    popularBadge: { ar: 'الأكثر طلباً', en: 'Most Popular' },
    selectPlan: { ar: 'اطلب هذه الباقة', en: 'Choose This Plan' },
  },
  demo: {
    eyebrow: { ar: 'احجز نسختك التجريبية', en: 'BOOK A LIVE DEMO' },
    title: { ar: 'جاهز تشوف النظام عملياً على منيو مطعمك؟', en: 'Ready to See Mabeeh Running on Your Menu?' },
    subtitle: {
      ar: 'سجّل بياناتك وسيتواصل معك فريقنا لترتيب عرض عملي مجاني وتجهيز نسخة تجريبية مناسبة لعدد فروعك.',
      en: 'Leave your details and our team will schedule a free live walkthrough tailored to your branches.',
    },
    fields: {
      name: { ar: 'الاسم الكامل', en: 'Full Name' },
      phone: { ar: 'رقم الموبايل / واتساب', en: 'Phone / WhatsApp' },
      business: { ar: 'اسم المطعم أو النشاط', en: 'Restaurant / Business Name' },
      branches: { ar: 'عدد الفروع', en: 'Number of Branches' },
      plan: { ar: 'الباقة المهتم بها', en: 'Interested Plan' },
      notes: { ar: 'ملاحظات إضافية (اختياري)', en: 'Additional Notes (Optional)' },
    },
    submit: { ar: 'إرسال طلب الديمو', en: 'Submit Demo Request' },
    submitting: { ar: 'جارٍ الإرسال...', en: 'Sending...' },
    successTitle: { ar: 'تم استلام طلبك بنجاح!', en: 'Demo Request Received!' },
    successText: {
      ar: 'شكراً لتواصلك مع فريق مبيع. يمكنك إرسال التفاصيل مباشرة عبر واتساب لتسريع التواصل.',
      en: 'Thank you for reaching out. You can also send your details directly via WhatsApp for instant response.',
    },
    whatsappBtn: { ar: 'إرسال عبر واتساب الآن', en: 'Send via WhatsApp Now' },
    anotherBtn: { ar: 'إرسال طلب آخر', en: 'Submit Another Request' },
  },
  footer: {
    rights: { ar: 'جميع الحقوق محفوظة لنظام مبيع لنقاط البيع', en: 'All rights reserved · Mabeeh POS' },
  },
};

export const SERVICES: ServiceItem[] = [
  {
    id: 'pos-fast',
    category: 'pos',
    icon: 'cart',
    title: { ar: 'كاشير سريع باللمس والباركود', en: 'Fast Touch & Barcode POS' },
    desc: {
      ar: 'شاشة بيع مصممة لسرعة الأداء مع دعم اختصارات الكيبورد (F2-F9)، تعليق الفواتير، الدفع النقدي والبطاقة والمختلط، والخصومات المحددة بصلاحيات.',
      en: 'High-speed checkout supporting shortcuts (F2-F9), held carts, cash/card/split tenders, and permission-guarded discounts.',
    },
    highlights: {
      ar: ['دعم التيك أواي والصالة والدليفري', 'تعليقات خاصة لكل صنف (بدون كاتشب...)', 'حساب تلقائي للضريبة والخدمة'],
      en: ['Takeaway, Dine-In & Delivery', 'Per-item kitchen notes', 'Auto tax & service charge rules'],
    },
  },
  {
    id: 'tables-sections',
    category: 'pos',
    icon: 'utensils',
    title: { ar: 'إدارة الصالة والسكاشن والطاولات', en: 'Dining Sections & Tables' },
    desc: {
      ar: 'تقسيم المطعم لسكاشن (الدور الأول، الجاردن، الباركينج) مع حالة فورية لكل طاولة وإرسال الإضافات الجديدة فقط للمطبخ دون تكرار.',
      en: 'Organize floor sections and tables with live busy/available status, sending only newly added items to kitchen.',
    },
    highlights: {
      ar: ['حالتان واضحتان: متاحة / مشغولة', 'طباعة الإضافات الجديدة فقط (Delta)', 'طباعة نسختين للفاتورة عند الحساب'],
      en: ['Live Available / Busy status', 'Delta-only kitchen printing', 'Dual receipt print on settlement'],
    },
  },
  {
    id: 'delivery-dispatch',
    category: 'delivery',
    icon: 'truck',
    title: { ar: 'الدليفري وشاشة توزيع الطيارين', en: 'Delivery & Driver Dispatch' },
    desc: {
      ar: 'بحث فوري برقم العميل، ربط العميل بمنطقة التوصيل والرسوم، ومتابعة الطيارين المتاحين وفي الخارج مع طباعة فاتورة عهدة الطيار.',
      en: 'Instant caller phone lookup, zone-based delivery fees, live driver availability lists, and settlement manifests.',
    },
    highlights: {
      ar: ['فصل الطيارين المتاحين عن في الخارج', 'عداد الأوردرات المفتوحة لكل طيار', 'توزيع متعدد وطباعة عهدة مجمّعة'],
      en: ['Available vs Out-on-delivery lists', 'Active order counter per driver', 'Multi-order driver manifest'],
    },
  },
  {
    id: 'kitchen-routing',
    category: 'kitchen',
    icon: 'printer',
    title: { ar: 'توجيه طابعات المطبخ والتجميع', en: 'Kitchen Printer Routing' },
    desc: {
      ar: 'تقسيم الفاتورة الواحدة تلقائياً على طابعات المشويات والبيتزا والبار، حسب المطبخ أو التصنيف أو الصنف، مع إيصال التجميع (Backup).',
      en: 'Automatically split one order across Grill, Pizza, and Bar printers by kitchen, category, or item, plus Backup Receipt.',
    },
    highlights: {
      ar: ['دعم طابعات الشبكة والويندوز', 'عنوان مخصص باسم كل مطبخ', 'معاينة رولات المطبخ قبل الطباعة'],
      en: ['Network IP & Windows printers', 'Custom kitchen station headers', 'Live thermal roll preview'],
    },
  },
  {
    id: 'recipes-stock',
    category: 'inventory',
    icon: 'layers',
    title: { ar: 'الوصفات (BOM) والمخزون والمشتريات', en: 'Recipes (BOM), Stock & Purchasing' },
    desc: {
      ar: 'ربط أصناف البيع بمكونات المخزن لخصم الخامات تلقائياً عند كل بيعة، مع أوامر الشراء، الاستلام الجزئي، الجرد، وحساب تكلفة الصنف.',
      en: 'Link menu items to raw stock ingredients for auto-deduction per sale, plus POs, partial receiving, and stock counts.',
    },
    highlights: {
      ar: ['سحب آلي للمكونات عند البيع', 'حساب هامش الربح الحقيقي لكل صنف', 'أوامر شراء ومرتجعات ومستحقات موردين'],
      en: ['Auto ingredient deduction', 'True item profit margins', 'POs, returns & supplier balances'],
    },
  },
  {
    id: 'hq-branches',
    category: 'branches',
    icon: 'gitbranch',
    title: { ar: 'المركز الرئيسي (HQ) وتعدد الفروع', en: 'HQ Multi-Branch & Price Tiers' },
    desc: {
      ar: 'إدارة مركزية للمنتجات والمستخدمين مع 4 مستويات أسعار (الساحل، التجمع...)، وسحب كل فرع لبياناته بضغطة زر للعمل أوفلاين باستقلالية.',
      en: 'Centralize catalog & users with 4 selling price tiers, while each branch pulls updates on demand and operates independently.',
    },
    highlights: {
      ar: ['4 مستويات أسعار لكل صنف', 'مزامنة آمنة بكود الفرع والمفتاح', 'استقلالية كاملة عند انقطاع الإنترنت'],
      en: ['4 price tiers per item', 'Secure branch code & sync key', 'Resilient independent branch DB'],
    },
  },
  {
    id: 'void-return',
    category: 'pos',
    icon: 'receipt',
    title: { ar: 'الإلغاء الجزئي والمرتجعات والورديات', en: 'Partial Void, Returns & Shifts' },
    desc: {
      ar: 'إلغاء صنف أو كمية محددة من الفاتورة أو مرتجع كامل مع رد المخزون، مع خيار العمل بنظام الورديات أو فتح وإغلاق يوم العمل.',
      en: 'Void specific item quantities or process full returns with stock restocking, supporting both Shifts and Daily-Close modes.',
    },
    highlights: {
      ar: ['إلغاء جزئي بالكمية (نصف كيلو...)', 'تقارير مستقلة للفويد والمرتجعات', 'فتح وإغلاق يوم العمل بترحيل التاريخ'],
      en: ['Quantity-level partial void', 'Dedicated void & return reports', 'Daily close with date rollover'],
    },
  },
  {
    id: 'reports-security',
    category: 'branches',
    icon: 'barChart',
    title: { ar: 'التقارير والأرباح وسجل العمليات', en: 'Reports, Profits & Audit Log' },
    desc: {
      ar: 'تقارير المبيعات، الأرباح، المخزون، أرصدة العملاء والموردين، وتصدير Excel وPDF وCSV بالعربي، مع صلاحيات دقيقة وسجل تدقيق شامل.',
      en: 'Sales, profit, stock, and balance reports with Arabic Excel/PDF/CSV export, granular RBAC permissions, and audit trail.',
    },
    highlights: {
      ar: ['تصدير CSV/Excel/PDF متوافق بالعربي', 'صلاحيات مخصصة لكل شاشة وإجراء', 'نسخ احتياطي مجدول واستعادة فورية'],
      en: ['Arabic-ready Excel/PDF/CSV export', 'Granular per-feature permissions', 'Scheduled backup & one-click restore'],
    },
  },
];

export const PRICING_PLANS: PricingPlan[] = [
  {
    id: 'starter',
    name: { ar: 'الباقة الأساسية', en: 'Starter' },
    tagline: { ar: 'تركيب محلي لفرع واحد (كافيه أو مطعم سريع)', en: 'On-premise setup for 1 cafe or QSR branch' },
    monthlyPrice: { ar: '6,500 ج.م / سنة', en: '$149 / yr' },
    annualPrice: { ar: '12,000 ج.م (دائم)', en: '$299 (Lifetime)' },
    features: {
      ar: [
        'تركيب محلي أوفلاين 100% في مقر المطعم',
        'نقطة بيع غير محدودة الفواتير',
        'إدارة الأصناف والتصنيفات والمخزون',
        'دعم الطابعات الحرارية ودرج الكاشير',
        'تدريب شامل عند التركيب + دعم فني',
      ],
      en: [
        '100% offline on-site installation',
        'Unlimited POS invoices',
        'Catalog, categories & inventory',
        'Thermal printer & cash drawer support',
        'On-site training + technical support',
      ],
    },
  },
  {
    id: 'pro',
    popular: true,
    name: { ar: 'باقة المطاعم الاحترافية', en: 'Restaurant Pro' },
    tagline: { ar: 'كل أدوات الصالة والمطبخ والدليفري والوصفات', en: 'Full dine-in, kitchen routing, delivery & BOM suite' },
    monthlyPrice: { ar: '10,500 ج.م / سنة', en: '$249 / yr' },
    annualPrice: { ar: '18,500 ج.م (دائم)', en: '$449 (Lifetime)' },
    features: {
      ar: [
        'كل مميزات الباقة الأساسية',
        'الصالة والسكاشن والطاولات (Delta Print)',
        'توجيه طابعات المطبخ والبار + Backup',
        'الدليفري ومناطق التوصيل وعهدة الطيارين',
        'الوصفات (BOM) وخصم المكونات الآلي',
      ],
      en: [
        'Everything in Starter',
        'Dining sections & tables (Delta print)',
        'Multi-kitchen printer routing + Backup',
        'Delivery zones & driver dispatch manifests',
        'Recipes (BOM) & auto ingredient deduction',
      ],
    },
  },
  {
    id: 'enterprise',
    name: { ar: 'باقة السلاسل والفروع (HQ)', en: 'Multi-Branch HQ' },
    tagline: { ar: 'سيرفر مركزي HQ + ربط فروع أوفلاين بأسعار متعددة', en: 'Central HQ server + offline branches with price tiers' },
    monthlyPrice: { ar: '16,000 ج.م / سنة', en: '$399 / yr' },
    annualPrice: { ar: '28,000 ج.م (دائم)', en: '$699 (Lifetime)' },
    features: {
      ar: [
        'كل مميزات باقة المطاعم الاحترافية',
        'سيرفر مركزي (HQ) ومزامنة الفروع',
        'حتى 4 مستويات أسعار مختلفة لكل فرع',
        'إدارة صلاحيات متقدمة وسجل تدقيق شامل',
        'نسخ احتياطي تلقائي ودعم أولوية قصوى',
      ],
      en: [
        'Everything in Restaurant Pro',
        'Central HQ server & branch pull sync',
        'Up to 4 price tiers per branch',
        'Granular RBAC & full audit trail',
        'Automated backups & priority support',
      ],
    },
  },
];
