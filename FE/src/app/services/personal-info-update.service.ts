import { Injectable } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../environments/environment';

export interface PersonalInfoUpdateRequest {
    taxId: string;
    phoneNumber?: string;
    email?: string;
    houseNumber?: string;
    street?: string;
    ward?: string;
    district?: string;
    province?: string;
    occupation?: string;
    dateOfBirth?: string;
}

@Injectable({
    providedIn: 'root'
})
export class PersonalInfoUpdateService {
    private apiUrl = `${environment.apiUrl}/personal-info-update`;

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

    // User gửi yêu cầu cập nhật
    requestUpdate(data: PersonalInfoUpdateRequest): Observable<any> {
        return this.http.post(`${this.apiUrl}/request`, data, {
            headers: this.getHeaders()
        });
    }
}
