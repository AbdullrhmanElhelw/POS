// Vercel Serverless Function (Node.js) — Zero extra dependencies, uses built-in fetch + Supabase REST API.
interface ApiRequest {
  method?: string;
  body?: unknown;
  headers: Record<string, string | string[] | undefined>;
}

interface ApiResponse {
  status: (code: number) => ApiResponse;
  json: (data: unknown) => void;
  setHeader: (name: string, value: string) => void;
}

interface DemoPayload {
  name?: string;
  phone?: string;
  business?: string;
  branches?: number;
  plan?: string;
  notes?: string;
  id?: string;
  status?: string;
}

function getEnv(key: string): string | undefined {
  return (globalThis as { process?: { env?: Record<string, string | undefined> } }).process?.env?.[key];
}

export default async function handler(req: ApiRequest, res: ApiResponse) {
  res.setHeader('Content-Type', 'application/json; charset=utf-8');

  const supabaseUrl = getEnv('SUPABASE_URL')?.replace(/\/$/, '');
  const supabaseKey = getEnv('SUPABASE_SERVICE_ROLE_KEY');
  const adminKey = getEnv('ADMIN_API_KEY');
  const webhookUrl = getEnv('DEMO_WEBHOOK_URL');

  if (req.method === 'POST') {
    const body = (typeof req.body === 'string' ? JSON.parse(req.body) : req.body || {}) as DemoPayload;
    const name = body.name?.trim() ?? '';
    const phone = body.phone?.trim() ?? '';
    const business = body.business?.trim() ?? '';
    const branches = Math.max(1, Math.min(500, Number(body.branches) || 1));
    const plan = body.plan?.trim() || 'Starter';
    const notes = body.notes?.trim() || null;

    if (!name || !phone || !business) {
      res.status(400).json({ error: 'Name, phone, and business name are required.' });
      return;
    }

    let persisted = false;

    if (supabaseUrl && supabaseKey) {
      const dbRes = await fetch(`${supabaseUrl}/rest/v1/demo_requests`, {
        method: 'POST',
        headers: {
          apikey: supabaseKey,
          Authorization: `Bearer ${supabaseKey}`,
          'Content-Type': 'application/json',
          Prefer: 'return=representation',
        },
        body: JSON.stringify({
          contact_name: name.slice(0, 120),
          phone: phone.slice(0, 30),
          business_name: business.slice(0, 150),
          branch_count: branches,
          plan: plan.slice(0, 80),
          notes: notes ? notes.slice(0, 500) : null,
          status: 'new',
        }),
      });

      if (!dbRes.ok) {
        const detail = await dbRes.text();
        res.status(502).json({ error: 'Failed to save demo request.', detail });
        return;
      }

      persisted = true;
    }

    if (webhookUrl) {
      await fetch(webhookUrl, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json', Accept: 'application/json' },
        body: JSON.stringify({ name, phone, business, branches, plan, notes }),
      }).catch(() => {});
    }

    res.status(201).json({ ok: true, persisted });
    return;
  }

  // Admin endpoints (GET list / PATCH status) require ADMIN_API_KEY
  const providedKey = req.headers['x-admin-key'];
  const keyStr = Array.isArray(providedKey) ? providedKey[0] : providedKey;
  if (!adminKey || keyStr !== adminKey) {
    res.status(401).json({ error: 'Unauthorized' });
    return;
  }

  if (!supabaseUrl || !supabaseKey) {
    res.status(503).json({ error: 'Supabase is not configured yet.' });
    return;
  }

  if (req.method === 'GET') {
    const dbRes = await fetch(`${supabaseUrl}/rest/v1/demo_requests?select=*&order=created_at.desc`, {
      headers: {
        apikey: supabaseKey,
        Authorization: `Bearer ${supabaseKey}`,
      },
    });
    const rows = await dbRes.json();
    res.status(dbRes.ok ? 200 : 502).json(rows);
    return;
  }

  if (req.method === 'PATCH') {
    const body = (typeof req.body === 'string' ? JSON.parse(req.body) : req.body || {}) as DemoPayload;
    const allowed = new Set(['new', 'contacted', 'scheduled', 'closed']);
    if (!body.id || !body.status || !allowed.has(body.status)) {
      res.status(400).json({ error: 'Valid id and status are required.' });
      return;
    }

    const dbRes = await fetch(`${supabaseUrl}/rest/v1/demo_requests?id=eq.${encodeURIComponent(body.id)}`, {
      method: 'PATCH',
      headers: {
        apikey: supabaseKey,
        Authorization: `Bearer ${supabaseKey}`,
        'Content-Type': 'application/json',
      },
      body: JSON.stringify({ status: body.status }),
    });
    res.status(dbRes.ok ? 200 : 502).json({ ok: dbRes.ok });
    return;
  }

  res.status(405).json({ error: 'Method not allowed' });
}
