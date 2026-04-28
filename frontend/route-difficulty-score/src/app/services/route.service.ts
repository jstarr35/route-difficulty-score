import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { DifficultyScore } from '../models/difficulty-score.model';
import { RouteAnalysisRequest } from '../models/route-analysis-request.model';
import { environment } from '../../environments/environment';

@Injectable({ providedIn: 'root' })
export class RouteService {
  private readonly base = `${environment.apiUrl}/api/routes`;

  constructor(private http: HttpClient) {}

  getDifficulty(activityId: number): Observable<DifficultyScore> {
    return this.http.get<DifficultyScore>(`${this.base}/${activityId}/difficulty`);
  }

  analyzeRoute(request: RouteAnalysisRequest): Observable<DifficultyScore> {
    return this.http.post<DifficultyScore>(`${this.base}/analyze`, request);
  }
}
