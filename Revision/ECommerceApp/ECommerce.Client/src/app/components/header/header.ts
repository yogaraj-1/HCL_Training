import { Component, inject, computed } from '@angular/core';
import { Router, RouterLink } from '@angular/router';

import { TokenService } from '../../services/token';
import { AuthService } from '../../services/auth';

@Component({
  selector: 'app-header',
  imports: [RouterLink],
  templateUrl: './header.html',
  styleUrl: './header.css'
})
export class Header {
  private tokenService = inject(TokenService);
  private authService = inject(AuthService);
  private router = inject(Router);

  isLoggedIn = this.tokenService.isLoggedIn;

  isAdmin = computed(() =>
    this.tokenService.userRole() === 'Admin'
  );

  logout(): void {
    this.authService.logout();
    this.router.navigate(['/login']);
  }
}