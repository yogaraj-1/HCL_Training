import { TestBed } from '@angular/core/testing';
import { Router } from '@angular/router';
import { adminGuard } from './admin-guard';
import { TokenService } from '../services/token';

describe('AdminGuard', () => {
  let tokenService: TokenService;
  let router: Router;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        TokenService,
        {
          provide: Router,
          useValue: {
            createUrlTree: vi.fn((url) => url)
          }
        }
      ]
    });

    tokenService = TestBed.inject(TokenService);
    router = TestBed.inject(Router);

    localStorage.clear();
  });

  afterEach(() => {
    localStorage.clear();
  });

  function createToken(role: string): string {
    const payload = btoa(JSON.stringify({ role }));
    return `header.${payload}.signature`;
  }

  it('should allow Admin users', () => {
    tokenService.setToken(createToken('Admin'));

    const result = TestBed.runInInjectionContext(() =>
      adminGuard({} as any, {} as any)
    );

    expect(result).toBe(true);
  });

  it('should redirect Customer users to home', () => {
    tokenService.setToken(createToken('Customer'));

    const result = TestBed.runInInjectionContext(() =>
      adminGuard({} as any, {} as any)
    );

    expect(result).toEqual(['/home']);
  });

  it('should redirect users without a token to login', () => {
    const result = TestBed.runInInjectionContext(() =>
      adminGuard({} as any, {} as any)
    );

    expect(result).toEqual(['/login']);
  });
});