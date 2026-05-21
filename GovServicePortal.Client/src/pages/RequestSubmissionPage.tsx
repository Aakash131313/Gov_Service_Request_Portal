import { FormEvent, useState } from "react";
import { apiClient } from "../api/client";
import { Button } from "../components/Button";
import { Card } from "../components/Card";
import { ErrorBanner } from "../components/ErrorBanner";
import { Field, SelectInput, TextArea, TextInput } from "../components/Field";
import type { RequestPriority } from "../types/requests";
import { departments, requestCategories, requestPriorities } from "../utils/constants";
import { toErrorMessage } from "../utils/format";

interface SubmissionForm {
  firstName: string;
  lastName: string;
  email: string;
  phoneNumber: string;
  mailingAddress: string;
  title: string;
  description: string;
  requestCategoryId: string;
  priority: RequestPriority;
  assignedDepartment: string;
}

const initialForm: SubmissionForm = {
  firstName: "",
  lastName: "",
  email: "",
  phoneNumber: "",
  mailingAddress: "",
  title: "",
  description: "",
  requestCategoryId: "1",
  priority: "Medium",
  assignedDepartment: "PublicWorks"
};

export function RequestSubmissionPage() {
  const [form, setForm] = useState<SubmissionForm>(initialForm);
  const [errors, setErrors] = useState<Partial<Record<keyof SubmissionForm, string>>>({});
  const [message, setMessage] = useState("");
  const [apiError, setApiError] = useState("");
  const [isSubmitting, setIsSubmitting] = useState(false);

  function updateField<K extends keyof SubmissionForm>(field: K, value: SubmissionForm[K]) {
    setForm((current) => ({ ...current, [field]: value }));
  }

  function validate() {
    const nextErrors: Partial<Record<keyof SubmissionForm, string>> = {};

    if (!form.firstName.trim()) nextErrors.firstName = "First name is required.";
    if (!form.lastName.trim()) nextErrors.lastName = "Last name is required.";
    if (!/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(form.email)) nextErrors.email = "Enter a valid email address.";
    if (form.phoneNumber && form.phoneNumber.replace(/\D/g, "").length < 7) {
      nextErrors.phoneNumber = "Enter a valid phone number.";
    }
    if (!form.title.trim()) nextErrors.title = "Title is required.";
    if (form.title.length > 150) nextErrors.title = "Title must be 150 characters or fewer.";
    if (!form.description.trim()) nextErrors.description = "Description is required.";
    if (form.description.length > 2000) nextErrors.description = "Description must be 2000 characters or fewer.";
    if (!form.requestCategoryId) nextErrors.requestCategoryId = "Category is required.";

    setErrors(nextErrors);
    return Object.keys(nextErrors).length === 0;
  }

  async function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    setMessage("");
    setApiError("");

    if (!validate()) return;

    setIsSubmitting(true);
    try {
      const created = await apiClient.createRequest({
        citizenFirstName: form.firstName.trim(),
        citizenLastName: form.lastName.trim(),
        citizenEmail: form.email.trim(),
        citizenPhoneNumber: form.phoneNumber.trim() || undefined,
        citizenMailingAddress: form.mailingAddress.trim() || undefined,
        title: form.title.trim(),
        description: form.description.trim(),
        requestCategoryId: Number(form.requestCategoryId),
        priority: form.priority,
        assignedDepartment: form.assignedDepartment
      });
      setMessage(`Request #${created.id} was submitted successfully.`);
      setForm(initialForm);
      setErrors({});
    } catch (error) {
      setApiError(toErrorMessage(error));
    } finally {
      setIsSubmitting(false);
    }
  }

  return (
    <div className="page-grid">
      <Card title="Citizen Request Submission" subtitle="Capture the request details and citizen contact information.">
        {apiError && <ErrorBanner message={apiError} />}
        {message && <div className="success-banner">{message}</div>}
        <form className="form-grid" onSubmit={handleSubmit}>
          <Field label="First Name" error={errors.firstName}>
            <TextInput value={form.firstName} onChange={(event) => updateField("firstName", event.target.value)} />
          </Field>
          <Field label="Last Name" error={errors.lastName}>
            <TextInput value={form.lastName} onChange={(event) => updateField("lastName", event.target.value)} />
          </Field>
          <Field label="Email" error={errors.email}>
            <TextInput type="email" value={form.email} onChange={(event) => updateField("email", event.target.value)} />
          </Field>
          <Field label="Phone" error={errors.phoneNumber}>
            <TextInput value={form.phoneNumber} onChange={(event) => updateField("phoneNumber", event.target.value)} />
          </Field>
          <Field label="Mailing Address">
            <TextInput value={form.mailingAddress} onChange={(event) => updateField("mailingAddress", event.target.value)} />
          </Field>
          <Field label="Title" error={errors.title}>
            <TextInput value={form.title} onChange={(event) => updateField("title", event.target.value)} />
          </Field>
          <Field label="Category" error={errors.requestCategoryId}>
            <SelectInput value={form.requestCategoryId} onChange={(event) => updateField("requestCategoryId", event.target.value)}>
              {requestCategories.map((category) => (
                <option key={category.id} value={category.id}>
                  {category.label}
                </option>
              ))}
            </SelectInput>
          </Field>
          <Field label="Priority">
            <SelectInput value={form.priority} onChange={(event) => updateField("priority", event.target.value as RequestPriority)}>
              {requestPriorities.map((priority) => (
                <option key={priority} value={priority}>
                  {priority}
                </option>
              ))}
            </SelectInput>
          </Field>
          <Field label="Department">
            <SelectInput value={form.assignedDepartment} onChange={(event) => updateField("assignedDepartment", event.target.value)}>
              {departments.map((department) => (
                <option key={department} value={department}>
                  {department}
                </option>
              ))}
            </SelectInput>
          </Field>
          <Field label="Description" error={errors.description}>
            <TextArea value={form.description} onChange={(event) => updateField("description", event.target.value)} />
          </Field>
          <div className="form-actions">
            <Button disabled={isSubmitting}>{isSubmitting ? "Submitting..." : "Submit Request"}</Button>
          </div>
        </form>
      </Card>
    </div>
  );
}
