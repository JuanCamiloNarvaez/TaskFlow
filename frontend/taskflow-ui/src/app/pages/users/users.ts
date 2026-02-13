import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, Validators, FormGroup } from '@angular/forms';
import { UsersService } from '../../services/users.service';
import { UserReadDto } from '../../models/user.model';
import { finalize } from 'rxjs/operators';
import { ChangeDetectorRef } from '@angular/core';

@Component({
  selector: 'app-users',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './users.html',
})
export class UsersComponent implements OnInit {
  users: UserReadDto[] = [];
  loading = false;
  submitting = false;
  error: string | null = null;
  success: string | null = null;

  form: FormGroup;

  constructor(private usersService: UsersService, private fb: FormBuilder, private cdr: ChangeDetectorRef) {
    this.form = this.fb.group({
      name: ['', [Validators.required, Validators.maxLength(120)]],
      email: ['', [Validators.required, Validators.email, Validators.maxLength(255)]],
    });
  }

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.loading = true;
    this.error = null;

    this.usersService.getAll().subscribe({
      next: (data) => {
        this.users = data;
        this.cdr.detectChanges();
        this.loading = false;
      },
      error: (err) => {
        this.error = err?.error?.error ?? 'Error loading users';
        this.loading = false;
      }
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

  const dto = {
    name: (this.form.value.name ?? '').trim(),
    email: (this.form.value.email ?? '').trim(),
  };

  this.usersService.create(dto)
    .pipe(finalize(() => this.submitting = false))
    .subscribe({
      next: () => {
        this.success = 'User created';
        this.form.reset();
        this.load();
      },
      error: (err) => {
        this.error = err?.error?.error ?? 'Error creating user';
      }
    });
  }
}
