import { CheckCircle2, MessageCircle, Send } from 'lucide-react';
import { FormEvent, useEffect, useState } from 'react';
import { COPY, Lang, PRICING_PLANS, WHATSAPP_NUMBER } from '../data/content';

interface DemoSectionProps {
  lang: Lang;
  selectedPlan: string;
}

export function DemoSection({ lang, selectedPlan }: DemoSectionProps) {
  const [name, setName] = useState('');
  const [phone, setPhone] = useState('');
  const [business, setBusiness] = useState('');
  const [branches, setBranches] = useState(1);
  const [plan, setPlan] = useState(selectedPlan || PRICING_PLANS[1].name[lang]);
  const [notes, setNotes] = useState('');
  const [submitting, setSubmitting] = useState(false);
  const [submitted, setSubmitted] = useState(false);
  const [error, setError] = useState('');

  useEffect(() => {
    if (selectedPlan) {
      setPlan(selectedPlan);
    }
  }, [selectedPlan]);

  const buildWhatsAppUrl = () => {
    const msg =
      lang === 'ar'
        ? `مرحباً، أرغب في طلب ديمو لنظام مبيع:\n• الاسم: ${name}\n• الموبايل: ${phone}\n• النشاط: ${business}\n• عدد الفروع: ${branches}\n• الباقة: ${plan}${notes ? `\n• ملاحظات: ${notes}` : ''}`
        : `Hello, I'd like to request a Mabeeh POS demo:\n• Name: ${name}\n• Phone: ${phone}\n• Business: ${business}\n• Branches: ${branches}\n• Plan: ${plan}${notes ? `\n• Notes: ${notes}` : ''}`;
    return `https://wa.me/${WHATSAPP_NUMBER}?text=${encodeURIComponent(msg)}`;
  };

  const handleSubmit = async (e: FormEvent) => {
    e.preventDefault();
    setError('');

    if (!name.trim() || !phone.trim() || !business.trim()) {
      setError(
        lang === 'ar'
          ? 'يرجى إدخال الاسم ورقم الموبايل واسم النشاط.'
          : 'Please fill in your name, phone number, and business name.'
      );
      return;
    }

    setSubmitting(true);
    try {
      const endpoint = (import.meta.env.VITE_DEMO_WEBHOOK_URL as string | undefined) || '/api/demo-requests';
      const res = await fetch(endpoint, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json', Accept: 'application/json' },
        body: JSON.stringify({ name, phone, business, branches, plan, notes }),
      });

      // On static-only previews (e.g., vite preview / GitHub Pages) /api may return 404/405; still allow instant WhatsApp submission.
      if (!res.ok && res.status >= 500) {
        throw new Error('Server error');
      }

      setSubmitted(true);
    } catch {
      setError(
        lang === 'ar'
          ? 'تعذر الاتصال بالسيرفر حالياً، يمكنك الإرسال مباشرة عبر واتساب.'
          : 'Could not reach server. Please send directly via WhatsApp.'
      );
    } finally {
      setSubmitting(false);
    }
  };

  const resetForm = () => {
    setSubmitted(false);
    setName('');
    setPhone('');
    setBusiness('');
    setBranches(1);
    setNotes('');
    setError('');
  };

  return (
    <section id="demo" className="scroll-mt-24 border-t border-[#E8DAC6] bg-[#FAF8F4] py-20">
      <div className="mx-auto grid max-w-6xl items-start gap-12 px-5 sm:px-8 lg:grid-cols-12">
        <div className="lg:col-span-5">
          <span className="text-xs font-extrabold tracking-widest text-[#F07863] uppercase">
            {COPY.demo.eyebrow[lang]}
          </span>
          <h2 className="mt-3 text-3xl font-black leading-snug text-[#202A44] sm:text-4xl">
            {COPY.demo.title[lang]}
          </h2>
          <p className="mt-4 text-base leading-8 text-slate-600">{COPY.demo.subtitle[lang]}</p>

          <div className="mt-8 rounded-2xl border border-[#E8DAC6] bg-white p-5 text-sm text-slate-600">
            <p className="font-bold text-[#202A44]">
              {lang === 'ar' ? 'ماذا يشمل العرض التجريبي؟' : 'What is included in your live demo?'}
            </p>
            <ul className="mt-3 space-y-2 text-xs leading-6 text-slate-600">
              <li>• {lang === 'ar' ? 'تجربة حية لشاشة الكاشير والصالة والدليفري' : 'Live walkthrough of POS, Dine-In & Delivery'}</li>
              <li>• {lang === 'ar' ? 'شرح عملي لتوجيه طابعات المطبخ والوصفات' : 'Hands-on kitchen routing & BOM recipe demo'}</li>
              <li>• {lang === 'ar' ? 'مناقشة خطة التسعير والتركيب لفروعك' : 'Tailored rollout & pricing plan for your branches'}</li>
            </ul>
          </div>
        </div>

        <div className="lg:col-span-7">
          <div className="brand-card rounded-3xl p-6 sm:p-8">
            {submitted ? (
              <div className="py-8 text-center">
                <span className="mx-auto flex h-16 w-16 items-center justify-center rounded-full bg-emerald-100 text-emerald-700">
                  <CheckCircle2 className="h-9 w-9" />
                </span>
                <h3 className="mt-5 text-2xl font-black text-[#202A44]">{COPY.demo.successTitle[lang]}</h3>
                <p className="mx-auto mt-2 max-w-md text-sm leading-7 text-slate-600">
                  {COPY.demo.successText[lang]}
                </p>

                <div className="mt-7 flex flex-wrap justify-center gap-3">
                  <a
                    href={buildWhatsAppUrl()}
                    target="_blank"
                    rel="noreferrer"
                    className="inline-flex items-center gap-2 rounded-xl bg-emerald-600 px-5 py-3 text-sm font-extrabold text-white transition hover:bg-emerald-700"
                  >
                    <MessageCircle className="h-4 w-4" />
                    {COPY.demo.whatsappBtn[lang]}
                  </a>
                  <button
                    type="button"
                    onClick={resetForm}
                    className="rounded-xl border border-[#E8DAC6] bg-[#FAF9F6] px-5 py-3 text-sm font-bold text-[#202A44] hover:bg-[#F2E8D8]"
                  >
                    {COPY.demo.anotherBtn[lang]}
                  </button>
                </div>
              </div>
            ) : (
              <form onSubmit={handleSubmit} className="space-y-4">
                {error && (
                  <div className="rounded-xl border border-red-200 bg-red-50 px-4 py-3 text-xs font-bold text-red-700">
                    {error}
                  </div>
                )}

                <div className="grid gap-4 sm:grid-cols-2">
                  <div>
                    <label className="mb-1.5 block text-xs font-bold text-[#202A44]">{COPY.demo.fields.name[lang]} *</label>
                    <input
                      type="text"
                      value={name}
                      onChange={(e) => setName(e.target.value)}
                      placeholder={lang === 'ar' ? 'أحمد محمد' : 'Ahmed Mohamed'}
                      className="brand-input"
                    />
                  </div>
                  <div>
                    <label className="mb-1.5 block text-xs font-bold text-[#202A44]">{COPY.demo.fields.phone[lang]} *</label>
                    <input
                      type="tel"
                      dir="ltr"
                      value={phone}
                      onChange={(e) => setPhone(e.target.value)}
                      placeholder="01012345678"
                      className="brand-input text-start"
                    />
                  </div>
                </div>

                <div className="grid gap-4 sm:grid-cols-3">
                  <div className="sm:col-span-2">
                    <label className="mb-1.5 block text-xs font-bold text-[#202A44]">{COPY.demo.fields.business[lang]} *</label>
                    <input
                      type="text"
                      value={business}
                      onChange={(e) => setBusiness(e.target.value)}
                      placeholder={lang === 'ar' ? 'مطعم ومشويات...' : 'Grill House...'}
                      className="brand-input"
                    />
                  </div>
                  <div>
                    <label className="mb-1.5 block text-xs font-bold text-[#202A44]">{COPY.demo.fields.branches[lang]}</label>
                    <input
                      type="number"
                      min={1}
                      max={500}
                      value={branches}
                      onChange={(e) => setBranches(Math.max(1, Number(e.target.value) || 1))}
                      className="brand-input tabular-nums"
                    />
                  </div>
                </div>

                <div>
                  <span className="mb-2 block text-xs font-bold text-[#202A44]">{COPY.demo.fields.plan[lang]}</span>
                  <div className="grid gap-2 sm:grid-cols-3" role="radiogroup" aria-label={COPY.demo.fields.plan[lang]}>
                    {PRICING_PLANS.map((p) => {
                      const active = plan === p.name[lang];
                      return (
                        <button
                          key={p.id}
                          type="button"
                          onClick={() => setPlan(p.name[lang])}
                          className={`rounded-xl border px-3 py-2.5 text-xs font-bold transition ${
                            active
                              ? 'border-[#F07863] bg-[#F07863]/10 text-[#202A44] ring-2 ring-[#F07863]/30'
                              : 'border-[#E8DAC6] bg-[#FAF9F6] text-slate-600 hover:bg-[#F2E8D8]/60'
                          }`}
                        >
                          {p.name[lang]}
                        </button>
                      );
                    })}
                  </div>
                </div>

                <div>
                  <label className="mb-1.5 block text-xs font-bold text-[#202A44]">{COPY.demo.fields.notes[lang]}</label>
                  <textarea
                    rows={3}
                    value={notes}
                    onChange={(e) => setNotes(e.target.value)}
                    placeholder={lang === 'ar' ? 'العنوان، عدد الكاشيرات والطابعات، أو الموعد المناسب للمعاينة' : 'Location, POS terminals, or preferred visit time'}
                    className="brand-input resize-none"
                  />
                </div>

                <button
                  type="submit"
                  disabled={submitting}
                  className="inline-flex w-full items-center justify-center gap-2 rounded-xl bg-[#F07863] px-6 py-3.5 text-sm font-black text-white shadow-md shadow-[#F07863]/20 transition hover:bg-[#E2624C] disabled:opacity-60"
                >
                  <Send className="h-4 w-4" />
                  {submitting ? COPY.demo.submitting[lang] : COPY.demo.submit[lang]}
                </button>
              </form>
            )}
          </div>
        </div>
      </div>
    </section>
  );
}
