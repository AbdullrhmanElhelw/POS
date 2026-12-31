import { COPY, Lang } from '../data/content';

interface BrandMarkProps {
  lang: Lang;
  compact?: boolean;
}

export function BrandMark({ lang, compact = false }: BrandMarkProps) {
  return (
    <span className="inline-flex items-center gap-3">
      <svg className="h-10 w-10 shrink-0" viewBox="0 0 56 56" aria-hidden="true" focusable="false">
        <rect x="1" y="1" width="54" height="54" rx="15" fill="#F2E8D8" />
        <path
          d="M16 12h23a3 3 0 0 1 3 3v19l-5-4-5 4-5-4-5 4-6-4V15a3 3 0 0 1 3-3Z"
          fill="none"
          stroke="#202A44"
          strokeWidth="3.2"
          strokeLinecap="round"
          strokeLinejoin="round"
        />
        <path d="M21 19h13M21 25h10" stroke="#9CC7DB" strokeWidth="3.4" strokeLinecap="round" />
        <path
          d="m31 37 5 5 10-12"
          fill="none"
          stroke="#F07863"
          strokeWidth="5"
          strokeLinecap="round"
          strokeLinejoin="round"
        />
      </svg>
      <span>
        <strong className="block text-lg font-extrabold tracking-tight text-[#202A44]">
          {COPY.brand.name[lang]}
        </strong>
        {!compact && (
          <small className="block text-[11px] font-semibold text-slate-500">
            {COPY.brand.tagline[lang]}
          </small>
        )}
      </span>
    </span>
  );
}
