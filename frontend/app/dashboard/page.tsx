'use client';

import { useState, useEffect } from 'react';
import { useRouter } from 'next/navigation';
import { api } from '@/lib/api';

const HEIR_TYPES = [
  { value: 'Husband', label: 'الزوج' },
  { value: 'Wife', label: 'الزوجة' },
  { value: 'Son', label: 'الابن' },
  { value: 'Daughter', label: 'البنت' },
  { value: 'Father', label: 'الأب' },
  { value: 'Mother', label: 'الأم' },
];

type HeirEntry = { type: string; count: number };
type ResultHeir = {
  type: string;
  count: number;
  share: string;
  isBlocked: boolean;
};
type CaseResult = { id: string; status: string; heirs: ResultHeir[] };

export default function DashboardPage() {
  const [heirs, setHeirs] = useState<HeirEntry[]>([]);
  const [selectedType, setSelectedType] = useState(HEIR_TYPES[0].value);
  const [count, setCount] = useState(1);
  const [result, setResult] = useState<CaseResult | null>(null);
  const [error, setError] = useState('');
  const [loading, setLoading] = useState(false);
  const [checkingAuth, setCheckingAuth] = useState(true);
  const router = useRouter();

  useEffect(() => {
    const token = localStorage.getItem('token');

    if (!token) {
      router.replace('/login');
    } else {
      setTimeout(() => {
        setCheckingAuth(false);
      }, 0);
    }
  }, [router]);

  function handleLogout() {
    localStorage.removeItem('token');
    router.push('/login');
  }

  function getAuthHeaders() {
    const token = localStorage.getItem('token');
    if (!token) {
      router.push('/login');
      return null;
    }
    return { Authorization: `Bearer ${token}` };
  }

  function addHeirToList() {
    if (heirs.some((h) => h.type === selectedType)) {
      setError('هذا النوع مُضاف بالفعل.');
      return;
    }
    setHeirs([...heirs, { type: selectedType, count }]);
    setError('');
  }

  function removeHeir(type: string) {
    setHeirs(heirs.filter((h) => h.type !== type));
  }

  async function handleCalculate() {
    const headers = getAuthHeaders();
    if (!headers) return;

    setLoading(true);
    setError('');

    try {
      const createRes = await api.post('/inheritance-cases', {}, { headers });
      const caseId = createRes.data.id;

      for (const heir of heirs) {
        await api.post(
          `/inheritance-cases/${caseId}/heirs`,
          { heirType: heir.type, count: heir.count },
          { headers },
        );
      }

      await api.post(`/inheritance-cases/${caseId}/calculate`, {}, { headers });

      const finalRes = await api.get(`/inheritance-cases/${caseId}`, {
        headers,
      });
      setResult(finalRes.data);
    } catch (err: unknown) {
      const message =
        (err as { response?: { data?: { error?: string } } })?.response?.data
          ?.error || 'حدث خطأ أثناء الحساب. تأكد من صحة تركيبة الورثة.';
      setError(message);
    } finally {
      setLoading(false);
    }
  }

  if (checkingAuth) {
    return null;
  }

  const cardStyle: React.CSSProperties = {
    background: 'var(--glass)',
    backdropFilter: 'blur(16px)',
    border: '1px solid var(--glass-border)',
    borderRadius: '20px',
    padding: '32px',
    maxWidth: '560px',
    width: '100%',
    margin: '0 auto 24px',
  };

  return (
    <main style={{ minHeight: '100vh', padding: '60px 24px' }}>
      <div
        style={{
          display: 'flex',
          justifyContent: 'space-between',
          alignItems: 'center',
          maxWidth: '560px',
          margin: '0 auto 30px',
        }}
      >
        <h1
          className="amiri"
          style={{ fontSize: '1.8rem', color: 'var(--gold-glow)' }}
        >
          حاسبة الفرائض
        </h1>
        <button
          onClick={handleLogout}
          style={{
            background: 'transparent',
            border: '1px solid var(--glass-border)',
            color: 'var(--ivory-dim)',
            padding: '8px 18px',
            borderRadius: '30px',
            cursor: 'pointer',
            fontSize: '0.9rem',
          }}
        >
          تسجيل خروج
        </button>
      </div>

      <div style={cardStyle}>
        <h2
          style={{
            fontSize: '1.1rem',
            marginBottom: '16px',
            color: 'var(--ivory)',
          }}
        >
          أضف وارثًا
        </h2>

        <div style={{ display: 'flex', gap: '10px', flexWrap: 'wrap' }}>
          <select
            value={selectedType}
            onChange={(e) => setSelectedType(e.target.value)}
            style={{
              flex: '1 1 160px',
              padding: '12px',
              borderRadius: '10px',
              border: '1px solid var(--glass-border)',
              background: 'rgba(255,255,255,0.03)',
              color: 'var(--ivory)',
            }}
          >
            {HEIR_TYPES.map((t) => (
              <option key={t.value} value={t.value} style={{ color: '#000' }}>
                {t.label}
              </option>
            ))}
          </select>

          <input
            type="number"
            min={1}
            value={count}
            onChange={(e) => setCount(Number(e.target.value))}
            style={{
              width: '80px',
              padding: '12px',
              borderRadius: '10px',
              border: '1px solid var(--glass-border)',
              background: 'rgba(255,255,255,0.03)',
              color: 'var(--ivory)',
            }}
          />

          <button
            onClick={addHeirToList}
            style={{
              padding: '12px 20px',
              borderRadius: '10px',
              border: 'none',
              background: 'var(--gold)',
              color: '#1a1205',
              fontWeight: 700,
              cursor: 'pointer',
            }}
          >
            إضافة
          </button>
        </div>

        {heirs.length > 0 && (
          <ul style={{ marginTop: '20px', listStyle: 'none' }}>
            {heirs.map((h) => (
              <li
                key={h.type}
                style={{
                  display: 'flex',
                  justifyContent: 'space-between',
                  padding: '10px 0',
                  borderBottom: '1px solid var(--line)',
                }}
              >
                <span>
                  {HEIR_TYPES.find((t) => t.value === h.type)?.label} (×
                  {h.count})
                </span>
                <button
                  onClick={() => removeHeir(h.type)}
                  style={{
                    background: 'none',
                    border: 'none',
                    color: '#E8847A',
                    cursor: 'pointer',
                  }}
                >
                  حذف
                </button>
              </li>
            ))}
          </ul>
        )}

        {error && (
          <p style={{ color: '#E8847A', marginTop: '14px' }}>{error}</p>
        )}

        <button
          onClick={handleCalculate}
          disabled={loading || heirs.length === 0}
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
            cursor: loading ? 'not-allowed' : 'pointer',
            opacity: loading || heirs.length === 0 ? 0.5 : 1,
          }}
        >
          {loading ? 'جارٍ الحساب...' : 'احسب التوزيع'}
        </button>
      </div>

      {result && (
        <div style={cardStyle}>
          <h2
            className="amiri"
            style={{ color: 'var(--gold-glow)', marginBottom: '16px' }}
          >
            نتيجة التوزيع
          </h2>
          {result.heirs.map((h) => (
            <div
              key={h.type}
              style={{
                display: 'flex',
                justifyContent: 'space-between',
                padding: '12px 0',
                borderBottom: '1px solid var(--line)',
              }}
            >
              <span>{HEIR_TYPES.find((t) => t.value === h.type)?.label}</span>
              <span
                style={{
                  color: h.isBlocked ? 'var(--ivory-dim)' : 'var(--gold-glow)',
                }}
              >
                {h.isBlocked ? 'محجوب' : h.share}
              </span>
            </div>
          ))}
        </div>
      )}
    </main>
  );
}
