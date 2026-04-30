import { Component } from '@angular/core';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { environment } from '../../../environments/environment';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [MatCardModule, MatButtonModule, MatIconModule],
  template: `
    <div class="login-container">
      <mat-card class="login-card">
        <mat-card-header>
          <mat-icon mat-card-avatar>terrain</mat-icon>
          <mat-card-title>Route Difficulty Score</mat-card-title>
          <mat-card-subtitle>Connect your Strava account to get started</mat-card-subtitle>
        </mat-card-header>
        <mat-card-content>
          <p class="description">
            Analyze the difficulty of your cycling and running routes using elevation, grade distribution, and more.
          </p>
        </mat-card-content>
        <mat-card-actions>
          <a mat-raised-button color="warn" [href]="stravaLoginUrl" class="strava-btn">
            <mat-icon>directions_run</mat-icon>
            Connect with Strava
          </a>
        </mat-card-actions>
      </mat-card>
    </div>
  `,
  styles: [`
    .login-container {
      display: flex;
      justify-content: center;
      align-items: center;
      min-height: calc(100vh - 64px);
      padding: 24px;
    }
    .login-card {
      max-width: 420px;
      width: 100%;
      padding: 16px;
    }
    mat-card-header {
      margin-bottom: 16px;
    }
    mat-icon[mat-card-avatar] {
      font-size: 40px;
      width: 40px;
      height: 40px;
      color: #3f51b5;
    }
    .description {
      color: #555;
      line-height: 1.6;
    }
    mat-card-actions {
      padding: 16px;
      display: flex;
      justify-content: center;
    }
    .strava-btn {
      gap: 8px;
      padding: 8px 24px;
      font-size: 1rem;
    }
  `]
})
export class LoginComponent {
  readonly stravaLoginUrl = `${environment.apiUrl}/api/auth/strava/login`;
}
