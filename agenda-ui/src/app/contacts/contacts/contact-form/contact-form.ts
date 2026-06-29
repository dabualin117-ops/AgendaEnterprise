import { Component, inject } from '@angular/core';
import { ContactService } from '../../contact.service'; 
import { CreateContactCommand } from '../../contact.model'; 

@Component({
  selector: 'app-contact-form',
  standalone: true,
  template: `
    <button (click)="salveazaContact()" style="padding: 10px 20px; background: #28a745; color: white; border: none; border-radius: 4px; cursor: pointer; font-weight: bold;">
      Trimite în .NET
    </button>
  `
})
export class ContactFormComponent {
  private contactService = inject(ContactService);

  salveazaContact() {
    const nouContact: CreateContactCommand = {
      firstName: 'Ion',
      lastName: 'Popescu',
      phoneNumber: '0722123456',
      email: 'ion.popescu@gmail.com'
    };

    this.contactService.createContact(nouContact).subscribe({
      next: (response: any) => { // 🎯 Schimbat în 'response' pentru că primim un obiect JSON
        console.log('Răspuns complet primit de la .NET:', response);
        
        // Extrage ID-ul din obiect indiferent de cum l-a numit .NET-ul în controller (id sau guidId)
        const idReal = response?.id || response?.guidId || response?.$value || JSON.stringify(response);
        
        console.log('Contactul a fost salvat cu succes în Postgres. ID-ul este:', idReal);
        alert('Succes! ID generat în Postgres: ' + idReal); // ✨ Acum va afișa textul GUID-ului!
      },
      error: (err: any) => { 
        console.error('Ceva a mers greșit în pipeline-ul .NET:', err);
        alert('Eroare la trimiterea în .NET!');
      }
    });
  }
}