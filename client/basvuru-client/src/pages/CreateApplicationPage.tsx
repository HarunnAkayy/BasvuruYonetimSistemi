import { useState } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import { applicationApi } from '../api/applicationApi';
import { useAuth } from '../context/AuthContext';

const SUPPORT_TYPES = [
  { value: 1, label: 'Gıda' },
  { value: 2, label: 'Barınma' },
  { value: 3, label: 'Eğitim' },
  { value: 4, label: 'Sağlık' },
  { value: 5, label: 'Diğer' },
];

export default function CreateApplicationPage() {
  const { role } = useAuth();
  const navigate = useNavigate();
  const [form, setForm] = useState({
    tcKimlikNo: '',
    firstName: '',
    lastName: '',
    birthDate: '',
    phoneNumber: '',
    supportType: 1,
    description: '',
  });
  const [error, setError] = useState('');
  const [loading, setLoading] = useState(false);

  const handleChange = (e: React.ChangeEvent<HTMLInputElement | HTMLTextAreaElement | HTMLSelectElement>) => {
    const { name, value } = e.target;
    setForm((prev) => ({ ...prev, [name]: name === 'supportType' ? Number(value) : value }));
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setError('');
    setLoading(true);
    try {
      const payload = isCitizen
        ? { supportType: form.supportType, description: form.description }
        : form;
      const response = await applicationApi.create(payload);
      if (response.success) {
        navigate(`/applications/${response.data.id}`);
      } else {
        setError(response.message);
      }
    } catch (err: unknown) {
      const axiosErr = err as { response?: { data?: { message?: string; errors?: string[] } } };
      setError(axiosErr.response?.data?.message || axiosErr.response?.data?.errors?.[0] || 'Başvuru oluşturulamadı.');
    } finally {
      setLoading(false);
    }
  };

  const isCitizen = role === 'Citizen';

  return (
    <div className="page">
      <header className="header">
        <h1>Yeni Başvuru</h1>
        <Link to="/applications" className="btn-secondary">Geri</Link>
      </header>

      <form onSubmit={handleSubmit} className="form-card">
        {!isCitizen && (
          <>
            <div className="form-row">
              <div className="form-group">
                <label>TC Kimlik No</label>
                <input name="tcKimlikNo" value={form.tcKimlikNo} onChange={handleChange} maxLength={11} required />
              </div>
              <div className="form-group">
                <label>Telefon</label>
                <input name="phoneNumber" value={form.phoneNumber} onChange={handleChange} required />
              </div>
            </div>
            <div className="form-row">
              <div className="form-group">
                <label>Ad</label>
                <input name="firstName" value={form.firstName} onChange={handleChange} required />
              </div>
              <div className="form-group">
                <label>Soyad</label>
                <input name="lastName" value={form.lastName} onChange={handleChange} required />
              </div>
            </div>
            <div className="form-group">
              <label>Doğum Tarihi</label>
              <input name="birthDate" type="date" value={form.birthDate} onChange={handleChange} required />
            </div>
          </>
        )}

        <div className="form-group">
          <label>Destek Türü</label>
          <select name="supportType" value={form.supportType} onChange={handleChange}>
            {SUPPORT_TYPES.map((t) => (
              <option key={t.value} value={t.value}>{t.label}</option>
            ))}
          </select>
        </div>

        <div className="form-group">
          <label>Açıklama (min 10 karakter)</label>
          <textarea name="description" value={form.description} onChange={handleChange} rows={5} required minLength={10} maxLength={1000} />
        </div>

        {error && <div className="error-message">{error}</div>}

        <button type="submit" disabled={loading} className="btn-primary">
          {loading ? 'Kaydediliyor...' : 'Başvuru Oluştur'}
        </button>
      </form>
    </div>
  );
}
