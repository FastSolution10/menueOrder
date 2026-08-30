import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { catchError, throwError } from 'rxjs';

export const errorInterceptor: HttpInterceptorFn = (req, next) => {
  return next(req).pipe(
    catchError((error: HttpErrorResponse) => {
      const message = error.error?.title ?? error.error?.message ?? error.message ?? 'Unexpected error';
      console.error(`[HTTP ${error.status}] ${req.method} ${req.url} — ${message}`);
      return throwError(() => error);
    }),
  );
};
