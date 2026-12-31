import { Lang } from './content';

export interface IndustryItem {
  id: string;
  icon: 'utensils' | 'truck' | 'coffee' | 'store' | 'flame' | 'building';
  title: Record<Lang, string>;
  desc: Record<Lang, string>;
  tag: Record<Lang, string>;
}

export interface HardwareItem {
  title: Record<Lang, string>;
  desc: Record<Lang, string>;
  spec: Record<Lang, string>;
}

export interface FaqItem {
  q: Record<Lang, string>;
  a: Record<Lang, string>;
}

export const HERO_METRICS: { value: string; label: Record<Lang, string> }[] = [
  { value: '100%', label: { ar: 'تشغيل محلي أوفلاين بدون نت', en: 'Offline On-Premise Uptime' } },
  { value: '4', label: { ar: 'مستويات أسعار مختلفة لكل فرع', en: 'Price Tiers Per Branch' } },
  { value: '80mm / 58mm', label: { ar: 'دعم كامل للطابعات الحرارية', en: 'Thermal Printer Support' } },
  { value: 'On-Site', label: { ar: 'تركيب وتدريب في مقر العميل', en: 'On-Site Setup & Training' } },
];

export const INDUSTRIES: IndustryItem[] = [
  {
    id: 'dine-in',
    icon: 'utensils',
    tag: { ar: 'الأكثر استخداماً', en: 'Most Popular' },
    title: { ar: 'المطاعم الكاملة (صالة وطاولات)', en: 'Full-Service Dine-In Restaurants' },
    desc: {
      ar: 'إدارة السكاشن (الدور الأول، الجاردن، VIP) بحالة فورية للطاولات، وطباعة الإضافات الجديدة فقط للمطبخ، وطباعة نسختين للفاتورة للويتر والعميل.',
      en: 'Manage floor sections and tables with live status, delta-only kitchen printing for additions, and dual receipts on checkout.',
    },
  },
  {
    id: 'delivery',
    icon: 'truck',
    tag: { ar: 'ديسباتش متكامل', en: 'Full Dispatch' },
    title: { ar: 'مطاعم الدليفري والتيك أواي', en: 'Delivery & Takeaway Spots' },
    desc: {
      ar: 'بحث لحظي برقم تليفون العميل، ربط العميل بمنطقة التوصيل والرسوم، وشاشة توزيع تفصل الطيارين المتاحين عن في الخارج مع فاتورة عهدة مجمّعة.',
      en: 'Instant phone lookup, zone-based fees, and a live dispatch board separating available vs out drivers with settlement manifests.',
    },
  },
  {
    id: 'cafes',
    icon: 'coffee',
    tag: { ar: 'سرعة فائقة', en: 'Ultra Fast' },
    title: { ar: 'الكافيهات ومطاعم الوجبات السريعة', en: 'Cafes & Quick Service (QSR)' },
    desc: {
      ar: 'واجهة لمس سريعة مع اختصارات الكيبورد، تعليقات تحضير لكل مشروب أو ساندويتش، وتوجيه فوري لبار المشروبات الساخنة والباردة.',
      en: 'Fast touch UI with keyboard shortcuts, item-level prep notes, and instant routing to hot/cold bar printers.',
    },
  },
  {
    id: 'cloud-kitchens',
    icon: 'flame',
    tag: { ar: 'متعدد المطابخ', en: 'Multi-Kitchen' },
    title: { ar: 'المطابخ السحابية (Cloud Kitchens)', en: 'Cloud & Ghost Kitchens' },
    desc: {
      ar: 'توجيه كل صنف أو تصنيف لطابعة المطبخ الخاصة به مع تذكرة تجميع (Backup Receipt) للـ Expeditor ووقت التحضير المستهدف.',
      en: 'Route every category or item to its kitchen printer with an expeditor Backup Receipt and target prep minutes.',
    },
  },
  {
    id: 'retail',
    icon: 'store',
    tag: { ar: 'باركود ومخزون', en: 'Barcode & Stock' },
    title: { ar: 'المخابز والحلويات والسوبر ماركت', en: 'Bakeries, Sweets & Retail' },
    desc: {
      ar: 'دعم البيع بالباركود السريع، تعدد الباركود للصنف، طباعة ملصقات الباركود، متابعة الرصيد الافتتاحي، والتنبيه عند الحد الأدنى.',
      en: 'Quick barcode scanning, extra barcodes, barcode label printing, opening balances, and low-stock alerts.',
    },
  },
  {
    id: 'chains',
    icon: 'building',
    tag: { ar: 'إدارة مركزية HQ', en: 'HQ Central' },
    title: { ar: 'السلاسل والمطاعم متعددة الفروع', en: 'Multi-Branch Chains' },
    desc: {
      ar: 'سيرفر مركزي (HQ) لإدارة الأصناف والمستخدمين و4 مستويات أسعار، مع سحب كل فرع لبياناته بضغطة زر للعمل باستقلالية تامة.',
      en: 'Central HQ server for catalog, users, and 4 price tiers — each branch pulls updates on demand and runs offline.',
    },
  },
];

export const WHY_US: { title: Record<Lang, string>; problem: Record<Lang, string>; solution: Record<Lang, string> }[] = [
  {
    title: { ar: 'توقف عن القلق من عجز الدرج والتلاعب', en: 'Stop Cash Discrepancies & Leakage' },
    problem: {
      ar: 'صعوبة مراقبة الخصومات أو الإلغاءات والمرتجعات عند غيابك عن الفرع.',
      en: 'Hard to track unauthorized discounts, voids, or returns when away from the branch.',
    },
    solution: {
      ar: 'صلاحيات دقيقة لكل إجراء، إلزام إدخال سبب الفويد والمرتجع، وتقارير مستقلة وسجل تدقيق (Audit Log) يسجل كل حركة بالمستخدم والتوقيت.',
      en: 'Granular permissions per action, mandatory void/return reasons, dedicated reports, and a full user/timestamp audit trail.',
    },
  },
  {
    title: { ar: 'وداعاً لتأخير المطبخ وتكرار الطلبات', en: 'Eliminate Kitchen Delays & Duplicates' },
    problem: {
      ar: 'اختلاط طلبات المشويات والبيتزا والبار في تذكرة واحدة أو إعادة طباعة الطلب القديم عند الإضافة.',
      en: 'Mixed grill/pizza/bar tickets or reprinting already-sent items when guests add more.',
    },
    solution: {
      ar: 'توجيه ذكي لكل مطبخ بعنوانه المستقل، وطباعة الإضافات الجديدة فقط (Delta) على الطاولات، مع إيصال تجميع للتحقق قبل التسليم.',
      en: 'Smart per-kitchen routing with station headers, delta-only printing for table additions, and expeditor backup receipts.',
    },
  },
  {
    title: { ar: 'تحكم حقيقي في الهدر وتكلفة الصنف', en: 'True Food Cost & Waste Control' },
    problem: {
      ar: 'مبيعات قوية لكن صافي الربح غير واضح لأن سحب الخامات من المخزن يتم يدوياً.',
      en: 'High sales volume without clear net profit due to manual raw-material tracking.',
    },
    solution: {
      ar: 'نظام وصفات (BOM) يخصم الجرامات والعبوات تلقائياً من المخزن مع كل فاتورة ويحسب تكلفة الصنف وهامش الربح الفعلي لحظياً.',
      en: 'Recipe BOM deducts grams and packaging automatically per sale, calculating real item cost and profit margin instantly.',
    },
  },
];

export const HARDWARE_ITEMS: HardwareItem[] = [
  {
    title: { ar: 'طابعات الشبكة الحرارية (LAN / IP)', en: 'Network Thermal Printers (LAN/IP)' },
    desc: { ar: 'ربط مباشر عبر IP في المطبخ والبار بدون الحاجة لويندوز في كل محطة.', en: 'Direct IP printing to kitchen & bar stations.' },
    spec: { ar: '80mm / 58mm · ESC/POS', en: '80mm / 58mm · ESC/POS' },
  },
  {
    title: { ar: 'طابعات الويندوز والمحلية (USB)', en: 'Windows Local Printers (USB)' },
    desc: { ar: 'تعريف الطابعة مرة واحدة من الإعدادات والطباعة الصامتة الفورية للكاشير.', en: 'Configure once in settings for silent instant printing.' },
    spec: { ar: 'Windows Spooler + Raster AR', en: 'Windows Spooler + Raster AR' },
  },
  {
    title: { ar: 'درج الكاشير وقارئ الباركود', en: 'Cash Drawer & Barcode Scanner' },
    desc: { ar: 'فتح تلقائي للدرج عند الدفع النقدي، وإضافة سريعة للأصناف بالباركود.', en: 'Auto drawer kick on cash tender & rapid barcode scanning.' },
    spec: { ar: 'RJ11 Kick · 1D/2D USB', en: 'RJ11 Kick · 1D/2D USB' },
  },
  {
    title: { ar: 'أي جهاز كمبيوتر أو شاشة لمس', en: 'Any PC, Laptop, or Touch POS' },
    desc: { ar: 'واجهة ويب سريعة تعمل على شاشات اللمس أو اللابتوب مع اختصارات الكيبورد.', en: 'Responsive web UI for touchscreens & desktops with shortcuts.' },
    spec: { ar: 'F2–F9 Shortcuts · RTL/LTR', en: 'F2–F9 Shortcuts · RTL/LTR' },
  },
];

export const FAQS: FaqItem[] = [
  {
    q: { ar: 'هل النظام يعمل لو الإنترنت قطع في الفرع؟', en: 'Does the system work if branch internet goes down?' },
    a: {
      ar: 'نعم، في وضع الفروع (HQ / Branch) كل فرع يمتلك قاعدة بياناته المحلية المستقلة؛ يسحب الأصناف والأسعار من المركز الرئيسي ويعمل أوفلاين بالكامل دون توقف الكاشير.',
      en: 'Yes. In HQ/Branch mode, each branch runs on its own local database, pulling catalog & prices from HQ and selling seamlessly offline.',
    },
  },
  {
    q: { ar: 'هل أقدر أوصل أكتر من طابعة للمطابخ والبار؟', en: 'Can I connect multiple kitchen and bar printers?' },
    a: {
      ar: 'بالتأكيد. تقدر تضيف أي عدد من الطابعات وتختار التوجيه إما على مستوى المطبخ أو التصنيف أو الصنف نفسه، مع خيار طباعة إيصال تجميع (Backup Receipt) عند الكاشير.',
      en: 'Absolutely. Add unlimited printers and route by kitchen, category, or individual item, plus an optional expeditor backup receipt.',
    },
  },
  {
    q: { ar: 'هل أسعار الأصناف تقدر تختلف من فرع لفرع؟', en: 'Can menu prices differ across branches?' },
    a: {
      ar: 'نعم، النظام يدعم حتى 4 مستويات أسعار مختلفة لكل صنف، وتختار مستوى السعر الخاص بكل فرع (مثل الساحل، التجمع، وسط البلد) من إعدادات المركز الرئيسي.',
      en: 'Yes. Up to 4 price tiers per item are supported, with each branch assigned its own active price tier from HQ.',
    },
  },
  {
    q: { ar: 'هل التقارير بتصدر لملفات Excel بالعربي بشكل سليم؟', en: 'Do reports export cleanly to Excel in Arabic?' },
    a: {
      ar: 'نعم، جميع التقارير تدعم التصدير الفوري بصيغ Excel (.xlsx) وPDF وCSV بترميز UTF-8 BOM متوافق تماماً مع اللغة العربية.',
      en: 'Yes. All reports export directly to Excel (.xlsx), PDF, and UTF-8 BOM CSV with full Arabic support.',
    },
  },
  {
    q: { ar: 'كيف يتم حساب تكلفة الوجبات وسحب المكونات؟', en: 'How are meal costs and ingredient stock tracked?' },
    a: {
      ar: 'من خلال شاشة الوصفات (BOM) تربط كل صنف بيع بمكوناته المخزنية بالجرام أو القطعة؛ وعند كل فاتورة بيع يخصم النظام المكونات تلقائياً ويحسب لك صافي الربح.',
      en: 'Via the Recipes (BOM) screen, you link each menu item to raw ingredients; every sale auto-deducts stock and calculates real net profit.',
    },
  },
  {
    q: { ar: 'كم يستغرق تركيب النظام وتدريب الكاشير؟', en: 'How long does setup and staff training take?' },
    a: {
      ar: 'يمكن تجهيز المنيو والطابعات والسكاشن وتشغيل أول فرع في نفس اليوم، كما يوفر النظام استيراد جماعي للمنتجات من CSV لتوفير الوقت.',
      en: 'Menu, printers, and floor sections can go live the same day, with bulk CSV product import for fast onboarding.',
    },
  },
];
