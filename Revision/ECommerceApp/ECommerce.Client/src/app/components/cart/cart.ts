
import {
  Component,
  inject,
  OnInit,
  ChangeDetectorRef
} from '@angular/core';

import { CartService } from '../../services/cart';

import {
  CartResponse,
  CartItemResponse
} from '../../models/ecommerce.models';

@Component({
  selector: 'app-cart',
  imports: [],
  templateUrl: './cart.html',
  styleUrl: './cart.css'
})
export class Cart implements OnInit {

  private cartService = inject(CartService);
  private cdr = inject(ChangeDetectorRef);

  cart: CartResponse | null = null;

  isLoading = false;
  isUpdating = false;

  errorMessage = '';
  successMessage = '';

  ngOnInit(): void {
    this.loadCart();
  }

  loadCart(): void {
    this.isLoading = true;
    this.errorMessage = '';

    this.cartService.getCart().subscribe({
      next: (response) => {
        this.cart = response;
        this.isLoading = false;
        this.cdr.detectChanges();
      },
      error: (error) => {
        this.errorMessage =
          error.error?.message || 'Unable to load your cart.';

        this.isLoading = false;
        this.cdr.detectChanges();
      }
    });
  }

  updateQuantity(item: CartItemResponse, change: number): void {

    const newQuantity = item.quantity + change;

    if (newQuantity < 1 || this.isUpdating) {
      return;
    }

    this.isUpdating = true;
    this.errorMessage = '';
    this.successMessage = '';

    this.cartService.updateCartItem(
      item.cartItemId,
      { quantity: newQuantity }
    ).subscribe({
      next: (response) => {
        this.cart = response;
        this.successMessage = 'Cart quantity updated successfully.';
        this.isUpdating = false;
        this.cdr.detectChanges();
      },
      error: (error) => {
        this.errorMessage =
          error.error?.message || 'Unable to update quantity.';

        this.isUpdating = false;
        this.cdr.detectChanges();
      }
    });
  }

  removeItem(cartItemId: number): void {

    if (this.isUpdating) {
      return;
    }

    this.isUpdating = true;
    this.errorMessage = '';
    this.successMessage = '';

    this.cartService.removeCartItem(cartItemId).subscribe({
      next: () => {
        this.isUpdating = false;
        this.successMessage = 'Product removed from cart.';
        this.loadCart();
      },
      error: (error) => {
        this.errorMessage =
          error.error?.message || 'Unable to remove cart item.';

        this.isUpdating = false;
        this.cdr.detectChanges();
      }
    });
  }
}
