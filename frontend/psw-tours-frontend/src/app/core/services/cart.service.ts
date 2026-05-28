import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface CartItem {
  tourId: number;
  name: string;
  price: number;
  date: string;
}

export interface CartResponse {
  items: CartItem[];
  totalPrice: number;
  availableBonusPoints: number;
}

export interface ConfirmPurchaseRequest {
  useBonusPoints: boolean;
}

export interface ConfirmPurchaseResponse {
  purchaseId: number;
  originalPrice: number;
  usedBonusPoints: number;
  finalPrice: number;
  message: string;
}

export interface PurchasedTour {
  tourId: number;
  tourName: string;
  price: number;
  purchasedAt: string;
  tourDate: string;
  status: string;
}

@Injectable({
  providedIn: 'root',
})
export class CartService {
  private readonly apiUrl = 'https://localhost:7041/api/cart';
  private readonly purchasesApiUrl = 'https://localhost:7041/api/purchases';

  constructor(private http: HttpClient) {}

  getCart(): Observable<CartResponse> {
    return this.http.get<CartResponse>(this.apiUrl);
  }

  addToCart(tourId: number): Observable<{ message: string }> {
    return this.http.post<{ message: string }>(`${this.apiUrl}/${tourId}`, {});
  }

  removeFromCart(tourId: number): Observable<{ message: string }> {
    return this.http.delete<{ message: string }>(`${this.apiUrl}/${tourId}`);
  }

  confirmPurchase(useBonusPoints: boolean): Observable<ConfirmPurchaseResponse> {
    return this.http.post<ConfirmPurchaseResponse>(
      `${this.purchasesApiUrl}/confirm`,
      { useBonusPoints }
    );
  }

  getMyPurchasedTours(): Observable<PurchasedTour[]> {
    return this.http.get<PurchasedTour[]>(`${this.purchasesApiUrl}/my`);
  }
}