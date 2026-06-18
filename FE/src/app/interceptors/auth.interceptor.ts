import { HttpInterceptorFn } from '@angular/common/http';

export const authInterceptor: HttpInterceptorFn = (req, next) => {
    const token = localStorage.getItem('authToken');

    console.log('🔐 Interceptor called for:', req.url);
    console.log('🔑 Token:', token ? 'EXISTS' : 'NOT FOUND');
    console.log('📦 Full token:', token);

    if (token) {
        const cloned = req.clone({
            setHeaders: {
                Authorization: `Bearer ${token}`
            }
        });
        console.log('✅ Token attached to request');
        return next(cloned);
    }

    console.log('⚠️ No token found, sending request without auth');
    return next(req);
};
