import { Component, AfterViewInit, ChangeDetectorRef, ViewChild, ElementRef } from '@angular/core';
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
  
  @ViewChild('imageInput') imageInput!: ElementRef<HTMLInputElement>;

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
  temporaryMarker: any = null;

  createdTourId: number | null = null;
  selectedImageFile: File | null = null;

  keyPoint = {
    name: '',
    description: '',
    imageUrl: '',
    latitude: 0,
    longitude: 0
  };

  keyPointErrorMessage = '';
  keyPointSuccessMessage = '';

  keyPoints: any[] = [];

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
    if (this.temporaryMarker) {
      this.map.removeLayer(this.temporaryMarker);
    }

    this.temporaryMarker = L.marker([lat, lng]).addTo(this.map);

    this.keyPoint.latitude = lat;
    this.keyPoint.longitude = lng;

    this.keyPointSuccessMessage = '';
    this.keyPointErrorMessage = '';

    this.cdr.detectChanges();
  }

  addKeyPoint(form: any) {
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

    if (!this.selectedImageFile) {
      this.keyPointErrorMessage = 'Image is required.';
      return;
    }

    this.tourService.uploadKeyPointImage(this.selectedImageFile).subscribe({
      next: (response) => {
        console.log('Key point added successfully:', response);
        console.log('Saved key point:', this.keyPoint);

        const keyPointToSend = {
          ...this.keyPoint,
          imageUrl: response.imageUrl
        };

        console.log('Sending key point:', keyPointToSend);

        this.tourService.addKeyPoint(this.createdTourId!, keyPointToSend).subscribe({
          next: (result) => {
            console.log('Key point saved successfully:', result);

            this.loadKeyPoints();

            this.keyPointSuccessMessage = 'Key point added successfully!';
            this.keyPointErrorMessage = '';

            this.temporaryMarker = null;

            this.keyPoint = {
              name: '',
              description: '',
              imageUrl: '',
              latitude: 0,
              longitude: 0
            };

            this.selectedImageFile = null;

            if (this.imageInput) {
              this.imageInput.nativeElement.value = '';
            }

            form.resetForm();
            this.cdr.detectChanges();
          },
          error: (error) => {
            console.error('Error saving key point:', error);
            this.keyPointErrorMessage = 'Failed to add key point.';
          }
        });

        this.keyPointSuccessMessage = '';
        this.keyPointErrorMessage = '';

        this.temporaryMarker = null;

        this.keyPoint = {
          name: '',
          description: '',
          imageUrl: '',
          latitude: 0,
          longitude: 0
        };

        this.selectedImageFile = null;

        if (this.imageInput) {
          this.imageInput.nativeElement.value = '';
        }

        form.resetForm();
        this.cdr.detectChanges();
        
      },
      error: () => {
        this.keyPointErrorMessage = "Image upload failed.";
      }
    });
  }

  onImageSelected(event: any) {
    const file = event.target.files[0];
    if (file) {
      this.selectedImageFile = file;
    }

    this.keyPointErrorMessage = '';
    this.keyPointSuccessMessage = ''; 
  }

  loadKeyPoints(): void {
    if (!this.createdTourId) return;

    this.tourService.getKeyPoints(this.createdTourId).subscribe({
      next: (keyPoints) => {
        console.log('Loaded key points:', keyPoints);
        this.keyPoints = keyPoints;
        this.cdr.detectChanges();
      },
      error: (error) => {
        console.error('Error loading key points:', error);
      }
    });
  }
}