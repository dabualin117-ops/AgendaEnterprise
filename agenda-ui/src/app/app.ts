import { Component, OnInit, inject } from '@angular/core';  
import { CommonModule } from '@angular/common';  
import { FormsModule } from '@angular/forms';
import { HttpClient } from '@angular/common/http';
import { AgendaService, AgendaEvent } from './services/agenda';
import { ContactFormComponent } from './contacts/contacts/contact-form/contact-form'; 

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [CommonModule, FormsModule, ContactFormComponent], 
  template: `
    <div style="padding: 30px; font-family: sans-serif; max-width: 800px; margin: 0 auto;">
      <h1>Aplicație Agenda Enterprise 🏎️</h1>
      <p>Testăm conexiunea Full-Stack cu .NET 10 și Postgres</p>
      <hr style="margin-bottom: 30px;">

      <section style="margin-bottom: 40px; padding: 20px; background: #fff3cd; border: 1px solid #ffeeba; border-radius: 8px;">
        <h3>🔒 Pasul 0: Autentificare JWT (Necesar pentru Pasul 1 și 2)</h3>
        <div *ngIf="!isLoggedIn(); else loggedInTemplate">
          <div style="display: flex; gap: 10px; margin-bottom: 10px;">
            <input type="text" [(ngModel)]="loginData.username" placeholder="Utilizator (admin)" style="padding: 8px; flex: 1;">
            <input type="password" [(ngModel)]="loginData.password" placeholder="Parolă (parola123)" style="padding: 8px; flex: 1;">
          </div>
          <button (click)="onLogin()" style="padding: 10px 20px; background: #ffc107; color: #212529; border: none; font-weight: bold; cursor: pointer;">
            Autentificare
          </button>
        </div>
        <ng-template #loggedInTemplate>
          <div style="display: flex; justify-content: space-between; align-items: center;">
            <span style="color: #856404; font-weight: bold;">✅ Ești autentificat în sistem! Token-ul JWT este activ.</span>
            <button (click)="onLogout()" style="padding: 5px 15px; background: #dc3545; color: white; border: none; cursor: pointer;">
              Ieși din cont
            </button>
          </div>
        </ng-template>
      </section>

      <section style="margin-bottom: 40px; padding: 20px; background: #f9f9f9; border-radius: 8px;">
        <h3>Pasul 1: Test Buton Direct</h3>
        <app-contact-form></app-contact-form>
      </section>

      <section style="margin-bottom: 40px; padding: 20px; border: 1px solid #ddd; border-radius: 8px;">
        <h3>Pasul 2: Adaugă Eveniment în Agendă</h3>
        <form (ngSubmit)="onSubmit()">
          <div style="margin-bottom: 10px;">
            <label style="display:block;">Titlu:</label>
            <input type="text" [(ngModel)]="newEvent.title" name="title" style="width:100%; padding:8px;" required>
          </div>
          <div style="margin-bottom: 10px;">
            <label style="display:block;">Descriere:</label>
            <textarea [(ngModel)]="newEvent.description" name="description" style="width:100%; padding:8px;"></textarea>
          </div>
          <div style="margin-bottom: 15px;">
            <label style="display:block;">URL Imagine:</label>
            <input type="text" [(ngModel)]="newEvent.imageUrl" name="imageUrl" style="width:100%; padding:8px;">
          </div>
          <button type="submit" style="padding: 10px 20px; background: #007bff; color: white; border: none; cursor: pointer;">
            Adaugă Eveniment
          </button>
        </form>
      </section>

      <section>
        <h3>Evenimente Actuale din .NET:</h3>
        <div *ngIf="events.length === 0" style="color: #666;">Nu există evenimente disponibile.</div>
        <ul>
          <li *ngFor="let ev of events" style="margin-bottom: 15px; padding: 10px; background: #f0f4f8; list-style: none; border-left: 4px solid #007bff;">
            <strong>{{ ev.title }}</strong>
            <p style="margin: 5px 0;">{{ ev.description }}</p>
            <img *ngIf="ev.imageUrl" [src]="ev.imageUrl" style="max-width: 200px; display: block; margin-top: 5px;" alt="event image">
          </li>
        </ul>
      </section>
    </div>
  `
})
export class App implements OnInit { 
  // Injectări moderne specifice Angular Standalone
  private agendaService = inject(AgendaService);
  private http = inject(HttpClient);

  events: AgendaEvent[] = [];
  
  newEvent: AgendaEvent = {
    title: '',
    description: '',
    imageUrl: ''
  };

  // Datele pentru formularul de Login
  loginData = {
    username: '',
    password: ''
  };

  ngOnInit(): void {
    this.loadEvents();
  }

  // Verifică dinamic dacă avem token în browser
  isLoggedIn(): boolean {
    return !!localStorage.getItem('token');
  }

  onLogin(): void {
    this.http.post('http://localhost:5238/api/auth/login', this.loginData).subscribe({
      next: (res: any) => {
        localStorage.setItem('token', res.token);
        alert('Logat cu succes! Acum poți interacționa cu API-ul securizat.');
        this.loadEvents(); // Reîncarcă evenimentele acum că avem token valid
      },
      error: (err) => alert('Autentificare eșuată: ' + (err.error?.message || 'Server oprit'))
    });
  }

  onLogout(): void {
    localStorage.removeItem('token');
    this.events = []; // Golim lista vizuală deoarece API-ul oricum va da 401
    alert('Te-ai deconectat.');
  }

  loadEvents(): void {
    this.agendaService.getEvents().subscribe({
      next: (data: any) => {
        console.log('--- DATE PRIMITE DE LA .NET ---', data);
        
        if (data && data.$values && Array.isArray(data.$values)) {
          this.events = data.$values;
        } 
        else if (Array.isArray(data)) {
          this.events = data;
        } 
        else if (data && typeof data === 'object') {
          this.events = [data];
        } 
        else {
          this.events = [];
        }
      },
      error: (err) => console.error('Eroare la încărcarea evenimentelor:', err)
    });
  }

  onSubmit(): void {
    if (!this.newEvent.title) return;

    this.agendaService.createEvent(this.newEvent).subscribe({
      next: (createdEvent) => {
        console.log('Eveniment trimis cu succes!', createdEvent);
        this.loadEvents(); 
        this.newEvent = { title: '', description: '', imageUrl: '' }; 
      },
      error: (err) => {
        console.error('--- DETALII EROARE API ---');
        console.error('Cod Status:', err.status);
        console.error('Mesaj Eroare:', err.message);
      }
    });
  }
}