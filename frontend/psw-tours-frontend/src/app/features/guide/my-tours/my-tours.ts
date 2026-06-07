import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { GuideTour, TourService } from '../../../core/services/tour.service';
import { ReplacementService } from '../../../core/services/replacement.service';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';

@Component({
  selector: 'app-my-tours',
  imports: [CommonModule, FormsModule],
  templateUrl: './my-tours.html',
  styleUrl: './my-tours.scss',
})
export class MyTours implements OnInit {
  tours: GuideTour[] = [];
  errorMessage = '';
  successMessage = '';
  isLoading = false;
  sortOrder = 'newest';

  filteredTours: GuideTour[] = [];
  statusFilter = 'all';

  constructor(
    private tourService: TourService,
    private replacementService: ReplacementService,
    private cdr: ChangeDetectorRef,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.loadTours();
  }

  loadTours(): void {
    this.isLoading = true;
    this.errorMessage = '';

    this.tourService.getMyTours().subscribe({
      next: (tours) => {
        console.log('Loaded tours in component:', tours);
        this.tours = tours;
        this.applyFilters();
        this.isLoading = false;
        this.cdr.detectChanges();
        console.log('isLoading:', this.isLoading);
      },
      error: (error) => {
        console.error('Error loading guide tours:', error);
        this.errorMessage = 'Failed to load tours.';
        this.isLoading = false;
      }
    });
  }

  sortTours(): void {
    this.sortFilteredTours();
  }

  goToDetails(tourId: number): void {
    this.router.navigate(['/guide/tours', tourId]);
  }

  applyFilters(): void {
    this.filteredTours = this.tours.filter(tour => {
      if (this.statusFilter === 'all') {
        return true;
      }

      return tour.status === this.statusFilter;
    });

    this.sortFilteredTours();
  }

  sortFilteredTours(): void {
    this.filteredTours.sort((a, b) => {
      const firstDate = new Date(a.date).getTime();
      const secondDate = new Date(b.date).getTime();

      if (this.sortOrder === 'newest') {
        return secondDate - firstDate;
      }

      return firstDate - secondDate;
    });
  }

  requestReplacement(tourId: number): void {
    this.successMessage = '';
    this.errorMessage = '';

    this.replacementService.requestReplacement(tourId).subscribe({
      next: () => {
        this.successMessage = 'Replacement request created successfully.';

        this.loadTours();

        setTimeout(() => {
          this.successMessage = '';
          this.cdr.detectChanges();
        }, 3000);
      },
      error: (error) => {
        console.error('Error requesting replacement:', error);
        this.errorMessage = error.error?.message || 'Failed to request replacement.';
      }
    });
  }

  publishTour(tourId: number): void {
    this.successMessage = '';
    this.errorMessage = '';

    this.tourService.publishTour(tourId).subscribe({
      next: () => {
        this.successMessage = 'Tour published successfully.';

        this.tours = this.tours.map(tour =>
          tour.id === tourId
            ? { ...tour, status: 'Published' }
            : tour
        );

        this.applyFilters();
        this.cdr.detectChanges();

        setTimeout(() => {
          this.successMessage = '';
          this.cdr.detectChanges();
        }, 3000);
      },
      error: (error) => {
        console.error('Error publishing tour:', error);

        this.errorMessage =
          typeof error.error === 'string'
            ? error.error
            : error.error?.message || 'Failed to publish tour.';

        this.cdr.detectChanges();

        setTimeout(() => {
          this.errorMessage = '';
          this.cdr.detectChanges();
        }, 3000);
      }
    });
  }
}