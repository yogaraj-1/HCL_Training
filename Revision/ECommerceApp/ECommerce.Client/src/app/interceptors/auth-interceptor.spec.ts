import { TestBed } from '@angular/core/testing';
import {
  HttpClient,
  provideHttpClient,
  withInterceptors
} from '@angular/common/http';
import {
  HttpTestingController,
  provideHttpClientTesting
} from '@angular/common/http/testing';

import { authInterceptor } from './auth-interceptor';
import { TokenService } from '../services/token';
import { finalizeConsumerAfterComputation } from '@angular/core/primitives/signals';

describe('AuthInterceptor', () => {
  let http: HttpClient;
  let httpMock: HttpTestingController;
  let tokenService: TokenService;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        TokenService,
        provideHttpClient(withInterceptors([authInterceptor])),
        provideHttpClientTesting()
      ]
    });

    http = TestBed.inject(HttpClient);
    httpMock = TestBed.inject(HttpTestingController);
    tokenService = TestBed.inject(TokenService);

    localStorage.clear();
  });

  afterEach(() => {
    httpMock.verify();
    localStorage.clear();
  });

  it('should attach JWT token to request', () => {
    tokenService.setToken('test.jwt.token');

    http.get('/api/products').subscribe();

    const request = httpMock.expectOne('/api/products');

    expect(request.request.headers.get('Authorization'))
      .toBe('Bearer test.jwt.token');

    request.flush([]);
  });

  it('should not attach authorization header without token', () => {
    http.get('/api/products').subscribe();

    const request = httpMock.expectOne('/api/products');

   expect(request.request.headers.has('Authorization')).toBe(false);
  });
});