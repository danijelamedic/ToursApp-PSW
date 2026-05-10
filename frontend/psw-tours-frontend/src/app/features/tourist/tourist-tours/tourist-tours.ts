import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { TourService, PublishedTour } from '../../../core/services/tour.service';

@Component({
  selector: 'app-tourist-tours',
  imports: [CommonModule],
  templateUrl: './tourist-tours.html',
  styleUrl: './tourist-tours.scss'
})
export class TouristTours implements OnInit {
  tours: PublishedTour[] = [];
  isLoading = false;
  errorMessage = '';

  constructor(
    private tourService: TourService,
    private cdr: ChangeDetectorRef
  ) { }

  ngOnInit(): void {
    this.loadPublishedTours();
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
  }

  addToCart(tourId: number): void {
    console.log('Add to cart tour', tourId);
  }
}