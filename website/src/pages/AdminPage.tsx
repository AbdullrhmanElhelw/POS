import { Lock, RefreshCw } from 'lucide-react';
import { FormEvent, useState } from 'react';
import { Lang } from '../data/content';

interface AdminPageProps {
  lang: Lang;
}

interface LeadRow {
  id: string;
  contact_name: string;
  phone: string;
  business_name: string;
  branch_count: number;
  plan: string;
  notes: string | null;
  status: string;
  created_at: string;
}

export function AdminPage({ lang }: AdminPageProps) {
  const [adminKey, setAdminKey] = useState('');
  const [unlocked, setUnlocked] = useState(false);
  const [rows, setRows] = useState<LeadRow[]>([]);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState('');

  const loadRows = async (key: string) => {
    setLoading(true);
    setError('');
    try {
      const res = await fetch('/api/demo-requests', {
        headers: { 'x-admin-key': key },
      });
      if (!res.ok) {
        const body = (await res.json().catch(() => ({}))) as { error?: string };
        throw new Error(body.error || 'Failed to load');
      }
      const data = (await res.json()) as LeadRow[];
      setRows(data);
      setUnlocked(true);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error loading leads');
    } finally {
      setLoading(false);
    }
  };

  const handleLogin = (e: FormEvent) => {
    e.preventDefault();
    if (adminKey.trim()) {
      void loadRows(adminKey.trim());
    }
  };

  const updateStatus = async (id: string, status: string) => {
    const res = await fetch('/api/demo-requests', {
      method: 'PATCH',
      headers: {
        'Content-Type': 'application/json',
        'x-admin-key': adminKey.trim(),
      },
      body: JSON.stringify({ id, status }),
    });
    if (res.ok) {
      setRows((prev) => prev.map((r) => (r.id === id ? { ...r, status } : r)));
    }
  };

  return (
    <section className="mx-auto max-w-6xl px-5 py-16 sm:px-8">
      {!unlocked ? (
        <div className="brand-card mx-auto max-w-md rounded-3xl p-8 text-center">
          <span className="mx-auto flex h-12 w-12 items-center justify-center rounded-2xl bg-[#202A44] text-white">
            <Lock className="h-5 w-5" />
          </span>
          <h1 className="mt-4 text-xl font-black text-[#202A44]">
            {lang === 'ar' ? 'لوحة متابعة طلبات الديمو' : 'Demo Requests Admin'}
          </h1>
          <p className="mt-1.5 text-xs text-slate-500">
            {lang === 'ar' ? 'أدخل مفتاح الإدارة (ADMIN_API_KEY) لعرض الطلبات' : 'Enter ADMIN_API_KEY to view leads'}
          </p>
          {error && <p className="mt-4 rounded-xl bg-red-50 p-3 text-xs font-bold text-red-700">{error}</p>}
          <form onSubmit={handleLogin} className="mt-6 space-y-3">
            <input
              type="password"
              value={adminKey}
              onChange={(e) => setAdminKey(e.target.value)}
              placeholder="ADMIN_API_KEY"
              className="brand-input text-center"
            />
            <button
              type="submit"
              disabled={loading}
              className="w-full rounded-xl bg-[#202A44] py-3 text-sm font-extrabold text-white hover:bg-[#2b3759]"
            >
              {loading ? '...' : lang === 'ar' ? 'دخول' : 'Unlock'}
            </button>
          </form>
        </div>
      ) : (
        <div className="space-y-6">
          <div className="flex flex-wrap items-center justify-between gap-4">
            <div>
              <h1 className="text-2xl font-black text-[#202A44]">
                {lang === 'ar' ? `طلبات الديمو (${rows.length})` : `Demo Requests (${rows.length})`}
              </h1>
              <p className="text-xs text-slate-500">
                {lang === 'ar' ? 'متصل بقاعدة بيانات Supabase المجانية' : 'Connected to free Supabase PostgreSQL'}
              </p>
            </div>
            <button
              type="button"
              onClick={() => void loadRows(adminKey.trim())}
              className="inline-flex items-center gap-2 rounded-xl border border-[#E8DAC6] bg-white px-4 py-2 text-xs font-bold text-[#202A44] hover:bg-[#F2E8D8]"
            >
              <RefreshCw className="h-3.5 w-3.5" />
              {lang === 'ar' ? 'تحديث' : 'Refresh'}
            </button>
          </div>

          <div className="brand-card overflow-hidden rounded-2xl">
            <div className="overflow-x-auto">
              <table className="w-full text-start text-sm">
                <thead>
                  <tr className="border-b border-[#E8DAC6] bg-[#FAF8F4] text-xs font-extrabold text-[#202A44]">
                    <th className="px-4 py-3 text-start">{lang === 'ar' ? 'التاريخ' : 'Date'}</th>
                    <th className="px-4 py-3 text-start">{lang === 'ar' ? 'العميل' : 'Name'}</th>
                    <th className="px-4 py-3 text-start">{lang === 'ar' ? 'الموبايل' : 'Phone'}</th>
                    <th className="px-4 py-3 text-start">{lang === 'ar' ? 'النشاط' : 'Business'}</th>
                    <th className="px-4 py-3 text-start">{lang === 'ar' ? 'الفروع' : 'Branches'}</th>
                    <th className="px-4 py-3 text-start">{lang === 'ar' ? 'الباقة' : 'Plan'}</th>
                    <th className="px-4 py-3 text-start">{lang === 'ar' ? 'الحالة' : 'Status'}</th>
                  </tr>
                </thead>
                <tbody className="divide-y divide-slate-100 bg-white">
                  {rows.map((r) => (
                    <tr key={r.id}>
                      <td dir="ltr" className="px-4 py-3 text-xs text-slate-500">
                        {new Date(r.created_at).toLocaleDateString()}
                      </td>
                      <td className="px-4 py-3 font-bold text-[#202A44]">{r.contact_name}</td>
                      <td dir="ltr" className="px-4 py-3 text-start font-mono text-xs">{r.phone}</td>
                      <td className="px-4 py-3">{r.business_name}</td>
                      <td className="px-4 py-3 tabular-nums">{r.branch_count}</td>
                      <td className="px-4 py-3 text-xs">{r.plan}</td>
                      <td className="px-4 py-3">
                        <select
                          value={r.status}
                          onChange={(e) => void updateStatus(r.id, e.target.value)}
                          className="rounded-lg border border-[#E8DAC6] bg-[#FAF9F6] px-2.5 py-1 text-xs font-bold text-[#202A44]"
                        >
                          <option value="new">new</option>
                          <option value="contacted">contacted</option>
                          <option value="scheduled">scheduled</option>
                          <option value="closed">closed</option>
                        </select>
                      </td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          </div>
        </div>
      )}
    </section>
  );
}
