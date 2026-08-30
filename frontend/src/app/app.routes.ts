import { Routes } from '@angular/router';
import { authGuard } from './core/guards/auth.guard';

export const routes: Routes = [
  {
    path: 't/:branchId/:token',
    loadComponent: () => import('./features/scan/scan-landing/scan-landing').then((m) => m.ScanLanding),
  },
  {
    path: 'staff/login',
    loadComponent: () => import('./features/auth/staff-login/staff-login').then((m) => m.StaffLogin),
  },
  {
    path: 'staff/landing',
    canActivate: [authGuard],
    loadComponent: () => import('./features/auth/staff-landing/staff-landing').then((m) => m.StaffLanding),
  },
  {
    path: 'restaurants',
    loadComponent: () => import('./features/restaurant/restaurant-list/restaurant-list').then((m) => m.RestaurantList),
  },
  {
    path: 'restaurants/:restaurantId/owner-setup',
    loadComponent: () => import('./features/staff/owner-setup/owner-setup').then((m) => m.OwnerSetup),
  },
  {
    path: 'restaurants/:restaurantId/staff',
    canActivate: [authGuard],
    loadComponent: () => import('./features/staff/staff-page/staff-page').then((m) => m.StaffPage),
  },
  {
    path: 'restaurants/new',
    loadComponent: () => import('./features/restaurant/restaurant-form/restaurant-form').then((m) => m.RestaurantForm),
  },
  {
    path: 'restaurants/:restaurantId/edit',
    loadComponent: () => import('./features/restaurant/restaurant-form/restaurant-form').then((m) => m.RestaurantForm),
  },
  {
    path: 'restaurants/:restaurantId/branches',
    loadComponent: () => import('./features/restaurant/branch-list/branch-list').then((m) => m.BranchList),
  },
  {
    path: 'restaurants/:restaurantId/branches/new',
    loadComponent: () => import('./features/restaurant/branch-detail/branch-detail').then((m) => m.BranchDetail),
  },
  {
    path: 'restaurants/:restaurantId/branches/:branchId',
    loadComponent: () => import('./features/restaurant/branch-detail/branch-detail').then((m) => m.BranchDetail),
  },
  {
    path: 'restaurants/:restaurantId/branches/:branchId/qr-codes',
    canActivate: [authGuard],
    loadComponent: () => import('./features/tables/qr-print-view/qr-print-view').then((m) => m.QrPrintView),
  },
  {
    path: 'kitchen',
    canActivate: [authGuard],
    loadComponent: () => import('./features/kitchen/kitchen-board/kitchen-board').then((m) => m.KitchenBoard),
  },
  { path: '', pathMatch: 'full', redirectTo: 'restaurants' },
  { path: '**', redirectTo: 'restaurants' },
];
