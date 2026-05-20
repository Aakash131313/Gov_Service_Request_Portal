import { useEffect, useState } from "react";
import { apiClient } from "../api/client";
import { Button } from "../components/Button";
import { Card } from "../components/Card";
import { EmptyState } from "../components/EmptyState";
import { ErrorBanner } from "../components/ErrorBanner";
import { LoadingState } from "../components/LoadingState";
import { StatusBadge } from "../components/StatusBadge";
import type { ServiceRequest } from "../types/requests";
import { formatCategory, formatDateTime, toErrorMessage } from "../utils/format";

interface RequestDetailPageProps {
  requestId: number;
  onBack: () => void;
  onDeleted: () => void;
}

export function RequestDetailPage({ onBack, onDeleted, requestId }: RequestDetailPageProps) {
  const [request, setRequest] = useState<ServiceRequest | null>(null);
  const [isLoading, setIsLoading] = useState(true);
  const [isDeleting, setIsDeleting] = useState(false);
  const [error, setError] = useState("");

  useEffect(() => {
    let isCurrent = true;
    setIsLoading(true);
    setError("");

    apiClient
      .getRequestById(requestId)
      .then((data) => {
        if (isCurrent) setRequest(data);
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
  }, [requestId]);

  async function deleteRequest() {
    const confirmed = window.confirm("Delete this service request?");
    if (!confirmed) return;

    setIsDeleting(true);
    setError("");
    try {
      await apiClient.deleteRequest(requestId);
      onDeleted();
    } catch (caughtError) {
      setError(toErrorMessage(caughtError));
    } finally {
      setIsDeleting(false);
    }
  }

  if (isLoading) return <LoadingState label="Loading request details" />;
  if (error) return <ErrorBanner message={error} />;
  if (!request) return <EmptyState title="Request not found" message="The selected request could not be loaded." />;

  return (
    <div className="page-grid">
      <Card title={request.title} subtitle={`Request #${request.id}`}>
        <div className="detail-actions">
          <Button variant="secondary" onClick={onBack}>Back</Button>
          <Button variant="danger" onClick={deleteRequest} disabled={isDeleting}>
            {isDeleting ? "Deleting..." : "Delete"}
          </Button>
        </div>
        <div className="detail-grid">
          <div>
            <span>Status</span>
            <StatusBadge value={request.status} />
          </div>
          <div>
            <span>Priority</span>
            <StatusBadge tone="priority" value={request.priority} />
          </div>
          <div>
            <span>Category</span>
            <strong>{formatCategory(request.category)}</strong>
          </div>
          <div>
            <span>Department</span>
            <strong>{formatCategory(request.assignedDepartment || "Unassigned")}</strong>
          </div>
          <div>
            <span>Citizen</span>
            <strong>{request.citizenName || "Demo citizen"}</strong>
          </div>
          <div>
            <span>Updated</span>
            <strong>{formatDateTime(request.updatedAt)}</strong>
          </div>
        </div>
        <div className="description-block">
          <h3>Description</h3>
          <p>{request.description}</p>
        </div>
        {request.resolutionNotes && (
          <div className="description-block">
            <h3>Resolution Notes</h3>
            <p>{request.resolutionNotes}</p>
          </div>
        )}
      </Card>
      <Card title="Agency Notes">
        {request.agencyNotes.length === 0 ? (
          <EmptyState title="No agency notes" message="Staff notes will appear here after review activity is added." />
        ) : (
          <div className="note-list">
            {request.agencyNotes.map((note) => (
              <article key={note.id} className="note-item">
                <strong>{note.createdBy}</strong>
                <span>{formatDateTime(note.createdAt)}</span>
                <p>{note.noteText}</p>
              </article>
            ))}
          </div>
        )}
      </Card>
    </div>
  );
}
