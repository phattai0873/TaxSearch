import { Component, inject, OnInit, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { FormsModule } from '@angular/forms';
import * as XLSX from 'xlsx';
import { environment } from '../../../environments/environment';
import { AuthService } from '../../../services/auth.service';

@Component({
    selector: 'app-admin-personal-info',
    standalone: true,
    imports: [CommonModule, FormsModule],
    templateUrl: './personal-info.component.html',
})
export class AdminPersonalInfoComponent implements OnInit, OnDestroy {
    private http = inject(HttpClient);
    private authService = inject(AuthService);
    data: any[] = [];
    loading = false;

    // Pagination
    page = 1;
    pageSize = 20;
    total = 0;

    // Edit modal
    editingItem: any = null;
    submitting = false;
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

        this.http.get<any[]>(`${environment.apiUrl}/admin/personal-info`, { headers })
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

    // Mở modal edit
    editItem(item: any) {
        this.editingItem = { ...item }; // Clone object
        // Convert DateOnly to string format for input[type="date"]
        if (this.editingItem.dateOfBirth) {
            const date = new Date(this.editingItem.dateOfBirth);
            this.editingItem.dateOfBirth = date.toISOString().split('T')[0];
        }
    }

    // Lưu cập nhật
    saveEdit() {
        if (!this.editingItem) return;

        this.submitting = true;
        const token = this.authService.getToken();
        const headers = new HttpHeaders({
            'Authorization': `Bearer ${token}`,
            'Content-Type': 'application/json'
        });

        const payload = {
            fullName: this.editingItem.fullName,
            phoneNumber: this.editingItem.phoneNumber,
            email: this.editingItem.email,
            houseNumber: this.editingItem.houseNumber,
            street: this.editingItem.street,
            ward: this.editingItem.ward,
            district: this.editingItem.district,
            province: this.editingItem.province,
            address: this.editingItem.address,
            occupation: this.editingItem.occupation,
            dateOfBirth: this.editingItem.dateOfBirth,
            userId: this.editingItem.userId // Admin có thể gán ownership
        };

        this.http.put(`${environment.apiUrl}/admin/personal-info/${this.editingItem.personId}`,
            payload,
            { headers }
        ).subscribe({
            next: () => {
                alert('Cập nhật thành công!');
                this.editingItem = null;
                this.submitting = false;
                this.loadData(); // Reload data
            },
            error: (err) => {
                alert('Lỗi: ' + (err.error?.error || 'Không xác định'));
                this.submitting = false;
            }
        });
    }

    // Đóng modal
    closeModal() {
        this.editingItem = null;
    }

    exportToExcel() {
        const ws: XLSX.WorkSheet = XLSX.utils.json_to_sheet(this.data);
        const wb: XLSX.WorkBook = XLSX.utils.book_new();
        XLSX.utils.book_append_sheet(wb, ws, 'PersonalInfo');
        XLSX.writeFile(wb, 'DanhSachCaNhan.xlsx');
    }

    // Computed properties for stats
    get countWithDetails(): number {
        return this.data.filter(d => d.phoneNumber).length;
    }

    get countMissingDetails(): number {
        return this.data.filter(d => !d.phoneNumber).length;
    }

    get countWithUserId(): number {
        return this.data.filter(d => d.userId).length;
    }
}
