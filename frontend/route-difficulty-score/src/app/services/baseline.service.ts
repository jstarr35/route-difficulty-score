import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { UserBaseline } from '../models/user-baseline.model';
import { environment } from '../../environments/environment';

@Injectable({ providedIn: 'root' })
export class BaselineService {
  private readonly base = `${environment.apiUrl}/api/baseline`;

  constructor(private http: HttpClient) {}

  getBaseline(userId: number): Observable<UserBaseline> {
    return this.http.get<UserBaseline>(`${this.base}?userId=${userId}`);
  }
}
