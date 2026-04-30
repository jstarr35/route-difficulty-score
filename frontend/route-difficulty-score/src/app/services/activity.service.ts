import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Activity } from '../models/activity.model';
import { environment } from '../../environments/environment';

export interface ActivitySyncResponse {
  message: string;
  jobId: string;
}

export interface ActivitySyncJobStatus {
  jobId: string;
  state: string;
  reason?: string;
  createdAt?: string;
  expiresAt?: string;
  method?: string;
}

@Injectable({ providedIn: 'root' })
export class ActivityService {
  private readonly base = `${environment.apiUrl}/api/activities`;

  constructor(private http: HttpClient) {}

  getActivities(userId: number): Observable<Activity[]> {
    return this.http.get<Activity[]>(`${this.base}?userId=${userId}`);
  }

  syncActivities(userId: number): Observable<ActivitySyncResponse> {
    return this.http.post<ActivitySyncResponse>(`${this.base}/sync?userId=${userId}`, {});
  }

  getSyncJobStatus(jobId: string): Observable<ActivitySyncJobStatus> {
    return this.http.get<ActivitySyncJobStatus>(`${this.base}/sync/${encodeURIComponent(jobId)}`);
  }
}
