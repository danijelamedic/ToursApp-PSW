import { CommonModule } from '@angular/common';
import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ProblemService, GuideProblem } from '../../../core/services/problem.service';

@Component({
  selector: 'app-guide-problems',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './guide-problems.html',
  styleUrl: './guide-problems.scss',
})
export class GuideProblems implements OnInit {
  problems: GuideProblem[] = [];
  isLoading = false;
  errorMessage = '';
  successMessage = '';
  
  statusFilter = 'All';

  constructor(
    private problemService: ProblemService,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    this.loadProblems();
  }

  loadProblems(): void {
    this.isLoading = true;
    this.errorMessage = '';

    this.problemService.getGuideProblems().subscribe({
      next: (response) => {
        this.problems = response.problems;
        this.isLoading = false;
        this.cdr.detectChanges();
        
        this.problems = response.problems.sort((a, b) => {
            const statusDifference =
                this.getStatusOrder(a.status) - this.getStatusOrder(b.status);

            if (statusDifference !== 0) {
                return statusDifference;
            }

            return new Date(b.createdAt).getTime() - new Date(a.createdAt).getTime();
        });
      },
      error: () => {
        this.errorMessage = 'Failed to load tour problems.';
        this.isLoading = false;
        this.cdr.detectChanges();
      }
    });
  }

  resolveProblem(problemId: number): void {
    this.problemService.resolveProblem(problemId).subscribe({
        next: () => {
        this.successMessage = 'Problem marked as resolved.';
        this.errorMessage = '';
        this.loadProblems();
        },
        error: (error) => {
        this.successMessage = '';
        this.errorMessage = error.error?.message || error.error || 'Failed to resolve problem.';
        this.cdr.detectChanges();
        }
    });
  }

    sendToReview(problemId: number): void {
    this.problemService.sendToReview(problemId).subscribe({
        next: () => {
        this.successMessage = 'Problem sent to admin review.';
        this.errorMessage = '';
        this.loadProblems();
        },
        error: (error) => {
        this.successMessage = '';
        this.errorMessage = error.error?.message || error.error || 'Failed to send problem to review.';
        this.cdr.detectChanges();
        }
    });
  }

  private getStatusOrder(status: string): number {
    const order: Record<string, number> = {
        Pending: 1,
        InReview: 2,
        Resolved: 3,
        Rejected: 4
    };

    return order[status] ?? 99;
  }

  get filteredProblems() {
    if (this.statusFilter === 'All') {
      return this.problems;
    }

    return this.problems.filter(p => p.status === this.statusFilter);
  }
}