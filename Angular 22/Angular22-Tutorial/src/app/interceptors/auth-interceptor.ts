import { HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { PostService } from '../Services/post-service';

export const authInterceptor: HttpInterceptorFn = (req, next) => {
  // return next(req);

  // const modifiedRequest = req.clone({
  //   setHeaders:{
  //     'X-app-version':'1.0',
  //   }
  // });

  // return next(modifiedRequest);

  // JWT Authentication
  const postService = inject(PostService);
  // const token = postService.getToken();

  const token = localStorage.getItem('token');
  if (token) {
    const authRequest = req.clone({
      setHeaders: {
        Authorization: `Bearer ${token}`,
      }
    });
    return next(authRequest);
  }

  return next(req);
};
