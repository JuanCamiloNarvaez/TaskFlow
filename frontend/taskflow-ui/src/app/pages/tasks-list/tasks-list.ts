import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { TasksService } from '../../services/tasks.service';
import { TaskReadDto, TaskStatus } from '../../models/task.model';

@Component({
  selector: 'app-tasks-list',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './tasks-list.html',
})
export class TasksListComponent implements OnInit {
  tasks: TaskReadDto[] = [];
  loading = false;
  error: string | null = null;

  statuses: Array<TaskStatus | 'All'> = ['All', 'Pending', 'InProgress', 'Done'];
  selectedStatus: TaskStatus | 'All' = 'All';

  updatingId: number | null = null;

  constructor(private tasksService: TasksService) {}

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.loading = true;
    this.error = null;

    const status = this.selectedStatus === 'All' ? undefined : this.selectedStatus;

    this.tasksService.getAll(status).subscribe({
      next: (data) => {
        this.tasks = data;
        this.loading = false;
      },
      error: (err) => {
        this.error = err?.error?.error ?? 'Error loading tasks';
        this.loading = false;
      },
    });
  }

  canMoveTo(current: TaskStatus, next: TaskStatus): boolean {
    // Business rule: cannot go Pending to Done directly
    if (current === 'Pending' && next === 'Done') return false;
    return current !== next;
  }

  setStatus(id: number, next: TaskStatus): void {
    const task = this.tasks.find(t => t.id === id);
    if (!task) return;

    if (!this.canMoveTo(task.status, next)) {
      this.error = 'No se permite cambiar directamente de Pending a Done.';
      return;
    }

    this.updatingId = id;
    this.error = null;

    this.tasksService.updateStatus(id, next).subscribe({
      next: () => {
        task.status = next;
        this.tasks = [...this.tasks];
        this.updatingId = null;
      },
      error: (err) => {
        this.error = err?.error?.error ?? 'Error updating status';
        this.updatingId = null;
      }
    });
  }
}
