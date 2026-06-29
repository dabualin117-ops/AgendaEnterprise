import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

// Structura de date (Modelul) care se potrivește la fix cu ce trimite și primește API-ul tău .NET
export interface AgendaEvent {
  id?: string;
  title: string;
  description?: string;
  imageUrl?: string;
  ocrExtractedText?: string;
  status?: string;
}

@Injectable({
  providedIn: 'root'
})
export class AgendaService {
  // ⚠️ ATENȚIE: Verifică portul din Scalar/Swagger-ul tău de .NET și modifică-l dacă diferă (ex: 5001, 7200, etc.)
  private apiUrl = 'http://localhost:5238/api/Events'; 

  constructor(private http: HttpClient) { }

  // 1. Cere toate evenimentele salvate în PostgreSQL
  getEvents(): Observable<AgendaEvent[]> {
    return this.http.get<AgendaEvent[]>(this.apiUrl);
  }

  // 2. Trimite un eveniment nou (Pornește lanțul: API -> RabbitMQ -> Worker)
  createEvent(event: AgendaEvent): Observable<AgendaEvent> {
    return this.http.post<AgendaEvent>(this.apiUrl, event);
  }
}