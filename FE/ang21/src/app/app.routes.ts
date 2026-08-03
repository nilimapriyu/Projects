import { Routes } from '@angular/router';
import { DashboardLayoutComponent } from './components/dashboard-layout/dashboard-layout.component';
import { TaskBoardComponent } from './components/task-board/task-board.component';
import { TaskListComponent } from './components/task-list/task-list.component';
import { TaskAnalyticsComponent } from './components/task-analytics/task-analytics.component';

export const routes: Routes = [
  { path: '', redirectTo: 'dashboard', pathMatch: 'full' },
  { 
    path: 'dashboard', 
    component: DashboardLayoutComponent,
    children: [
      { path: '', redirectTo: 'board', pathMatch: 'full' },
      { path: 'board', component: TaskBoardComponent },
      { path: 'list', component: TaskListComponent },
      { path: 'analytics', component: TaskAnalyticsComponent }
    ]
  },
  { path: '**', redirectTo: 'dashboard' }
];
