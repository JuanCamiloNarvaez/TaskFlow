import { Routes } from '@angular/router';
import { TasksListComponent } from './pages/tasks-list/tasks-list';
import { TaskCreateComponent } from './pages/task-create/task-create';
import { UsersComponent } from './pages/users/users';

export const routes: Routes = [
  { path: '', component: TasksListComponent },
  { path: 'tasks/new', component: TaskCreateComponent },
  { path: 'users', component: UsersComponent },
];
