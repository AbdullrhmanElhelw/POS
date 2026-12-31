import { Globe, Menu, PhoneCall, X } from 'lucide-react';
import { useState } from 'react';
import { Link, NavLink } from 'react-router-dom';
import { COPY, Lang, WHATSAPP_NUMBER } from '../data/content';
import { BrandMark } from './BrandMark';

interface NavbarProps {
  lang: Lang;
  onToggleLang: () => void;
}

export function Navbar({ lang, onToggleLang }: NavbarProps) {
  const [open, setOpen] = useState(false);

  const linkCls = ({ isActive }: { isActive: boolean }) =>
    `transition ${isActive ? 'text-[#F07863]' : 'text-[#202A44] hover:text-[#F07863]'}`;

  return (
    <>
      <div className="bg-[#202A44] px-4 py-2 text-center text-[11px] font-semibold text-[#F2E8D8] sm:text-xs">
        <div className="mx-auto flex max-w-7xl flex-wrap items-center justify-center gap-x-4 gap-y-1 sm:justify-between sm:px-4">
          <span>
            {lang === 'ar'
              ? '✨ تركيب وتدريب مجاني لأول فرع · دعم فني محلي في مصر على مدار الساعة'
              : '✨ Free Setup & Training for Your First Branch · 24/7 Local Support in Egypt'}
          </span>
          <a
            href={`https://wa.me/${WHATSAPP_NUMBER}`}
            target="_blank"
            rel="noreferrer"
            className="inline-flex items-center gap-1 font-bold text-[#F07863] hover:underline"
          >
            <PhoneCall className="h-3 w-3" />
            <span dir="ltr">+20 114 916 0105</span>
          </a>
        </div>
      </div>

      <header className="sticky top-0 z-50 border-b border-[#E8DAC6] bg-white/95 backdrop-blur-md">
        <div className="mx-auto flex max-w-7xl items-center justify-between gap-4 px-5 py-3 sm:px-8">
          <Link to="/" className="shrink-0">
            <BrandMark lang={lang} />
          </Link>

          <nav className="hidden items-center gap-6 text-xs font-bold lg:flex xl:text-sm">
            <NavLink to="/" end className={linkCls}>
              {lang === 'ar' ? 'الرئيسية' : 'Home'}
            </NavLink>
            <NavLink to="/solutions" className={linkCls}>
              {lang === 'ar' ? 'الحلول والموديولات' : 'Solutions'}
            </NavLink>
            <NavLink to="/pricing" className={linkCls}>
              {COPY.nav.pricing[lang]}
            </NavLink>
            <NavLink to="/about" className={linkCls}>
              {lang === 'ar' ? 'عن مبيع' : 'About'}
            </NavLink>
            <NavLink to="/contact" className={linkCls}>
              {lang === 'ar' ? 'تواصل معنا' : 'Contact'}
            </NavLink>
          </nav>

          <div className="flex items-center gap-2.5">
            <button
              type="button"
              onClick={onToggleLang}
              className="inline-flex items-center gap-1.5 rounded-xl border border-[#E8DAC6] bg-[#FAF9F6] px-3 py-2 text-xs font-bold text-[#202A44] transition hover:border-[#202A44]/30 hover:bg-[#F2E8D8]/60"
            >
              <Globe className="h-3.5 w-3.5 text-[#4D8CA7]" />
              {lang === 'ar' ? 'English' : 'العربية'}
            </button>

            <Link
              to="/contact"
              className="hidden rounded-xl bg-[#F07863] px-4 py-2.5 text-xs font-extrabold text-white shadow-sm transition hover:bg-[#E2624C] sm:inline-flex"
            >
              {COPY.nav.cta[lang]}
            </Link>

            <button
              type="button"
              aria-label="Toggle Menu"
              onClick={() => setOpen((v) => !v)}
              className="inline-flex rounded-xl border border-[#E8DAC6] p-2 text-[#202A44] lg:hidden"
            >
              {open ? <X className="h-5 w-5" /> : <Menu className="h-5 w-5" />}
            </button>
          </div>
        </div>

        {open && (
          <div className="border-t border-[#E8DAC6] bg-white px-5 py-4 lg:hidden">
            <div className="flex flex-col gap-3 text-sm font-bold text-[#202A44]">
              <NavLink to="/" end onClick={() => setOpen(false)} className="py-1.5">
                {lang === 'ar' ? 'الرئيسية' : 'Home'}
              </NavLink>
              <NavLink to="/solutions" onClick={() => setOpen(false)} className="py-1.5">
                {lang === 'ar' ? 'الحلول والموديولات' : 'Solutions'}
              </NavLink>
              <NavLink to="/pricing" onClick={() => setOpen(false)} className="py-1.5">
                {COPY.nav.pricing[lang]}
              </NavLink>
              <NavLink to="/about" onClick={() => setOpen(false)} className="py-1.5">
                {lang === 'ar' ? 'عن مبيع' : 'About'}
              </NavLink>
              <NavLink to="/contact" onClick={() => setOpen(false)} className="py-1.5">
                {lang === 'ar' ? 'تواصل معنا' : 'Contact'}
              </NavLink>
              <Link
                to="/contact"
                onClick={() => setOpen(false)}
                className="mt-2 rounded-xl bg-[#F07863] px-4 py-2.5 text-center font-extrabold text-white"
              >
                {COPY.nav.cta[lang]}
              </Link>
            </div>
          </div>
        )}
      </header>
    </>
  );
}
