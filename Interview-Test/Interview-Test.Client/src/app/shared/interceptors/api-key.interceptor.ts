import { HttpInterceptorFn } from '@angular/common/http';

export const apiKeyInterceptor: HttpInterceptorFn = (req, next) => {

  const cloned = req.clone({
    setHeaders: {
      'x-api-key': 'sk_live_ABC123XYZ'
    }
  });

  return next(cloned);
};