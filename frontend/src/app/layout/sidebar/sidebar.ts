import { CUSTOM_ELEMENTS_SCHEMA, Component } from '@angular/core';
import { RouterLink, RouterLinkActive } from '@angular/router';

@Component({
  selector: 'app-sidebar',
  imports: [RouterLink, RouterLinkActive],
  templateUrl: './sidebar.html',
  styleUrl: './sidebar.scss',
  schemas: [CUSTOM_ELEMENTS_SCHEMA],
})
export class Sidebar {
  readonly navItems = [
    { label: 'Restaurants', icon: 'lucide:building-2', link: '/restaurants' },
    { label: 'Kitchen Board', icon: 'lucide:chef-hat', link: '/kitchen' },
    { label: 'Staff Login', icon: 'lucide:log-in', link: '/staff/login' },
  ];
}
