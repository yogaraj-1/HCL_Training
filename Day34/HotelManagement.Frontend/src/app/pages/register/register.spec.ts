import { HttpErrorResponse } from '@angular/common/http';
import { TestBed } from '@angular/core/testing';
import { Router, provideRouter } from '@angular/router';
import { Observable, of, throwError } from 'rxjs';
import { beforeEach, describe, expect, it, vi } from 'vitest';

import { AuthService } from '../../core/services/auth';
import { AuthResponse, RegisterRequest } from '../../core/models/models';
import { Register } from './register';

describe('Register', () => {
  let register: Register;
  let registerRequest: ReturnType<typeof vi.fn<(request: RegisterRequest) => Observable<AuthResponse>>>;
  let homeFor: ReturnType<typeof vi.fn<AuthService['homeFor']>>;
  let router: Router;

  beforeEach(() => {
    registerRequest = vi.fn<(request: RegisterRequest) => Observable<AuthResponse>>();
    homeFor = vi.fn<AuthService['homeFor']>();

    TestBed.configureTestingModule({
      imports: [Register],
      providers: [
        { provide: AuthService, useValue: { register: registerRequest, homeFor } },
        provideRouter([]),
      ],
    });

    const fixture = TestBed.createComponent(Register);
    register = fixture.componentInstance;
    router = TestBed.inject(Router);
    vi.spyOn(router, 'navigateByUrl').mockResolvedValue(true);
    fixture.detectChanges();
  });

  it('does not register when the passwords do not match', () => {
    register.form.password = 'password123';
    register.form.confirmPassword = 'different123';

    register.submit();

    expect(registerRequest).not.toHaveBeenCalled();
    expect(register.error()).toBe('Passwords do not match.');
  });

  it('registers the form and navigates to the role home page', () => {
    const response: AuthResponse = {
      token: 'token',
      expiresAt: '2030-01-01T00:00:00Z',
      userId: 'user-id',
      fullName: 'Alex Customer',
      email: 'alex@example.com',
      role: 'Customer',
    };
    register.form = {
      fullName: 'Alex Customer',
      email: 'alex@example.com',
      password: 'password123',
      confirmPassword: 'password123',
    };
    registerRequest.mockReturnValue(of(response));
    homeFor.mockReturnValue('/');

    register.submit();

    expect(registerRequest).toHaveBeenCalledWith(register.form);
    expect(homeFor).toHaveBeenCalledWith('Customer');
    expect(router.navigateByUrl).toHaveBeenCalledWith('/');
    expect(register.loading()).toBe(true);
  });

  it('shows the server error and clears loading when registration fails', () => {
    register.form.password = 'password123';
    register.form.confirmPassword = 'password123';
    registerRequest.mockReturnValue(
      throwError(() => new HttpErrorResponse({ status: 400, error: 'Email is already registered.' })),
    );

    register.submit();

    expect(register.loading()).toBe(false);
    expect(register.error()).toBe('Email is already registered.');
  });
});
