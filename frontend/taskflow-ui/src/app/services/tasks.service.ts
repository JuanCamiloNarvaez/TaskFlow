import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment.development';
import { TaskReadDto, TaskStatus } from '../models/task.model';
import { TaskCreateDto } from '../models/task.model';

@Injectable({ providedIn: 'root' })
export class TasksService {
  private base = `${environment.apiUrl}/api/tasks`;

  constructor(private http: HttpClient) {}

  getAll(status?: TaskStatus): Observable<TaskReadDto[]> {
    let params = new HttpParams();
    if (status) params = params.set('status', status);
    return this.http.get<TaskReadDto[]>(this.base, { params });
  }

  create(dto: TaskCreateDto) {
    return this.http.post<TaskReadDto>(this.base, dto);
  }
  
  updateStatus(id: number, newStatus: 'Pending' | 'InProgress' | 'Done') {
    return this.http.put<{ id: number; status: string }>(
      `${this.base}/${id}/status`,
      { newStatus }
    );
  }
}
