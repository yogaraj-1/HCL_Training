import { Component, inject, signal } from '@angular/core';
import { Router, RouterLink } from '@angular/router';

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

isLoggedIn = this.tokenService.isLoggedIn;
isAdmin = this.tokenService.userRole;


  logout(): void {
  this.authService.logout();
  this.router.navigate(['/login']);
}
}