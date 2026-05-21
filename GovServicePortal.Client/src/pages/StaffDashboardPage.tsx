import { FormEvent, useEffect, useState } from "react";
import { apiClient } from "../api/client";
import { Button } from "../components/Button";
import { Card } from "../components/Card";
import { ErrorBanner } from "../components/ErrorBanner";
import { Field, SelectInput, TextArea } from "../components/Field";
import { LoadingState } from "../components/LoadingState";
import { RequestList } from "../components/RequestList";
import type { RequestStatus, ServiceRequest, SummaryReport } from "../types/requests";
import { requestStatuses } from "../utils/constants";
import { toErrorMessage } from "../utils/format";

interface StaffDashboardPageProps {
  onSelectRequest: (requestId: number) => void;
}

export function StaffDashboardPage({ onSelectRequest }: StaffDashboardPageProps) {
  const [summary, setSummary] = useState<SummaryReport | null>(null);
  const [requests, setRequests] = useState<ServiceRequest[]>([]);
  const [selectedRequestId, setSelectedRequestId] = useState("");
  const [status, setStatus] = useState<RequestStatus>("InReview");
  const [resolutionNotes, setResolutionNotes] = useState("");
  const [isLoading, setIsLoading] = useState(true);
  const [isUpdating, setIsUpdating] = useState(false);
  const [message, setMessage] = useState("");
  const [error, setError] = useState("");

  async function loadDashboard() {
    setIsLoading(true);
    setError("");
    try {
      const [summaryData, requestData] = await Promise.all([
        apiClient.getReportSummary(),
        apiClient.getRequests()
      ]);
      setSummary(summaryData);
      setRequests(requestData);
      if (!selectedRequestId && requestData.length > 0) {
        setSelectedRequestId(String(requestData[0].id));
      }
    } catch (caughtError) {
      setError(toErrorMessage(caughtError));
    } finally {
      setIsLoading(false);
    }
  }

  useEffect(() => {
    void loadDashboard();
  }, []);

  async function updateStatus(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    setMessage("");
    setError("");

    if (!selectedRequestId) {
      setError("Select a request to update.");
      return;
    }

    if (status === "Resolved" && !resolutionNotes.trim()) {
      setError("Resolution notes are required when resolving a request.");
      return;
    }

    setIsUpdating(true);
    try {
      const updated = await apiClient.updateRequestStatus(Number(selectedRequestId), {
        status,
        resolutionNotes: status === "Resolved" ? resolutionNotes.trim() : null
      });
      setMessage(`Request #${updated.id} moved to ${updated.status}.`);
      setResolutionNotes("");
      await loadDashboard();
    } catch (caughtError) {
      setError(toErrorMessage(caughtError));
    } finally {
      setIsUpdating(false);
    }
  }

  if (isLoading) return <LoadingState label="Loading staff dashboard" />;

  return (
    <div className="dashboard-grid">
      {error && <ErrorBanner message={error} />}
      {message && <div className="success-banner">{message}</div>}
      <div className="metric-grid">
        <MetricCard label="Total Requests" value={summary?.totalRequests ?? 0} />
        <MetricCard label="Open Requests" value={summary?.openRequests ?? 0} />
        <MetricCard label="Resolved Requests" value={summary?.resolvedRequests ?? 0} />
        <MetricCard label="Avg Days Open" value={summary?.averageDaysOpen ?? 0} />
      </div>
      <Card title="Staff Workflow" subtitle="Update request status using the staff role header.">
        <form className="status-form" onSubmit={updateStatus}>
          <Field label="Request">
            <SelectInput value={selectedRequestId} onChange={(event) => setSelectedRequestId(event.target.value)}>
              {requests.length === 0 && <option value="">No requests available</option>}
              {requests.map((request) => (
                <option key={request.id} value={request.id}>
                  #{request.id} - {request.title}
                </option>
              ))}
            </SelectInput>
          </Field>
          <Field label="Status">
            <SelectInput value={status} onChange={(event) => setStatus(event.target.value as RequestStatus)}>
              {requestStatuses.filter((item) => item !== "Submitted").map((item) => (
                <option key={item} value={item}>
                  {item}
                </option>
              ))}
            </SelectInput>
          </Field>
          {status === "Resolved" && (
            <Field label="Resolution Notes">
              <TextArea value={resolutionNotes} onChange={(event) => setResolutionNotes(event.target.value)} />
            </Field>
          )}
          <Button disabled={isUpdating || requests.length === 0}>{isUpdating ? "Updating..." : "Update Status"}</Button>
        </form>
      </Card>
      <Card title="Current Request Queue">
        <RequestList compact requests={requests} onSelect={onSelectRequest} />
      </Card>
      <Card title="Requests By Category">
        <GroupList items={summary?.requestsByCategory ?? []} />
      </Card>
      <Card title="Requests By Status">
        <GroupList items={summary?.requestsByStatus ?? []} />
      </Card>
    </div>
  );
}

function MetricCard({ label, value }: { label: string; value: number }) {
  return (
    <div className="metric-card">
      <span>{label}</span>
      <strong>{value}</strong>
    </div>
  );
}

function GroupList({ items }: { items: { name: string; count: number }[] }) {
  if (items.length === 0) {
    return <p className="muted-text">No report data available.</p>;
  }

  return (
    <div className="group-list">
      {items.map((item) => (
        <div key={item.name}>
          <span>{item.name}</span>
          <strong>{item.count}</strong>
        </div>
      ))}
    </div>
  );
}
