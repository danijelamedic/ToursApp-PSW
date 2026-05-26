import { CommonModule } from '@angular/common';
import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { ActivatedRoute, Route, Router } from '@angular/router';
import { CartResponse, CartService } from '../../../core/services/cart.service';

@Component({
  selector: 'app-cart',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './cart.html',
  styleUrl: './cart.scss'
})
export class Cart implements OnInit {
  cart: CartResponse | null = null;
  isLoading = false;
  successMessage = '';
  errorMessage = '';

  constructor(
    private cartService: CartService,
    private cdr: ChangeDetectorRef,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.loadCart();
  }

  loadCart(): void {
    this.isLoading = true;
    this.errorMessage = '';

    this.cartService.getCart().subscribe({
      next: (cart) => {
        console.log('Cart loaded:', cart);
        this.cart = cart;
        this.isLoading = false;
        this.cdr.detectChanges();
      },
      error: (error) => {
        console.error('Load cart error:', error);
        this.errorMessage = error.error?.message || 'Failed to load cart.';
        this.isLoading = false;
        this.cdr.detectChanges();
      }
    });
  }

  removeFromCart(tourId: number): void {
    this.successMessage = '';
    this.errorMessage = '';

    this.cartService.removeFromCart(tourId).subscribe({
      next: () => {
        this.successMessage = 'Tour removed from cart.';
        this.loadCart();
      },
      error: (error) => {
        this.errorMessage = error.error?.message || 'Failed to remove tour from cart.';
      }
    });
  }

  goBack(): void {
    this.router.navigate(['/tourist/tours']);
  }

  viewDetails(tourId: number): void {
    this.router.navigate(['/tourist/tours', tourId]);
  }
}