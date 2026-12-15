import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { catchError, throwError } from 'rxjs';
import { ProblemDetails } from '../models/api-response.model';
import { AuthService } from '../services/auth.service';
import { ToastService } from '../services/toast.service';

export const errorInterceptor: HttpInterceptorFn = (req, next) => {
  const toast = inject(ToastService);
  const auth = inject(AuthService);

  return next(req).pipe(
    catchError((err: HttpErrorResponse) => {
      if (err.status === 401 && auth.isAuthenticated()) {
        auth.logout();
        toast.error('Session expired', 'Please sign in again.');
        return throwError(() => err);
      }

      const problem = err.error as ProblemDetails | null;
      let message = problem?.detail || 'Something went wrong. Please try again.';

      if (problem?.errors) {
        const firstField = Object.values(problem.errors)[0];
        if (firstField?.length) {
          message = firstField[0];
        }
      }

      toast.error(problem?.title || 'Request failed', message);
      return throwError(() => err);
    })
  );
};
