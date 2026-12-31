import { MapPin, MessageCircle, PhoneCall } from 'lucide-react';
import { DemoSection } from '../components/DemoSection';
import { Lang, WHATSAPP_NUMBER } from '../data/content';

interface ContactPageProps {
  lang: Lang;
  selectedPlan: string;
}

export function ContactPage({ lang, selectedPlan }: ContactPageProps) {
  return (
    <div>
      <section className="hero-backdrop border-b border-[#E8DAC6] py-14 text-center">
        <div className="mx-auto max-w-4xl px-5 sm:px-8">
          <h1 className="text-3xl font-black text-[#202A44] sm:text-5xl">
            {lang === 'ar' ? 'تواصل معنا واحجز معاينة لنظام مبيع' : 'Contact Us & Book Your Mabeeh Demo'}
          </h1>
          <p className="mt-4 text-base text-slate-600">
            {lang === 'ar'
              ? 'فريق المبيعات والتركيب متاح للرد على استفساراتك وتحديد موعد معاينة في مطعمك.'
              : 'Our sales & on-site deployment team is ready to answer your questions and schedule a visit.'}
          </p>

          <div className="mt-8 grid gap-4 sm:grid-cols-3">
            <a
              href={`tel:+${WHATSAPP_NUMBER}`}
              className="brand-card flex items-center justify-center gap-3 rounded-2xl p-4 text-sm font-extrabold text-[#202A44] hover:border-[#F07863]"
            >
              <PhoneCall className="h-5 w-5 text-[#F07863]" />
              <span dir="ltr">+20 114 916 0105</span>
            </a>

            <a
              href={`https://wa.me/${WHATSAPP_NUMBER}`}
              target="_blank"
              rel="noreferrer"
              className="brand-card flex items-center justify-center gap-3 rounded-2xl p-4 text-sm font-extrabold text-emerald-700 hover:border-emerald-400"
            >
              <MessageCircle className="h-5 w-5" />
              <span>{lang === 'ar' ? 'محادثة واتساب مباشرة' : 'Direct WhatsApp Chat'}</span>
            </a>

            <div className="brand-card flex items-center justify-center gap-3 rounded-2xl p-4 text-sm font-bold text-[#202A44]">
              <MapPin className="h-5 w-5 text-[#4D8CA7]" />
              <span>{lang === 'ar' ? 'القاهرة · جميع محافظات مصر' : 'Cairo · All Egypt'}</span>
            </div>
          </div>
        </div>
      </section>

      <DemoSection lang={lang} selectedPlan={selectedPlan} />
    </div>
  );
}
