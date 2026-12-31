# مبيع (Mabeeh POS) — الموقع التعريفي وطلبات الديمو

موقع ثابت (Static SPA) مبني بـ **React + TypeScript + Vite + Tailwind CSS v4** لعرض خدمات نظام مبيع واستقبال طلبات الديمو والتجربة المجانية.

## التشغيل محلياً
```bash
npm install
npm run dev
```

## النشر المجاني (Free Hosting)
المشروع يخرج ملفات ثابتة في مجلد `dist/` بعد `npm run build`، ويمكن رفعه مجاناً على:

1. **Vercel** (الأسهل):
   - اربط الريبو واختر `Root Directory` = `website`
   - Build Command: `npm run build`
   - Output Directory: `dist`
2. **Netlify**:
   - Base directory: `website`
   - Build command: `npm run build`
   - Publish directory: `website/dist`
3. **Cloudflare Pages**:
   - Root directory: `website`
   - Build command: `npm run build`
   - Build output directory: `dist`

## ربط نموذج طلب الديمو (اختياري)
- افتراضياً: النموذج يجهز رسالة واتساب فورية بالبيانات، ويمكن تعديل رقم الواتساب في `src/data/content.ts` (`WHATSAPP_NUMBER`).
- إذا أردت إرسال الطلبات مباشرة إلى بريدك عبر خدمة مجانية مثل **Formspree** أو **Web3Forms**، أنشئ ملف `.env`:
  ```env
  VITE_DEMO_WEBHOOK_URL=https://formspree.io/f/your-id
  ```
