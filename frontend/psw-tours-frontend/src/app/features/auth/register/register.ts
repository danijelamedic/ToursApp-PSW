import { CommonModule } from '@angular/common';
import { ChangeDetectorRef, Component } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { AuthService } from '../../../core/services/auth.service';

@Component({
  selector: 'app-register',
  imports: [RouterLink, ReactiveFormsModule, CommonModule],
  templateUrl: './register.html',
  styleUrl: './register.scss'
})
export class Register {
  form: FormGroup;
  errorMessage: string = '';
  successMessage: string = '';

  interests = ['Nature', 'Art', 'Sport', 'Shopping', 'Food'];

  constructor(
    private fb: FormBuilder,
    private router: Router,
    private authService: AuthService,
    private cdr: ChangeDetectorRef
  ) {
    this.form = this.fb.group({
      username: ['', Validators.required],
      password: ['', Validators.required],
      firstName: ['', Validators.required],
      lastName: ['', Validators.required],
      email: ['', [Validators.required, Validators.email]],
      interests: [[], Validators.required],
      wantsRecommendations: [false]
    });
  }

  toggleInterest(interest: string) {
    const currentInterests = this.form.value.interests as string[];

    if (currentInterests.includes(interest)) {
      this.form.patchValue({
        interests: currentInterests.filter(i => i !== interest)
      });
    } else {
      this.form.patchValue({
        interests: [...currentInterests, interest]
      });
    }

    this.form.get('interests')?.markAsTouched();
    this.form.get('interests')?.updateValueAndValidity();
  }

  isInterestSelected(interest: string): boolean {
    return this.form.value.interests.includes(interest);
  }

  onSubmit() {
    this.errorMessage = '';
    this.successMessage = '';

    if (this.form.invalid) {
      this.form.markAllAsTouched();
      this.errorMessage = 'Please fill in all required fields correctly.';
      this.cdr.detectChanges();
      return;
    }
    
    const registerData = this.form.value;

    this.authService.register(registerData).subscribe({
      next: (res) => {
        console.log('REGISTER SUCCESS', res);

        this.authService.login({
          username: registerData.username,
          password: registerData.password
        }).subscribe({
          next: (loginResponse: any) => {
            console.log('REGISTER + AUTO LOGIN SUCCESS', loginResponse);

            this.authService.saveToken(loginResponse.token);
            this.authService.saveRole(loginResponse.role);

            this.router.navigate(['/tourist']);
          },
          error: () => {
            this.successMessage = 'Registration successful. Please log in.';
            this.router.navigate(['/login']);
          }
        });
      },
      error: (err) => {
        console.error('REGISTER ERROR', err);
        if (err.status === 400) {
          this.errorMessage = err.error?.error || 'Registration failed.';
        } else {
          this.errorMessage = 'Something went wrong. Try again.';
        }

        this.cdr.detectChanges();
      }
    });
  }
}