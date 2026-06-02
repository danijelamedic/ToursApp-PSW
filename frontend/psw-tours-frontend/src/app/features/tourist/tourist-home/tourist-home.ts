import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

import {
  ProfileService,
  UserProfile,
  UpdateProfileRequest
} from '../../../core/services/profile.service';

@Component({
  selector: 'app-tourist-home',
  imports: [CommonModule, FormsModule],
  templateUrl: './tourist-home.html',
  styleUrl: './tourist-home.scss'
})
export class TouristHome implements OnInit {

  profile: UserProfile | null = null;

  selectedInterests: string[] = [];
  wantsRecommendations = false;

  successMessage = '';
  errorMessage = '';

  availableInterests = [
    'Nature',
    'Art',
    'Sport',
    'Shopping',
    'Food'
  ];

  constructor(
    private profileService: ProfileService,
    private cdr: ChangeDetectorRef
  ) { }

  ngOnInit(): void {
    this.loadProfile();
  }

  loadProfile(): void {
    this.profileService.getProfile().subscribe({
      next: (profile) => {
        console.log('PROFILE LOADED', profile);
        this.profile = profile;
        this.selectedInterests = [...profile.interests];
        this.wantsRecommendations = profile.wantsRecommendations;
        this.cdr.detectChanges();
      },
      error: (error) => {
        console.error('PROFILE LOAD ERROR', error);
        this.errorMessage = 'Failed to load profile.';
        this.cdr.detectChanges();
      }
    });
  }

  toggleInterest(interest: string): void {
    if (this.selectedInterests.includes(interest)) {
      this.selectedInterests = this.selectedInterests.filter(i => i !== interest);
    } else {
      this.selectedInterests.push(interest);
    }
  }

  saveProfile(): void {
    const request: UpdateProfileRequest = {
      interests: this.selectedInterests,
      wantsRecommendations: this.wantsRecommendations
    };

    this.profileService.updateProfile(request).subscribe({
      next: () => {
        this.successMessage = 'Profile updated successfully.';
        this.errorMessage = '';
        this.cdr.detectChanges();
      },
      error: () => {
        this.errorMessage = 'Failed to update profile.';
        this.successMessage = '';
        this.cdr.detectChanges();
      }
    });
  }
}