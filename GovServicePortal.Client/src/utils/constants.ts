import type { RequestPriority, RequestStatus } from "../types/requests";

export const requestStatuses: RequestStatus[] = ["Submitted", "InReview", "Resolved", "Rejected"];

export const requestPriorities: RequestPriority[] = ["Low", "Medium", "High", "Urgent"];

export const requestCategories = [
  { id: 1, name: "PublicWorks", label: "Public Works" },
  { id: 2, name: "MotorVehicles", label: "Motor Vehicles" },
  { id: 3, name: "Permits", label: "Permits" },
  { id: 4, name: "BenefitsSupport", label: "Benefits Support" },
  { id: 5, name: "AddressChange", label: "Address Change" }
];

export const departments = ["PublicWorks", "MotorVehicles", "Permits", "BenefitsSupport", "AddressChange"];

export const demoCitizenId = 1;
