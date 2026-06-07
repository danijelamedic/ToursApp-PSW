import { CommonModule } from '@angular/common';
import { Component, ChangeDetectorRef, OnInit } from '@angular/core';
import { RouterModule } from '@angular/router';
import { ProblemService } from '../../../core/services/problem.service';

@Component({
  selector: 'app-admin-home',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './admin-home.html',
  styleUrl: './admin-home.scss',
})
export class AdminHome implements OnInit {
  reviewCount = 0;

  constructor(
    private problemService: ProblemService,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    this.loadReviewCount();
  }

  loadReviewCount(): void {
    this.problemService.getProblemsInReview().subscribe({
      next: (response) => {
        this.reviewCount = response.problems.length;
        this.cdr.detectChanges();
      },
      error: () => {
        this.reviewCount = 0;
        this.cdr.detectChanges();
      }
    });
  }
}