import { useEffect, useState } from "react";
import { apiClient } from "../api/client";
import { Card } from "../components/Card";
import { ErrorBanner } from "../components/ErrorBanner";
import { SelectInput } from "../components/Field";
import { LoadingState } from "../components/LoadingState";
import { RequestList } from "../components/RequestList";
import type { RequestFilters, RequestPriority, RequestStatus, ServiceRequest } from "../types/requests";
import { departments, requestCategories, requestPriorities, requestStatuses } from "../utils/constants";
import { toErrorMessage } from "../utils/format";

interface RequestListPageProps {
  onSelectRequest: (requestId: number) => void;
}

export function RequestListPage({ onSelectRequest }: RequestListPageProps) {
  const [filters, setFilters] = useState<RequestFilters>({});
  const [requests, setRequests] = useState<ServiceRequest[]>([]);
  const [isLoading, setIsLoading] = useState(true);
  const [error, setError] = useState("");

  useEffect(() => {
    let isCurrent = true;
    setIsLoading(true);
    setError("");

    apiClient
      .getRequests(filters)
      .then((data) => {
        if (isCurrent) setRequests(data);
      })
      .catch((caughtError) => {
        if (isCurrent) setError(toErrorMessage(caughtError));
      })
      .finally(() => {
        if (isCurrent) setIsLoading(false);
      });

    return () => {
      isCurrent = false;
    };
  }, [filters]);

  return (
    <Card title="Service Requests" subtitle="Filter and review citizen service request activity.">
      <div className="filters">
        <SelectInput value={filters.status || ""} onChange={(event) => setFilters((current) => ({ ...current, status: event.target.value as RequestStatus || undefined }))}>
          <option value="">All statuses</option>
          {requestStatuses.map((status) => (
            <option key={status} value={status}>
              {status}
            </option>
          ))}
        </SelectInput>
        <SelectInput value={filters.category || ""} onChange={(event) => setFilters((current) => ({ ...current, category: event.target.value || undefined }))}>
          <option value="">All categories</option>
          {requestCategories.map((category) => (
            <option key={category.name} value={category.name}>
              {category.label}
            </option>
          ))}
        </SelectInput>
        <SelectInput value={filters.priority || ""} onChange={(event) => setFilters((current) => ({ ...current, priority: event.target.value as RequestPriority || undefined }))}>
          <option value="">All priorities</option>
          {requestPriorities.map((priority) => (
            <option key={priority} value={priority}>
              {priority}
            </option>
          ))}
        </SelectInput>
        <SelectInput value={filters.department || ""} onChange={(event) => setFilters((current) => ({ ...current, department: event.target.value || undefined }))}>
          <option value="">All departments</option>
          {departments.map((department) => (
            <option key={department} value={department}>
              {department}
            </option>
          ))}
        </SelectInput>
      </div>
      {error && <ErrorBanner message={error} />}
      {isLoading ? <LoadingState label="Loading requests" /> : <RequestList requests={requests} onSelect={onSelectRequest} />}
    </Card>
  );
}
