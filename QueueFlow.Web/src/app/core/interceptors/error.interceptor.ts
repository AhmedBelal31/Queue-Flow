import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { catchError, throwError } from 'rxjs';
import { ProblemDetails } from '../models/api-response.model';
import { AuthService } from '../services/auth.service';
import { I18nService } from '../services/i18n.service';
import { ToastService } from '../services/toast.service';

export const errorInterceptor: HttpInterceptorFn = (req, next) => {
  const toast = inject(ToastService);
  const auth = inject(AuthService);
  const i18n = inject(I18nService);

  return next(req).pipe(
    catchError((err: HttpErrorResponse) => {
      const isAr = i18n.lang() === 'ar';

      if (err.status === 0) {
        toast.error(
          isAr ? 'مشكلة في الاتصال بالسيرفر' : 'Connection Error',
          isAr
            ? 'مش قادرين نوصل للسيرفر دلوقتي. تأكد من الإنترنت وجرب تاني.'
            : 'Unable to reach the server. Please check your connection and try again.'
        );
        return throwError(() => err);
      }

      if (err.status === 401 && auth.isAuthenticated()) {
        auth.logout();
        toast.error(
          isAr ? 'انتهت الجلسة' : 'Session Expired',
          isAr ? 'سجّل دخولك من تاني عشان تكمل.' : 'Please sign in again to continue.'
        );
        return throwError(() => err);
      }

      if (err.status === 429) {
        toast.error(
          isAr ? 'طلبات كتير في وقت قصير' : 'Too Many Requests',
          isAr ? 'استنى شوية وجرب تاني.' : 'Please wait a moment and try again.'
        );
        return throwError(() => err);
      }

      const problem = err.error as ProblemDetails | null;
      if (problem?.detail?.toLowerCase().includes('no waiting tickets')) {
        toast.info(
          isAr ? 'الطابور فاضي حالياً 🎉' : 'Queue is All Caught Up 🎉',
          isAr ? 'كل العملاء خلصوا، مفيش حد مستني في الطابور ده دلوقتي.' : 'No waiting customers left in this queue.'
        );
        return throwError(() => err);
      }

      let title = problem?.title || (isAr ? 'حصلت مشكلة' : 'Request Failed');
      let message =
        problem?.detail ||
        (isAr ? 'حصل خطأ غير متوقع، جرب تاني.' : 'Something went wrong. Please try again.');

      if (problem?.errors) {
        const allErrors = Object.values(problem.errors).flat().filter(Boolean);
        if (allErrors.length > 0) {
          title = isAr ? 'تأكد من البيانات المدخلة' : 'Validation Error';
          message = allErrors.join(' · ');
        }
      } else if (err.status === 403) {
        title = isAr ? 'غير مصرح' : 'Access Denied';
        message = isAr ? 'معندكش صلاحية تعمل الإجراء ده.' : 'You do not have permission for this action.';
      } else if (err.status === 409) {
        title = isAr ? 'تعارض في البيانات' : 'Conflict';
      }

      toast.error(title, message);
      return throwError(() => err);
    })
  );
};
