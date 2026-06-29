import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { CreateContactCommand } from './contact.model';

@Injectable({
  providedIn: 'root' // Face serviciul disponibil în toată aplicația
})
export class ContactService {
  // Injectăm HttpClient folosind funcția nativă inject() din Angular modern
  private http = inject(HttpClient);
  
  // URL-ul de bază al WebAPI-ului tău local (ajustează portul dacă diferă)
  private apiUrl = 'http://localhost:5238/api/contacts'; 

  /**
   * Trimite comanda de creare a unui contact către backend.
   * @param command Datele contactului (prenume, nume, telefon, email)
   * @returns Un Observable ce conține un string (GUID-ul generat de .NET și Postgres)
   */
  createContact(command: CreateContactCommand): Observable<string> {
    // Trimitem request-ul POST. Menționăm <string> pentru că .NET-ul returnează un Guid ca text.
    return this.http.post<string>(this.apiUrl, command);
  }
}