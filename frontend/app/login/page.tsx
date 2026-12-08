'use client';

import { useState } from 'react';
import { useRouter } from 'next/navigation';
import { api } from '@/lib/api';

export default function LoginPage() {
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
      const response = await api.post('/auth/login', { email, password });
      localStorage.setItem('token', response.data.token);
      router.push('/dashboard');
    } catch {
      setError('بيانات الدخول غير صحيحة.');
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
          تسجيل الدخول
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
          {loading ? 'جارٍ الدخول...' : 'دخول'}
        </button>
        <p
          style={{
            textAlign: 'center',
            marginTop: '20px',
            color: 'var(--ivory-dim)',
            fontSize: '0.9rem',
          }}
        >
          معندكش حساب؟{' '}
          <a href="/register" style={{ color: 'var(--gold-glow)' }}>
            اعمل حساب جديد
          </a>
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
