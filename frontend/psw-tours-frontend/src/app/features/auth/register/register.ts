import { Component } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { AuthService } from '../../../core/services/auth.service';

@Component({
  selector: 'app-register',
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './register.html',
  styleUrl: './register.scss',
})
export class Register {
  registerForm: FormGroup;

  interests = [
    { label: 'Nature', value: 'Nature' },
    { label: 'Art', value: 'Art' },
    { label: 'Sport', value: 'Sport' },
    { label: 'Shopping', value: 'Shopping' },
    { label: 'Food', value: 'Food' }
  ];

  successMessage = '';
  errorMessage = '';

  constructor(
    private fb: FormBuilder,
    private authService: AuthService
  ) {
    this.registerForm = this.fb.group({
      username: ['', Validators.required],
      password: ['', [Validators.required, Validators.minLength(6)]],
      firstName: ['', Validators.required],
      lastName: ['', Validators.required],
      email: ['', [Validators.required, Validators.email]],
      interests: [[]],
      wantsRecommendations: [false]
    });
  }

  onInterestChange(event: Event, interest: string): void {
    const checkbox = event.target as HTMLInputElement;
    const selectedInterests = this.registerForm.get('interests')?.value as string[];

    if (checkbox.checked) {
      this.registerForm.patchValue({
        interests: [...selectedInterests, interest]
      });
    } else {
      this.registerForm.patchValue({
        interests: selectedInterests.filter(i => i !== interest)
      });
    }
  }

  onSubmit(): void {
    this.successMessage = '';
    this.errorMessage = '';

    if (this.registerForm.invalid) {
      this.registerForm.markAllAsTouched();
      return;
    }

    this.authService.register(this.registerForm.value).subscribe({
      next: () => {
        this.successMessage = 'Registration successful. You can now log in.';
        this.registerForm.reset({
          interests: [],
          wantsRecommendations: false
        });
      },
      error: () => {
        this.errorMessage = 'Registration failed. Please check your data.';
      }
    });
  }
}