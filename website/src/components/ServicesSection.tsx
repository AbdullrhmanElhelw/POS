import {
  BarChart3,
  Check,
  GitBranch,
  Layers,
  Printer,
  Receipt,
  ShieldCheck,
  ShoppingCart,
  Truck,
  UtensilsCrossed,
} from 'lucide-react';
import { useState } from 'react';
import { COPY, Lang, ServiceCategoryId, ServiceItem, SERVICES } from '../data/content';

interface ServicesSectionProps {
  lang: Lang;
}

function ServiceIcon({ name }: { name: ServiceItem['icon'] }) {
  const cls = 'h-5 w-5';
  switch (name) {
    case 'cart':
      return <ShoppingCart className={cls} />;
    case 'utensils':
      return <UtensilsCrossed className={cls} />;
    case 'truck':
      return <Truck className={cls} />;
    case 'printer':
      return <Printer className={cls} />;
    case 'layers':
      return <Layers className={cls} />;
    case 'gitbranch':
      return <GitBranch className={cls} />;
    case 'shield':
      return <ShieldCheck className={cls} />;
    case 'barChart':
      return <BarChart3 className={cls} />;
    case 'receipt':
      return <Receipt className={cls} />;
  }
}

export function ServicesSection({ lang }: ServicesSectionProps) {
  const [activeTab, setActiveTab] = useState<ServiceCategoryId>('all');

  const items = activeTab === 'all' ? SERVICES : SERVICES.filter((s) => s.category === activeTab);

  return (
    <section id="services" className="mx-auto max-w-7xl scroll-mt-24 px-5 py-20 sm:px-8">
      <div className="mx-auto max-w-3xl text-center">
        <span className="text-xs font-extrabold tracking-widest text-[#F07863] uppercase">
          {COPY.services.eyebrow[lang]}
        </span>
        <h2 className="mt-3 text-3xl font-black leading-snug text-[#202A44] sm:text-4xl">
          {COPY.services.title[lang]}
        </h2>
        <div className="mx-auto mt-4 h-1 w-12 rounded-full bg-[#F07863]" aria-hidden="true" />
        <p className="mt-4 text-base text-slate-600">{COPY.services.subtitle[lang]}</p>
      </div>

      <div className="mt-10 flex flex-wrap justify-center gap-2">
        {COPY.services.tabs.map((tab) => {
          const active = activeTab === tab.id;
          return (
            <button
              key={tab.id}
              type="button"
              onClick={() => setActiveTab(tab.id)}
              className={`rounded-full px-4 py-2 text-xs font-bold transition sm:text-sm ${
                active
                  ? 'bg-[#202A44] text-white shadow-sm'
                  : 'border border-[#E8DAC6] bg-white text-[#202A44] hover:bg-[#F2E8D8]/60'
              }`}
            >
              {tab.label[lang]}
            </button>
          );
        })}
      </div>

      <div className="mt-10 grid gap-6 md:grid-cols-2 lg:grid-cols-3">
        {items.map((service) => (
          <article
            key={service.id}
            className="brand-card group flex flex-col justify-between rounded-2xl p-6 transition hover:-translate-y-1 hover:border-[#F07863]/60"
          >
            <div>
              <div className="flex h-11 w-11 items-center justify-center rounded-xl bg-[#9CC7DB]/30 text-[#202A44] transition group-hover:bg-[#F07863] group-hover:text-white">
                <ServiceIcon name={service.icon} />
              </div>
              <h3 className="mt-5 text-lg font-extrabold text-[#202A44]">{service.title[lang]}</h3>
              <p className="mt-2.5 text-sm leading-7 text-slate-600">{service.desc[lang]}</p>
            </div>

            <ul className="mt-5 space-y-2 border-t border-slate-100 pt-4">
              {service.highlights[lang].map((hl, i) => (
                <li key={i} className="flex items-center gap-2 text-xs font-semibold text-[#202A44]">
                  <Check className="h-3.5 w-3.5 shrink-0 text-[#F07863]" />
                  <span>{hl}</span>
                </li>
              ))}
            </ul>
          </article>
        ))}
      </div>
    </section>
  );
}
