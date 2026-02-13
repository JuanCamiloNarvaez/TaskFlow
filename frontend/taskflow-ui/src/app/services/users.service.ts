import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment.development';
import { UserCreateDto, UserReadDto } from '../models/user.model';

@Injectable({ providedIn: 'root' })
export class UsersService {
  private base = `${environment.apiUrl}/api/users`;

  constructor(private http: HttpClient) {}

  getAll(): Observable<UserReadDto[]> {
    return this.http.get<UserReadDto[]>(this.base);
  }

  create(dto: UserCreateDto): Observable<UserReadDto> {
    return this.http.post<UserReadDto>(this.base, dto);
  }
}
