import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, Router } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatProgressBarModule } from '@angular/material/progress-bar';
import { MatIconModule } from '@angular/material/icon';
import { MatDividerModule } from '@angular/material/divider';
import { MatChipsModule } from '@angular/material/chips';
import { DifficultyScore } from '../../models/difficulty-score.model';
import { RouteService } from '../../services/route.service';

@Component({
  selector: 'app-route-detail',
  standalone: true,
  imports: [
    CommonModule, MatCardModule, MatButtonModule, MatProgressBarModule,
    MatIconModule, MatDividerModule, MatChipsModule
  ],
  template: `
    <div class="detail-container">
      <button mat-button (click)="goBack()"><mat-icon>arrow_back</mat-icon> Back</button>
      <h1>Route Difficulty Analysis</h1>

      @if (loading()) {
        <p>Loading...</p>
      }

      @if (!loading() && score()) {
        <div class="score-overview">
          <mat-card class="score-card">
            <mat-card-content>
              <div class="big-score">{{ score()!.score | number:'1.1-1' }}</div>
              <mat-chip class="classification-chip" [class]="'chip-' + score()!.classification.toLowerCase().replace(' ', '-')">
                {{ score()!.classification }}
              </mat-chip>
              <p class="comparison-message">{{ score()!.comparisonMessage }}</p>
              <div class="percentile">
                <span>Percentile vs your history</span>
                <mat-progress-bar mode="determinate" [value]="score()!.percentileVsHistory"></mat-progress-bar>
                <span>{{ score()!.percentileVsHistory | number:'1.1-1' }}%</span>
              </div>
            </mat-card-content>
          </mat-card>
        </div>

        <mat-card class="breakdown-card">
          <mat-card-header><mat-card-title>Score Breakdown</mat-card-title></mat-card-header>
          <mat-card-content>
            @for (component of scoreComponents(); track component.label) {
              <div class="score-row">
                <span class="label">{{ component.label }}</span>
                <mat-progress-bar mode="determinate" [value]="component.pct" [color]="component.color"></mat-progress-bar>
                <span class="value">{{ component.raw | number:'1.2-2' }}</span>
              </div>
            }
          </mat-card-content>
        </mat-card>

        <mat-card class="weights-card">
          <mat-card-header><mat-card-title>Formula</mat-card-title></mat-card-header>
          <mat-card-content>
            <code>RDS = (Elevation×0.25) + (Grade×0.25) + (Surface×0.10) + (Weather×0.15) + (Effort×0.25)</code>
          </mat-card-content>
        </mat-card>
      }

      @if (!loading() && !score()) {
        <mat-card>
          <mat-card-content class="no-data">
            <mat-icon>info</mat-icon>
            <p>No difficulty score computed for this activity yet.</p>
          </mat-card-content>
        </mat-card>
      }
    </div>
  `,
  styles: [`
    .detail-container { padding: 24px; max-width: 800px; margin: 0 auto; }
    .score-overview { margin-bottom: 24px; }
    .score-card { text-align: center; padding: 24px; }
    .big-score { font-size: 4rem; font-weight: 700; color: #3f51b5; line-height: 1; }
    .classification-chip { margin: 8px 0 !important; }
    .chip-easy { background: #e8f5e9 !important; color: #2e7d32 !important; }
    .chip-moderate { background: #fff3e0 !important; color: #ef6c00 !important; }
    .chip-hard { background: #fbe9e7 !important; color: #bf360c !important; }
    .chip-very-hard { background: #fce4ec !important; color: #880e4f !important; }
    .comparison-message { color: #555; font-style: italic; }
    .percentile { display: flex; flex-direction: column; gap: 4px; margin-top: 16px; }
    .breakdown-card { margin-bottom: 16px; }
    .score-row { display: grid; grid-template-columns: 160px 1fr 60px; align-items: center; gap: 12px; margin: 12px 0; }
    .label { font-weight: 500; }
    .value { text-align: right; font-weight: 600; }
    .weights-card code { font-size: 0.9rem; background: #f5f5f5; padding: 12px; display: block; border-radius: 4px; }
    .no-data { display: flex; flex-direction: column; align-items: center; padding: 48px; }
    .no-data mat-icon { font-size: 48px; width: 48px; height: 48px; color: #ccc; }
  `]
})
export class RouteDetailComponent implements OnInit {
  score = signal<DifficultyScore | null>(null);
  loading = signal(true);

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private routeService: RouteService
  ) {}

  ngOnInit(): void {
    const id = Number(this.route.snapshot.paramMap.get('id'));
    this.routeService.getDifficulty(id).subscribe({
      next: (s) => { this.score.set(s); this.loading.set(false); },
      error: () => { this.loading.set(false); }
    });
  }

  goBack(): void { this.router.navigate(['/dashboard']); }

  scoreComponents(): { label: string; raw: number; pct: number; color: 'primary' | 'accent' | 'warn' }[] {
    const s = this.score();
    if (!s) return [];
    return [
      { label: 'Elevation (25%)', raw: s.elevationScore, pct: Math.min(s.elevationScore * 50, 100), color: 'primary' },
      { label: 'Grade (25%)', raw: s.gradeScore, pct: Math.min(s.gradeScore * 33, 100), color: 'primary' },
      { label: 'Surface (10%)', raw: s.surfaceScore, pct: Math.min((s.surfaceScore - 1) * 200, 100), color: 'accent' },
      { label: 'Weather (15%)', raw: s.weatherScore, pct: Math.min((s.weatherScore - 1) * 100, 100), color: 'accent' },
      { label: 'Effort Dev. (25%)', raw: s.effortDeviationScore, pct: Math.min(Math.abs(s.effortDeviationScore) * 100, 100), color: 'warn' },
    ];
  }
}
