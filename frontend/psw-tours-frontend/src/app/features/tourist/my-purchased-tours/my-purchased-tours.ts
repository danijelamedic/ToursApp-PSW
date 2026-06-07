import { CommonModule } from '@angular/common';
import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { CartService, PurchasedTour } from '../../../core/services/cart.service';
import { TourService } from '../../../core/services/tour.service';
import { ProblemService } from '../../../core/services/problem.service';


@Component({
  selector: 'app-my-purchased-tours',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './my-purchased-tours.html',
  styleUrl: './my-purchased-tours.scss',
})
export class MyPurchasedTours implements OnInit {
  purchasedTours: PurchasedTour[] = [];
  isLoading = false;
  errorMessage = '';
  successMessage = '';

  selectedTourId: number | null = null;
  selectedRating = 5;
  ratingComment = '';
  selectedPurchaseIndex: number | null = null;

  selectedProblemTourId: number | null = null;
  selectedProblemPurchaseIndex: number | null = null;
  problemTitle = '';
  problemDescription = '';

  constructor(
    private cartService: CartService,
    private tourService: TourService,
    private problemService: ProblemService,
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
    this.router.navigate(['/tourist/tours', tourId], {
      queryParams: { purchased: true }
    });
  }

  openRatingForm(tourId: number, index: number): void {
    this.selectedTourId = tourId;
    this.selectedPurchaseIndex = index;
    this.selectedRating = 5;
    this.ratingComment = '';
    this.successMessage = '';
    this.errorMessage = '';
  }

  cancelRating(): void {
    this.selectedTourId = null;
    this.selectedPurchaseIndex = null;
    this.ratingComment = '';
  }

  submitRating(): void {
    if (!this.selectedTourId) return;

    if ((this.selectedRating === 1 || this.selectedRating === 2) && !this.ratingComment.trim()) {
      this.errorMessage = 'Comment is required for ratings 1 and 2.';
      return;
    }

    this.tourService.rateTour(this.selectedTourId, {
      rating: this.selectedRating,
      comment: this.ratingComment
    }).subscribe({
      next: () => {
        this.successMessage = 'Tour rated successfully.';
        this.selectedPurchaseIndex = null;
        this.selectedTourId = null;
        this.ratingComment = '';
        this.loadPurchasedTours();
        this.cdr.detectChanges();
      },
      error: (error) => {
        this.errorMessage = error.error?.message || error.error || 'Failed to rate tour.';
        this.cdr.detectChanges();
      }
    });
  }

  openProblemForm(tourId: number, index: number): void {
    this.selectedProblemTourId = tourId;
    this.selectedProblemPurchaseIndex = index;
    this.problemTitle = '';
    this.problemDescription = '';
    this.successMessage = '';
    this.errorMessage = '';
  }

  cancelProblem(): void {
    this.selectedProblemTourId = null;
    this.selectedProblemPurchaseIndex = null;
    this.problemTitle = '';
    this.problemDescription = '';
  }

  submitProblem(): void {
    if (!this.selectedProblemTourId) return;

    if (!this.problemTitle.trim() || !this.problemDescription.trim()) {
      this.errorMessage = 'Title and description are required.';
      return;
    }

    this.problemService.reportProblem(this.selectedProblemTourId, {
      title: this.problemTitle,
      description: this.problemDescription
    }).subscribe({
      next: () => {
        this.successMessage = 'Problem reported successfully.';
        this.errorMessage = '';

        this.selectedProblemTourId = null;
        this.selectedProblemPurchaseIndex = null;
        this.problemTitle = '';
        this.problemDescription = '';

        this.cdr.detectChanges();
      },
      error: (error) => {
        this.successMessage = '';
        this.errorMessage = error.error?.message || error.error || 'Failed to report problem.';
        this.cdr.detectChanges();
      }
    });
  }
}