import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class AuthService {

  private apiUrl = 'https://localhost:7041/api/auth'; 

  constructor(private http: HttpClient) {}

  login(data: { username: string; password: string }): Observable<any> {
    return this.http.post(`${this.apiUrl}/login`, data);
  }

  saveToken(token: string): void {
    localStorage.setItem('token', token);
  }

  saveRole(role: string): void {
    localStorage.setItem('role', role);
  }

  getRole(): string | null {
    return localStorage.getItem('role');
  }

  logout(): void {
    localStorage.removeItem('token');
    localStorage.removeItem('role');
  }
  
  isLoggedIn(): boolean {
    return !!localStorage.getItem('token');
  }

  getToken() {
    return localStorage.getItem('token');
  }

  register(data: {
    username: string;
    password: string;
    firstName: string;
    lastName: string;
    email: string;
    interests: string[];
    wantsRecommendations: boolean;
  }) {
    return this.http.post(`${this.apiUrl}/register`, data);
  }

  getUserId(): number | null {
    const token = this.getToken();

    if (!token) {
      return null;
    }

    const payload = JSON.parse(atob(token.split('.')[1]));

    return Number(
      payload.nameid ||
      payload.sub ||
      payload['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier']
    );
  }
}