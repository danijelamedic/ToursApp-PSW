import { CommonModule } from '@angular/common';
import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { ProblemService, AdminProblem } from '../../../core/services/problem.service';

@Component({
  selector: 'app-problem-review',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './problem-review.html',
  styleUrl: './problem-review.scss',
})
export class ProblemReview implements OnInit {
  problems: AdminProblem[] = [];
  isLoading = false;
  errorMessage = '';
  successMessage = '';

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

    this.problemService.getProblemsInReview().subscribe({
      next: (response) => {
        this.problems = response.problems;
        this.isLoading = false;
        this.cdr.detectChanges();
      },
      error: () => {
        this.errorMessage = 'Failed to load problems in review.';
        this.isLoading = false;
        this.cdr.detectChanges();
      }
    });
  }

  returnToGuide(problemId: number): void {
    this.problemService.returnProblemToGuide(problemId).subscribe({
      next: () => {
        this.successMessage = 'Problem returned to guide.';
        this.errorMessage = '';
        this.loadProblems();
      },
      error: (error) => {
        this.successMessage = '';
        this.errorMessage = error.error?.message || error.error || 'Failed to return problem.';
        this.cdr.detectChanges();
      }
    });
  }

  rejectProblem(problemId: number): void {
    this.problemService.rejectProblem(problemId).subscribe({
      next: () => {
        this.successMessage = 'Problem rejected.';
        this.errorMessage = '';
        this.loadProblems();
      },
      error: (error) => {
        this.successMessage = '';
        this.errorMessage = error.error?.message || error.error || 'Failed to reject problem.';
        this.cdr.detectChanges();
      }
    });
  }
}