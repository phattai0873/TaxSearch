import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { SearchService, SearchResult } from '../../services/search.service';
import { UpdateService } from '../../services/update.service';
import { AuthService } from '../../services/auth.service';
import { catchError, of } from 'rxjs';

@Component({
  selector: 'app-personal-search',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './personal-search.html',
})
export class PersonalSearchComponent {
  query = '';
  loading = false;
  result?: SearchResult;
  error?: string;
  activeTab: 'business' | 'personal' = 'personal';

  // Edit Mode
  isEditing = false;
  editData: any = {};
  submitting = false;

  private searchService = inject(SearchService);
  private updateService = inject(UpdateService);
  private authService = inject(AuthService);

  get currentUserType(): string | null {
    return this.authService.getUserType();
  }

  isLoggedIn(): boolean {
    return !!this.authService.getToken();
  }

  canUpdate(): boolean {
    if (!this.isLoggedIn()) return false;
    const requiredType = this.activeTab === 'business' ? 'Business' : 'Personal';
    return this.currentUserType === requiredType;
  }

  onSearch() {
    const q = this.query.trim();

    if (!q) {
      alert('Vui lòng nhập Cccd hoặc Mã số thuế!');
      return;
    }

    if (!(/^\d{12}$/.test(q) || /^\d{10}$/.test(q))) {
      alert('Cccd phải là 12 chữ số, MST phải là 10 chữ số!');
      return;
    }

    this.loading = true;
    this.result = undefined;
    this.error = undefined;
    this.isEditing = false;

    this.searchService.search(q)
      .pipe(catchError(err => {
        if (err.status === 500) {
          this.error = err.error?.error || 'Hệ thống tạm thời không thể truy cập nguồn dữ liệu bên ngoài.';
        } else if (err.status === 404) {
          this.error = 'Không tìm thấy thông tin với mã số đã nhập.';
        } else {
          this.error = 'Có lỗi xảy ra khi kết nối đến server.';
        }
        this.loading = false;
        return of(null);
      }))
      .subscribe(res => {
        this.result = res || undefined;
        this.loading = false;

        if (this.result?.data) {
          const data = this.result.data as any;
          this.editData = {
            fullName: data.fullName || data.FullName || data.name || '',
            taxId: data.taxId || data.TaxId || '',
            idnumber: data.idnumber || data.Idnumber || '',
            dateOfBirth: data.dateOfBirth || data.DateOfBirth || '',
            occupation: data.occupation || data.Occupation || '',
            phoneNumber: data.phoneNumber || data.PhoneNumber || data.phone || '',
            email: data.email || data.Email || '',
            address: data.address || data.Address || '',
            houseNumber: data.houseNumber || data.HouseNumber || '',
            street: data.street || data.Street || '',
            ward: data.ward || data.Ward || '',
            district: data.district || data.District || '',
            province: data.province || data.Province || '',
            representative: data.representative || data.Representative || '',
            foundingDate: data.foundingDate || data.FoundingDate || '',
            businessField: data.businessField || data.BusinessField || ''
          };

          // Format dateOfBirth for input[type="date"]
          if (this.editData.dateOfBirth && this.editData.dateOfBirth.includes('T')) {
            this.editData.dateOfBirth = this.editData.dateOfBirth.split('T')[0];
          }
          if (this.editData.foundingDate && this.editData.foundingDate.includes('T')) {
            this.editData.foundingDate = this.editData.foundingDate.split('T')[0];
          }
        }

        if (res?.message) {
          console.log('📢 ', res.message);
        }
      });
  }

  toggleEdit() {
    this.isEditing = !this.isEditing;
  }

  submitUpdate() {
    if (!this.editData) return;

    this.submitting = true;

    // Determine type based on data or tab
    const type = this.result?.data?.type || (this.activeTab === 'business' ? 'Business' : 'Personal');

    // Prepare payload for UpdateService (generic JSON content)
    const payload = {
      taxId: this.result?.data?.taxId || this.query,
      type: (type === 'Business' ? 'Business' : 'Personal') as 'Personal' | 'Business',
      content: JSON.stringify(this.editData)
    };

    this.updateService.requestUpdate(payload)
      .subscribe({
        next: (res) => {
          alert('Yêu cầu cập nhật đã được gửi thành công! Vui lòng chờ admin duyệt.');
          this.isEditing = false;
          this.submitting = false;
        },
        error: (err) => {
          alert('Gửi yêu cầu thất bại: ' + (err.error?.error || 'Lỗi không xác định'));
          this.submitting = false;
        }
      });
  }
}
