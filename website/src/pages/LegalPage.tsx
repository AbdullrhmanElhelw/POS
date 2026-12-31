import { Lang } from '../data/content';

interface LegalPageProps {
  lang: Lang;
  mode: 'privacy' | 'terms';
}

export function LegalPage({ lang, mode }: LegalPageProps) {
  const isPrivacy = mode === 'privacy';

  return (
    <section className="mx-auto max-w-4xl px-5 py-16 sm:px-8">
      <div className="brand-card rounded-3xl p-8 sm:p-10">
        <h1 className="text-2xl font-black text-[#202A44] sm:text-3xl">
          {isPrivacy
            ? lang === 'ar' ? 'سياسة الخصوصية' : 'Privacy Policy'
            : lang === 'ar' ? 'الشروط والأحكام' : 'Terms of Service'}
        </h1>
        <div className="mt-6 space-y-4 text-sm leading-8 text-slate-600">
          {isPrivacy ? (
            <>
              <p>
                {lang === 'ar'
                  ? 'نحترم خصوصية بياناتك بالكامل. البيانات المُدخلة في نموذج طلب الديمو (الاسم، رقم الهاتف، اسم النشاط) تُستخدم فقط للتواصل معك وتنسيق العرض التجريبي وتركيب النظام.'
                  : 'We respect your privacy. Information submitted in the demo request form (name, phone, business name) is used solely to contact you and arrange your product demo.'}
              </p>
              <p>
                {lang === 'ar'
                  ? 'في نظام مبيع المثبت محلياً (On-Premise)، تبقى جميع بيانات فواتيرك ومخزونك وعملائك داخل قاعدة البيانات الخاصة بك في مقر نشاطك ولا يتم مشاركتها مع أي طرف ثالث.'
                  : 'With on-premise Mabeeh installations, all invoices, stock, and customer records stay strictly on your local server and are never shared with third parties.'}
              </p>
            </>
          ) : (
            <>
              <p>
                {lang === 'ar'
                  ? 'يتم ترخيص نظام مبيع وفق الباقة المتفق عليها وعدد الفروع ونقاط البيع، ويشمل التركيب الأولي والتدريب والدعم الفني وفق بنود التعاقد.'
                  : 'Mabeeh POS is licensed per agreed plan and branch count, including initial on-site setup, staff training, and support as specified in your agreement.'}
              </p>
              <p>
                {lang === 'ar'
                  ? 'المعاينات والطلبات المرسلة عبر الموقع غير ملزمة مالياً لحين إتمام التعاقد الرسمي.'
                  : 'Demo requests submitted through this website carry no financial obligation until formal agreement.'}
              </p>
            </>
          )}
        </div>
      </div>
    </section>
  );
}
