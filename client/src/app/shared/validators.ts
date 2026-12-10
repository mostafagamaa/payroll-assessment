import { ValidatorFn } from '@angular/forms';

const pad = (value: number) => value.toString().padStart(2, '0');

/** Today's date as yyyy-MM-dd in local time, the format used by date inputs. */
export function todayIso(): string {
  const now = new Date();
  return `${now.getFullYear()}-${pad(now.getMonth() + 1)}-${pad(now.getDate())}`;
}

export function currentMonthIso(): string {
  return todayIso().slice(0, 7);
}

export const notInFuture: ValidatorFn = (control) =>
  control.value && control.value > todayIso() ? { futureDate: true } : null;

export const positiveAmount: ValidatorFn = (control) => {
  if (control.value === null || control.value === '') {
    return null;
  }
  return Number(control.value) > 0 ? null : { positive: true };
};
