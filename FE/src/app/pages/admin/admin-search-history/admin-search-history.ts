import { Component, OnInit } from '@angular/core';
import { NgFor, NgIf, DatePipe } from '@angular/common';
import { SearchHistoryService } from '../../../services/search-history.service';
import { SearchHistoryDto } from '../../../models/search-history.model';

interface UserItem {
  userId: number;
  username: string;
  email: string;
  historyCount: number;
}

@Component({
  standalone: true,
  selector: 'app-admin-search-history',
  imports: [NgFor, NgIf, DatePipe],
  templateUrl: './admin-search-history.html'
})
export class AdminSearchHistoryComponent implements OnInit {
  users: UserItem[] = [];
  histories: SearchHistoryDto[] = [];
  selectedUser: UserItem | null = null;
  isPublicView = false;
  loading = false;
  error?: string;

  constructor(private historyService: SearchHistoryService) { }

  ngOnInit() {
    this.loadUsers();
  }

  loadUsers() {
    this.loading = true;
    this.historyService.getUsers().subscribe({
      next: (res) => {
        this.users = res;
        this.loading = false;
      },
      error: (err) => {
        console.error('Error loading users', err);
        this.error = 'Không thể tải danh sách user';
        this.loading = false;
      }
    });
  }

  selectUser(user: UserItem) {
    this.selectedUser = user;
    this.isPublicView = false;
    this.loading = true;
    this.historyService.getUserHistoryById(user.userId).subscribe({
      next: (res) => {
        this.histories = res;
        this.loading = false;
      },
      error: (err) => {
        console.error('Error loading user history', err);
        this.error = 'Không thể tải lịch sử của user này';
        this.loading = false;
      }
    });
  }

  selectPublic() {
    this.selectedUser = null;
    this.isPublicView = true;
    this.loading = true;
    this.historyService.getPublicHistory().subscribe({
      next: (res) => {
        this.histories = res;
        this.loading = false;
      },
      error: (err) => {
        console.error('Error loading public history', err);
        this.error = 'Không thể tải lịch sử khách vãng lai';
        this.loading = false;
      }
    });
  }
}
