import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule, NgForm } from '@angular/forms';
import { TourService } from '../../../core/services/tour.service';

@Component({
  selector: 'app-create-tour',
  imports: [CommonModule, FormsModule],
  templateUrl: './create-tour.html',
  styleUrl: './create-tour.scss',
})
export class CreateTour {
  tour = {
    name: '',
    description: '',
    difficulty: '',
    category: '',
    price: 0,
    date: ''
  };

  constructor(private tourService: TourService) {}

  difficulties = ['Easy', 'Medium', 'Hard'];
  categories = ['Nature', 'Art', 'Sport', 'Shopping', 'Food'];

  errorMessage = '';
  successMessage = '';

  today = new Date().toISOString().split('T')[0];
  submitted = false;

  createTour(form: NgForm): void {
    this.submitted = true;
    this.errorMessage = '';
    this.successMessage = '';

    if (form.invalid) {
      this.errorMessage = 'Please fill in all required fields.';
      return;
    }

    if (this.tour.price < 0) {
      this.errorMessage = 'Price cannot be negative.';
      return;
    }

    if (this.tour.date < this.today) {
      this.errorMessage = 'Tour date cannot be in the past.';
      return;
    }
    
    const formattedTour = {
      ...this.tour,
      date: new Date(this.tour.date).toISOString()
    };

    console.log('Sending tour:', formattedTour);

    this.tourService.createTour(formattedTour).subscribe({
      next: (response) => {
        console.log('Tour created successfully:', response);

        this.successMessage = 'Tour created successfully! You can now add key points.';
        this.errorMessage = '';

        this.tour = {
          name: '',
          description: '',
          difficulty: '',
          category: '',
          price: 0,
          date: ''
        };

        form.resetForm({
          name: '',
          description: '',
          difficulty: '',
          category: '',
          price: 0,
          date: ''
        });

        this.submitted = false;
      },
      error: (error) => {
        console.error('Error creating tour:', error);

        this.successMessage = '';

        if (error.status === 400) {
          this.errorMessage = 'Invalid data. Please check inputs.';
        } else if (error.status === 401) {
          this.errorMessage = 'Unauthorized. Please login again.';
        } else if (error.status === 403) {
          this.errorMessage = 'You do not have permission.';
        } else {
          this.errorMessage = 'Something went wrong. Try again.';
        }
      }
    });
  }
}