import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../environments/environment';

@Component({
    selector: 'app-api-docs',
    standalone: true,
    imports: [CommonModule, FormsModule],
    templateUrl: './api-docs.component.html',
    styles: [`
    pre {
      background-color: #f8fafc;
      padding: 1rem;
      border-radius: 0.5rem;
      overflow-x: auto;
    }
  `]
})
export class ApiDocsComponent {
    private http = inject(HttpClient);
    activeTab: 'business' | 'personal' | 'admin' = 'business';

    // Business Search
    businessTaxId = '0317736746';
    businessResult: any = null;
    businessLoading = false;

    // Personal Search
    personalId = '001099012345';
    personalResult: any = null;
    personalLoading = false;

    // Admin Search (Address)
    lat = 10.762622;
    lng = 106.660172;
    adminResult: any = null;
    adminLoading = false;

    testBusinessSearch() {
        this.businessLoading = true;
        this.businessResult = null;
        this.http.get(`${environment.apiUrl}/api/search/business?taxId=${this.businessTaxId}`)
            .subscribe({
                next: (res) => {
                    this.businessResult = res;
                    this.businessLoading = false;
                },
                error: (err) => {
                    this.businessResult = err;
                    this.businessLoading = false;
                }
            });
    }

    testPersonalSearch() {
        this.personalLoading = true;
        this.personalResult = null;
        this.http.get(`${environment.apiUrl}/api/search/personal?id=${this.personalId}`)
            .subscribe({
                next: (res) => {
                    this.personalResult = res;
                    this.personalLoading = false;
                },
                error: (err) => {
                    this.personalResult = err;
                    this.personalLoading = false;
                }
            });
    }

    testAdminSearch() {
        this.adminLoading = true;
        this.adminResult = null;
        this.http.get(`${environment.apiUrl}/api/address/reverse-geocode?lat=${this.lat}&lng=${this.lng}`)
            .subscribe({
                next: (res) => {
                    this.adminResult = res;
                    this.adminLoading = false;
                },
                error: (err) => {
                    this.adminResult = err;
                    this.adminLoading = false;
                }
            });
    }
}
