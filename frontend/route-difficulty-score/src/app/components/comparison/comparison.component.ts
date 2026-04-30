import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatCardModule } from '@angular/material/card';
import { MatTableModule } from '@angular/material/table';
import { MatProgressBarModule } from '@angular/material/progress-bar';
import { MatChipsModule } from '@angular/material/chips';
import { MatIconModule } from '@angular/material/icon';
import { Activity } from '../../models/activity.model';
import { ActivityService } from '../../services/activity.service';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-comparison',
  standalone: true,
  imports: [
    CommonModule, MatCardModule, MatTableModule, MatProgressBarModule,
    MatChipsModule, MatIconModule
  ],
  template: `
    <div class="comparison-container">
      <h1>Performance Comparison</h1>
      <p class="subtitle">How your routes compare to your historical performance.</p>

      @if (loading()) { <p>Loading...</p> }

      @if (!loading() && scoredActivities().length > 0) {
        <div class="summary-row">
          <mat-card>
            <mat-card-content>
              <div class="stat-value">{{ distribution().easy }}</div>
              <div class="stat-label easy">Easy</div>
            </mat-card-content>
          </mat-card>
          <mat-card>
            <mat-card-content>
              <div class="stat-value">{{ distribution().moderate }}</div>
              <div class="stat-label moderate">Moderate</div>
            </mat-card-content>
          </mat-card>
          <mat-card>
            <mat-card-content>
              <div class="stat-value">{{ distribution().hard }}</div>
              <div class="stat-label hard">Hard</div>
            </mat-card-content>
          </mat-card>
          <mat-card>
            <mat-card-content>
              <div class="stat-value">{{ distribution().veryHard }}</div>
              <div class="stat-label very-hard">Very Hard</div>
            </mat-card-content>
          </mat-card>
        </div>

        <mat-card>
          <mat-card-header><mat-card-title>Score Distribution</mat-card-title></mat-card-header>
          <mat-card-content>
            @for (a of scoredActivities(); track a.id) {
              <div class="dist-row">
                <span class="act-name">{{ a.name }}</span>
                <mat-progress-bar
                  mode="determinate"
                  [value]="a.difficultyScore!.score"
                  [color]="getColor(a.difficultyScore!.classification)">
                </mat-progress-bar>
                <span class="act-score">{{ a.difficultyScore!.score | number:'1.1-1' }}</span>
                <mat-chip [class]="'chip-' + a.difficultyScore!.classification.toLowerCase().replace(' ','-')">
                  {{ a.difficultyScore!.classification }}
                </mat-chip>
              </div>
            }
          </mat-card-content>
        </mat-card>
      }

      @if (!loading() && scoredActivities().length === 0) {
        <mat-card>
          <mat-card-content class="empty-state">
            <mat-icon>bar_chart</mat-icon>
            <p>No scored activities yet. Sync activities and compute difficulty scores first.</p>
          </mat-card-content>
        </mat-card>
      }
    </div>
  `,
  styles: [`
    .comparison-container { padding: 24px; max-width: 1200px; margin: 0 auto; }
    .subtitle { color: #666; margin-bottom: 24px; }
    .summary-row { display: grid; grid-template-columns: repeat(4, 1fr); gap: 16px; margin-bottom: 24px; }
    .stat-value { font-size: 2.5rem; font-weight: 700; line-height: 1.0; }
    .stat-label { font-size: 0.875rem; font-weight: 600; text-transform: uppercase; }
    .easy { color: #2e7d32; }
    .moderate { color: #ef6c00; }
    .hard { color: #bf360c; }
    .very-hard { color: #880e4f; }
    .dist-row { display: grid; grid-template-columns: 200px 1fr 60px 110px; align-items: center; gap: 12px; margin: 8px 0; }
    .act-name { overflow: hidden; text-overflow: ellipsis; white-space: nowrap; }
    .act-score { font-weight: 600; text-align: right; }
    .chip-easy { background: #e8f5e9 !important; color: #2e7d32 !important; }
    .chip-moderate { background: #fff3e0 !important; color: #ef6c00 !important; }
    .chip-hard { background: #fbe9e7 !important; color: #bf360c !important; }
    .chip-very-hard { background: #fce4ec !important; color: #880e4f !important; }
    .empty-state { display: flex; flex-direction: column; align-items: center; padding: 48px; }
    .empty-state mat-icon { font-size: 64px; width: 64px; height: 64px; color: #ccc; }
  `]
})
export class ComparisonComponent implements OnInit {
  activities = signal<Activity[]>([]);
  loading = signal(true);

  constructor(
    private activityService: ActivityService,
    private authService: AuthService
  ) {}

  ngOnInit(): void {
    const userId = this.authService.userId();
    if (!userId) { this.loading.set(false); return; }
    this.activityService.getActivities(userId).subscribe({
      next: (acts) => { this.activities.set(acts); this.loading.set(false); },
      error: () => this.loading.set(false)
    });
  }

  scoredActivities(): Activity[] {
    return this.activities()
      .filter(a => a.difficultyScore)
      .sort((a, b) => (b.difficultyScore?.score ?? 0) - (a.difficultyScore?.score ?? 0));
  }

  distribution(): { easy: number; moderate: number; hard: number; veryHard: number } {
    const scored = this.scoredActivities();
    return {
      easy: scored.filter(a => a.difficultyScore?.classification === 'Easy').length,
      moderate: scored.filter(a => a.difficultyScore?.classification === 'Moderate').length,
      hard: scored.filter(a => a.difficultyScore?.classification === 'Hard').length,
      veryHard: scored.filter(a => a.difficultyScore?.classification === 'Very Hard').length,
    };
  }

  getColor(classification: string): 'primary' | 'accent' | 'warn' {
    if (classification === 'Hard' || classification === 'Very Hard') return 'warn';
    if (classification === 'Moderate') return 'accent';
    return 'primary';
  }
}
