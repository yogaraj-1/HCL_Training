import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';

import { inject } from '@angular/core';
import { Router } from '@angular/router';
import { TokenService } from '../../services/token';
import { AuthService } from '../../services/auth';
@Component({
  imports: [RouterLink],
  selector: 'app-header',
  styleUrl: './header.css',
  templateUrl: './header.html',
})
export class Header {

  private tokenService = inject(TokenService);
private authService = inject(AuthService);
private router = inject(Router);

get isLoggedIn(): boolean {
  return this.tokenService.getToken() !== null;
}

get isAdmin(): boolean {
  return this.tokenService.getRole() === 'Admin';
}

logout(): void {
  this.authService.logout();
  this.router.navigate(['/login']);
}
}
