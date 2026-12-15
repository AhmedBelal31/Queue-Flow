import { Routes } from '@angular/router';
import { authGuard } from './core/guards/auth.guard';
import { roleGuard } from './core/guards/role.guard';
import { AppShellComponent } from './shared/layout/app-shell.component';

export const routes: Routes = [
  {
    path: '',
    loadComponent: () => import('./features/landing/landing.page').then((m) => m.LandingPage)
  },
  {
    path: 'auth/login',
    loadComponent: () => import('./features/auth/pages/login.page').then((m) => m.LoginPage)
  },
  {
    path: 'auth/register',
    loadComponent: () => import('./features/auth/pages/register.page').then((m) => m.RegisterPage)
  },
  {
    path: 'provider',
    component: AppShellComponent,
    canActivate: [authGuard, roleGuard(['Provider', 'Employee'])],
    children: [
      {
        path: 'overview',
        canActivate: [roleGuard(['Provider'])],
        loadComponent: () => import('./features/provider/pages/overview.page').then((m) => m.ProviderOverviewPage)
      },
      {
        path: 'queues',
        loadComponent: () => import('./features/provider/pages/queues.page').then((m) => m.ProviderQueuesPage)
      },
      {
        path: 'appointments',
        loadComponent: () => import('./features/provider/pages/appointments.page').then((m) => m.ProviderAppointmentsPage)
      },
      {
        path: 'management',
        canActivate: [roleGuard(['Provider'])],
        loadComponent: () => import('./features/provider/pages/management.page').then((m) => m.ProviderManagementPage)
      },
      {
        path: 'schedule',
        canActivate: [roleGuard(['Provider'])],
        loadComponent: () => import('./features/provider/pages/schedule.page').then((m) => m.ProviderSchedulePage)
      },
      { path: '', redirectTo: 'queues', pathMatch: 'full' }
    ]
  },
  {
    path: 'customer',
    component: AppShellComponent,
    canActivate: [authGuard, roleGuard(['Customer'])],
    children: [
      {
        path: 'explore',
        loadComponent: () => import('./features/customer/pages/explore.page').then((m) => m.CustomerExplorePage)
      },
      {
        path: 'tickets',
        loadComponent: () => import('./features/customer/pages/my-tickets.page').then((m) => m.CustomerTicketsPage)
      },
      {
        path: 'appointments',
        loadComponent: () => import('./features/customer/pages/my-appointments.page').then((m) => m.CustomerAppointmentsPage)
      },
      { path: '', redirectTo: 'explore', pathMatch: 'full' }
    ]
  },
  { path: '**', redirectTo: '' }
];
