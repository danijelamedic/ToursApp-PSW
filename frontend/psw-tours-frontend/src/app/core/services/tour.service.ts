import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';

@Injectable({
  providedIn: 'root'
})
export class TourService {

  private apiUrl = 'https://localhost:7041/api/tours';

  constructor(private http: HttpClient) {}

  createTour(tour: any) {
    return this.http.post(this.apiUrl, tour);
  }

  addKeyPoint(tourId: number, keyPoint: any) {
    return this.http.post(`${this.apiUrl}/${tourId}/keypoints`, keyPoint);
  }
}