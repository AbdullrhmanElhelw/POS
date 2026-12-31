import { Cpu, Monitor, Printer, ScanBarcode } from 'lucide-react';
import { Lang } from '../data/content';
import { HARDWARE_ITEMS } from '../data/extraContent';

interface HardwareSectionProps {
  lang: Lang;
}

export function HardwareSection({ lang }: HardwareSectionProps) {
  const icons = [Printer, Cpu, ScanBarcode, Monitor];

  return (
    <section id="hardware" className="scroll-mt-24 border-y border-[#E8DAC6] bg-white py-20">
      <div className="mx-auto max-w-7xl px-5 sm:px-8">
        <div className="grid items-center gap-12 lg:grid-cols-12">
          <div className="lg:col-span-5">
            <span className="text-xs font-extrabold tracking-widest text-[#F07863] uppercase">
              {lang === 'ar' ? 'التوافق مع الأجهزة' : 'HARDWARE READY'}
            </span>
            <h2 className="mt-3 text-3xl font-black leading-snug text-[#202A44] sm:text-4xl">
              {lang === 'ar' ? 'يعمل مع طابعاتك وأجهزتك الحالية بدون تعقيد' : 'Works Seamlessly With Your Existing Printers & POS Hardware'}
            </h2>
            <p className="mt-4 text-base leading-8 text-slate-600">
              {lang === 'ar'
                ? 'اربط طابعات الفواتير والمطابخ مرة واحدة وقت التركيب، لتعمل الطباعة الصامتة ودرج الكاشير والباركود تلقائياً بدون أي نوافذ إضافية أمام الكاشير.'
                : 'Configure receipt and kitchen printers once at setup for silent auto-printing, cash drawer kick, and barcode scanning.'}
            </p>
          </div>

          <div className="grid gap-4 sm:grid-cols-2 lg:col-span-7">
            {HARDWARE_ITEMS.map((item, idx) => {
              const Icon = icons[idx % icons.length];
              return (
                <div key={idx} className="rounded-2xl border border-[#E8DAC6] bg-[#FAF9F6] p-5">
                  <div className="flex items-center justify-between gap-2">
                    <span className="flex h-10 w-10 items-center justify-center rounded-xl bg-[#9CC7DB]/35 text-[#202A44]">
                      <Icon className="h-5 w-5" />
                    </span>
                    <span dir="ltr" className="rounded-full bg-white px-2.5 py-1 text-[11px] font-bold text-[#4D8CA7] border border-[#E8DAC6]">
                      {item.spec[lang]}
                    </span>
                  </div>
                  <h3 className="mt-4 text-base font-extrabold text-[#202A44]">{item.title[lang]}</h3>
                  <p className="mt-2 text-xs leading-6 text-slate-600">{item.desc[lang]}</p>
                </div>
              );
            })}
          </div>
        </div>
      </div>
    </section>
  );
}
