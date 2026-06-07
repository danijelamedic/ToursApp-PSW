import { CommonModule } from '@angular/common';
import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { AdminService, BlockedUser } from '../../../core/services/admin.service';

@Component({
  selector: 'app-blocked-users',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './blocked-users.html',
  styleUrl: './blocked-users.scss',
})
export class BlockedUsers implements OnInit {
  users: BlockedUser[] = [];
  isLoading = false;
  errorMessage = '';
  successMessage = '';

  constructor(
    private adminService: AdminService,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    this.loadBlockedUsers();
  }

  loadBlockedUsers(): void {
    this.isLoading = true;
    this.errorMessage = '';

    this.adminService.getBlockedUsers().subscribe({
      next: (users) => {
        this.users = users;
        this.isLoading = false;
        this.cdr.detectChanges();
      },
      error: () => {
        this.errorMessage = 'Failed to load blocked users.';
        this.isLoading = false;
        this.cdr.detectChanges();
      }
    });
  }

  unblockUser(user: BlockedUser): void {
    if (user.blockCount >= 3) {
      return;
    }

    this.adminService.unblockUser(user.id).subscribe({
      next: () => {
        this.successMessage = `${user.username} has been unblocked.`;
        this.errorMessage = '';
        this.loadBlockedUsers();
      },
      error: (error) => {
        this.successMessage = '';
        this.errorMessage = error.error?.message || error.error || 'Failed to unblock user.';
        this.cdr.detectChanges();
      }
    });
  }
}