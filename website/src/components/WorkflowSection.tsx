import { COPY, Lang } from '../data/content';

interface WorkflowSectionProps {
  lang: Lang;
}

export function WorkflowSection({ lang }: WorkflowSectionProps) {
  return (
    <section id="workflow" className="scroll-mt-24 border-y border-[#E8DAC6] bg-[#FAF8F4] py-20">
      <div className="mx-auto max-w-7xl px-5 sm:px-8">
        <div className="mx-auto max-w-2xl text-center">
          <span className="text-xs font-extrabold tracking-widest text-[#F07863] uppercase">
            {COPY.workflow.eyebrow[lang]}
          </span>
          <h2 className="mt-3 text-3xl font-black leading-snug text-[#202A44] sm:text-4xl">
            {COPY.workflow.title[lang]}
          </h2>
        </div>

        <div className="mt-12 grid gap-6 md:grid-cols-3">
          {COPY.workflow.steps.map((step) => (
            <div key={step.num} className="brand-card rounded-2xl p-6">
              <span className="inline-flex h-11 w-11 items-center justify-center rounded-xl bg-[#F2E8D8] text-sm font-black text-[#202A44] tabular-nums">
                {step.num}
              </span>
              <h3 className="mt-5 text-lg font-extrabold text-[#202A44]">{step.title[lang]}</h3>
              <p className="mt-2.5 text-sm leading-7 text-slate-600">{step.text[lang]}</p>
            </div>
          ))}
        </div>
      </div>
    </section>
  );
}
