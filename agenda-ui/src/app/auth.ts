import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { tap } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private http = inject(HttpClient);
  private apiUrl = 'http://localhost:5238/api/auth'; // 🎯 URL-ul API-ului tău .NET

  login(username: string, password: string) {
    return this.http.post<any>(`${this.apiUrl}/login`, { username, password })
      .pipe(
        // 'tap' ne permite să salvăm token-ul în localStorage automat la succes
        tap(res => {
          if (res && res.token) {
            localStorage.setItem('token', res.token); // 💾 Salvare în browser
          }
        })
      );
  }

  // Metodă utilă pentru deconectare
  logout() {
    localStorage.removeItem('token');
  }
}