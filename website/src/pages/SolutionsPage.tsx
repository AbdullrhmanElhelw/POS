import { Link } from 'react-router-dom';
import { HardwareSection } from '../components/HardwareSection';
import { IndustriesSection } from '../components/IndustriesSection';
import { ServicesSection } from '../components/ServicesSection';
import { SpotlightSection } from '../components/SpotlightSection';
import { Lang } from '../data/content';

interface SolutionsPageProps {
  lang: Lang;
}

export function SolutionsPage({ lang }: SolutionsPageProps) {
  return (
    <div>
      <section className="hero-backdrop border-b border-[#E8DAC6] py-16">
        <div className="mx-auto max-w-5xl px-5 text-center sm:px-8">
          <span className="inline-flex rounded-full border border-[#E8DAC6] bg-white px-3.5 py-1 text-xs font-extrabold text-[#F07863]">
            {lang === 'ar' ? 'حلول مبيع المتكاملة' : 'MABEEH SOLUTIONS'}
          </span>
          <h1 className="mt-4 text-3xl font-black text-[#202A44] sm:text-5xl">
            {lang === 'ar' ? 'كل موديولات التشغيل لإدارة مطعمك وفروعك' : 'Every Operational Module for Your Restaurant & Branches'}
          </h1>
          <p className="mx-auto mt-4 max-w-2xl text-base leading-8 text-slate-600">
            {lang === 'ar'
              ? 'استكشف تفاصيل الكاشير، الصالة والطاولات، توجيه طابعات المطبخ، الديسباتش، الوصفات (BOM)، والربط المركزي HQ.'
              : 'Explore POS checkout, dine-in tables, kitchen printer routing, delivery dispatch, recipes (BOM), and HQ sync.'}
          </p>
          <div className="mt-7 flex justify-center gap-3">
            <Link to="/contact" className="rounded-xl bg-[#F07863] px-6 py-3 text-sm font-extrabold text-white hover:bg-[#E2624C]">
              {lang === 'ar' ? 'احجز معاينة وتركيب تجريبي' : 'Book On-Site Demo'}
            </Link>
          </div>
        </div>
      </section>

      <SpotlightSection lang={lang} />
      <ServicesSection lang={lang} />
      <IndustriesSection lang={lang} />
      <HardwareSection lang={lang} />
    </div>
  );
}
