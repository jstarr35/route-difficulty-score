import { Component, signal, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule, ReactiveFormsModule, FormBuilder, Validators } from '@angular/forms';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatChipsModule } from '@angular/material/chips';
import { MatDividerModule } from '@angular/material/divider';
import { DifficultyScore } from '../../models/difficulty-score.model';
import { RouteService } from '../../services/route.service';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-route-analyzer',
  standalone: true,
  imports: [
    CommonModule, FormsModule, ReactiveFormsModule,
    MatCardModule, MatButtonModule, MatFormFieldModule, MatInputModule,
    MatSelectModule, MatProgressSpinnerModule, MatChipsModule, MatDividerModule
  ],
  template: `
    <div class="analyzer-container">
      <h1>Route Analyzer</h1>
      <p class="subtitle">Enter route details to compute a difficulty score.</p>

      <mat-card>
        <mat-card-header><mat-card-title>Route Parameters</mat-card-title></mat-card-header>
        <mat-card-content>
          <form [formGroup]="form" (ngSubmit)="analyze()" class="form-grid">
            <mat-form-field appearance="outline">
              <mat-label>Distance (km)</mat-label>
              <input matInput type="number" formControlName="distanceKm" min="0.1">
              @if (form.get('distanceKm')?.hasError('required')) {
                <mat-error>Required</mat-error>
              }
            </mat-form-field>

            <mat-form-field appearance="outline">
              <mat-label>Elevation Gain (m)</mat-label>
              <input matInput type="number" formControlName="elevationGain" min="0">
            </mat-form-field>

            <mat-form-field appearance="outline">
              <mat-label>Surface Type</mat-label>
              <mat-select formControlName="surfaceType">
                <mat-option value="">Paved (default)</mat-option>
                <mat-option value="gravel">Gravel</mat-option>
                <mat-option value="trail">Trail</mat-option>
              </mat-select>
            </mat-form-field>

            <mat-form-field appearance="outline" class="full-width">
              <mat-label>Elevation Profile (comma-separated meters, e.g. 0,50,100,150)</mat-label>
              <input matInput formControlName="elevationProfile" placeholder="0,50,100,200,150">
            </mat-form-field>

            <div class="submit-row">
              <button mat-raised-button color="primary" type="submit" [disabled]="form.invalid || analyzing()">
                Analyze Route
              </button>
              @if (analyzing()) { <mat-spinner diameter="24"></mat-spinner> }
            </div>
          </form>
        </mat-card-content>
      </mat-card>

      @if (result()) {
        <mat-card class="result-card">
          <mat-card-header><mat-card-title>Analysis Result</mat-card-title></mat-card-header>
          <mat-card-content>
            <div class="result-score">
              <span class="big-score">{{ result()!.score | number:'1.1-1' }}</span>
              <mat-chip [class]="'chip-' + result()!.classification.toLowerCase().replace(' ', '-')">
                {{ result()!.classification }}
              </mat-chip>
            </div>
            <p class="comparison-message">{{ result()!.comparisonMessage }}</p>
            <mat-divider></mat-divider>
            <div class="breakdown-grid">
              <div class="breakdown-item">
                <div class="item-label">Elevation</div>
                <div class="item-value">{{ result()!.elevationScore | number:'1.2-2' }}</div>
              </div>
              <div class="breakdown-item">
                <div class="item-label">Grade</div>
                <div class="item-value">{{ result()!.gradeScore | number:'1.2-2' }}</div>
              </div>
              <div class="breakdown-item">
                <div class="item-label">Surface</div>
                <div class="item-value">{{ result()!.surfaceScore | number:'1.2-2' }}</div>
              </div>
              <div class="breakdown-item">
                <div class="item-label">Weather</div>
                <div class="item-value">{{ result()!.weatherScore | number:'1.2-2' }}</div>
              </div>
              <div class="breakdown-item">
                <div class="item-label">Effort Dev.</div>
                <div class="item-value">{{ result()!.effortDeviationScore | number:'1.2-2' }}</div>
              </div>
              <div class="breakdown-item">
                <div class="item-label">Percentile</div>
                <div class="item-value">{{ result()!.percentileVsHistory | number:'1.1-1' }}%</div>
              </div>
            </div>
          </mat-card-content>
        </mat-card>
      }

      @if (error()) {
        <mat-card class="error-card">
          <mat-card-content>{{ error() }}</mat-card-content>
        </mat-card>
      }
    </div>
  `,
  styles: [`
    .analyzer-container { padding: 24px; max-width: 800px; margin: 0 auto; }
    .subtitle { color: #666; margin-bottom: 24px; }
    .form-grid { display: grid; grid-template-columns: 1fr 1fr; gap: 16px; }
    .full-width { grid-column: 1 / -1; }
    .submit-row { grid-column: 1 / -1; display: flex; align-items: center; gap: 16px; }
    .result-card { margin-top: 24px; }
    .result-score { display: flex; align-items: center; gap: 16px; margin-bottom: 12px; }
    .big-score { font-size: 3rem; font-weight: 700; color: #3f51b5; }
    .comparison-message { color: #555; font-style: italic; margin: 12px 0; }
    .breakdown-grid { display: grid; grid-template-columns: repeat(3, 1fr); gap: 16px; margin-top: 16px; }
    .breakdown-item { text-align: center; }
    .item-label { font-size: 0.8rem; color: #888; text-transform: uppercase; }
    .item-value { font-size: 1.25rem; font-weight: 600; color: #333; }
    .error-card { margin-top: 16px; background: #ffebee; }
    .chip-easy { background: #e8f5e9 !important; color: #2e7d32 !important; }
    .chip-moderate { background: #fff3e0 !important; color: #ef6c00 !important; }
    .chip-hard { background: #fbe9e7 !important; color: #bf360c !important; }
    .chip-very-hard { background: #fce4ec !important; color: #880e4f !important; }
  `]
})
export class RouteAnalyzerComponent {
  private fb = inject(FormBuilder);
  private routeService = inject(RouteService);
  private authService = inject(AuthService);

  result = signal<DifficultyScore | null>(null);
  analyzing = signal(false);
  error = signal<string | null>(null);
  form = this.fb.group({
    distanceKm: [null as number | null, [Validators.required, Validators.min(0.1)]],
    elevationGain: [0],
    surfaceType: [''],
    elevationProfile: ['']
  });

  analyze(): void {
    if (this.form.invalid) return;
    const v = this.form.value;
    const distanceMeters = (v.distanceKm ?? 0) * 1000;
    const elevationProfile = v.elevationProfile
      ? v.elevationProfile.split(',').map(Number).filter(n => !isNaN(n))
      : [];
    const distanceProfile = elevationProfile.map((_, i) => (i / Math.max(elevationProfile.length - 1, 1)) * distanceMeters);

    this.analyzing.set(true);
    this.error.set(null);
    this.routeService.analyzeRoute({
      distanceMeters,
      elevationGainMeters: v.elevationGain ?? 0,
      elevationProfile,
      distanceProfile,
      surfaceType: v.surfaceType || undefined,
      userId: this.authService.userId() ?? 0
    }).subscribe({
      next: (r) => { this.result.set(r); this.analyzing.set(false); },
      error: () => { this.error.set('Analysis failed. Please check your inputs and try again.'); this.analyzing.set(false); }
    });
  }
}
