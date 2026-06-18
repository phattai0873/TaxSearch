import { Component, inject, OnInit, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { FormsModule } from '@angular/forms';
import * as XLSX from 'xlsx';
import { environment } from '../../../environments/environment';
import { AuthService } from '../../../services/auth.service';

@Component({
    selector: 'app-admin-business-info',
    standalone: true,
    imports: [CommonModule, FormsModule],
    templateUrl: './business-info.component.html',
})
export class AdminBusinessInfoComponent implements OnInit, OnDestroy {
    private http = inject(HttpClient);
    private authService = inject(AuthService);
    data: any[] = [];
    loading = false;
    private pollingInterval: any;

    ngOnInit() {
        this.loadData();
        this.pollingInterval = setInterval(() => {
            this.loadData(true);
        }, 5000);
    }

    ngOnDestroy() {
        if (this.pollingInterval) {
            clearInterval(this.pollingInterval);
        }
    }

    loadData(isPolling = false) {
        if (!isPolling) {
            this.loading = true;
        }
        const token = this.authService.getToken();
        const headers = new HttpHeaders({
            'Authorization': `Bearer ${token}`
        });

        this.http.get<any[]>(`${environment.apiUrl}/admin/business-info`, { headers })
            .subscribe({
                next: (res) => {
                    this.data = res;
                    this.loading = false;
                },
                error: (err) => {
                    console.error(err);
                    this.loading = false;
                }
            });
    }

    exportToExcel() {
        const ws: XLSX.WorkSheet = XLSX.utils.json_to_sheet(this.data);
        const wb: XLSX.WorkBook = XLSX.utils.book_new();
        XLSX.utils.book_append_sheet(wb, ws, 'BusinessInfo');
        XLSX.writeFile(wb, 'DanhSachDoanhNghiep.xlsx');
    }
}
