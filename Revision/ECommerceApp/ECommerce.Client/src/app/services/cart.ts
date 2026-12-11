
import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

import {
  CartResponse,
  AddCartItem,
  UpdateCartItem
} from '../models/ecommerce.models';

@Injectable({
  providedIn: 'root'
})
export class CartService {

  private http = inject(HttpClient);

  private apiUrl = 'https://localhost:7279/api/cart';

  // Get the logged-in customer's cart
  getCart(): Observable<CartResponse> {
    return this.http.get<CartResponse>(this.apiUrl);
  }

  // Add a product to the cart
  addToCart(data: AddCartItem): Observable<CartResponse> {
    return this.http.post<CartResponse>(
      `${this.apiUrl}/items`,
      data
    );
  }

  // Update cart item quantity
  updateCartItem(
    cartItemId: number,
    data: UpdateCartItem
  ): Observable<CartResponse> {
    return this.http.put<CartResponse>(
      `${this.apiUrl}/items/${cartItemId}`,
      data
    );
  }

  // Remove a product from the cart
  removeCartItem(cartItemId: number): Observable<void> {
    return this.http.delete<void>(
      `${this.apiUrl}/items/${cartItemId}`
    );
  }
}
