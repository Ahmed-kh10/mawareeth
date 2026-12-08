'use client';

import { useState } from 'react';
import { useRouter } from 'next/navigation';
import Link from 'next/link';
import { api } from '@/lib/api';

export default function RegisterPage() {
  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');
  const [error, setError] = useState('');
  const [loading, setLoading] = useState(false);
  const router = useRouter();

  async function handleSubmit(e: React.FormEvent) {
    e.preventDefault();
    setError('');
    setLoading(true);

    try {
      const response = await api.post('/auth/register', { email, password });
      localStorage.setItem('token', response.data.token);
      router.push('/dashboard');
    } catch (err: unknown) {
      const message =
        (err as { response?: { data?: { error?: string } } })?.response?.data
          ?.error ||
        'تعذّر إنشاء الحساب. تأكد أن كلمة المرور قوية بما فيه الكفاية (8 أحرف على الأقل، حرف كبير، رقم، ورمز).';
      setError(message);
    } finally {
      setLoading(false);
    }
  }

  return (
    <main
      style={{
        minHeight: '100vh',
        display: 'flex',
        alignItems: 'center',
        justifyContent: 'center',
        padding: '24px',
      }}
    >
      <form
        onSubmit={handleSubmit}
        style={{
          background: 'var(--glass)',
          backdropFilter: 'blur(16px)',
          border: '1px solid var(--glass-border)',
          borderRadius: '20px',
          padding: '42px 34px',
          maxWidth: '400px',
          width: '100%',
        }}
      >
        <h1
          className="amiri"
          style={{
            fontSize: '1.8rem',
            color: 'var(--gold-glow)',
            textAlign: 'center',
            marginBottom: '30px',
          }}
        >
          إنشاء حساب جديد
        </h1>

        <input
          type="email"
          placeholder="البريد الإلكتروني"
          value={email}
          onChange={(e) => setEmail(e.target.value)}
          required
          style={inputStyle}
        />

        <input
          type="password"
          placeholder="كلمة المرور"
          value={password}
          onChange={(e) => setPassword(e.target.value)}
          required
          style={{ ...inputStyle, marginTop: '16px' }}
        />

        {error && (
          <p
            style={{ color: '#E8847A', fontSize: '0.9rem', marginTop: '12px' }}
          >
            {error}
          </p>
        )}

        <button
          type="submit"
          disabled={loading}
          style={{
            width: '100%',
            marginTop: '24px',
            padding: '14px',
            borderRadius: '40px',
            border: 'none',
            background:
              'linear-gradient(135deg, var(--gold-glow), var(--gold))',
            color: '#1a1205',
            fontWeight: 700,
            fontSize: '1rem',
            cursor: loading ? 'not-allowed' : 'pointer',
            opacity: loading ? 0.6 : 1,
          }}
        >
          {loading ? 'جارٍ الإنشاء...' : 'إنشاء الحساب'}
        </button>

        <p
          style={{
            textAlign: 'center',
            marginTop: '20px',
            color: 'var(--ivory-dim)',
            fontSize: '0.9rem',
          }}
        >
          عندك حساب بالفعل؟{' '}
          <Link href="/login" style={{ color: 'var(--gold-glow)' }}>
            سجّل دخولك
          </Link>
        </p>
      </form>
    </main>
  );
}

const inputStyle: React.CSSProperties = {
  width: '100%',
  padding: '14px 16px',
  borderRadius: '12px',
  border: '1px solid var(--glass-border)',
  background: 'rgba(255,255,255,0.03)',
  color: 'var(--ivory)',
  fontSize: '1rem',
  outline: 'none',
};
