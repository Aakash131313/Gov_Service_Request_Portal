import type { RequestPriority, RequestStatus } from "../types/requests";

interface StatusBadgeProps {
  value: RequestStatus | RequestPriority;
  tone?: "status" | "priority";
}

export function StatusBadge({ tone = "status", value }: StatusBadgeProps) {
  return <span className={`badge ${tone}-${value.toLowerCase()}`}>{value}</span>;
}
