import { CommonModule } from '@angular/common';
import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { Router } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { ProblemService, TouristProblem, ProblemStatusHistoryItem } from '../../../core/services/problem.service';

@Component({
  selector: 'app-reported-problems',
  standalone: true,
  imports: [CommonModule, FormsModule],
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

  statusFilter = 'All';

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