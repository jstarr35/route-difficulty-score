import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Activity } from '../models/activity.model';
import { environment } from '../../environments/environment';

@Injectable({ providedIn: 'root' })
export class ActivityService {
  private readonly base = `${environment.apiUrl}/api/activities`;

  constructor(private http: HttpClient) {}

  getActivities(userId: number): Observable<Activity[]> {
    return this.http.get<Activity[]>(`${this.base}?userId=${userId}`);
  }

  syncActivities(userId: number): Observable<{ message: string }> {
    return this.http.post<{ message: string }>(`${this.base}/sync?userId=${userId}`, {});
  }
}
