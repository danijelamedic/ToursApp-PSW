import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';

export interface GuideTour {
  id: number;
  name: string;
  description: string;
  difficulty: string;
  category: string;
  price: number;
  date: string;
  status: string;
  keyPointCount: number;
}

export interface TourDetails {
  id: number;
  name: string;
  description: string;
  difficulty: string;
  category: string;
  price: number;
  date: string;
  status: string;
  keyPoints: {
    id: number;
    name: string;
    description: string;
    imageUrl: string;
    latitude: number;
    longitude: number;
  }[];
}

export interface PublishedTour {
  id: number;
  name: string;
  description: string;
  difficulty: string;
  category: string;
  price: number;
  date: string;
  status: string;
  guideId: number;
  keyPoints: {
    id: number;
    name: string;
    description: string;
    imageUrl: string;
    latitude: number;
    longitude: number;
  }[];
}

export interface CreateTourRatingRequest {
  rating: number;
  comment: string;
}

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

  uploadKeyPointImage(file: File) {
    const formData = new FormData();
    formData.append('image', file);

    return this.http.post<{ imageUrl: string }>(
      `${this.apiUrl}/keypoint-images`,
      formData
    );
  }

  getKeyPoints(tourId: number) {
    return this.http.get<any[]>(`${this.apiUrl}/${tourId}/keypoints`);
  }

  publishTour(id: number) {
    return this.http.post(
      `${this.apiUrl}/${id}/publish`,
      {}
    );
  }

  //guide
  getMyTours() {
    console.log('Calling get my tours endpoint');
    return this.http.get<GuideTour[]>(`${this.apiUrl}/my`);
  }

  //guide
  getTourDetails(id: number) {
    return this.http.get<TourDetails>(`${this.apiUrl}/${id}`);
  }

  //tourist
  rateTour(tourId: number, request: CreateTourRatingRequest) {
    return this.http.post(`${this.apiUrl}/${tourId}/ratings`, request);
  }

  //tourist
  getPublishedTours() {
    return this.http.get<PublishedTour[]>(`${this.apiUrl}/published`);
  }

  //tourist
  getPublishedTourDetails(tourId: number) {
    return this.http.get<any>(`${this.apiUrl}/published/${tourId}`);
  }
}