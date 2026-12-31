import { Check } from 'lucide-react';
import { useState } from 'react';
import { COPY, Lang, PRICING_PLANS } from '../data/content';

interface PricingSectionProps {
  lang: Lang;
  onSelectPlan: (planName: string) => void;
}

export function PricingSection({ lang, onSelectPlan }: PricingSectionProps) {
  const [annual, setAnnual] = useState(true);

  return (
    <section id="pricing" className="mx-auto max-w-7xl scroll-mt-24 px-5 py-20 sm:px-8">
      <div className="mx-auto max-w-2xl text-center">
        <span className="text-xs font-extrabold tracking-widest text-[#F07863] uppercase">
          {COPY.pricing.eyebrow[lang]}
        </span>
        <h2 className="mt-3 text-3xl font-black leading-snug text-[#202A44] sm:text-4xl">
          {COPY.pricing.title[lang]}
        </h2>

        <div className="mt-7 inline-flex rounded-full border border-[#E8DAC6] bg-white p-1">
          <button
            type="button"
            onClick={() => setAnnual(false)}
            className={`rounded-full px-4 py-1.5 text-xs font-bold transition ${
              !annual ? 'bg-[#202A44] text-white' : 'text-slate-600 hover:text-[#202A44]'
            }`}
          >
            {COPY.pricing.monthly[lang]}
          </button>
          <button
            type="button"
            onClick={() => setAnnual(true)}
            className={`rounded-full px-4 py-1.5 text-xs font-bold transition ${
              annual ? 'bg-[#F07863] text-white' : 'text-slate-600 hover:text-[#202A44]'
            }`}
          >
            {COPY.pricing.annual[lang]}
          </button>
        </div>
      </div>

      <div className="mt-12 grid gap-6 lg:grid-cols-3">
        {PRICING_PLANS.map((plan) => (
          <div
            key={plan.id}
            className={`relative flex flex-col justify-between rounded-3xl p-7 transition ${
              plan.popular
                ? 'border-2 border-[#F07863] bg-white shadow-xl shadow-[#202A44]/10'
                : 'brand-card'
            }`}
          >
            {plan.popular && (
              <span className="absolute -top-3.5 start-6 rounded-full bg-[#F07863] px-3.5 py-1 text-[11px] font-black text-white">
                {COPY.pricing.popularBadge[lang]}
              </span>
            )}

            <div>
              <h3 className="text-xl font-black text-[#202A44]">{plan.name[lang]}</h3>
              <p className="mt-2 text-xs leading-6 text-slate-500">{plan.tagline[lang]}</p>

              <div className="mt-6 flex items-baseline gap-1.5">
                <span className="text-3xl font-black text-[#202A44] tabular-nums">
                  {annual ? plan.annualPrice[lang] : plan.monthlyPrice[lang]}
                </span>
                <span className="text-xs font-semibold text-slate-500">{COPY.pricing.perMonth[lang]}</span>
              </div>

              <ul className="mt-6 space-y-3 border-t border-slate-100 pt-6">
                {plan.features[lang].map((feat, i) => (
                  <li key={i} className="flex items-start gap-2.5 text-sm font-medium text-slate-700">
                    <Check className="mt-0.5 h-4 w-4 shrink-0 text-[#F07863]" />
                    <span>{feat}</span>
                  </li>
                ))}
              </ul>
            </div>

            <a
              href="#demo"
              onClick={() => onSelectPlan(plan.name[lang])}
              className={`mt-8 block rounded-xl py-3 text-center text-sm font-extrabold transition ${
                plan.popular
                  ? 'bg-[#F07863] text-white hover:bg-[#E2624C]'
                  : 'border border-[#E8DAC6] bg-[#FAF9F6] text-[#202A44] hover:bg-[#F2E8D8]'
              }`}
            >
              {COPY.pricing.selectPlan[lang]}
            </a>
          </div>
        ))}
      </div>
    </section>
  );
}
