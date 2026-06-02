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
  routeLine: L.Polyline | null = null;
  savedMarkers: L.Marker[] = [];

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

  publishSuccessMessage = '';
  publishErrorMessage = '';
  isPublished = false;
  createdTourName = '';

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

        this.resetMapForNewTour();

        this.keyPoints = [];
        this.isPublished = false;

        this.publishSuccessMessage = '';
        this.publishErrorMessage = '';

        if (this.routeLine) {
          this.map.removeLayer(this.routeLine);
          this.routeLine = null;
        }

        this.savedMarkers.forEach(marker => {
          this.map.removeLayer(marker);
        });

        this.savedMarkers = [];

        if (this.temporaryMarker) {
          this.map.removeLayer(this.temporaryMarker);
          this.temporaryMarker = null;
        }
        
        console.log('Tour created successfully:', response);

        this.createdTourId = response.id;

        this.successMessage = 'Tour created successfully! You can now add key points.';
        this.errorMessage = '';
       
        this.createdTourName = this.tour.name;
        this.isPublished = false;
        this.publishSuccessMessage = '';
        this.publishErrorMessage = '';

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

            if (this.temporaryMarker) {
              this.map.removeLayer(this.temporaryMarker);
              this.temporaryMarker = null;
            }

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

        this.renderSavedKeyPoints();
        this.drawRoute();

        this.cdr.detectChanges();
      },
      error: (error) => {
        console.error('Error loading key points:', error);
      }
    });
  }

  renderSavedKeyPoints(): void {
    this.savedMarkers.forEach(marker => {
      this.map.removeLayer(marker);
    });

    this.savedMarkers = [];

    this.keyPoints.forEach((keyPoint, index) => {
      const marker = L.marker([keyPoint.latitude, keyPoint.longitude])
        .addTo(this.map)
        .bindPopup(`${index + 1}. ${keyPoint.name}`);

      this.savedMarkers.push(marker);
    });
  }

  async drawRoute(): Promise<void> {
    if (this.routeLine) {
      this.map.removeLayer(this.routeLine);
      this.routeLine = null;
    }

    if (this.keyPoints.length < 2) return;

    const coordinates = this.keyPoints
      .map(kp => `${kp.longitude},${kp.latitude}`)
      .join(';');

    const url =
      `https://router.project-osrm.org/route/v1/driving/${coordinates}?overview=full&geometries=geojson`;

    try {
      const response = await fetch(url);
      const data = await response.json();

      if (!data.routes || data.routes.length === 0) {
        console.error('No route found');
        return;
      }

      const routeCoordinates: L.LatLngExpression[] =
        data.routes[0].geometry.coordinates.map((coord: number[]) => [
          coord[1],
          coord[0]
        ]);

      this.routeLine = L.polyline(routeCoordinates, {
        weight: 4
      }).addTo(this.map);

      this.map.fitBounds(this.routeLine.getBounds(), {
        padding: [30, 30]
      });
    } catch (error) {
      console.error('Error loading route:', error);
    }
  }

  canPublish(): boolean {
    return !!this.createdTourId && this.keyPoints.length >= 2 && !this.isPublished;
  }

  publishTour(): void {
    if (!this.createdTourId || this.isPublished) return;

    this.tourService.publishTour(this.createdTourId).subscribe({
      next: () => {
        this.isPublished = true;
        this.publishSuccessMessage = 'Tour published successfully!';
        this.publishErrorMessage = '';

        this.keyPointSuccessMessage = '';
        this.keyPointErrorMessage = '';

        console.log('Tour published');

        this.cdr.detectChanges();
      },
      error: (error) => {
        this.publishErrorMessage =
          error?.error?.message || error?.error || 'Tour cannot be published.';

        this.publishSuccessMessage = '';

        console.error('Error publishing tour:', error);

        this.cdr.detectChanges();
      }
    });
  }

  resetMapForNewTour(): void {
    this.keyPoints = [];

    this.routeLine = null;
    this.savedMarkers = [];
    this.markers = [];
    this.temporaryMarker = null;

    this.keyPoint = {
      name: '',
      description: '',
      imageUrl: '',
      latitude: 0,
      longitude: 0
    };

    this.selectedImageFile = null;

    this.publishSuccessMessage = '';
    this.publishErrorMessage = '';
    this.keyPointSuccessMessage = '';
    this.keyPointErrorMessage = '';

    this.map.eachLayer((layer: any) => {
      if (layer instanceof L.Marker || layer instanceof L.Polyline) {
        this.map.removeLayer(layer);
      }
    });
  }
}