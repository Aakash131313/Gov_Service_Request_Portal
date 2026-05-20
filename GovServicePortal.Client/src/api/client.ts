import type {
  ApiErrorBody,
  CreateServiceRequest,
  HealthCheck,
  RequestFilters,
  ServiceRequest,
  SummaryReport,
  UpdateRequestStatus,
  UpdateServiceRequest
} from "../types/requests";

const baseUrl = (import.meta.env.VITE_API_BASE_URL || "http://localhost:5157").replace(/\/$/, "");

async function request<T>(path: string, options: RequestInit = {}): Promise<T> {
  const { headers, ...requestOptions } = options;

  const response = await fetch(`${baseUrl}${path}`, {
    ...requestOptions,
    headers: {
      "Content-Type": "application/json",
      ...headers
    }
  });

  if (!response.ok) {
    let body: ApiErrorBody | undefined;

    try {
      body = await response.json();
    } catch {
      body = undefined;
    }

    const validationMessages = body?.errors
      ? Object.values(body.errors).flat().join(" ")
      : undefined;

    throw new Error(body?.message || validationMessages || `Request failed with status ${response.status}.`);
  }

  if (response.status === 204) {
    return undefined as T;
  }

  return response.json() as Promise<T>;
}

function toQueryString(filters: RequestFilters): string {
  const query = new URLSearchParams();

  Object.entries(filters).forEach(([key, value]) => {
    if (value) {
      query.set(key, value);
    }
  });

  const serialized = query.toString();
  return serialized ? `?${serialized}` : "";
}

export const apiClient = {
  healthCheck: () => request<HealthCheck>("/api/health"),
  getRequests: (filters: RequestFilters = {}) => request<ServiceRequest[]>(`/api/requests${toQueryString(filters)}`),
  getRequestById: (id: number) => request<ServiceRequest>(`/api/requests/${id}`),
  createRequest: (payload: CreateServiceRequest) =>
    request<ServiceRequest>("/api/requests", {
      method: "POST",
      body: JSON.stringify(payload)
    }),
  updateRequest: (id: number, payload: UpdateServiceRequest) =>
    request<ServiceRequest>(`/api/requests/${id}`, {
      method: "PUT",
      body: JSON.stringify(payload)
    }),
  updateRequestStatus: (id: number, payload: UpdateRequestStatus) =>
    request<ServiceRequest>(`/api/requests/${id}/status`, {
      method: "PATCH",
      headers: {
        "X-User-Role": "Staff"
      },
      body: JSON.stringify(payload)
    }),
  deleteRequest: (id: number) =>
    request<void>(`/api/requests/${id}`, {
      method: "DELETE"
    }),
  getReportSummary: () => request<SummaryReport>("/api/reports/summary")
};
