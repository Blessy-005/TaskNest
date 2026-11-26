import { Routes } from '@angular/router';
import { DashboardComponent } from './features/dashboard/dashboard';
import { TaskListComponent } from './features/tasks/task-list/task-list';

export const routes: Routes = [
  { path: '', component: DashboardComponent },
  { path: 'tasks', component: TaskListComponent },
  { path: '**', redirectTo: '' }
];
