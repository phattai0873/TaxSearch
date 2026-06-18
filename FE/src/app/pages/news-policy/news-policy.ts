import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { catchError, of } from 'rxjs';

import { environment } from '../../environments/environment';

@Component({
    selector: 'app-news-policy', // Giữ selector cũ để không phải sửa router
    standalone: true,
    imports: [CommonModule, FormsModule],
    templateUrl: './news-policy.html'
})
export class NewsPolicyPage {
    apiKey = '';
    selectedEndpoint = 'person';
    queryParam = '';

    loading = false;
    response: any = null;
    status: number = 0;
    responseTime = 0;

    private http = inject(HttpClient);
    private apiUrl = `${environment.apiUrl}/lookup`; // Base URL

    constructor() {
        // Load API Key từ localStorage nếu có
        const savedKey = localStorage.getItem('userApiKey');
        if (savedKey) this.apiKey = savedKey;
    }

    executeTest() {
        if (!this.apiKey || !this.queryParam) return;

        this.loading = true;
        this.response = null;
        const startTime = Date.now();

        // Lưu API Key
        localStorage.setItem('userApiKey', this.apiKey);

        const headers = new HttpHeaders().set('X-API-Key', this.apiKey);
        let url = `${this.apiUrl}/${this.selectedEndpoint}`;

        // Param name tùy thuộc vào endpoint
        const q = this.queryParam.trim();
        if (this.selectedEndpoint === 'administrative') {
            url += `?query=${encodeURIComponent(q)}`;
        } else {
            url += `?id=${encodeURIComponent(q)}`;
        }

        this.http.get(url, { headers, observe: 'response' })
            .pipe(
                catchError(err => {
                    this.status = err.status;
                    return of({ body: err.error, status: err.status });
                })
            )
            .subscribe((res: any) => {
                this.loading = false;
                this.responseTime = Date.now() - startTime;

                if (res.body) {
                    this.response = res.body;
                    this.status = res.status;
                } else {
                    // Success case from http.get (observe: response)
                    this.response = res.body;
                    this.status = res.status;
                }
            });
    }
}
