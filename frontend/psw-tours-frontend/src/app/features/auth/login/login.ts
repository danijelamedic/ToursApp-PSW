import { Component, ChangeDetectorRef } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { FormBuilder, FormGroup, ReactiveFormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';

import { AuthService } from '../../../core/services/auth.service';

@Component({
  selector: 'app-login',
  imports: [RouterLink, ReactiveFormsModule, CommonModule],
  templateUrl: './login.html',
  styleUrl: './login.scss'
})
export class Login {
  errorMessage: string = '';

  form: FormGroup;

  constructor(
      private fb: FormBuilder,
      private router: Router,
      private authService: AuthService,
      private cdr: ChangeDetectorRef
    ) {
    this.form = this.fb.group({
      username: [''],
      password: ['']
    });
  }

  onSubmit() {
    this.errorMessage = '';

    this.authService.login(this.form.value).subscribe({
      next: (res) => {
      console.log('LOGIN SUCCESS', res);

      this.authService.saveToken(res.token);
      this.authService.saveRole(res.role);

      const roleRoutes: Record<string, string> = {
        Tourist: '/tourist',
        Guide: '/guide',
        Admin: '/admin'
      };

      const targetRoute = roleRoutes[res.role] || '/';
      this.router.navigateByUrl(targetRoute);
    },
      error: (err) => {
        console.error('LOGIN ERROR', err);

        if (err.status === 400 || err.status === 401) {
          this.errorMessage = err.error?.error || 'Invalid username or password.';
        } else {
          this.errorMessage = 'Something went wrong. Try again.';
        }

        this.cdr.detectChanges();
      }
    });
  }
}