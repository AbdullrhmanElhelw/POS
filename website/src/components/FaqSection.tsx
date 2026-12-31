import { ChevronDown } from 'lucide-react';
import { useState } from 'react';
import { Lang } from '../data/content';
import { FAQS } from '../data/extraContent';

interface FaqSectionProps {
  lang: Lang;
}

export function FaqSection({ lang }: FaqSectionProps) {
  const [openIndex, setOpenIndex] = useState<number | null>(0);

  return (
    <section id="faq" className="scroll-mt-24 py-20">
      <div className="mx-auto max-w-4xl px-5 sm:px-8">
        <div className="text-center">
          <span className="text-xs font-extrabold tracking-widest text-[#F07863] uppercase">
            {lang === 'ar' ? 'الأسئلة الشائعة' : 'FAQ'}
          </span>
          <h2 className="mt-3 text-3xl font-black leading-snug text-[#202A44] sm:text-4xl">
            {lang === 'ar' ? 'إجابات واضحة قبل ما تبدأ' : 'Common Questions Answered'}
          </h2>
        </div>

        <div className="mt-10 space-y-3">
          {FAQS.map((item, idx) => {
            const isOpen = openIndex === idx;
            return (
              <div key={idx} className="brand-card overflow-hidden rounded-2xl">
                <button
                  type="button"
                  onClick={() => setOpenIndex(isOpen ? null : idx)}
                  className="flex w-full items-center justify-between gap-4 px-6 py-4 text-start font-extrabold text-[#202A44]"
                >
                  <span className="text-sm sm:text-base">{item.q[lang]}</span>
                  <ChevronDown
                    className={`h-5 w-5 shrink-0 text-[#F07863] transition-transform ${isOpen ? 'rotate-180' : ''}`}
                  />
                </button>
                {isOpen && (
                  <div className="border-t border-slate-100 px-6 py-4 text-sm leading-7 text-slate-600">
                    {item.a[lang]}
                  </div>
                )}
              </div>
            );
          })}
        </div>
      </div>
    </section>
  );
}
