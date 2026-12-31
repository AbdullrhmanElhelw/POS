import { CheckCircle2, ShieldAlert } from 'lucide-react';
import { Lang } from '../data/content';
import { WHY_US } from '../data/extraContent';

interface WhyUsSectionProps {
  lang: Lang;
}

export function WhyUsSection({ lang }: WhyUsSectionProps) {
  return (
    <section id="why-us" className="scroll-mt-24 py-20">
      <div className="mx-auto max-w-7xl px-5 sm:px-8">
        <div className="mx-auto max-w-3xl text-center">
          <span className="text-xs font-extrabold tracking-widest text-[#F07863] uppercase">
            {lang === 'ar' ? 'لماذا مبيع؟' : 'WHY MABEEH'}
          </span>
          <h2 className="mt-3 text-3xl font-black leading-snug text-[#202A44] sm:text-4xl">
            {lang === 'ar' ? 'حلول عملية لأكبر 3 مشاكل بتواجه أصحاب المطاعم' : 'Built to Solve the 3 Biggest Restaurant Pain Points'}
          </h2>
          <div className="mx-auto mt-4 h-1 w-12 rounded-full bg-[#F07863]" aria-hidden="true" />
        </div>

        <div className="mt-12 grid gap-6 lg:grid-cols-3">
          {WHY_US.map((card, idx) => (
            <article key={idx} className="brand-card flex flex-col justify-between rounded-2xl p-6">
              <div>
                <h3 className="text-lg font-black text-[#202A44]">{card.title[lang]}</h3>
                <div className="mt-4 rounded-xl border border-red-100 bg-red-50/70 p-3.5">
                  <div className="flex items-center gap-2 text-xs font-bold text-red-700">
                    <ShieldAlert className="h-4 w-4 shrink-0" />
                    <span>{lang === 'ar' ? 'التحدي:' : 'The Problem:'}</span>
                  </div>
                  <p className="mt-1.5 text-xs leading-6 text-red-900/80">{card.problem[lang]}</p>
                </div>

                <div className="mt-3 rounded-xl border border-emerald-100 bg-emerald-50/70 p-3.5">
                  <div className="flex items-center gap-2 text-xs font-bold text-emerald-700">
                    <CheckCircle2 className="h-4 w-4 shrink-0" />
                    <span>{lang === 'ar' ? 'الحل في مبيع:' : 'Mabeeh Solution:'}</span>
                  </div>
                  <p className="mt-1.5 text-xs leading-6 text-emerald-950/85">{card.solution[lang]}</p>
                </div>
              </div>
            </article>
          ))}
        </div>
      </div>
    </section>
  );
}
