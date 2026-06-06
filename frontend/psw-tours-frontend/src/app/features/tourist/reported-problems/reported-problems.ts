import { CommonModule } from '@angular/common';
import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { Router } from '@angular/router';
import { ProblemService, TouristProblem, ProblemStatusHistoryItem } from '../../../core/services/problem.service';

@Component({
  selector: 'app-reported-problems',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './reported-problems.html',
  styleUrl: './reported-problems.scss',
})
export class ReportedProblems implements OnInit {
  problems: TouristProblem[] = [];
  isLoading = false;
  errorMessage = '';
  
  selectedProblemTitle = '';
  selectedHistory: ProblemStatusHistoryItem[] = [];
  isHistoryModalOpen = false;
  historyErrorMessage = '';

  constructor(
    private problemService: ProblemService,
    private router: Router,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    this.loadProblems();
  }

  loadProblems(): void {
    this.isLoading = true;
    this.errorMessage = '';

    this.problemService.getMyProblems().subscribe({
      next: (response) => {
        this.problems = response.problems;
        this.isLoading = false;
        this.cdr.detectChanges();
      },
      error: () => {
        this.errorMessage = 'Failed to load reported problems.';
        this.isLoading = false;
        this.cdr.detectChanges();
      }
    });
  }

  goBack(): void {
    this.router.navigate(['/tourist/my-purchased-tours']);
  }
  
  openHistory(problem: TouristProblem): void {
    this.selectedProblemTitle = problem.title;
    this.selectedHistory = [];
    this.historyErrorMessage = '';
    this.isHistoryModalOpen = true;

    this.problemService.getStatusHistory(problem.id).subscribe({
        next: (response) => {
        this.selectedHistory = response.events;
        this.cdr.detectChanges();
        },
        error: () => {
        this.historyErrorMessage = 'Failed to load status history.';
        this.cdr.detectChanges();
        }
    });
    }

    closeHistory(): void {
    this.isHistoryModalOpen = false;
    this.selectedProblemTitle = '';
    this.selectedHistory = [];
    this.historyErrorMessage = '';
  }
  
  getEventDescription(event: any): string {

    if (event.oldStatus === 'Pending' && event.newStatus === 'Pending') {
        return 'Tourist reported a problem';
    }

    if (event.oldStatus === 'Pending' && event.newStatus === 'InReview') {
        return 'Guide sent the problem to admin review';
    }

    if (event.oldStatus === 'InReview' && event.newStatus === 'Pending') {
        return 'Admin returned the problem to guide';
    }

    if (event.oldStatus === 'Pending' && event.newStatus === 'Resolved') {
        return 'Guide resolved the problem';
    }

    if (event.oldStatus === 'InReview' && event.newStatus === 'Rejected') {
        return 'Admin rejected the problem';
    }
    if (event.oldStatus === 'Resolved' && event.newStatus === 'Pending') {
        return 'Guide reopened the problem';
    }

    if (event.oldStatus === 'Rejected' && event.newStatus === 'Rejected') {
        return 'Problem remains rejected';
    }  
    return `${event.oldStatus} → ${event.newStatus}`;
  }

}