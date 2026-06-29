export const ApplicationStatus = {
  Pending: 'Pending',
  UnderReview: 'UnderReview',
  Approved: 'Approved',
  Rejected: 'Rejected',
} as const;

export type ApplicationStatusName = (typeof ApplicationStatus)[keyof typeof ApplicationStatus];

const STATUS_FROM_NUMBER: Record<number, ApplicationStatusName> = {
  1: ApplicationStatus.Pending,
  2: ApplicationStatus.UnderReview,
  3: ApplicationStatus.Approved,
  4: ApplicationStatus.Rejected,
};

const STATUS_LABELS: Record<ApplicationStatusName, string> = {
  Pending: 'Beklemede',
  UnderReview: 'İnceleniyor',
  Approved: 'Onaylandı',
  Rejected: 'Reddedildi',
};

export function normalizeApplicationStatus(status: number | string): ApplicationStatusName {
  if (typeof status === 'string') {
    return status as ApplicationStatusName;
  }
  return STATUS_FROM_NUMBER[status] ?? ApplicationStatus.Pending;
}

export function toApiStatus(status: number | string): ApplicationStatusName {
  return normalizeApplicationStatus(status);
}

export function getStatusLabel(status: number | string, fallback?: string): string {
  const normalized = normalizeApplicationStatus(status);
  return STATUS_LABELS[normalized] ?? fallback ?? normalized;
}
