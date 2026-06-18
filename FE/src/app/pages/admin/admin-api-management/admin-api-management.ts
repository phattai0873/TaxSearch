// admin-api-management.ts
import { Component, OnInit } from '@angular/core';
import { Apikey } from '../../../models/apikey.model';
import { ApikeyService } from '../../../services/apikey.service';
import { NgFor, NgIf } from '@angular/common';

@Component({
  standalone: true,
  selector: 'app-admin-api-management',
  imports: [NgFor, NgIf],
  templateUrl: 'admin-api-management.html'
})
export class AdminApiManagementComponent implements OnInit {
  apikeys: Apikey[] = [];
  constructor(private apikeyService: ApikeyService) { }

  ngOnInit() {
    this.loadApikeys();
  }

  loadApikeys() {
    this.apikeyService.getAllApikeys().subscribe(res => this.apikeys = res);
  }

  toggleApikey(key: Apikey) {
    if (!confirm(`Bạn có chắc muốn ${key.isActive ? 'tắt' : 'bật'} API key này?`)) return;

    this.apikeyService.toggleApikey(key.apikeyId).subscribe({
      next: (res) => {
        // Update local state
        key.isActive = !key.isActive;
      },
      error: (err) => {
        console.error('Lỗi khi toggle API key:', err);
        alert('Không thể thay đổi trạng thái API key');
      }
    });
  }
}
