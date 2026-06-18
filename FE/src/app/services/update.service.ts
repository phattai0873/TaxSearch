import { Injectable } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../environments/environment';

export interface UpdateRequestDto {
    taxId: string;
    type: 'Personal' | 'Business';
    content: string; // JSON string
}

@Injectable({
    providedIn: 'root'
})
export class UpdateService {
    private apiUrl = `${environment.apiUrl}/update`;

    constructor(private http: HttpClient) { }

    private getHeaders(): HttpHeaders {
        const token = localStorage.getItem('authToken');
        if (token) {
            return new HttpHeaders({
                Authorization: `Bearer ${token}`
            });
        }
        return new HttpHeaders();
    }

    requestUpdate(data: UpdateRequestDto): Observable<any> {
        return this.http.post(`${this.apiUrl}/request`, data, {
            headers: this.getHeaders()
        });
    }

    getPendingRequests(): Observable<any[]> {
        return this.http.get<any[]>(`${this.apiUrl}/pending`, {
            headers: this.getHeaders()
        });
    }

    approveRequest(id: number, type: string = 'Personal'): Observable<any> {
        return this.http.post(`${this.apiUrl}/approve/${id}?type=${type}`, {}, {
            headers: this.getHeaders()
        });
    }

    rejectRequest(id: number, type: string = 'Personal'): Observable<any> {
        return this.http.post(`${this.apiUrl}/reject/${id}?type=${type}`, {}, {
            headers: this.getHeaders()
        });
    }
}
