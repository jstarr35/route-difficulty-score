import { Injectable, signal } from '@angular/core';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly USER_ID_KEY = 'userId';

  userId = signal<number | null>(this.loadUserId());

  private loadUserId(): number | null {
    const params = new URLSearchParams(window.location.search);
    const fromUrl = params.get('userId');
    if (fromUrl) {
      localStorage.setItem(this.USER_ID_KEY, fromUrl);
      return Number(fromUrl);
    }
    const stored = localStorage.getItem(this.USER_ID_KEY);
    return stored ? Number(stored) : null;
  }

  isAuthenticated(): boolean {
    return this.userId() !== null;
  }

  logout(): void {
    localStorage.removeItem(this.USER_ID_KEY);
    this.userId.set(null);
  }
}
