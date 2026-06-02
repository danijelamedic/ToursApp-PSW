import { CommonModule } from '@angular/common';
import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { TourDetails as TourDetailsModel, TourService } from '../../../core/services/tour.service';
import { ReplacementService } from '../../../core/services/replacement.service';
import * as L from 'leaflet';

@Component({
  selector: 'app-tour-details',
  imports: [CommonModule],
  templateUrl: './tour-details.html',
  styleUrl: './tour-details.scss',
})
export class TourDetails implements OnInit {
  tour: TourDetailsModel | null = null;
  isLoading = false;
  errorMessage = '';
  successMessage = '';
  tourId = 0;

  private map: L.Map | null = null;
  private routeLine: L.Polyline | null = null;

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private tourService: TourService,
    private replacementService: ReplacementService,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    this.tourId = Number(this.route.snapshot.paramMap.get('id'));

    if (!this.tourId) {
      this.errorMessage = 'Invalid tour id.';
      return;
    }

    this.loadTour(this.tourId);
  }

  loadTour(id: number): void {
    this.isLoading = true;
    this.errorMessage = '';

    this.tourService.getTourDetails(id).subscribe({
      next: (tour) => {
        this.tour = tour;
        this.isLoading = false;
        this.cdr.detectChanges();

        setTimeout(() => {
          this.initMap();
          this.renderRoute();
        }, 0);
      },
      error: (error) => {
        console.error('Error loading tour details:', error);
        this.errorMessage = 'Failed to load tour details.';
        this.isLoading = false;
        this.cdr.detectChanges();
      }
    });
  }

  initMap(): void {
    if (this.map) {
      this.map.remove();
      this.map = null;
    }

    this.map = L.map('tour-map').setView([45.2671, 19.8335], 13);

    L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', {
      attribution: '© OpenStreetMap contributors'
    }).addTo(this.map);
  }

  renderRoute(): void {
    if (!this.map || !this.tour || this.tour.keyPoints.length === 0) {
      return;
    }

    const coordinates: L.LatLngExpression[] = this.tour.keyPoints.map(kp => [
      kp.latitude,
      kp.longitude
    ]);

    this.tour.keyPoints.forEach((kp, index) => {
      L.marker([kp.latitude, kp.longitude])
        .addTo(this.map!)
        .bindPopup(`${index + 1}. ${kp.name}`);
    });

    if (coordinates.length >= 2) {
      this.routeLine = L.polyline(coordinates, {
        color: '#355f7c',
        weight: 4
      }).addTo(this.map);

      this.map.fitBounds(this.routeLine.getBounds(), {
        padding: [30, 30]
      });
    } else {
      this.map.setView(coordinates[0], 14);
    }
  }

  goBack(): void {
    this.router.navigate(['/guide']);
  }

  requestReplacement(): void {
    this.successMessage = '';
    this.errorMessage = '';

    this.replacementService.requestReplacement(this.tourId).subscribe({
      next: () => {
        this.successMessage = 'Replacement request created successfully.';

        this.loadTour(this.tourId);

        setTimeout(() => {
          this.successMessage = '';
          this.cdr.detectChanges();
        }, 3000);
      },
      error: (error) => {
        console.error('Error requesting replacement:', error);
        this.errorMessage = error.error?.message || 'Failed to request replacement.';
      }
    });
  }
}