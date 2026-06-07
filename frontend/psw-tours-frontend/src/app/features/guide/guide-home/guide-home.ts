import { CommonModule } from '@angular/common';
import { Component, ChangeDetectorRef, OnInit } from '@angular/core';
import { RouterModule } from '@angular/router';
import { ProblemService } from '../../../core/services/problem.service';

@Component({
  selector: 'app-guide-home',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './guide-home.html',
  styleUrl: './guide-home.scss',
})
export class GuideHome implements OnInit {
  pendingCount = 0;

  constructor(
    private problemService: ProblemService,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    this.loadPendingProblemsCount();
  }

  loadPendingProblemsCount(): void {
    this.problemService.getGuideProblems().subscribe({
      next: (response) => {
        this.pendingCount = response.problems.filter(p => p.status === 'Pending').length;
        this.cdr.detectChanges();
      },
      error: () => {
        this.pendingCount = 0;
        this.cdr.detectChanges();
      }
    });
  }
}