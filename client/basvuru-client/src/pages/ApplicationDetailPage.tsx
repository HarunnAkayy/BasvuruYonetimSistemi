import { useEffect, useState } from 'react';
import { Link, useParams } from 'react-router-dom';
import { applicationApi } from '../api/applicationApi';
import { useAuth } from '../context/AuthContext';
import { ApplicationStatus, getStatusLabel, normalizeApplicationStatus } from '../utils/applicationStatus';
import type { ApplicationDetail, ApplicationNote } from '../types';

export default function ApplicationDetailPage() {
  const { id } = useParams<{ id: string }>();
  const { role } = useAuth();
  const [application, setApplication] = useState<ApplicationDetail | null>(null);
  const [notes, setNotes] = useState<ApplicationNote[]>([]);
  const [newNote, setNewNote] = useState('');
  const [error, setError] = useState('');
  const [loading, setLoading] = useState(true);

  const canManage = role === 'Admin' || role === 'Personnel';
  const canApprove = canManage;

  const loadData = async () => {
    if (!id) return;
    setLoading(true);
    try {
      const [appRes, notesRes] = await Promise.all([
        applicationApi.getById(id),
        applicationApi.getNotes(id),
      ]);
      if (appRes.success) setApplication(appRes.data);
      if (notesRes.success) setNotes(notesRes.data);
    } catch {
      setError('Başvuru yüklenemedi.');
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    loadData();
  }, [id]);

  const handleStatusChange = async (newStatus: string) => {
    if (!id) return;
    setError('');
    try {
      const response = await applicationApi.updateStatus(id, newStatus);
      if (response.success) setApplication(response.data);
    } catch (err: unknown) {
      const axiosErr = err as { response?: { data?: { message?: string } } };
      setError(axiosErr.response?.data?.message || 'Durum güncellenemedi.');
    }
  };

  const handleAddNote = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!id || !newNote.trim()) return;
    try {
      const response = await applicationApi.addNote(id, newNote);
      if (response.success) {
        setNotes((prev) => [response.data, ...prev]);
        setNewNote('');
      }
    } catch {
      setError('Not eklenemedi.');
    }
  };

  const handleDelete = async () => {
    if (!id || !confirm('Başvuruyu silmek istediğinize emin misiniz?')) return;
    try {
      await applicationApi.delete(id);
      window.location.href = '/applications';
    } catch {
      setError('Silme işlemi başarısız.');
    }
  };

  if (loading) return <div className="page"><p>Yükleniyor...</p></div>;
  if (!application) return <div className="page"><p>Başvuru bulunamadı.</p></div>;

  const currentStatus = normalizeApplicationStatus(application.status);

  return (
    <div className="page">
      <header className="header">
        <div>
          <h1>{application.applicationNumber}</h1>
          <p>{application.citizenFullName} - {getStatusLabel(application.status, application.statusName)}</p>
        </div>
        <Link to="/applications" className="btn-secondary">Geri</Link>
      </header>

      {error && <div className="error-message">{error}</div>}

      <div className="detail-grid">
        <div className="detail-card">
          <h3>Başvuru Bilgileri</h3>
          <dl>
            <dt>TC Kimlik No</dt><dd>{application.tcKimlikNo}</dd>
            <dt>Destek Türü</dt><dd>{application.supportTypeName}</dd>
            <dt>Telefon</dt><dd>{application.phoneNumber}</dd>
            <dt>Oluşturulma</dt><dd>{new Date(application.createdDate).toLocaleString('tr-TR')}</dd>
            <dt>Açıklama</dt><dd>{application.description}</dd>
          </dl>
        </div>

        {canManage && (
          <div className="detail-card">
            <h3>İşlemler</h3>
            <div className="action-buttons">
              {currentStatus === ApplicationStatus.Pending && (
                <button onClick={() => handleStatusChange(ApplicationStatus.UnderReview)} className="btn-primary">
                  İncelemeye Al
                </button>
              )}
              {canApprove && currentStatus === ApplicationStatus.UnderReview && (
                <>
                  <button onClick={() => handleStatusChange(ApplicationStatus.Approved)} className="btn-success">Onayla</button>
                  <button onClick={() => handleStatusChange(ApplicationStatus.Rejected)} className="btn-danger">Reddet</button>
                </>
              )}
              {role === 'Admin' && (
                <button onClick={handleDelete} className="btn-danger">Sil</button>
              )}
            </div>
          </div>
        )}
      </div>

      <div className="detail-card">
        <h3>Notlar</h3>
        {canManage && (
          <form onSubmit={handleAddNote} className="note-form">
            <textarea value={newNote} onChange={(e) => setNewNote(e.target.value)} placeholder="Not ekle..." rows={3} required />
            <button type="submit" className="btn-primary">Not Ekle</button>
          </form>
        )}
        <ul className="notes-list">
          {notes.map((note) => (
            <li key={note.id}>
              <strong>{note.createdByName}</strong>
              <span>{new Date(note.createdDate).toLocaleString('tr-TR')}</span>
              <p>{note.note}</p>
            </li>
          ))}
          {notes.length === 0 && <p>Henüz not yok.</p>}
        </ul>
      </div>
    </div>
  );
}
