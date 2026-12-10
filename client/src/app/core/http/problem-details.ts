import { HttpErrorResponse } from '@angular/common/http';
import { FormGroup } from '@angular/forms';

/** RFC 7807 body returned by the API for every error. */
export interface ProblemDetails {
  title?: string;
  detail?: string;
  status?: number;
  errors?: Record<string, string[]>;
}

export function toProblemDetails(error: unknown): ProblemDetails {
  if (!(error instanceof HttpErrorResponse)) {
    return { title: 'Unexpected error' };
  }
  if (error.status === 0) {
    return { title: 'Cannot reach the server', detail: 'Check that the API is running and try again.' };
  }
  if (error.error && typeof error.error === 'object') {
    return error.error as ProblemDetails;
  }
  return { title: error.statusText || 'Request failed', status: error.status };
}

export function problemMessage(problem: ProblemDetails): string {
  return problem.detail ?? problem.title ?? 'Request failed';
}

/**
 * Shows server validation errors on the matching form controls.
 * Returns the messages that have no matching control so they can be shown as a general error.
 */
export function applyServerErrors(form: FormGroup, problem: ProblemDetails): string[] {
  const unmatched: string[] = [];
  for (const [field, messages] of Object.entries(problem.errors ?? {})) {
    const controlPath = field.replace(/\[(\d+)\]/g, '.$1');
    const control = form.get(controlPath);
    if (control) {
      control.setErrors({ ...control.errors, server: messages.join(' ') });
      control.markAsTouched();
    } else {
      unmatched.push(...messages);
    }
  }
  return unmatched;
}
