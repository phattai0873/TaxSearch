import { Injectable } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Observable } from 'rxjs';
import { SearchHistoryDto } from '../models/search-history.model';
import { environment } from '../environments/environment';

@Injectable({ providedIn: 'root' })
export class SearchHistoryService {
  private apiUrl = `${environment.apiUrl}/SearchHistory`; // Sửa: searchhistory → SearchHistory

  constructor(private http: HttpClient) { }

  private getHeaders(): HttpHeaders {
    const token = localStorage.getItem('authToken');
    return new HttpHeaders({
      Authorization: `Bearer ${token}`
    });
  }

  // User: Lấy lịch sử của chính mình
  getMyHistory(): Observable<SearchHistoryDto[]> {
    return this.http.get<SearchHistoryDto[]>(`${this.apiUrl}/my-history`, {
      headers: this.getHeaders()
    });
  }

  // Admin: Lấy danh sách user
  getUsers(): Observable<any[]> {
    return this.http.get<any[]>(`${this.apiUrl}/admin/users`, {
      headers: this.getHeaders()
    });
  }

  // Admin: Lấy lịch sử của 1 user cụ thể
  getUserHistoryById(userId: number): Observable<SearchHistoryDto[]> {
    return this.http.get<SearchHistoryDto[]>(`${this.apiUrl}/admin/user/${userId}`, {
      headers: this.getHeaders()
    });
  }

  // Admin: Lấy lịch sử public (khách vãng lai)
  getPublicHistory(): Observable<SearchHistoryDto[]> {
    return this.http.get<SearchHistoryDto[]>(`${this.apiUrl}/admin/public`, {
      headers: this.getHeaders()
    });
  }
}
