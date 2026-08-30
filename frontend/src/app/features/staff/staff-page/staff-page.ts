import { Component, input, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { StaffList } from '../staff-list/staff-list';

@Component({
  selector: 'app-staff-page',
  imports: [RouterLink, StaffList],
  templateUrl: './staff-page.html',
  styleUrl: './staff-page.scss',
})
export class StaffPage {
  readonly restaurantId = input.required<string>();
  protected readonly title = signal('Staff');
}
