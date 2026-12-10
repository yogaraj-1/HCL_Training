import { TestBed } from '@angular/core/testing';
import { Router } from '@angular/router';
import { authGuard } from './auth-guard';
import { TokenService } from '../services/token';

describe('AuthGuard', () => {
  let tokenService: TokenService;
  let router: Router;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        TokenService,
        {
          provide: Router,
          useValue: {
            createUrlTree: vi.fn().mockReturnValue('/login')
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

  it('should allow navigation when token exists', () => {
    tokenService.setToken('test.jwt.token');

    const result = TestBed.runInInjectionContext(() =>
      authGuard({} as any, {} as any)
    );

    expect(result).toBe(true);
  });

  it('should redirect to login when token does not exist', () => {
    const result = TestBed.runInInjectionContext(() =>
      authGuard({} as any, {} as any)
    );

    expect(result).toBe('/login');
    expect(router.createUrlTree).toHaveBeenCalledWith(['/login']);
  });
});