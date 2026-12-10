import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import {
  HttpTestingController,
  provideHttpClientTesting
} from '@angular/common/http/testing';

import { AuthService } from './auth';
import { TokenService } from './token';

describe('AuthService', () => {
  let service: AuthService;
  let httpMock: HttpTestingController;
  let tokenService: TokenService;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        AuthService,
        TokenService,
        provideHttpClient(),
        provideHttpClientTesting()
      ]
    });

    service = TestBed.inject(AuthService);
    httpMock = TestBed.inject(HttpTestingController);
    tokenService = TestBed.inject(TokenService);

    localStorage.clear();
  });

  afterEach(() => {
    httpMock.verify();
    localStorage.clear();
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  it('should register a customer', () => {
    const registerData = {
      name: 'Test User',
      email: 'test@example.com',
      password: 'Password123'
    };

    service.register(registerData).subscribe(response => {
      expect(response).toBe('Registration successful');
    });

    const request = httpMock.expectOne(
      'https://localhost:7279/api/auth/register'
    );

    expect(request.request.method).toBe('POST');
    expect(request.request.body).toEqual(registerData);

    request.flush('Registration successful');
  });

  it('should login and store the JWT token', () => {
    const loginData = {
      email: 'test@example.com',
      password: 'Password123'
    };

    const response = {
      token: 'test.jwt.token'
    };

    service.login(loginData).subscribe(result => {
      expect(result).toEqual(response);
      expect(tokenService.getToken()).toBe(response.token);
    });

    const request = httpMock.expectOne(
      'https://localhost:7279/api/auth/login'
    );

    expect(request.request.method).toBe('POST');
    expect(request.request.body).toEqual(loginData);

    request.flush(response);
  });

  it('should remove token during logout', () => {
    tokenService.setToken('test.jwt.token');

    service.logout();

    expect(tokenService.getToken()).toBeNull();
  });
});