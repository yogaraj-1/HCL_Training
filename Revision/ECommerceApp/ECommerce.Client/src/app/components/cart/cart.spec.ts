
import { TestBed } from '@angular/core/testing';
import { describe, it, expect, beforeEach, vi } from 'vitest';
import { of } from 'rxjs';

import { Cart } from './cart';
import { CartService } from '../../services/cart';

describe('Cart', () => {

  let component: Cart;

  const mockCartService = {
    getCart: vi.fn().mockReturnValue(
      of({
        cartId: 1,
        items: [],
        totalAmount: 0
      })
    ),

    updateCartItem: vi.fn(),

    removeCartItem: vi.fn()
  };

  beforeEach(async () => {

    await TestBed.configureTestingModule({
      imports: [Cart],
      providers: [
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
    expect(component.cart?.cartId).toBe(1);
  });

  it('should display an empty cart when there are no items', () => {
    expect(component.cart?.items.length).toBe(0);
  });

});
