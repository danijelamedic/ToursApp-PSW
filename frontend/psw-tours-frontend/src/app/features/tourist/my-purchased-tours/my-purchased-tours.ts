import { CommonModule } from '@angular/common';
import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { Router } from '@angular/router';
import { CartService, PurchasedTour } from '../../../core/services/cart.service';

@Component({
  selector: 'app-my-purchased-tours',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './my-purchased-tours.html',
  styleUrl: './my-purchased-tours.scss',
})
export class MyPurchasedTours implements OnInit {
  purchasedTours: PurchasedTour[] = [];
  isLoading = false;
  errorMessage = '';

  constructor(
    private cartService: CartService,
    private router: Router,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    this.loadPurchasedTours();
  }

  loadPurchasedTours(): void {
    this.isLoading = true;
    this.errorMessage = '';

    this.cartService.getMyPurchasedTours().subscribe({
      next: (tours) => {
        this.purchasedTours = tours;
        this.isLoading = false;
        this.cdr.detectChanges();
      },
      error: (error) => {
        this.errorMessage = error.error?.message || 'Failed to load purchased tours.';
        this.isLoading = false;
        this.cdr.detectChanges();
      },
    });
  }

  goBack(): void {
    this.router.navigate(['/tourist/tours']);
  }

  viewDetails(tourId: number): void {
    this.router.navigate(['/tourist/tours', tourId]);
  }
}