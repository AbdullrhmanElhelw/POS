import { useEffect, useState } from 'react';
import { Route, Routes, useLocation } from 'react-router-dom';
import { Footer } from './components/Footer';
import { Navbar } from './components/Navbar';
import { Lang } from './data/content';
import { AboutPage } from './pages/AboutPage';
import { AdminPage } from './pages/AdminPage';
import { ContactPage } from './pages/ContactPage';
import { HomePage } from './pages/HomePage';
import { LegalPage } from './pages/LegalPage';
import { PricingPage } from './pages/PricingPage';
import { SolutionsPage } from './pages/SolutionsPage';

export function App() {
  const [lang, setLang] = useState<Lang>('ar');
  const [selectedPlan, setSelectedPlan] = useState('');
  const { pathname } = useLocation();

  useEffect(() => {
    document.documentElement.lang = lang;
    document.documentElement.dir = lang === 'ar' ? 'rtl' : 'ltr';
  }, [lang]);

  useEffect(() => {
    window.scrollTo({ top: 0, behavior: 'instant' as ScrollBehavior });
  }, [pathname]);

  return (
    <div className="flex min-h-screen flex-col bg-[#FAF9F6] text-slate-800">
      <Navbar lang={lang} onToggleLang={() => setLang((prev) => (prev === 'ar' ? 'en' : 'ar'))} />
      <main className="flex-1">
        <Routes>
          <Route path="/" element={<HomePage lang={lang} selectedPlan={selectedPlan} onSelectPlan={setSelectedPlan} />} />
          <Route path="/solutions" element={<SolutionsPage lang={lang} />} />
          <Route path="/pricing" element={<PricingPage lang={lang} onSelectPlan={setSelectedPlan} />} />
          <Route path="/about" element={<AboutPage lang={lang} />} />
          <Route path="/contact" element={<ContactPage lang={lang} selectedPlan={selectedPlan} />} />
          <Route path="/privacy" element={<LegalPage lang={lang} mode="privacy" />} />
          <Route path="/terms" element={<LegalPage lang={lang} mode="terms" />} />
          <Route path="/admin" element={<AdminPage lang={lang} />} />
        </Routes>
      </main>
      <Footer lang={lang} />
    </div>
  );
}
