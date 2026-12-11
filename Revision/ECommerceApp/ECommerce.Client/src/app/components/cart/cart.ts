
import {
  Component,
  ChangeDetectorRef,
  OnInit,
  inject
} from '@angular/core';

import { AsyncPipe } from '@angular/common';
import { RouterLink } from '@angular/router';

import { CartService } from '../../services/cart';
import { CartItemResponse } from '../../models/ecommerce.models';

@Component({
  selector: 'app-cart',
  imports: [AsyncPipe, RouterLink],
  templateUrl: './cart.html',
  styleUrl: './cart.css'
})
export class Cart implements OnInit {
  private readonly cartService = inject(CartService);
  private readonly cdr = inject(ChangeDetectorRef);

  readonly cart$ = this.cartService.cart$;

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
      next: () => {
        this.isLoading = false;
        this.cdr.detectChanges();
      },
      error: error => {
        this.errorMessage =
          error.error?.message || 'Unable to load your cart.';

        this.isLoading = false;
        this.cdr.detectChanges();
      }
    });
  }

  updateQuantity(item: CartItemResponse, change: number): void {
    const quantity = item.quantity + change;

    if (quantity < 1 || this.isUpdating) return;

    this.isUpdating = true;
    this.errorMessage = '';
    this.successMessage = '';

    this.cartService.updateCartItem(
      item.cartItemId,
      { quantity }
    ).subscribe({
      next: () => {
        this.successMessage = 'Cart quantity updated successfully.';
        this.isUpdating = false;
        this.cdr.detectChanges();
      },
      error: error => {
        this.errorMessage =
          error.error?.message || 'Unable to update quantity.';

        this.isUpdating = false;
        this.cdr.detectChanges();
      }
    });
  }

  removeItem(cartItemId: number): void {
    if (this.isUpdating) return;

    this.isUpdating = true;
    this.errorMessage = '';
    this.successMessage = '';

    this.cartService.removeCartItem(cartItemId).subscribe({
      next: () => {
        this.successMessage = 'Product removed from cart.';
        this.isUpdating = false;
        this.cdr.detectChanges();
      },
      error: error => {
        this.errorMessage =
          error.error?.message || 'Unable to remove cart item.';

        this.isUpdating = false;
        this.cdr.detectChanges();
      }
    });
  }
}
