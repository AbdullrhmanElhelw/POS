import { useNavigate } from 'react-router-dom';
import { ComparisonAndProofSection } from '../components/ComparisonAndProofSection';
import { FaqSection } from '../components/FaqSection';
import { PricingSection } from '../components/PricingSection';
import { Lang } from '../data/content';

interface PricingPageProps {
  lang: Lang;
  onSelectPlan: (planName: string) => void;
}

export function PricingPage({ lang, onSelectPlan }: PricingPageProps) {
  const navigate = useNavigate();

  const handleSelect = (planName: string) => {
    onSelectPlan(planName);
    navigate('/contact');
  };

  return (
    <div>
      <section className="hero-backdrop border-b border-[#E8DAC6] py-14 text-center">
        <div className="mx-auto max-w-4xl px-5 sm:px-8">
          <h1 className="text-3xl font-black text-[#202A44] sm:text-5xl">
            {lang === 'ar' ? 'باقات مرنة للتركيب المحلي وإدارة الفروع' : 'Flexible On-Premise & Multi-Branch Plans'}
          </h1>
          <p className="mt-4 text-base text-slate-600">
            {lang === 'ar'
              ? 'اختر الباقة المناسبة لعدد فروعك مع تركيب وتدريب فعلي في مقر المطعم.'
              : 'Pick the plan that fits your branch count with on-site setup and training.'}
          </p>
        </div>
      </section>

      <PricingSection lang={lang} onSelectPlan={handleSelect} />
      <ComparisonAndProofSection lang={lang} />
      <FaqSection lang={lang} />
    </div>
  );
}
