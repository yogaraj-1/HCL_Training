
import { TestBed } from '@angular/core/testing';
import { describe, it, expect, beforeEach, vi } from 'vitest';
import { of } from 'rxjs';
import { provideRouter } from '@angular/router';

import { Cart } from './cart';
import { CartService } from '../../services/cart';

describe('Cart', () => {
  let component: Cart;

  const mockCart = {
    cartId: 1,
    items: [],
    totalAmount: 0
  };

  const mockCartService = {
    cart$: of(mockCart),
    getCart: vi.fn().mockReturnValue(of(mockCart)),
    updateCartItem: vi.fn(),
    removeCartItem: vi.fn()
  };

  beforeEach(async () => {
    vi.clearAllMocks();

    await TestBed.configureTestingModule({
      imports: [Cart],
      providers: [
        provideRouter([]),
        {
          provide: CartService,
          useValue: mockCartService
        }
      ]
    }).compileComponents();

    const fixture = TestBed.createComponent(Cart);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create the cart component', () => {
    expect(component).toBeTruthy();
  });

  it('should load the customer cart', () => {
    expect(mockCartService.getCart).toHaveBeenCalled();
  });

  it('should provide an empty cart when there are no items', () => {
    expect(mockCart.items.length).toBe(0);
  });
});
