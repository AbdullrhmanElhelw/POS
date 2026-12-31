import { CheckCircle2, HardDrive, ShieldCheck, Users } from 'lucide-react';
import { Link } from 'react-router-dom';
import { WorkflowSection } from '../components/WorkflowSection';
import { Lang, WHATSAPP_NUMBER } from '../data/content';

interface AboutPageProps {
  lang: Lang;
}

export function AboutPage({ lang }: AboutPageProps) {
  const pillars = [
    {
      icon: HardDrive,
      title: { ar: 'تركيب محلي أوفلاين في مقر العميل', en: 'On-Site Offline Installation' },
      desc: {
        ar: 'نأتي إليك ونقوم بتثبيت النظام على أجهزتك وربط الطابعات ودرج الكاشير والشبكة الداخلية لتعمل بأقصى سرعة بدون اعتماد على الإنترنت.',
        en: 'We install the system directly on your local hardware, connect printers, cash drawers, and LAN so your store never stops.',
      },
    },
    {
      icon: Users,
      title: { ar: 'تدريب عملي للكاشير والمديرين', en: 'Hands-On Staff Training' },
      desc: {
        ar: 'ندرب فريق الكاشير والمطبخ والديسباتش على الدورة الكاملة من استلام الطلب وحتى تقفيل الوردية أو اليوم.',
        en: 'We train your cashiers, kitchen staff, and dispatchers on the full operational workflow.',
      },
    },
    {
      icon: ShieldCheck,
      title: { ar: 'أمان البيانات والنسخ الاحتياطي', en: 'Data Ownership & Backups' },
      desc: {
        ar: 'بيانات مبيعاتك ومخزونك محفوظة في مكانك مع نسخ احتياطي تلقائي مجدول وإمكانية استعادة فورية بضغطة زر.',
        en: 'Your sales and inventory stay on-site with automated scheduled backups and one-click restore.',
      },
    },
  ];

  return (
    <div>
      <section className="hero-backdrop border-b border-[#E8DAC6] py-16">
        <div className="mx-auto max-w-5xl px-5 text-center sm:px-8">
          <span className="inline-flex rounded-full border border-[#E8DAC6] bg-white px-3.5 py-1 text-xs font-extrabold text-[#F07863]">
            {lang === 'ar' ? 'عن نظام مبيع' : 'ABOUT MABEEH'}
          </span>
          <h1 className="mt-4 text-3xl font-black leading-snug text-[#202A44] sm:text-5xl">
            {lang === 'ar'
              ? 'شريكك التقني في تشغيل وتطوير مطعمك بأمان كامل'
              : 'Your Technology Partner for Reliable Restaurant Operations'}
          </h1>
          <p className="mx-auto mt-5 max-w-2xl text-base leading-8 text-slate-600">
            {lang === 'ar'
              ? 'تم تطوير نظام مبيع ليجمع بين قوة الأنظمة المحاسبية والإدارية وسهولة التشغيل اليومي في المطاعم والكافيهات المصرية، مع تركيز كامل على الاستقرار الأوفلاين والسرعة.'
              : 'Mabeeh is built to combine enterprise accounting & inventory control with effortless daily restaurant speed and offline reliability.'}
          </p>
        </div>
      </section>

      <section className="mx-auto max-w-7xl px-5 py-16 sm:px-8">
        <div className="grid gap-6 md:grid-cols-3">
          {pillars.map((p, i) => {
            const Icon = p.icon;
            return (
              <div key={i} className="brand-card rounded-2xl p-6">
                <span className="flex h-11 w-11 items-center justify-center rounded-xl bg-[#9CC7DB]/30 text-[#202A44]">
                  <Icon className="h-5 w-5" />
                </span>
                <h2 className="mt-4 text-lg font-black text-[#202A44]">{p.title[lang]}</h2>
                <p className="mt-2.5 text-sm leading-7 text-slate-600">{p.desc[lang]}</p>
              </div>
            );
          })}
        </div>

        <div className="brand-card mt-10 flex flex-col items-center justify-between gap-6 rounded-3xl p-8 md:flex-row">
          <div className="space-y-2">
            <h3 className="text-xl font-black text-[#202A44]">
              {lang === 'ar' ? 'جاهز للمعاينة في مقر مطعمك؟' : 'Ready for an on-site visit?'}
            </h3>
            <p className="flex items-center gap-2 text-sm text-slate-600">
              <CheckCircle2 className="h-4 w-4 text-[#F07863]" />
              {lang === 'ar' ? 'تغطية شاملة للقاهرة والجيزة والإسكندرية وجميع المحافظات.' : 'Coverage across Cairo, Giza, Alexandria, and all governorates.'}
            </p>
          </div>
          <div className="flex flex-wrap gap-3">
            <Link to="/contact" className="rounded-xl bg-[#F07863] px-5 py-3 text-sm font-extrabold text-white hover:bg-[#E2624C]">
              {lang === 'ar' ? 'اطلب ديمو الآن' : 'Request Demo'}
            </Link>
            <a
              href={`https://wa.me/${WHATSAPP_NUMBER}`}
              target="_blank"
              rel="noreferrer"
              className="rounded-xl border border-[#E8DAC6] bg-white px-5 py-3 text-sm font-bold text-[#202A44] hover:bg-[#F2E8D8]"
            >
              {lang === 'ar' ? 'تواصل واتساب' : 'WhatsApp'}
            </a>
          </div>
        </div>
      </section>

      <WorkflowSection lang={lang} />
    </div>
  );
}
