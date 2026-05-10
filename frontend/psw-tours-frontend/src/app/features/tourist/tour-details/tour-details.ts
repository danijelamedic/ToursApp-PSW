import { Component, ChangeDetectorRef } from '@angular/core';
import { ActivatedRoute, Route, Router } from '@angular/router';
import { CommonModule } from '@angular/common';
import { TourService } from '../../../core/services/tour.service';
import * as L from 'leaflet';

@Component({
  selector: 'app-tour-details',
  imports: [ CommonModule ],
  templateUrl: './tour-details.html',
  styleUrl: './tour-details.scss',
})
export class TourDetails {

  tour: any = null;
  isLoading = true;
  errorMessage = '';
  private map: L.Map | null = null;

  constructor(
    private route: ActivatedRoute,
    private tourService: TourService,
    private cdr: ChangeDetectorRef,
    private router: Router
  ) { }
  
  ngOnInit(): void {
    const tourId = Number(this.route.snapshot.paramMap.get('id'));

    this.tourService.getPublishedTourDetails(tourId).subscribe({
      next: (response) => {
        this.tour = response;
        this.isLoading = false;

        console.log('Tour details loaded:', response);

        this.cdr.detectChanges();

        setTimeout(() => {
          this.initializeMap();
        }, 0);
      },
      error: () => {
        this.errorMessage = 'Failed to load tour details.';
        this.isLoading = false;

        this.cdr.detectChanges();
      }
    });
  }
  goBack(): void {
    this.router.navigate(['/tourist/tours']);
  }

  private initializeMap(): void {
    if (!this.tour || !this.tour.keyPoints || this.tour.keyPoints.length === 0) {
      return;
    }

    if (this.map) {
      this.map.remove();
    }

    const firstPoint = this.tour.keyPoints[0];

    this.map = L.map('tourist-tour-map').setView(
      [firstPoint.latitude, firstPoint.longitude],
      13
    );

    L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', {
      attribution: '&copy; OpenStreetMap contributors'
    }).addTo(this.map);

    const coordinates: L.LatLngExpression[] = [];

    this.tour.keyPoints.forEach((keyPoint: any) => {
      const position: L.LatLngExpression = [
        keyPoint.latitude,
        keyPoint.longitude
      ];

      coordinates.push(position);

      L.marker(position)
        .addTo(this.map!)
        .bindPopup(`<strong>${keyPoint.name}</strong><br>${keyPoint.description}`);
    });

    if (coordinates.length >= 2) {
      L.polyline(coordinates).addTo(this.map);
      this.map.fitBounds(L.latLngBounds(coordinates), {
        padding: [40, 40]
      });
    }
  }
}
