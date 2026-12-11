
import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { BehaviorSubject, Observable, tap } from 'rxjs';

import {
  CartResponse,
  AddCartItem,
  UpdateCartItem
} from '../models/ecommerce.models';

@Injectable({
  providedIn: 'root'
})
export class CartService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = 'https://localhost:7279/api/cart';

  private readonly cartSubject =
    new BehaviorSubject<CartResponse | null>(null);

  readonly cart$ = this.cartSubject.asObservable();

  getCart(): Observable<CartResponse> {
    return this.http.get<CartResponse>(this.apiUrl).pipe(
      tap(cart => this.cartSubject.next(cart))
    );
  }

  addToCart(data: AddCartItem): Observable<CartResponse> {
    return this.http.post<CartResponse>(
      `${this.apiUrl}/items`,
      data
    ).pipe(
      tap(cart => this.cartSubject.next(cart))
    );
  }

  updateCartItem(
    cartItemId: number,
    data: UpdateCartItem
  ): Observable<CartResponse> {
    return this.http.put<CartResponse>(
      `${this.apiUrl}/items/${cartItemId}`,
      data
    ).pipe(
      tap(cart => this.cartSubject.next(cart))
    );
  }

  removeCartItem(cartItemId: number): Observable<void> {
    return this.http.delete<void>(
      `${this.apiUrl}/items/${cartItemId}`
    ).pipe(
      tap(() => {
        const currentCart = this.cartSubject.value;

        if (!currentCart) return;

        const items = currentCart.items.filter(
          item => item.cartItemId !== cartItemId
        );

        const totalAmount = items.reduce(
          (total, item) => total + item.subtotal,
          0
        );

        this.cartSubject.next({
          ...currentCart,
          items,
          totalAmount
        });
      })
    );
  }
}
