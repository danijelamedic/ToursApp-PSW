import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface CreateTourProblemRequest {
  title: string;
  description: string;
}

export interface TouristProblem {
  id: number;
  tourId: number;
  touristId: number;
  tourName: string;
  title: string;
  description: string;
  status: string;
  createdAt: string;
}

export interface GetTouristProblemsResponse {
  success: boolean;
  problems: TouristProblem[];
}

export interface ProblemStatusHistoryItem {
  id: number;
  oldStatus: string;
  newStatus: string;
  changedAt: string;
}

export interface ProblemStatusHistoryResponse {
  success: boolean;
  events: ProblemStatusHistoryItem[];
}

export interface GuideProblem {
  id: number;
  tourId: number;
  touristId: number;
  tourName: string;
  title: string;
  description: string;
  status: string;
  createdAt: string;
}

export interface GetGuideProblemsResponse {
  success: boolean;
  problems: GuideProblem[];
}

export interface AdminProblem {
  id: number;
  tourId: number;
  touristId: number;
  tourName: string;
  title: string;
  description: string;
  status: string;
  createdAt: string;
}

export interface GetAdminProblemsResponse {
  success: boolean;
  problems: AdminProblem[];
}

@Injectable({
  providedIn: 'root'
})
export class ProblemService {
  private apiUrl = 'https://localhost:7041/api/tour-problems';

  constructor(private http: HttpClient) {}

  reportProblem(tourId: number, request: CreateTourProblemRequest): Observable<void> {
    return this.http.post<void>(`${this.apiUrl}/tours/${tourId}`, request);
  }
  
  getMyProblems(): Observable<GetTouristProblemsResponse> {
    return this.http.get<GetTouristProblemsResponse>(`${this.apiUrl}/my`);
  }
    
  getStatusHistory(problemId: number): Observable<ProblemStatusHistoryResponse> {
    return this.http.get<ProblemStatusHistoryResponse>(
        `${this.apiUrl}/problems/${problemId}/status-history`
    );
  }
  
  getGuideProblems(): Observable<GetGuideProblemsResponse> {
    return this.http.get<GetGuideProblemsResponse>(`${this.apiUrl}/guide`);
  }
    
  resolveProblem(problemId: number): Observable<void> {
    return this.http.post<void>(`${this.apiUrl}/${problemId}/resolve`, {});
  }

  sendToReview(problemId: number): Observable<void> {
    return this.http.post<void>(`${this.apiUrl}/${problemId}/send-to-review`, {});
  }

  getProblemsInReview(): Observable<GetAdminProblemsResponse> {
    return this.http.get<GetAdminProblemsResponse>(
      `${this.apiUrl}/admin/in-review`
    );
  }

  returnProblemToGuide(problemId: number): Observable<any> {
    return this.http.put<any>(
      `${this.apiUrl}/admin/problems/${problemId}/return-to-guide`,
      {}
    );
  }

  rejectProblem(problemId: number): Observable<any> {
    return this.http.put<any>(
      `${this.apiUrl}/admin/problems/${problemId}/reject`,
      {}
    );
  }
}