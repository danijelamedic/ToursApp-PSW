import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface ReplacementRequest {
  id: number;
  name: string;
  date: string;
  price: number;
  guideId: number;
}

@Injectable({
  providedIn: 'root'
})
export class ReplacementService {
  private apiUrl = 'https://localhost:7041/api/tours';

  constructor(private http: HttpClient) {}

  requestReplacement(tourId: number): Observable<void> {
    return this.http.post<void>(`${this.apiUrl}/${tourId}/request-replacement`, {});
  }

  getReplacementRequests(): Observable<ReplacementRequest[]> {
    return this.http.get<ReplacementRequest[]>(`${this.apiUrl}/replacement-requests`);
  }

  takeReplacement(tourId: number): Observable<void> {
    return this.http.post<void>(`${this.apiUrl}/${tourId}/take-replacement`, {});
  }
}