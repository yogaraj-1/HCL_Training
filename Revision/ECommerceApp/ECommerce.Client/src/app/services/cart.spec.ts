
import { TestBed } from '@angular/core/testing';
import {
  HttpTestingController,
  provideHttpClientTesting
} from '@angular/common/http/testing';
import { provideHttpClient } from '@angular/common/http';
import {
  describe,
  it,
  expect,
  beforeEach,
  afterEach
} from 'vitest';

import { CartService } from './cart';

import {
  CartResponse,
  AddCartItem,
  UpdateCartItem
} from '../models/ecommerce.models';

describe('CartService', () => {

  let service: CartService;
  let httpMock: HttpTestingController;

  const apiUrl = 'https://localhost:7279/api/cart';

  const mockCart: CartResponse = {
    cartId: 1,
    items: [
      {
        cartItemId: 10,
        productId: 5,
        productName: 'Laptop',
        price: 50000,
        quantity: 2,
        subtotal: 100000
      }
    ],
    totalAmount: 100000
  };

  beforeEach(() => {

    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(),
        provideHttpClientTesting()
      ]
    });

    service = TestBed.inject(CartService);
    httpMock = TestBed.inject(HttpTestingController);

  });

  afterEach(() => {
    httpMock.verify();
  });

  // GET CART
  it('should retrieve the customer cart', () => {

    service.getCart().subscribe(response => {
      expect(response).toEqual(mockCart);
    });

    const request = httpMock.expectOne(apiUrl);

    expect(request.request.method).toBe('GET');

    request.flush(mockCart);

  });

  // ADD TO CART
  it('should add a product to the cart', () => {

    const addData: AddCartItem = {
      productId: 5,
      quantity: 1
    };

    service.addToCart(addData).subscribe(response => {
      expect(response).toEqual(mockCart);
    });

    const request = httpMock.expectOne(`${apiUrl}/items`);

    expect(request.request.method).toBe('POST');
    expect(request.request.body).toEqual(addData);

    request.flush(mockCart);

  });

  // UPDATE CART ITEM
  it('should update the quantity of a cart item', () => {

    const updateData: UpdateCartItem = {
      quantity: 3
    };

    service.updateCartItem(10, updateData).subscribe(response => {
      expect(response).toEqual(mockCart);
    });

    const request = httpMock.expectOne(`${apiUrl}/items/10`);

    expect(request.request.method).toBe('PUT');
    expect(request.request.body).toEqual(updateData);

    request.flush(mockCart);

  });

  // REMOVE CART ITEM
  it('should remove a cart item', () => {

    service.removeCartItem(10).subscribe(response => {
      expect(response).toBeNull();
    });

    const request = httpMock.expectOne(`${apiUrl}/items/10`);

    expect(request.request.method).toBe('DELETE');

    request.flush(null);

  });

});
