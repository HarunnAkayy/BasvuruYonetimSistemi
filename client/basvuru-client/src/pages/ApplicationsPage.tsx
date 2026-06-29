import { useEffect, useState } from 'react';
import { Link } from 'react-router-dom';
import { applicationApi } from '../api/applicationApi';
import { useAuth } from '../context/AuthContext';
import { getStatusLabel, normalizeApplicationStatus } from '../utils/applicationStatus';
import type { ApplicationListItem } from '../types';

const STATUS_CLASS: Record<string, string> = {
  Pending: 'status-1',
  UnderReview: 'status-2',
  Approved: 'status-3',
  Rejected: 'status-4',
};

export default function ApplicationsPage() {
  const { fullName, role, logout } = useAuth();
  const [applications, setApplications] = useState<ApplicationListItem[]>([]);
  const [search, setSearch] = useState('');
  const [page, setPage] = useState(1);
  const [totalPages, setTotalPages] = useState(1);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');

  const loadApplications = async () => {
    setLoading(true);
    try {
      const response = await applicationApi.getAll({
        pageNumber: page,
        pageSize: 10,
        search: search || undefined,
        sortBy: 'createdDate',
        sortDescending: true,
      });
      if (response.success) {
        setApplications(response.data.items);
        setTotalPages(response.data.totalPages);
      }
    } catch {
      setError('Başvurular yüklenemedi.');
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    loadApplications();
  }, [page]);

  const handleSearch = (e: React.FormEvent) => {
    e.preventDefault();
    setPage(1);
    loadApplications();
  };

  return (
    <div className="page">
      <header className="header">
        <div>
          <h1>Başvurular</h1>
          <p>{fullName} ({role})</p>
        </div>
        <div className="header-actions">
          {(role === 'Citizen' || role === 'Admin') && (
            <Link to="/applications/new" className="btn-primary">Yeni Başvuru</Link>
          )}
          <button onClick={logout} className="btn-secondary">Çıkış</button>
        </div>
      </header>

      <form onSubmit={handleSearch} className="search-bar">
        <input
          type="text"
          placeholder="Başvuru no, TC, ad soyad ara..."
          value={search}
          onChange={(e) => setSearch(e.target.value)}
        />
        <button type="submit" className="btn-primary">Ara</button>
      </form>

      {error && <div className="error-message">{error}</div>}

      {loading ? (
        <p>Yükleniyor...</p>
      ) : (
        <>
          <table className="data-table">
            <thead>
              <tr>
                <th>Başvuru No</th>
                <th>Vatandaş</th>
                <th>Destek Türü</th>
                <th>Durum</th>
                <th>Tarih</th>
                <th></th>
              </tr>
            </thead>
            <tbody>
              {applications.map((app) => {
                const status = normalizeApplicationStatus(app.status);
                return (
                <tr key={app.id}>
                  <td>{app.applicationNumber}</td>
                  <td>{app.citizenFullName}</td>
                  <td>{app.supportTypeName}</td>
                  <td>
                    <span className={`status ${STATUS_CLASS[status] ?? ''}`}>
                      {getStatusLabel(app.status, app.statusName)}
                    </span>
                  </td>
                  <td>{new Date(app.createdDate).toLocaleDateString('tr-TR')}</td>
                  <td>
                    <Link to={`/applications/${app.id}`} className="link">Detay</Link>
                  </td>
                </tr>
              );})}
            </tbody>
          </table>

          <div className="pagination">
            <button disabled={page <= 1} onClick={() => setPage((p) => p - 1)}>Önceki</button>
            <span>Sayfa {page} / {totalPages}</span>
            <button disabled={page >= totalPages} onClick={() => setPage((p) => p + 1)}>Sonraki</button>
          </div>
        </>
      )}
    </div>
  );
}
