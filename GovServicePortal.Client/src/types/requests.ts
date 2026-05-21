export type RequestStatus = "Submitted" | "InReview" | "Resolved" | "Rejected";

export type RequestPriority = "Low" | "Medium" | "High" | "Urgent";

export interface AgencyNote {
  id: number;
  serviceRequestId: number;
  noteText: string;
  createdBy: string;
  createdAt: string;
}

export interface ServiceRequest {
  id: number;
  citizenId: number;
  citizenName: string;
  title: string;
  description: string;
  requestCategoryId: number;
  category: string;
  status: RequestStatus;
  priority: RequestPriority;
  createdAt: string;
  updatedAt: string;
  assignedDepartment?: string | null;
  resolutionNotes?: string | null;
  agencyNotes: AgencyNote[];
}

export interface CreateServiceRequest {
  citizenId?: number;
  citizenFirstName?: string;
  citizenLastName?: string;
  citizenEmail?: string;
  citizenPhoneNumber?: string;
  citizenMailingAddress?: string;
  title: string;
  description: string;
  requestCategoryId: number;
  priority: RequestPriority;
  assignedDepartment?: string;
}

export interface UpdateServiceRequest {
  title?: string;
  description?: string;
  requestCategoryId?: number;
  status?: RequestStatus;
  priority?: RequestPriority;
  assignedDepartment?: string | null;
  resolutionNotes?: string | null;
}

export interface UpdateRequestStatus {
  status: RequestStatus;
  resolutionNotes?: string | null;
}

export interface RequestFilters {
  status?: RequestStatus;
  category?: string;
  priority?: RequestPriority;
  department?: string;
}

export interface ReportGroup {
  name: string;
  count: number;
}

export interface SummaryReport {
  totalRequests: number;
  openRequests: number;
  resolvedRequests: number;
  averageDaysOpen: number;
  requestsByCategory: ReportGroup[];
  requestsByStatus: ReportGroup[];
}

export interface HealthCheck {
  status: string;
  service: string;
  timestampUtc: string;
}

export interface ApiErrorBody {
  message?: string;
  errors?: Record<string, string[]>;
}
