import { Routes } from '@angular/router';
import { authGuard, roleGuard } from './core/auth/auth.guard';
import { LoginComponent } from './features/login/login.component';

export const routes: Routes = [
  { path: 'login', component: LoginComponent },
  { path: '', redirectTo: 'login', pathMatch: 'full' },
  {
    path: 'dashboard',
    canActivate: [authGuard],
    loadComponent: () => import('./features/dashboard/dashboard.component').then(m => m.DashboardComponent)
  },
  {
    path: 'hospital-records',
    canActivate: [authGuard],
    loadComponent: () => import('./features/hospital-records/hospital-records.component').then(m => m.HospitalRecordsComponent)
  },
  {
    path: 'folders',
    canActivate: [authGuard],
    loadComponent: () => import('./features/folders/folders.component').then(m => m.FoldersComponent)
  },
  {
    path: 'datasets',
    canActivate: [authGuard],
    loadComponent: () => import('./features/datasets/datasets.component').then(m => m.DatasetsComponent)
  },
  {
    path: 'transformations',
    canActivate: [authGuard],
    loadComponent: () => import('./features/transformations/transformations.component').then(m => m.TransformationsComponent)
  },
  {
    path: 'report-builder',
    canActivate: [authGuard],
    loadComponent: () => import('./features/report-builder/report-builder.component').then(m => m.ReportBuilderComponent)
  },
  {
    path: 'report-preview/:id',
    canActivate: [authGuard],
    loadComponent: () => import('./features/report-preview/report-preview.component').then(m => m.ReportPreviewComponent)
  },
  {
    path: 'ai-assistant',
    canActivate: [authGuard],
    loadComponent: () => import('./features/ai-assistant/ai-assistant.component').then(m => m.AiAssistantComponent)
  },
  {
    path: 'settings',
    canActivate: [authGuard],
    loadComponent: () => import('./features/settings/settings.component').then(m => m.SettingsComponent)
  },
  {
    path: 'users',
    canActivate: [roleGuard('Admin')],
    loadComponent: () => import('./features/users/users.component').then(m => m.UsersComponent)
  },
  { path: '**', redirectTo: 'login' }
];
