import { Component, input } from '@angular/core';
import { AbstractControl, ValidationErrors } from '@angular/forms';

const messages: Record<string, (error: any) => string> = {
  required: () => 'This field is required.',
  email: () => 'Enter a valid email address.',
  maxlength: (error) => `Maximum ${error.requiredLength} characters.`,
  positive: () => 'Must be greater than 0.',
  futureDate: () => 'Cannot be in the future.',
  server: (error) => error,
};

/** Shows the first validation message of a control once the user has interacted with it. */
@Component({
  selector: 'app-field-error',
  template: `@if (message(); as text) { <small class="field-error">{{ text }}</small> }`,
})
export class FieldError {
  readonly control = input.required<AbstractControl | null>();

  message(): string | null {
    const control = this.control();
    if (!control?.errors || !(control.touched || control.dirty)) {
      return null;
    }
    return firstMessage(control.errors);
  }
}

function firstMessage(errors: ValidationErrors): string {
  const [key, value] = Object.entries(errors)[0];
  return messages[key]?.(value) ?? 'Invalid value.';
}
