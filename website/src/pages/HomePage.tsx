import { ComparisonAndProofSection } from '../components/ComparisonAndProofSection';
import { DemoSection } from '../components/DemoSection';
import { FaqSection } from '../components/FaqSection';
import { HardwareSection } from '../components/HardwareSection';
import { Hero } from '../components/Hero';
import { IndustriesSection } from '../components/IndustriesSection';
import { PricingSection } from '../components/PricingSection';
import { ServicesSection } from '../components/ServicesSection';
import { SpotlightSection } from '../components/SpotlightSection';
import { WhyUsSection } from '../components/WhyUsSection';
import { WorkflowSection } from '../components/WorkflowSection';
import { Lang } from '../data/content';

interface HomePageProps {
  lang: Lang;
  selectedPlan: string;
  onSelectPlan: (planName: string) => void;
}

export function HomePage({ lang, selectedPlan, onSelectPlan }: HomePageProps) {
  return (
    <>
      <Hero lang={lang} />
      <SpotlightSection lang={lang} />
      <IndustriesSection lang={lang} />
      <WhyUsSection lang={lang} />
      <ServicesSection lang={lang} />
      <ComparisonAndProofSection lang={lang} />
      <HardwareSection lang={lang} />
      <WorkflowSection lang={lang} />
      <PricingSection lang={lang} onSelectPlan={onSelectPlan} />
      <FaqSection lang={lang} />
      <DemoSection lang={lang} selectedPlan={selectedPlan} />
    </>
  );
}
