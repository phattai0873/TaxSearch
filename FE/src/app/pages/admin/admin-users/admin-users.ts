import { Component, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { environment } from '../../../environments/environment';
import { AuthService } from '../../../services/auth.service';

@Component({
  selector: 'app-admin-users',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './admin-users.html',
})
export class AdminUsersComponent implements OnInit {
  private http = inject(HttpClient);
  private authService = inject(AuthService);

  users: any[] = [];
  filteredUsers: any[] = [];
  loading = false;

  // Tabs
  activeTab: 'active' | 'inactive' = 'active';

  // Search
  searchQuery = '';

  ngOnInit() {
    this.loadUsers();
  }

  loadUsers() {
    this.loading = true;
    const token = this.authService.getToken();
    const headers = new HttpHeaders({
      'Authorization': `Bearer ${token}`
    });

    this.http.get<any[]>(`${environment.apiUrl}/admin/users`, { headers })
      .subscribe({
        next: (data) => {
          this.users = data;
          this.filterUsers();
          this.loading = false;
        },
        error: (err) => {
          console.error('Error loading users:', err);
          this.loading = false;
        }
      });
  }

  filterUsers() {
    let filtered = this.users;

    // Filter by status (active/inactive)
    if (this.activeTab === 'active') {
      filtered = filtered.filter(u => u.isActive !== false); // active users
    } else {
      filtered = filtered.filter(u => u.isActive === false); // inactive users
    }

    // Filter by search query
    if (this.searchQuery.trim()) {
      const query = this.searchQuery.toLowerCase();
      filtered = filtered.filter(u =>
        u.username?.toLowerCase().includes(query) ||
        u.email?.toLowerCase().includes(query) ||
        u.fullName?.toLowerCase().includes(query)
      );
    }

    this.filteredUsers = filtered;
  }

  onTabChange(tab: 'active' | 'inactive') {
    this.activeTab = tab;
    this.filterUsers();
  }

  onSearchChange() {
    this.filterUsers();
  }

  toggleUserStatus(user: any) {
    const token = this.authService.getToken();
    const headers = new HttpHeaders({
      'Authorization': `Bearer ${token}`
    });

    this.http.put(
      `${environment.apiUrl}/admin/users/${user.userId}/toggle-status`,
      {},
      { headers }
    ).subscribe({
      next: () => {
        user.isActive = !user.isActive;
        this.filterUsers();
      },
      error: (err) => {
        console.error('Error toggling user status:', err);
        alert('Không thể thay đổi trạng thái user');
      }
    });
  }
}