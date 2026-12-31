import { Building2, Coffee, Flame, Store, Truck, UtensilsCrossed } from 'lucide-react';
import { Lang } from '../data/content';
import { INDUSTRIES, IndustryItem } from '../data/extraContent';

interface IndustriesSectionProps {
  lang: Lang;
}

function IndustryIcon({ name }: { name: IndustryItem['icon'] }) {
  const cls = 'h-5 w-5';
  switch (name) {
    case 'utensils':
      return <UtensilsCrossed className={cls} />;
    case 'truck':
      return <Truck className={cls} />;
    case 'coffee':
      return <Coffee className={cls} />;
    case 'flame':
      return <Flame className={cls} />;
    case 'store':
      return <Store className={cls} />;
    case 'building':
      return <Building2 className={cls} />;
  }
}

export function IndustriesSection({ lang }: IndustriesSectionProps) {
  return (
    <section id="industries" className="scroll-mt-24 border-b border-[#E8DAC6] bg-white py-20">
      <div className="mx-auto max-w-7xl px-5 sm:px-8">
        <div className="mx-auto max-w-3xl text-center">
          <span className="text-xs font-extrabold tracking-widest text-[#F07863] uppercase">
            {lang === 'ar' ? 'قطاعات الأعمال' : 'WHO IT IS FOR'}
          </span>
          <h2 className="mt-3 text-3xl font-black leading-snug text-[#202A44] sm:text-4xl">
            {lang === 'ar' ? 'مصمم خصيصاً ليناسب طبيعة مطعمك أو نشاطك في مصر' : 'Tailored for Every F&B & Retail Format'}
          </h2>
          <div className="mx-auto mt-4 h-1 w-12 rounded-full bg-[#F07863]" aria-hidden="true" />
        </div>

        <div className="mt-12 grid gap-6 md:grid-cols-2 lg:grid-cols-3">
          {INDUSTRIES.map((item) => (
            <article
              key={item.id}
              className="rounded-2xl border border-[#E8DAC6] bg-[#FAF9F6] p-6 transition hover:-translate-y-1 hover:border-[#F07863]/60 hover:bg-white hover:shadow-lg"
            >
              <div className="flex items-center justify-between gap-3">
                <span className="flex h-11 w-11 items-center justify-center rounded-xl bg-[#202A44] text-white">
                  <IndustryIcon name={item.icon} />
                </span>
                <span className="rounded-full bg-[#F2E8D8] px-3 py-1 text-[11px] font-bold text-[#202A44]">
                  {item.tag[lang]}
                </span>
              </div>
              <h3 className="mt-5 text-lg font-extrabold text-[#202A44]">{item.title[lang]}</h3>
              <p className="mt-2.5 text-sm leading-7 text-slate-600">{item.desc[lang]}</p>
            </article>
          ))}
        </div>
      </div>
    </section>
  );
}
