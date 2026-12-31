-- Run this once in your free Supabase SQL Editor (https://supabase.com)
create table if not exists public.demo_requests (
  id uuid primary key default gen_random_uuid(),
  contact_name text not null,
  phone text not null,
  business_name text not null,
  branch_count integer not null default 1,
  plan text not null default 'Starter',
  notes text,
  status text not null default 'new',
  created_at timestamptz not null default now()
);

alter table public.demo_requests enable row level security;
