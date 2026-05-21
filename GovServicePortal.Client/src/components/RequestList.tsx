import type { ServiceRequest } from "../types/requests";
import { formatCategory, formatDateTime } from "../utils/format";
import { EmptyState } from "./EmptyState";
import { StatusBadge } from "./StatusBadge";

interface RequestListProps {
  requests: ServiceRequest[];
  onSelect: (requestId: number) => void;
  compact?: boolean;
}

export function RequestList({ compact = false, onSelect, requests }: RequestListProps) {
  if (requests.length === 0) {
    return <EmptyState title="No matching requests" message="Clear one or more filters, or submit a new demo service request." />;
  }

  return (
    <div className="request-table-wrap">
      <table className="request-table">
        <thead>
          <tr>
            <th>Request</th>
            <th>Status</th>
            <th>Priority</th>
            {!compact && <th>Category</th>}
            <th>Department</th>
            {!compact && <th>Updated</th>}
          </tr>
        </thead>
        <tbody>
          {requests.map((request) => (
            <tr key={request.id} onClick={() => onSelect(request.id)}>
              <td>
                <strong>{request.title}</strong>
                <span>#{request.id} - {request.citizenName || "Demo citizen"}</span>
              </td>
              <td>
                <StatusBadge value={request.status} />
              </td>
              <td>
                <StatusBadge tone="priority" value={request.priority} />
              </td>
              {!compact && <td>{formatCategory(request.category)}</td>}
              <td>{formatCategory(request.assignedDepartment || "Unassigned")}</td>
              {!compact && <td>{formatDateTime(request.updatedAt)}</td>}
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  );
}
