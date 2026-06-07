import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface BlockedUser {
  id: number;
  username: string;
  role: string;
  blockCount: number;
}

@Injectable({
  providedIn: 'root'
})
export class AdminService {
  private apiUrl = 'https://localhost:7041/api/admin/users';

  constructor(private http: HttpClient) {}

  getBlockedUsers(): Observable<BlockedUser[]> {
    return this.http.get<BlockedUser[]>(`${this.apiUrl}/blocked`);
  }

  unblockUser(userId: number): Observable<void> {
    return this.http.put<void>(`${this.apiUrl}/${userId}/unblock`, {});
  }
}