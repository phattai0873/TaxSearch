import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { UpdateService } from '../../services/update.service';

@Component({
    selector: 'app-admin-update-requests',
    standalone: true,
    imports: [CommonModule],
    template: `
    <div style="padding: var(--space-xl); background: var(--color-bg-light); min-height: 100vh;">
      <div class="container-brutalist">
        <div style="margin-bottom: var(--space-xl);">
          <h2 style="font-size: 40px; font-weight: 700; color: var(--color-dark-text); margin-bottom: 12px;">
            Quản lý Yêu cầu Cập nhật
          </h2>
          <p style="font-size: 16px; color: var(--color-light-text);">Duyệt các yêu cầu cập nhật thông tin từ người dùng</p>
        </div>

        <div *ngIf="loading" style="text-align: center; padding: 48px;">
          <div class="animate-spin" style="font-size: 40px; margin-bottom: 16px;">⏳</div>
          <div style="font-weight: 600; font-size: 18px; color: var(--color-tech-blue);">Đang tải dữ liệu...</div>
        </div>

        <div *ngIf="!loading && requests.length === 0" class="card-brutalist" style="text-align: center; padding: 48px;">
          <div style="font-size: 48px; margin-bottom: 16px;">📭</div>
          <div style="font-size: 18px; font-weight: 600; color: var(--color-light-text);">Không có yêu cầu nào đang chờ duyệt.</div>
        </div>

        <div *ngIf="!loading && requests.length > 0" class="card-brutalist" style="padding: 0; overflow: hidden;">
          <div style="overflow-x: auto;">
            <table style="width: 100%; border-collapse: collapse;">
              <thead style="background: var(--color-pastel-blue); border-bottom: 3px solid var(--color-black);">
                <tr>
                  <th style="padding: 16px 24px; text-align: left; font-weight: 700; text-transform: uppercase; font-size: 14px; border-right: 2px solid var(--color-black);">ID</th>
                  <th style="padding: 16px 24px; text-align: left; font-weight: 700; text-transform: uppercase; font-size: 14px; border-right: 2px solid var(--color-black);">Mã số thuế</th>
                  <th style="padding: 16px 24px; text-align: left; font-weight: 700; text-transform: uppercase; font-size: 14px; border-right: 2px solid var(--color-black);">Loại</th>
                  <th style="padding: 16px 24px; text-align: left; font-weight: 700; text-transform: uppercase; font-size: 14px; border-right: 2px solid var(--color-black);">Nội dung thay đổi</th>
                  <th style="padding: 16px 24px; text-align: left; font-weight: 700; text-transform: uppercase; font-size: 14px; border-right: 2px solid var(--color-black);">Ngày gửi</th>
                  <th style="padding: 16px 24px; text-align: left; font-weight: 700; text-transform: uppercase; font-size: 14px;">Hành động</th>
                </tr>
              </thead>
              <tbody>
                <tr *ngFor="let req of requests" 
                    style="border-bottom: 2px solid var(--color-neutral-gray); transition: background 0.2s;"
                    onmouseover="this.style.background='var(--color-bg-light)'"
                    onmouseout="this.style.background='transparent'">
                  <td style="padding: 16px 24px; font-weight: 600; color: var(--color-light-text); border-right: 2px solid var(--color-neutral-gray);">#{{ req.id }}</td>
                  <td style="padding: 16px 24px; font-family: monospace; color: var(--color-tech-blue); font-weight: 700; border-right: 2px solid var(--color-neutral-gray);">{{ req.taxId }}</td>
                  <td style="padding: 16px 24px; border-right: 2px solid var(--color-neutral-gray);">
                    <span class="badge-brutalist" 
                          [style.background]="req.type === 'Business' ? '#BBDEFB' : '#C8E6C9'"
                          [style.color]="req.type === 'Business' ? '#0D47A1' : '#1B5E20'">
                      {{ req.type === 'Business' ? 'Doanh nghiệp' : 'Cá nhân' }}
                    </span>
                  </td>
                  <td style="padding: 16px 24px; max-width: 300px; white-space: nowrap; overflow: hidden; text-overflow: ellipsis; border-right: 2px solid var(--color-neutral-gray);" [title]="req.content">
                    {{ formatContent(req.content) }}
                  </td>
                  <td style="padding: 16px 24px; color: var(--color-light-text); border-right: 2px solid var(--color-neutral-gray);">
                    {{ req.createdAt | date:'dd/MM/yyyy HH:mm' }}
                  </td>
                  <td style="padding: 16px 24px;">
                    <div style="display: flex; gap: 8px;">
                      <button (click)="approve(req.id)" class="btn-brutalist"
                              style="background: #E8F5E9; color: #1B5E20; padding: 8px 16px; font-size: 12px; height: auto;">
                        Duyệt
                      </button>
                      <button (click)="reject(req.id)" class="btn-brutalist"
                              style="background: #FFEBEE; color: #B71C1C; padding: 8px 16px; font-size: 12px; height: auto;">
                        Từ chối
                      </button>
                    </div>
                  </td>
                </tr>
              </tbody>
            </table>
          </div>
        </div>
      </div>
    </div>
    <style>
        .animate-spin {
            animation: spin 1s linear infinite;
        }
        @keyframes spin {
            from { transform: rotate(0deg); }
            to { transform: rotate(360deg); }
        }
    </style>
  `
})
export class AdminUpdateRequestsComponent implements OnInit {
    requests: any[] = [];
    loading = false;

    constructor(private updateService: UpdateService) { }

    ngOnInit() {
        this.loadRequests();
    }

    loadRequests() {
        this.loading = true;
        this.updateService.getPendingRequests().subscribe({
            next: (data) => {
                this.requests = data;
                this.loading = false;
            },
            error: (err) => {
                console.error('Error loading requests', err);
                this.loading = false;
            }
        });
    }

    formatContent(jsonContent: string): string {
        try {
            const data = JSON.parse(jsonContent);
            // Create a readable string summary
            return Object.keys(data)
                .map(key => `${key}: ${data[key]}`)
                .join(', ');
        } catch {
            return jsonContent;
        }
    }

    approve(id: number) {
        if (!confirm('Bạn có chắc chắn muốn duyệt yêu cầu này?')) return;

        this.updateService.approveRequest(id).subscribe({
            next: () => {
                alert('Đã duyệt thành công!');
                this.loadRequests();
            },
            error: (err) => alert('Lỗi khi duyệt: ' + (err.error?.error || 'Unknown error'))
        });
    }

    reject(id: number) {
        if (!confirm('Bạn có chắc chắn muốn từ chối yêu cầu này?')) return;

        this.updateService.rejectRequest(id).subscribe({
            next: () => {
                alert('Đã từ chối yêu cầu.');
                this.loadRequests();
            },
            error: (err) => alert('Lỗi khi từ chối: ' + (err.error?.error || 'Unknown error'))
        });
    }
}
