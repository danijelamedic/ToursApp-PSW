import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { TourService, PublishedTour } from '../../../core/services/tour.service';
import { CartService } from '../../../core/services/cart.service';
import { Router } from '@angular/router';

@Component({
  selector: 'app-tourist-tours',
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
  ) { }

  ngOnInit(): void {
    this.loadPublishedTours();
    this.loadCart();
  }

  loadPublishedTours(): void {
    console.log('Calling published tours endpoint');

    this.isLoading = true;
    this.errorMessage = '';

    this.tourService.getPublishedTours().subscribe({
     next: (tours) => {
      console.log('Published tours loaded:', tours);
      this.tours = tours;
      this.isLoading = false;
      console.log('isLoading after load:', this.isLoading);

      this.cdr.detectChanges();
    },
      error: (error) => {
      console.error('Failed to load published tours', error);
      this.errorMessage = 'Failed to load available tours.';
      this.isLoading = false;

      this.cdr.detectChanges();
    }
    });
  }

  viewDetails(tourId: number): void {
    console.log('View details for tour', tourId);
    this.router.navigate(['/tourist/tours', tourId]);
  }

  loadCart(): void {
    this.cartService.getCart().subscribe({
      next: (cart) => {
        this.addedTourIds = cart.items.map(item => item.tourId);
        this.cdr.detectChanges();
      },
      error: () => {
        console.log('Cart could not be loaded.');
      }
    });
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