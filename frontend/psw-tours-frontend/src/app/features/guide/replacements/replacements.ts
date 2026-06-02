import { CommonModule } from '@angular/common';
import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { ReplacementRequest, ReplacementService } from '../../../core/services/replacement.service';
import { AuthService } from '../../../core/services/auth.service';

@Component({
  selector: 'app-replacements',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './replacements.html',
  styleUrl: './replacements.scss'
})
export class Replacements implements OnInit {
  requests: ReplacementRequest[] = [];
  isLoading = false;
  errorMessage = '';
  successMessage = '';

  constructor(
    private replacementService: ReplacementService,
    private cdr: ChangeDetectorRef,
    private authService: AuthService
  ) {}

  ngOnInit(): void {
    this.loadRequests();
  }

  loadRequests(): void {
    this.isLoading = true;
    this.errorMessage = '';

    this.replacementService.getReplacementRequests().subscribe({
        next: (requests) => {
            const currentGuideId = Number(this.authService.getUserId());

            this.requests = requests.filter(request => request.guideId !== currentGuideId);

            this.isLoading = false;
            this.cdr.detectChanges();
        },
        error: (error) => {
            console.error('Error loading replacement requests:', error);
            this.errorMessage = 'Failed to load replacement requests.';
            this.isLoading = false;
            this.cdr.detectChanges();
        }
    });
  }

  acceptReplacement(tourId: number): void {
    this.successMessage = '';
    this.errorMessage = '';

    this.replacementService.takeReplacement(tourId).subscribe({
      next: () => {
        this.successMessage = 'Replacement accepted successfully.';
        this.loadRequests();

        setTimeout(() => {
          this.successMessage = '';
          this.cdr.detectChanges();
        }, 3000);
      },
      error: (error) => {
        console.error('Error accepting replacement:', error);
        this.errorMessage = error.error?.message || 'You cannot accept this replacement.';
        this.cdr.detectChanges();
      }
    });
  }
}