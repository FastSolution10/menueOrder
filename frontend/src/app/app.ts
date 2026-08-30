import { Component, signal } from '@angular/core';
import { NavigationEnd, Router, RouterOutlet } from '@angular/router';
import { filter } from 'rxjs';
import { Sidebar } from './layout/sidebar/sidebar';

@Component({
  imports: [RouterOutlet, Sidebar],
  selector: 'app-root',
  styleUrl: './app.scss',
  templateUrl: './app.html',
})
export class App {
  protected readonly title = signal('MenueOrder');
  protected readonly isCustomerRoute = signal(false);

  constructor(router: Router) {
    this.isCustomerRoute.set(router.url.startsWith('/t/'));
    router.events.pipe(filter((event) => event instanceof NavigationEnd)).subscribe((event) => {
      this.isCustomerRoute.set((event as NavigationEnd).urlAfterRedirects.startsWith('/t/'));
    });
  }
}
