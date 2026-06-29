import { HttpInterceptorFn } from '@angular/common/http';

export const authInterceptor: HttpInterceptorFn = (req, next) => {
  // 💾 Mergem la sertar și luăm token-ul salvat la login
  const token = localStorage.getItem('token');

  // 🕵️‍♂️ Debug în consolă ca să vezi live cum lucrează interceptorul tău
  console.log('--- INTERCEPTORUL RULEAZĂ. Token găsit în stocare:', token ? 'DA' : 'NU');

  // Dacă avem token, clonăm cererea HTTP și îi punem header-ul de securitate
  if (token) {
    const clonedReq = req.clone({
      setHeaders: {
        Authorization: `Bearer ${token}` // 🎯 Atenție: Spațiul dintre Bearer și token este obligatoriu!
      }
    });
    return next(clonedReq); // Trimite cererea securizată către .NET
  }

  // Dacă nu avem token (de exemplu la login), trimitem cererea simplă, curată
  return next(req);
};