import { Routes } from '@angular/router';
import { authGuard } from './guards/auth.guard';

export const routes: Routes = [
  { path: '', redirectTo: 'dashboard', pathMatch: 'full' },
  {
    path: 'login',
    loadComponent: () => import('./components/login/login.component').then(m => m.LoginComponent)
  },
  {
    path: 'dashboard',
    canActivate: [authGuard],
    loadComponent: () => import('./components/dashboard/dashboard.component').then(m => m.DashboardComponent)
  },
  {
    path: 'route-detail/:id',
    canActivate: [authGuard],
    loadComponent: () => import('./components/route-detail/route-detail.component').then(m => m.RouteDetailComponent)
  },
  {
    path: 'analyze',
    canActivate: [authGuard],
    loadComponent: () => import('./components/route-analyzer/route-analyzer.component').then(m => m.RouteAnalyzerComponent)
  },
  {
    path: 'comparison',
    canActivate: [authGuard],
    loadComponent: () => import('./components/comparison/comparison.component').then(m => m.ComparisonComponent)
  }
];
