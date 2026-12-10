import { Injectable, signal } from '@angular/core';

@Injectable({
  providedIn: 'root'
})
export class TokenService {

  private readonly TOKEN_KEY = 'auth_token';

  isLoggedIn = signal<boolean>(false);
  userRole = signal<string | null>(null);

  constructor() {
    this.loadToken();
  }

  private loadToken(): void {
    const token = this.getToken();

    if (token) {
      this.isLoggedIn.set(true);
      this.userRole.set(this.getRole());
    }
  }

  setToken(token: string): void {
    localStorage.setItem(this.TOKEN_KEY, token);
    this.isLoggedIn.set(true);
    this.userRole.set(this.getRole());
  }

  getToken(): string | null {
    return localStorage.getItem(this.TOKEN_KEY);
  }

  removeToken(): void {
    localStorage.removeItem(this.TOKEN_KEY);
    this.isLoggedIn.set(false);
    this.userRole.set(null);
  }

  getRole(): string | null {
    const token = this.getToken();

    if (!token) {
      return null;
    }

    try {
      const payload = token.split('.')[1];

      const decodedPayload = JSON.parse(
        atob(payload.replace(/-/g, '+').replace(/_/g, '/'))
      );

      return (
        decodedPayload.role ??
        decodedPayload[
          'http://schemas.microsoft.com/ws/2008/06/identity/claims/role'
        ] ??
        null
      );
    } catch {
      return null;
    }
  }
}