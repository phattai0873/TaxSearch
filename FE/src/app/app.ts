import { Component } from '@angular/core';
import { RouterOutlet, Router, NavigationEnd } from '@angular/router';
import { CommonModule } from '@angular/common';
import { ChatbotSearchComponent } from './pages/chatbot-search/chatbot-search';
import { filter } from 'rxjs/operators';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [CommonModule, RouterOutlet, ChatbotSearchComponent],
  template: `
    <router-outlet></router-outlet>
    <app-chatbot-search *ngIf="!isAdminRoute"></app-chatbot-search>
  `
})
export class App {
  isAdminRoute = false;

  constructor(private router: Router) {
    this.router.events.pipe(
      filter(event => event instanceof NavigationEnd)
    ).subscribe((event: any) => {
      this.isAdminRoute = event.url.startsWith('/admin');
    });
  }
}
