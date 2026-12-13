import { HttpErrorResponse } from '@angular/common/http';

export function problemDetail(error: HttpErrorResponse): string | undefined {
  const detail: unknown = error.error?.detail;
  return typeof detail === 'string' ? detail : undefined;
}
