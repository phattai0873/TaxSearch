import { Component, OnInit, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { UpdateService } from '../../../services/update.service';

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
                      <button (click)="openDetails(req)" class="btn-brutalist"
                              style="background: #E3F2FD; color: #1565C0; padding: 8px 16px; font-size: 12px; height: auto;">
                        Chi tiết
                      </button>
                      <button (click)="approve(req.id, req.type)" class="btn-brutalist"
                              style="background: #E8F5E9; color: #1B5E20; padding: 8px 16px; font-size: 12px; height: auto;">
                        Duyệt
                      </button>
                      <button (click)="reject(req.id, req.type)" class="btn-brutalist"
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

      <!-- Details Modal -->
      <div *ngIf="selectedRequest" style="position: fixed; top: 0; left: 0; right: 0; bottom: 0; background: rgba(0,0,0,0.5); display: flex; align-items: center; justify-content: center; z-index: 1000;">
        <div class="card-brutalist" style="width: 90%; max-width: 600px; max-height: 90vh; overflow-y: auto; background: white;">
          <div style="display: flex; justify-content: space-between; align-items: center; margin-bottom: 24px;">
            <h3 style="font-size: 24px; font-weight: 700; margin: 0;">Chi tiết Yêu cầu #{{ selectedRequest.id }}</h3>
            <button (click)="closeDetails()" style="background: none; border: none; font-size: 24px; cursor: pointer;">&times;</button>
          </div>

          <div style="margin-bottom: 24px;">
            <h4 style="font-size: 18px; font-weight: 700; border-bottom: 2px solid var(--color-black); padding-bottom: 8px; margin-bottom: 16px;">Thông tin Người dùng (Xác thực)</h4>
            <div style="display: grid; grid-template-columns: 1fr 1fr; gap: 16px;">
              <div>
                <div style="font-weight: 600; color: var(--color-light-text); font-size: 12px; text-transform: uppercase;">Họ và tên</div>
                <div style="font-size: 16px; font-weight: 500;">{{ selectedRequest.userFullName || 'Chưa cập nhật' }}</div>
              </div>
              <div>
                <div style="font-weight: 600; color: var(--color-light-text); font-size: 12px; text-transform: uppercase;">Ngày sinh</div>
                <div style="font-size: 16px; font-weight: 500;">{{ selectedRequest.userDateOfBirth ? (selectedRequest.userDateOfBirth | date:'dd/MM/yyyy') : 'Chưa cập nhật' }}</div>
              </div>
            </div>
          </div>

          <div style="margin-bottom: 24px;">
            <h4 style="font-size: 18px; font-weight: 700; border-bottom: 2px solid var(--color-black); padding-bottom: 8px; margin-bottom: 16px;">Nội dung Cập nhật</h4>
            <div style="background: var(--color-bg-light); padding: 16px; border: 2px solid var(--color-neutral-gray); border-radius: 8px;">
               <pre style="white-space: pre-wrap; font-family: monospace; margin: 0;">{{ formatContentJson(selectedRequest.content) }}</pre>
            </div>
          </div>

          <div style="display: flex; justify-content: flex-end; gap: 12px;">
            <button (click)="closeDetails()" class="btn-brutalist" style="background: var(--color-neutral-gray); color: var(--color-dark-text);">Đóng</button>
            <button (click)="approve(selectedRequest.id, selectedRequest.type); closeDetails()" class="btn-brutalist" style="background: #E8F5E9; color: #1B5E20;">Duyệt ngay</button>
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
export class AdminUpdateRequestsComponent implements OnInit, OnDestroy {
  requests: any[] = [];
  loading = false;
  selectedRequest: any = null;
  private pollingInterval: any;

  constructor(private updateService: UpdateService) { }

  ngOnInit() {
    this.loadRequests();
    this.pollingInterval = setInterval(() => {
      this.loadRequests(true);
    }, 5000);
  }

  ngOnDestroy() {
    if (this.pollingInterval) {
      clearInterval(this.pollingInterval);
    }
  }

  loadRequests(isPolling = false) {
    if (!isPolling) {
      this.loading = true;
    }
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
      // If it's already an object (from backend projection), use it directly
      const data = typeof jsonContent === 'string' ? JSON.parse(jsonContent) : jsonContent;
      return Object.keys(data)
        .filter(key => data[key]) // Only show non-null/non-empty
        .map(key => `${key}: ${data[key]}`)
        .join(', ');
    } catch {
      return typeof jsonContent === 'string' ? jsonContent : JSON.stringify(jsonContent);
    }
  }

  formatContentJson(content: any): string {
    try {
      const data = typeof content === 'string' ? JSON.parse(content) : content;
      // Filter out null/empty values for cleaner display
      const cleanData: any = {};
      Object.keys(data).forEach(key => {
        if (data[key] !== null && data[key] !== '' && data[key] !== undefined) {
          cleanData[key] = data[key];
        }
      });
      return JSON.stringify(cleanData, null, 2);
    } catch {
      return String(content);
    }
  }

  openDetails(req: any) {
    this.selectedRequest = req;
  }

  closeDetails() {
    this.selectedRequest = null;
  }

  approve(id: number, type: string) {
    if (!confirm('Bạn có chắc chắn muốn duyệt yêu cầu này?')) return;

    this.updateService.approveRequest(id, type).subscribe({
      next: () => {
        alert('Đã duyệt thành công!');
        this.loadRequests();
      },
      error: (err) => alert('Lỗi khi duyệt: ' + (err.error?.error || 'Unknown error'))
    });
  }

  reject(id: number, type: string) {
    if (!confirm('Bạn có chắc chắn muốn từ chối yêu cầu này?')) return;

    this.updateService.rejectRequest(id, type).subscribe({
      next: () => {
        alert('Đã từ chối yêu cầu.');
        this.loadRequests();
      },
      error: (err) => alert('Lỗi khi từ chối: ' + (err.error?.error || 'Unknown error'))
    });
  }
}
