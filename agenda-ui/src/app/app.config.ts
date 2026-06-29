import { ApplicationConfig, provideZonelessChangeDetection } from '@angular/core'; 
import { provideRouter } from '@angular/router';
// 🎯 MODIFICAT: Importăm "withInterceptors" pe lângă provideHttpClient
import { provideHttpClient, withInterceptors } from '@angular/common/http';
import { routes } from './app.routes';
// 🎯 ADĂUGAT: Importă interceptorul tău (asigură-te că ai creat fișierul auth.interceptor.ts)
import { authInterceptor } from './auth.interceptor'; 

export const appConfig: ApplicationConfig = {
  providers: [
    provideZonelessChangeDetection(), 
    provideRouter(routes),
    
    // 🎯 CORECTAT: Îi spunem explicit lui Angular să aplice interceptorul pe toate rutele HTTP
    provideHttpClient(
      withInterceptors([authInterceptor])
    )
  ]
};