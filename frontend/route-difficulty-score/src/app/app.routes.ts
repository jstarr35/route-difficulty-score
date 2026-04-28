import { Routes } from '@angular/router';

export const routes: Routes = [
  { path: '', redirectTo: 'dashboard', pathMatch: 'full' },
  {
    path: 'dashboard',
    loadComponent: () => import('./components/dashboard/dashboard.component').then(m => m.DashboardComponent)
  },
  {
    path: 'route-detail/:id',
    loadComponent: () => import('./components/route-detail/route-detail.component').then(m => m.RouteDetailComponent)
  },
  {
    path: 'analyze',
    loadComponent: () => import('./components/route-analyzer/route-analyzer.component').then(m => m.RouteAnalyzerComponent)
  },
  {
    path: 'comparison',
    loadComponent: () => import('./components/comparison/comparison.component').then(m => m.ComparisonComponent)
  }
];
