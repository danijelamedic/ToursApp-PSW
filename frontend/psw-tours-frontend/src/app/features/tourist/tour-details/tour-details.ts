import { Component, ChangeDetectorRef } from '@angular/core';
import { ActivatedRoute, Route, Router } from '@angular/router';
import { CommonModule } from '@angular/common';
import { TourService } from '../../../core/services/tour.service';
import { CartService } from '../../../core/services/cart.service';
import { environment } from '../../../../environments/environment';
import * as L from 'leaflet';
import 'leaflet-routing-machine';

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
  successMessage = '';
  isTourInCart = false;
  private map: L.Map | null = null;
  isPurchasedView = false;

  constructor(
    private route: ActivatedRoute,
    private tourService: TourService,
    private cartService: CartService,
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
        this.isPurchasedView =
        this.route.snapshot.queryParamMap.get('purchased') === 'true';

        this.cdr.detectChanges();
        this.loadCart();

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
      (L.Routing.control({
        waypoints: coordinates.map(coord => {
          const point = coord as [number, number];
          return L.latLng(point[0], point[1]);
        }),
        routeWhileDragging: false,
        addWaypoints: false,
        fitSelectedRoutes: true,
        show: false,

        lineOptions: {
          styles: [
            {
              color: '#355f7c',
              weight: 5
            }
          ]
        }

      } as any) as any).addTo(this.map);
    }
  }

  addToCart(): void {
    if (!this.tour) {
      return;
    }

    this.successMessage = '';
    this.errorMessage = '';

    this.cartService.addToCart(this.tour.id).subscribe({
      next: () => {
        console.log('Tour added from details');
        this.successMessage = 'Tour added to cart.';
        this.isTourInCart = true;
        this.cdr.detectChanges();
      },
      error: (error) => {
        this.errorMessage = error.error?.message || 'Failed to add tour to cart.';
      }
    });
  }

  loadCart(): void {
    this.cartService.getCart().subscribe({
      next: (cart) => {
        if (this.tour) {
          this.isTourInCart = cart.items.some(item => item.tourId === this.tour!.id);
          this.cdr.detectChanges();
        }
      }
    });
  }

  getImageUrl(imageUrl: string): string {
    if (!imageUrl) {
      return '';
    }

    if (imageUrl.startsWith('http')) {
      return imageUrl;
    }

    return `${environment.apiUrl}${imageUrl}`;
  }
}
