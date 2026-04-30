import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatTableModule } from '@angular/material/table';
import { MatChipsModule } from '@angular/material/chips';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { MatIconModule } from '@angular/material/icon';
import { Activity } from '../../models/activity.model';
import { ActivityService } from '../../services/activity.service';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [
    CommonModule, MatCardModule, MatButtonModule, MatTableModule,
    MatChipsModule, MatProgressSpinnerModule, MatSnackBarModule, MatIconModule
  ],
  template: `
    <div class="dashboard-container">
      <div class="header-row">
        <h1>Route Difficulty Dashboard</h1>
        <button mat-raised-button color="primary" (click)="syncActivities()" [disabled]="syncing()">
          <mat-icon>sync</mat-icon> Sync Activities
        </button>
      </div>

      @if (loading()) {
        <mat-spinner diameter="48" />
      }

      @if (!loading() && activities().length > 0) {
        <div class="stats-row">
          <mat-card>
            <mat-card-content>
              <div class="stat-value">{{ activities().length }}</div>
              <div class="stat-label">Total Activities</div>
            </mat-card-content>
          </mat-card>
          <mat-card>
            <mat-card-content>
              <div class="stat-value">{{ averageScore() | number:'1.1-1' }}</div>
              <div class="stat-label">Avg Difficulty Score</div>
            </mat-card-content>
          </mat-card>
          <mat-card>
            <mat-card-content>
              <div class="stat-value">{{ hardestActivity()?.difficultyScore?.classification ?? '—' }}</div>
              <div class="stat-label">Hardest Classification</div>
            </mat-card-content>
          </mat-card>
        </div>

        <mat-card class="table-card">
          <mat-card-header><mat-card-title>Recent Activities</mat-card-title></mat-card-header>
          <mat-card-content>
            <table mat-table [dataSource]="activities()" class="full-width">
              <ng-container matColumnDef="name">
                <th mat-header-cell *matHeaderCellDef>Name</th>
                <td mat-cell *matCellDef="let a">
                  <a (click)="viewDetail(a.id)" class="activity-link">{{ a.name }}</a>
                </td>
              </ng-container>
              <ng-container matColumnDef="date">
                <th mat-header-cell *matHeaderCellDef>Date</th>
                <td mat-cell *matCellDef="let a">{{ a.startDate | date:'mediumDate' }}</td>
              </ng-container>
              <ng-container matColumnDef="distance">
                <th mat-header-cell *matHeaderCellDef>Distance</th>
                <td mat-cell *matCellDef="let a">{{ (a.distanceMeters / 1000) | number:'1.1-1' }} km</td>
              </ng-container>
              <ng-container matColumnDef="elevation">
                <th mat-header-cell *matHeaderCellDef>Elevation</th>
                <td mat-cell *matCellDef="let a">{{ a.elevationGainMeters | number:'1.0-0' }} m</td>
              </ng-container>
              <ng-container matColumnDef="score">
                <th mat-header-cell *matHeaderCellDef>RDS</th>
                <td mat-cell *matCellDef="let a">
                  @if (a.difficultyScore) {
                    <span class="score-badge" [class]="'badge-' + a.difficultyScore.classification.toLowerCase().replace(' ', '-')">
                      {{ a.difficultyScore.score | number:'1.1-1' }}
                    </span>
                  } @else {
                    <span class="score-none">—</span>
                  }
                </td>
              </ng-container>
              <ng-container matColumnDef="classification">
                <th mat-header-cell *matHeaderCellDef>Classification</th>
                <td mat-cell *matCellDef="let a">
                  @if (a.difficultyScore) {
                    <mat-chip [class]="'chip-' + a.difficultyScore.classification.toLowerCase().replace(' ', '-')">
                      {{ a.difficultyScore.classification }}
                    </mat-chip>
                  }
                </td>
              </ng-container>
              <tr mat-header-row *matHeaderRowDef="displayedColumns"></tr>
              <tr mat-row *matRowDef="let row; columns: displayedColumns;" (click)="viewDetail(row.id)" class="clickable-row"></tr>
            </table>
          </mat-card-content>
        </mat-card>
      }

      @if (!loading() && activities().length === 0) {
        <mat-card>
          <mat-card-content class="empty-state">
            <mat-icon>directions_run</mat-icon>
            <p>No activities found. Sync your Strava activities to get started.</p>
          </mat-card-content>
        </mat-card>
      }
    </div>
  `,
  styles: [`
    .dashboard-container { padding: 24px; max-width: 1200px; margin: 0 auto; }
    .header-row { display: flex; justify-content: space-between; align-items: center; margin-bottom: 24px; }
    .stats-row { display: grid; grid-template-columns: repeat(3, 1fr); gap: 16px; margin-bottom: 24px; }
    .stat-value { font-size: 2rem; font-weight: 700; color: #3f51b5; line-height: 1.0; }
    .stat-label { font-size: 0.875rem; color: #666; }
    .table-card { margin-bottom: 24px; }
    .full-width { width: 100%; }
    .clickable-row { cursor: pointer; }
    .clickable-row:hover { background: #f5f5f5; }
    .activity-link { color: #3f51b5; cursor: pointer; text-decoration: underline; }
    .score-badge { padding: 4px 8px; border-radius: 4px; font-weight: 600; }
    .badge-easy { background: #e8f5e9; color: #2e7d32; }
    .badge-moderate { background: #fff3e0; color: #ef6c00; }
    .badge-hard { background: #fbe9e7; color: #bf360c; }
    .badge-very-hard { background: #fce4ec; color: #880e4f; }
    .chip-easy { background: #e8f5e9 !important; color: #2e7d32 !important; }
    .chip-moderate { background: #fff3e0 !important; color: #ef6c00 !important; }
    .chip-hard { background: #fbe9e7 !important; color: #bf360c !important; }
    .chip-very-hard { background: #fce4ec !important; color: #880e4f !important; }
    .empty-state { display: flex; flex-direction: column; align-items: center; padding: 48px; }
    .empty-state mat-icon { font-size: 64px; width: 64px; height: 64px; color: #ccc; }
    mat-spinner { margin: 48px auto; }
  `]
})
export class DashboardComponent implements OnInit {
  activities = signal<Activity[]>([]);
  loading = signal(true);
  syncing = signal(false);
  displayedColumns = ['name', 'date', 'distance', 'elevation', 'score', 'classification'];

  constructor(
    private activityService: ActivityService,
    private authService: AuthService,
    private router: Router,
    private snackBar: MatSnackBar
  ) {}

  ngOnInit(): void {
    this.loadActivities();
  }

  loadActivities(): void {
    const userId = this.authService.userId();
    if (!userId) return;
    this.loading.set(true);
    this.activityService.getActivities(userId).subscribe({
      next: (acts) => { this.activities.set(acts); this.loading.set(false); },
      error: () => { this.loading.set(false); this.snackBar.open('Failed to load activities', 'Close', { duration: 3000 }); }
    });
  }

  syncActivities(): void {
    const userId = this.authService.userId();
    if (!userId) return;
    this.syncing.set(true);
    this.activityService.syncActivities(userId).subscribe({
      next: () => {
        this.syncing.set(false);
        this.snackBar.open('Activity sync queued', 'Close', { duration: 3000 });
        this.loadActivities();
      },
      error: () => { this.syncing.set(false); this.snackBar.open('Sync failed', 'Close', { duration: 3000 }); }
    });
  }

  viewDetail(id: number): void {
    this.router.navigate(['/route-detail', id]);
  }

  averageScore(): number {
    const scored = this.activities().filter(a => a.difficultyScore);
    if (!scored.length) return 0;
    return scored.reduce((sum, a) => sum + (a.difficultyScore?.score ?? 0), 0) / scored.length;
  }

  hardestActivity(): Activity | undefined {
    return this.activities()
      .filter(a => a.difficultyScore)
      .sort((a, b) => (b.difficultyScore?.score ?? 0) - (a.difficultyScore?.score ?? 0))[0];
  }
}
