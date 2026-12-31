import { ArrowLeft, ArrowRight, CheckCircle2, ChefHat, LayoutGrid, Receipt, Truck } from 'lucide-react';
import { useState } from 'react';
import { COPY, Lang } from '../data/content';
import { HERO_METRICS } from '../data/extraContent';
import { BrandMark } from './BrandMark';

interface HeroProps {
  lang: Lang;
}

type PreviewTab = 'pos' | 'dispatch' | 'kitchen';

export function Hero({ lang }: HeroProps) {
  const [previewTab, setPreviewTab] = useState<PreviewTab>('pos');
  const Arrow = lang === 'ar' ? ArrowLeft : ArrowRight;

  return (
    <section id="hero" className="hero-backdrop relative overflow-hidden border-b border-[#E8DAC6]">
      <div className="mx-auto max-w-7xl px-5 pb-12 pt-12 sm:px-8 lg:pb-16 lg:pt-16">
        <div className="grid items-center gap-12 lg:grid-cols-12">
          <div className="lg:col-span-6">
            <span className="inline-flex items-center gap-2 rounded-full border border-[#E8DAC6] bg-white/85 px-3.5 py-1.5 text-xs font-bold text-[#202A44]">
              <span className="h-2 w-2 rounded-full bg-[#F07863]" />
              {COPY.hero.badge[lang]}
            </span>

            <h1 className="mt-6 text-3xl font-black leading-[1.3] tracking-tight text-[#202A44] sm:text-5xl">
              {COPY.hero.title[lang]}
            </h1>

            <p className="mt-5 text-base leading-8 text-slate-600 sm:text-lg">
              {COPY.hero.subtitle[lang]}
            </p>

            <div className="mt-8 flex flex-wrap items-center gap-3">
              <a
                href="#demo"
                className="inline-flex w-full items-center justify-center gap-2 rounded-xl bg-[#F07863] px-6 py-3.5 text-sm font-extrabold text-white shadow-md shadow-[#F07863]/20 transition hover:bg-[#E2624C] sm:w-auto"
              >
                <span>{COPY.hero.primaryCta[lang]}</span>
                <Arrow className="h-4 w-4" />
              </a>
              <a
                href="#services"
                className="inline-flex w-full items-center justify-center gap-2 rounded-xl border border-[#E8DAC6] bg-white px-6 py-3.5 text-sm font-bold text-[#202A44] transition hover:bg-[#F2E8D8]/60 sm:w-auto"
              >
                {COPY.hero.secondaryCta[lang]}
              </a>
            </div>

            <div className="mt-9 grid grid-cols-1 gap-3 sm:grid-cols-2">
              {COPY.hero.trust.map((item, idx) => (
                <div key={idx} className="flex items-center gap-2.5 text-sm font-medium text-[#202A44]">
                  <CheckCircle2 className="h-4 w-4 shrink-0 text-[#4D8CA7]" />
                  <span>{item[lang]}</span>
                </div>
              ))}
            </div>
          </div>

          <div className="relative isolate lg:col-span-6">
            <div className="absolute -inset-x-3 bottom-6 top-6 -z-10 rounded-[45%] bg-[#9CC7DB]/35 sm:-inset-x-6" aria-hidden="true" />
            <div className="absolute -bottom-2 start-3 -z-10 h-28 w-40 rounded-full bg-[#F2E8D8]" aria-hidden="true" />

            <div className="brand-card rounded-3xl p-5 sm:p-6">
              <div className="flex flex-wrap items-center justify-between gap-3 border-b border-slate-100 pb-4">
                <BrandMark lang={lang} compact />
                <div className="flex rounded-xl border border-[#E8DAC6] bg-[#FAF9F6] p-1">
                  {([
                    ['pos', lang === 'ar' ? 'الكاشير' : 'POS'],
                    ['dispatch', lang === 'ar' ? 'الديسباتش' : 'Dispatch'],
                    ['kitchen', lang === 'ar' ? 'المطبخ' : 'Kitchen'],
                  ] as const).map(([key, label]) => (
                    <button
                      key={key}
                      type="button"
                      onClick={() => setPreviewTab(key)}
                      className={`rounded-lg px-2.5 py-1 text-[11px] font-bold transition ${
                        previewTab === key ? 'bg-[#202A44] text-white' : 'text-slate-600 hover:text-[#202A44]'
                      }`}
                    >
                      {label}
                    </button>
                  ))}
                </div>
              </div>

              {previewTab === 'pos' && (
                <div className="mt-5 space-y-4">
                  <div className="grid grid-cols-3 gap-3">
                    <div className="rounded-2xl border border-[#E8DAC6] bg-[#FAF9F6] p-3.5">
                      <span className="text-[11px] font-semibold text-slate-500">{lang === 'ar' ? 'مبيعات اليوم' : 'Today Sales'}</span>
                      <p className="mt-1 text-base font-black text-[#202A44] tabular-nums sm:text-lg">42,850 {lang === 'ar' ? 'ج.م' : 'EGP'}</p>
                    </div>
                    <div className="rounded-2xl border border-[#E8DAC6] bg-[#FAF9F6] p-3.5">
                      <span className="text-[11px] font-semibold text-slate-500">{lang === 'ar' ? 'طاولات مشغولة' : 'Active Tables'}</span>
                      <p dir="ltr" className="mt-1 text-start text-base font-black text-[#F07863] tabular-nums sm:text-lg">12 / 18</p>
                    </div>
                    <div className="rounded-2xl border border-[#E8DAC6] bg-[#FAF9F6] p-3.5">
                      <span className="text-[11px] font-semibold text-slate-500">{lang === 'ar' ? 'فواتير الوردية' : 'Shift Invoices'}</span>
                      <p className="mt-1 text-base font-black text-[#4D8CA7] tabular-nums sm:text-lg">148</p>
                    </div>
                  </div>

                  <div className="space-y-2.5">
                    <div className="flex items-center justify-between rounded-2xl border border-slate-100 bg-white p-3.5">
                      <div className="flex items-center gap-3">
                        <span className="flex h-9 w-9 items-center justify-center rounded-xl bg-[#F2E8D8] text-[#202A44]">
                          <LayoutGrid className="h-4 w-4" />
                        </span>
                        <div>
                          <p className="text-sm font-bold text-[#202A44]">{lang === 'ar' ? 'صالة الدور الأول · طاولة T-04' : '1st Floor · Table T-04'}</p>
                          <p className="text-xs text-slate-500">{lang === 'ar' ? '4 أصناف · إضافة جديدة للمطبخ فقط' : '4 items · Delta sent to kitchen'}</p>
                        </div>
                      </div>
                      <span className="rounded-full bg-[#F07863]/15 px-2.5 py-1 text-[11px] font-bold text-[#F07863]">
                        {lang === 'ar' ? 'مشغولة' : 'Busy'}
                      </span>
                    </div>

                    <div className="flex items-center justify-between rounded-2xl border border-slate-100 bg-white p-3.5">
                      <div className="flex items-center gap-3">
                        <span className="flex h-9 w-9 items-center justify-center rounded-xl bg-[#9CC7DB]/30 text-[#202A44]">
                          <Receipt className="h-4 w-4" />
                        </span>
                        <div>
                          <p className="text-sm font-bold text-[#202A44]">{lang === 'ar' ? 'فاتورة تيك أواي #148' : 'Takeaway #148'}</p>
                          <p className="text-xs text-slate-500">{lang === 'ar' ? 'دفع نقدي · طباعة صامتة فورية' : 'Cash · Silent Thermal Print'}</p>
                        </div>
                      </div>
                      <span className="rounded-full bg-emerald-50 px-2.5 py-1 text-[11px] font-bold text-emerald-700">
                        {lang === 'ar' ? 'مكتمل' : 'Paid'}
                      </span>
                    </div>
                  </div>
                </div>
              )}

              {previewTab === 'dispatch' && (
                <div className="mt-5 space-y-3">
                  <div className="grid grid-cols-2 gap-3">
                    <div className="rounded-2xl border border-emerald-200 bg-emerald-50/70 p-3.5">
                      <span className="text-[11px] font-bold text-emerald-700">{lang === 'ar' ? 'طيارون متاحون' : 'Available Drivers'}</span>
                      <p className="mt-1 text-lg font-black text-emerald-900">5</p>
                    </div>
                    <div className="rounded-2xl border border-amber-200 bg-amber-50/70 p-3.5">
                      <span className="text-[11px] font-bold text-amber-800">{lang === 'ar' ? 'في الخارج الآن' : 'Out on Delivery'}</span>
                      <p className="mt-1 text-lg font-black text-amber-950">3 (7 {lang === 'ar' ? 'أوردرات' : 'orders'})</p>
                    </div>
                  </div>

                  <div className="flex items-center justify-between rounded-2xl border border-slate-100 bg-white p-3.5">
                    <div className="flex items-center gap-3">
                      <span className="flex h-9 w-9 items-center justify-center rounded-xl bg-[#9CC7DB]/30 text-[#202A44]">
                        <Truck className="h-4 w-4" />
                      </span>
                      <div>
                        <p className="text-sm font-bold text-[#202A44]">{lang === 'ar' ? 'الطيار: محمود · منطقة مدينة نصر' : 'Driver: Mahmoud · Nasr City'}</p>
                        <p className="text-xs text-slate-500">{lang === 'ar' ? 'طلب #145 + #146 · التحصيل: 640 ج.م' : 'Orders #145 + #146 · Collect: 640 EGP'}</p>
                      </div>
                    </div>
                    <span className="rounded-full bg-[#202A44] px-2.5 py-1 text-[11px] font-bold text-white">
                      {lang === 'ar' ? 'عهدة مطبوعة' : 'Manifest'}
                    </span>
                  </div>
                </div>
              )}

              {previewTab === 'kitchen' && (
                <div className="mt-5 grid gap-3 sm:grid-cols-2">
                  <div className="rounded-2xl border border-[#E8DAC6] bg-[#FAF9F6] p-4">
                    <div className="flex items-center justify-between border-b border-[#E8DAC6] pb-2">
                      <span className="inline-flex items-center gap-1.5 text-xs font-black text-[#202A44]">
                        <ChefHat className="h-3.5 w-3.5 text-[#F07863]" />
                        {lang === 'ar' ? 'مطبخ المشويات #104' : 'Grill Kitchen #104'}
                      </span>
                      <span className="text-[10px] font-bold text-slate-500">IP: .50</span>
                    </div>
                    <ul className="mt-2.5 space-y-1.5 text-xs font-semibold text-[#202A44]">
                      <li>1× {lang === 'ar' ? 'كيلو كفتة مشوية' : '1kg Grilled Kofta'}</li>
                      <li>2× {lang === 'ar' ? 'فرخة على الفحم (بدون شطة)' : '2x Charcoal Chicken (No spicy)'}</li>
                    </ul>
                  </div>

                  <div className="rounded-2xl border border-[#E8DAC6] bg-[#FAF9F6] p-4">
                    <div className="flex items-center justify-between border-b border-[#E8DAC6] pb-2">
                      <span className="inline-flex items-center gap-1.5 text-xs font-black text-[#202A44]">
                        <ChefHat className="h-3.5 w-3.5 text-[#4D8CA7]" />
                        {lang === 'ar' ? 'مطبخ البار #104' : 'Bar Station #104'}
                      </span>
                      <span className="text-[10px] font-bold text-slate-500">IP: .51</span>
                    </div>
                    <ul className="mt-2.5 space-y-1.5 text-xs font-semibold text-[#202A44]">
                      <li>3× {lang === 'ar' ? 'بيبسي كانز' : '3x Pepsi Can'}</li>
                      <li>1× {lang === 'ar' ? 'عصير مانجو فريش' : '1x Fresh Mango'}</li>
                    </ul>
                  </div>
                </div>
              )}
            </div>
          </div>
        </div>

        <div className="mt-12 grid grid-cols-2 gap-4 border-t border-[#E8DAC6] pt-8 lg:grid-cols-4">
          {HERO_METRICS.map((m, i) => (
            <div key={i} className="rounded-2xl border border-[#E8DAC6] bg-white/80 p-4 text-center">
              <p dir="ltr" className="text-2xl font-black text-[#202A44] tabular-nums">{m.value}</p>
              <p className="mt-1 text-xs font-semibold text-slate-600">{m.label[lang]}</p>
            </div>
          ))}
        </div>
      </div>
    </section>
  );
}
