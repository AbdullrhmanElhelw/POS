import { Check, Minus, Quote } from 'lucide-react';
import { Lang } from '../data/content';

interface ComparisonAndProofSectionProps {
  lang: Lang;
}

export function ComparisonAndProofSection({ lang }: ComparisonAndProofSectionProps) {
  const rows: { feature: Record<Lang, string>; mabeeh: Record<Lang, string>; cloud: Record<Lang, string> }[] = [
    {
      feature: { ar: 'البيع عند انقطاع الإنترنت', en: 'Selling When Internet Drops' },
      mabeeh: { ar: 'يعمل 100% أوفلاين محلياً بدون توقف', en: '100% Offline On-Site' },
      cloud: { ar: 'يتوقف أو يتعطل مع ضعف الشبكة', en: 'Stalls or slows down' },
    },
    {
      feature: { ar: 'سرعة الطباعة ودرج الكاشير', en: 'Thermal Print & Drawer Speed' },
      mabeeh: { ar: 'طباعة صامتة فورية بدون نوافذ متصفح', en: 'Instant silent print' },
      cloud: { ar: 'تعتمد على سرعة الاتصال والسيرفر', en: 'Depends on cloud latency' },
    },
    {
      feature: { ar: 'ملكية وأمان البيانات', en: 'Data Ownership & Privacy' },
      mabeeh: { ar: 'قاعدة بياناتك في مقر مطعمك + نسخ احتياطي', en: 'Hosted on-site + backups' },
      cloud: { ar: 'بياناتك بالكامل على سيرفر خارجي', en: 'External third-party only' },
    },
    {
      feature: { ar: 'توجيه طابعات المطبخ والـ Delta Print', en: 'Multi-Kitchen & Delta Routing' },
      mabeeh: { ar: 'مدمج بالكامل + إيصال تجميع (Backup)', en: 'Built-in + Backup Receipt' },
      cloud: { ar: 'غالباً إضافات مدفوعة منفصلة', en: 'Often paid add-ons' },
    },
  ];

  const stories = [
    {
      quote: {
        ar: '«بعد تركيب مبيع أوفلاين، مفيش ولا فاتورة وقفت وقت ضغط الجمعة، وتوجيه طابعات المشويات والبار شغال لوحده من غير غلطات.»',
        en: '“Since installing Mabeeh on-site, Friday rush never stalled once, and grill/bar kitchen routing runs error-free.”',
      },
      owner: { ar: 'أ. كريم محمود', en: 'Karim Mahmoud' },
      place: { ar: 'سلسلة مطاعم مشويات · القاهرة', en: 'Grill Chain · Cairo' },
    },
    {
      quote: {
        ar: '«شاشة الديسباتش فرقت معانا جداً؛ بقينا عارفين مين الطيار المتاح ومين بره ومعاه كام أوردر، وعهدة الطيار بتطلع بضغطة.»',
        en: '“The dispatch screen changed everything — we instantly see available vs out drivers and print manifests in one click.”',
      },
      owner: { ar: 'أ. حسام عبد الله', en: 'Hossam Abdullah' },
      place: { ar: 'مطعم بيتزا وكريب · الجيزة', en: 'Pizza & Crepe · Giza' },
    },
    {
      quote: {
        ar: '«ميزة الـ HQ والأسعار المتعددة خلتنا نتحكم في منيو فرع الساحل والتجمع من مكان واحد مع إن كل فرع شغال أوفلاين لوحده.»',
        en: '“HQ multi-tier pricing lets us manage our Sahel and Tagamoa branches from one place while each runs offline.”',
      },
      owner: { ar: 'م. طارق السعيد', en: 'Eng. Tarek Elsaid' },
      place: { ar: 'مجموعة كافيهات ومطاعم · 4 فروع', en: 'Cafe & Bistro Group · 4 Branches' },
    },
  ];

  return (
    <>
      <section id="comparison" className="scroll-mt-24 border-y border-[#E8DAC6] bg-[#FAF8F4] py-20">
        <div className="mx-auto max-w-5xl px-5 sm:px-8">
          <div className="text-center">
            <span className="text-xs font-extrabold tracking-widest text-[#F07863] uppercase">
              {lang === 'ar' ? 'المقارنة الحقيقية' : 'HEAD TO HEAD'}
            </span>
            <h2 className="mt-3 text-3xl font-black leading-snug text-[#202A44] sm:text-4xl">
              {lang === 'ar' ? 'ليه مبيع بالتركيب المحلي يتفوق على الأنظمة السحابية فقط؟' : 'Why On-Premise Mabeeh Outperforms Cloud-Only POS'}
            </h2>
          </div>

          <div className="brand-card mt-10 overflow-hidden rounded-3xl">
            <div className="overflow-x-auto">
              <table className="w-full text-start text-sm">
                <thead>
                  <tr className="border-b border-[#E8DAC6] bg-[#202A44] text-white">
                    <th className="px-5 py-4 text-start font-extrabold">{lang === 'ar' ? 'الميزة' : 'Capability'}</th>
                    <th className="px-5 py-4 text-start font-extrabold text-[#F07863]">{lang === 'ar' ? 'نظام مبيع (تركيب محلي)' : 'Mabeeh (On-Site)'}</th>
                    <th className="px-5 py-4 text-start font-bold text-slate-300">{lang === 'ar' ? 'أنظمة Cloud التقليدية' : 'Cloud-Only POS'}</th>
                  </tr>
                </thead>
                <tbody className="divide-y divide-slate-100 bg-white">
                  {rows.map((r, i) => (
                    <tr key={i}>
                      <td className="px-5 py-4 font-bold text-[#202A44]">{r.feature[lang]}</td>
                      <td className="px-5 py-4 font-bold text-emerald-700">
                        <span className="inline-flex items-center gap-1.5">
                          <Check className="h-4 w-4 shrink-0" />
                          {r.mabeeh[lang]}
                        </span>
                      </td>
                      <td className="px-5 py-4 text-slate-500">
                        <span className="inline-flex items-center gap-1.5">
                          <Minus className="h-4 w-4 shrink-0 text-slate-400" />
                          {r.cloud[lang]}
                        </span>
                      </td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          </div>
        </div>
      </section>

      <section id="testimonials" className="scroll-mt-24 py-20">
        <div className="mx-auto max-w-7xl px-5 sm:px-8">
          <div className="text-center">
            <span className="text-xs font-extrabold tracking-widest text-[#F07863] uppercase">
              {lang === 'ar' ? 'تجارب العملاء' : 'CLIENT RESULTS'}
            </span>
            <h2 className="mt-3 text-3xl font-black leading-snug text-[#202A44] sm:text-4xl">
              {lang === 'ar' ? 'نتائج ملموسة في المطاعم والكافيهات' : 'Real Results Across Restaurants & Cafes'}
            </h2>
          </div>

          <div className="mt-10 grid gap-6 md:grid-cols-3">
            {stories.map((s, idx) => (
              <blockquote key={idx} className="brand-card flex flex-col justify-between rounded-2xl p-6">
                <div>
                  <Quote className="h-7 w-7 text-[#F07863]/70" />
                  <p className="mt-4 text-sm leading-7 font-medium text-[#202A44]">{s.quote[lang]}</p>
                </div>
                <footer className="mt-6 border-t border-slate-100 pt-4">
                  <p className="text-sm font-black text-[#202A44]">{s.owner[lang]}</p>
                  <p className="text-xs font-semibold text-slate-500">{s.place[lang]}</p>
                </footer>
              </blockquote>
            ))}
          </div>
        </div>
      </section>

      <section className="mx-auto max-w-7xl px-5 pb-16 sm:px-8">
        <div className="rounded-3xl bg-[#202A44] px-6 py-12 text-center text-white shadow-xl sm:px-12">
          <h2 className="text-2xl font-black sm:text-3xl">
            {lang === 'ar'
              ? 'ابدأ تركيب نظام مبيع في مطعمك وخُد معاينة وتدريب مجاني'
              : 'Install Mabeeh On-Site With Free Setup & Staff Training'}
          </h2>
          <p className="mx-auto mt-3 max-w-2xl text-sm leading-7 text-[#F2E8D8]">
            {lang === 'ar'
              ? 'فريقنا يجهزلك المنيو والطابعات والسكاشن في المكان، لتبدأ البيع بثبات وأمان من أول يوم.'
              : 'Our team configures your menu, printers, and floor sections on-site so you sell smoothly from day one.'}
          </p>
          <div className="mt-7 flex flex-wrap justify-center gap-3">
            <a
              href="#demo"
              className="rounded-xl bg-[#F07863] px-6 py-3.5 text-sm font-extrabold text-white transition hover:bg-[#E2624C]"
            >
              {lang === 'ar' ? 'احجز معاينة الآن' : 'Book Your Demo Now'}
            </a>
          </div>
        </div>
      </section>
    </>
  );
}
