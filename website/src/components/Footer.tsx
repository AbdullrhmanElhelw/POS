import { Link } from 'react-router-dom';
import { COPY, Lang, WHATSAPP_NUMBER } from '../data/content';
import { BrandMark } from './BrandMark';

interface FooterProps {
  lang: Lang;
}

export function Footer({ lang }: FooterProps) {
  return (
    <footer className="border-t border-[#E8DAC6] bg-white py-12">
      <div className="mx-auto grid max-w-7xl gap-8 px-5 sm:grid-cols-2 sm:px-8 lg:grid-cols-4">
        <div>
          <BrandMark lang={lang} />
          <p className="mt-4 text-xs leading-6 text-slate-500">
            {lang === 'ar'
              ? 'نظام نقاط بيع وإدارة مطاعم وفروع بتركيب محلي أوفلاين وأعلى معايير الأمان.'
              : 'On-premise offline POS and multi-branch management built for speed and control.'}
          </p>
        </div>

        <div>
          <h3 className="text-xs font-black text-[#202A44] uppercase">{lang === 'ar' ? 'الصفحات' : 'Pages'}</h3>
          <ul className="mt-3 space-y-2 text-xs font-semibold text-slate-600">
            <li><Link to="/" className="hover:text-[#F07863]">{lang === 'ar' ? 'الرئيسية' : 'Home'}</Link></li>
            <li><Link to="/solutions" className="hover:text-[#F07863]">{lang === 'ar' ? 'الحلول والموديولات' : 'Solutions'}</Link></li>
            <li><Link to="/pricing" className="hover:text-[#F07863]">{COPY.nav.pricing[lang]}</Link></li>
            <li><Link to="/about" className="hover:text-[#F07863]">{lang === 'ar' ? 'عن مبيع' : 'About'}</Link></li>
          </ul>
        </div>

        <div>
          <h3 className="text-xs font-black text-[#202A44] uppercase">{lang === 'ar' ? 'قانوني وإدارة' : 'Legal & Admin'}</h3>
          <ul className="mt-3 space-y-2 text-xs font-semibold text-slate-600">
            <li><Link to="/privacy" className="hover:text-[#F07863]">{lang === 'ar' ? 'سياسة الخصوصية' : 'Privacy Policy'}</Link></li>
            <li><Link to="/terms" className="hover:text-[#F07863]">{lang === 'ar' ? 'الشروط والأحكام' : 'Terms of Service'}</Link></li>
            <li><Link to="/admin" className="hover:text-[#F07863]">{lang === 'ar' ? 'إدارة طلبات الديمو' : 'Demo Requests Admin'}</Link></li>
          </ul>
        </div>

        <div>
          <h3 className="text-xs font-black text-[#202A44] uppercase">{lang === 'ar' ? 'تواصل معنا' : 'Contact'}</h3>
          <ul className="mt-3 space-y-2 text-xs font-semibold text-slate-600">
            <li>
              <a href={`https://wa.me/${WHATSAPP_NUMBER}`} target="_blank" rel="noreferrer" dir="ltr" className="hover:text-[#F07863]">
                +20 114 916 0105
              </a>
            </li>
            <li><Link to="/contact" className="hover:text-[#F07863]">{lang === 'ar' ? 'احجز معاينة مجانية' : 'Book Free Demo'}</Link></li>
          </ul>
        </div>
      </div>

      <div className="mx-auto mt-10 max-w-7xl border-t border-slate-100 px-5 pt-6 text-center text-xs text-slate-500 sm:px-8">
        © {new Date().getFullYear()} {COPY.footer.rights[lang]}
      </div>
    </footer>
  );
}
