import { Component, AfterViewInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule, NgForm } from '@angular/forms';
import { TourService } from '../../../core/services/tour.service';
import * as L from 'leaflet';

const defaultIcon = L.icon({
  iconUrl: 'marker-icon.png',
  shadowUrl: 'marker-shadow.png',
  iconSize: [25, 41],
  iconAnchor: [12, 41],
  popupAnchor: [1, -34],
  shadowSize: [41, 41]
});

L.Marker.prototype.options.icon = defaultIcon;

@Component({
  selector: 'app-create-tour',
  imports: [CommonModule, FormsModule],
  templateUrl: './create-tour.html',
  styleUrl: './create-tour.scss',
})
export class CreateTour implements AfterViewInit {
  tour = {
    name: '',
    description: '',
    difficulty: '',
    category: '',
    price: 0,
    date: ''
  };

  constructor(
    private tourService: TourService,
    private cdr: ChangeDetectorRef
  ) {}

  difficulties = ['Easy', 'Medium', 'Hard'];
  categories = ['Nature', 'Art', 'Sport', 'Shopping', 'Food'];

  errorMessage = '';
  successMessage = '';

  today = new Date().toISOString().split('T')[0];
  submitted = false;

  map: any;
  markers: any[] = [];

  createdTourId: number | null = null;

  keyPoint = {
    name: '',
    description: '',
    imageUrl: '',
    latitude: 0,
    longitude: 0
  };

  keyPointErrorMessage = '';
  keyPointSuccessMessage = '';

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
      next: (response: any) => {
        console.log('Tour created successfully:', response);

        this.createdTourId = response.id;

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

  ngAfterViewInit(): void {
    this.initMap();
  }

  initMap(): void {
    this.map = L.map('map').setView([45.2671, 19.8335], 13);

    L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', {
      attribution: '© OpenStreetMap contributors'
    }).addTo(this.map);

    this.map.on('click', (e: any) => {
      const lat = e.latlng.lat;
      const lng = e.latlng.lng;

      console.log('Clicked:', lat, lng);

      this.addMarker(lat, lng);
    });
  }

  addMarker(lat: number, lng: number): void {
    const marker = L.marker([lat, lng]).addTo(this.map);

    this.keyPoint.latitude = lat;
    this.keyPoint.longitude = lng;

    this.keyPointSuccessMessage = '';
    this.keyPointErrorMessage = '';

    this.markers.push({
      lat,
      lng,
      marker
    });

    this.cdr.detectChanges();
  }

  addKeyPoint(form: NgForm): void {
    this.keyPointErrorMessage = '';
    this.keyPointSuccessMessage = '';

    if (!this.createdTourId) {
      this.keyPointErrorMessage = 'First create a tour.';
      return;
    }

    if (form.invalid) {
      this.keyPointErrorMessage = 'Please enter key point name and description.';
      return;
    }

    if (this.keyPoint.latitude === 0 || this.keyPoint.longitude === 0) {
      this.keyPointErrorMessage = 'Please click on the map to select location.';
      return;
    }

    const keyPointToSend = { ...this.keyPoint };

    console.log('Sending key point:', keyPointToSend);

    this.tourService.addKeyPoint(this.createdTourId, keyPointToSend).subscribe({
      next: (response) => {
        console.log('Key point added successfully:', response);

        this.keyPointSuccessMessage = 'Key point added successfully! Click on the map to add another one.';
        this.keyPointErrorMessage = '';

        this.keyPoint = {
          name: '',
          description: '',
          imageUrl: '',
          latitude: 0,
          longitude: 0
        };

        form.resetForm({
          keyPointName: '',
          keyPointDescription: '',
          keyPointImageUrl: ''
        });
      },
      error: (error) => {
        console.error('Error adding key point:', error);
        this.keyPointSuccessMessage = '';
        this.keyPointErrorMessage = 'Failed to add key point.';
      }
    });
  }
}