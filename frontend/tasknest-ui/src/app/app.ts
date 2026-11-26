import { Component } from '@angular/core';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [RouterLink, RouterLinkActive, RouterOutlet],
  template: `
    <header class="topbar">
      <a class="brand" routerLink="/">TaskNest</a>
      <nav>
        <a routerLink="/" routerLinkActive="active" [routerLinkActiveOptions]="{ exact: true }">Dashboard</a>
        <a routerLink="/tasks" routerLinkActive="active">Tasks</a>
      </nav>
    </header>
    <main class="page-shell">
      <router-outlet />
    </main>
    <footer>TaskNest · Learn by building</footer>
  `
})
export class AppComponent {}
