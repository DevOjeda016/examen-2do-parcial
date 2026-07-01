import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { catchError, throwError } from 'rxjs';

export const errorInterceptor: HttpInterceptorFn = (req, next) => {
  return next(req).pipe(
    catchError((error: HttpErrorResponse) => {
      console.error(`Error en ${req.method} ${req.url}:`, error.message);
      return throwError(() => new Error('No se pudo completar la solicitud. Verifica tu conexión o intenta más tarde.'));
    })
  );
};
