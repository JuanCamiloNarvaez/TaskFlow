import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, Validators, FormGroup } from '@angular/forms';
import { UsersService } from '../../services/users.service';
import { TasksService } from '../../services/tasks.service';
import { UserReadDto } from '../../models/user.model';
import { finalize } from 'rxjs/operators';
import { Router } from '@angular/router';

@Component({
  selector: 'app-task-create',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './task-create.html',
})
export class TaskCreateComponent implements OnInit {
  users: UserReadDto[] = [];
  loadingUsers = false;
  submitting = false;
  error: string | null = null;
  success: string | null = null;

  form: FormGroup;

  constructor(
    private fb: FormBuilder,
    private usersService: UsersService,
    private tasksService: TasksService,
    private router: Router
  ) {
    this.form = this.fb.group({
      title: ['', [Validators.required, Validators.maxLength(200)]],
      description: ['', [Validators.maxLength(1000)]],
      assignedUserId: [null as number | null, [Validators.required]],
      additionalDataJson: [''],
    });
  }

  ngOnInit(): void {
    this.loadUsers();
  }

  loadUsers(): void {
    this.loadingUsers = true;
    this.usersService.getAll().subscribe({
      next: (data) => { this.users = data; this.loadingUsers = false; },
      error: (err) => { this.error = err?.error?.error ?? 'Error loading users'; this.loadingUsers = false; }
    });
  }

  submit(): void {
  this.error = null;
  this.success = null;

  if (this.form.invalid) {
    this.form.markAllAsTouched();
    return;
  }

  this.submitting = true;

  const v = this.form.value;
  const dto = {
    title: (v.title ?? '').trim(),
    description: v.description?.trim() || null,
    assignedUserId: v.assignedUserId,
    additionalDataJson: v.additionalDataJson?.trim() || null,
  };

  this.tasksService.create(dto)
    .pipe(finalize(() => this.submitting = false))
    .subscribe({
      next: () => {
        this.success = 'Task created';
        this.form.reset();
        this.router.navigateByUrl('/');
      },
      error: (err) => {
        this.error = err?.error?.error ?? 'Error creating task';
      }
    });
  }
}
