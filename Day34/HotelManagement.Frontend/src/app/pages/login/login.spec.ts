import { HttpErrorResponse } from '@angular/common/http';
import { TestBed } from '@angular/core/testing';
import { ActivatedRoute, Router, convertToParamMap } from '@angular/router';
import { Observable, of, throwError } from 'rxjs';
import { beforeEach, describe, expect, it, vi } from 'vitest';

import { AuthResponse, LoginRequest } from '../../core/models/models';
import { AuthService } from '../../core/services/auth';
import { Login } from './login';

describe('Login', () => {
  let login: Login;
  let loginRequest: ReturnType<typeof vi.fn<(request: LoginRequest) => Observable<AuthResponse>>>;
  let homeFor: ReturnType<typeof vi.fn<AuthService['homeFor']>>;
  let router: { navigateByUrl: ReturnType<typeof vi.fn> };
  let activatedRoute: { snapshot: { queryParamMap: ReturnType<typeof convertToParamMap> } };

  beforeEach(() => {
    loginRequest = vi.fn<(request: LoginRequest) => Observable<AuthResponse>>();
    homeFor = vi.fn<AuthService['homeFor']>();
    router = { navigateByUrl: vi.fn().mockResolvedValue(true) };
    activatedRoute = { snapshot: { queryParamMap: convertToParamMap({}) } };

    TestBed.configureTestingModule({
      providers: [
        { provide: AuthService, useValue: { login: loginRequest, homeFor } },
        { provide: Router, useValue: router },
        { provide: ActivatedRoute, useValue: activatedRoute },
      ],
    });

    login = TestBed.runInInjectionContext(() => new Login());
  });

  it('submits the credentials and navigates to the role home page', () => {
    const response: AuthResponse = {
      token: 'token',
      expiresAt: '2030-01-01T00:00:00Z',
      userId: 'user-id',
      fullName: 'Alex Admin',
      email: 'alex@example.com',
      role: 'Admin',
    };
    login.email = 'alex@example.com';
    login.password = 'password123';
    loginRequest.mockReturnValue(of(response));
    homeFor.mockReturnValue('/admin');

    login.submit();

    expect(loginRequest).toHaveBeenCalledWith({ email: 'alex@example.com', password: 'password123' });
    expect(homeFor).toHaveBeenCalledWith('Admin');
    expect(router.navigateByUrl).toHaveBeenCalledWith('/admin');
  });

  it('navigates to the return URL when one is provided', () => {
    activatedRoute.snapshot.queryParamMap = convertToParamMap({ returnUrl: '/my-bookings' });
    loginRequest.mockReturnValue(
      of({
        token: 'token',
        expiresAt: '2030-01-01T00:00:00Z',
        userId: 'user-id',
        fullName: 'Alex Customer',
        email: 'alex@example.com',
        role: 'Customer',
      }),
    );

    login.submit();

    expect(router.navigateByUrl).toHaveBeenCalledWith('/my-bookings');
    expect(homeFor).not.toHaveBeenCalled();
  });

  it('shows the server error and clears loading when login fails', () => {
    loginRequest.mockReturnValue(
      throwError(() => new HttpErrorResponse({ status: 401, error: { message: 'Invalid credentials.' } })),
    );

    login.submit();

    expect(login.loading()).toBe(false);
    expect(login.error()).toBe('Invalid credentials.');
  });
});

