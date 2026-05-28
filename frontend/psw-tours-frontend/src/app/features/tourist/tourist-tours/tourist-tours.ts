import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { TourService, PublishedTour } from '../../../core/services/tour.service';
import { CartService } from '../../../core/services/cart.service';
import { Router } from '@angular/router';
import { forkJoin } from 'rxjs';

@Component({
  selector: 'app-tourist-tours',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './tourist-tours.html',
  styleUrl: './tourist-tours.scss'
})
export class TouristTours implements OnInit {
  tours: PublishedTour[] = [];
  isLoading = false;
  successMessage = '';
  errorMessage = '';
  addedTourIds: number[] = [];

  constructor(
    private tourService: TourService,
    private cartService: CartService,
    private cdr: ChangeDetectorRef,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.loadAvailableTours();
  }

  loadAvailableTours(): void {
    this.isLoading = true;
    this.errorMessage = '';

    forkJoin({
      publishedTours: this.tourService.getPublishedTours(),
      purchasedTours: this.cartService.getMyPurchasedTours(),
      cart: this.cartService.getCart()
    }).subscribe({
      next: ({ publishedTours, purchasedTours, cart }) => {
        const purchasedTourIds = purchasedTours.map(tour => tour.tourId);
        const now = new Date();

        this.tours = publishedTours.filter(tour =>
          !purchasedTourIds.includes(tour.id) &&
          new Date(tour.date) > now
        );

        this.addedTourIds = cart.items.map(item => item.tourId);

        this.isLoading = false;
        this.cdr.detectChanges();
      },
      error: (error) => {
        console.error('Failed to load available tours', error);
        this.errorMessage = 'Failed to load available tours.';
        this.isLoading = false;
        this.cdr.detectChanges();
      }
    });
  }

  viewDetails(tourId: number): void {
    this.router.navigate(['/tourist/tours', tourId]);
  }

  isInCart(tourId: number): boolean {
    return this.addedTourIds.includes(tourId);
  }

  addToCart(tourId: number): void {
    this.successMessage = '';
    this.errorMessage = '';

    this.cartService.addToCart(tourId).subscribe({
      next: () => {
        this.successMessage = 'Tour added to cart.';
        this.addedTourIds.push(tourId);
        this.cdr.detectChanges();
      },
      error: (error) => {
        this.errorMessage = error.error?.message || 'Failed to add tour to cart.';
      }
    });
  }
}