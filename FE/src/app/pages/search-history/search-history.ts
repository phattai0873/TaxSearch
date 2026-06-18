import { Component, OnInit, inject } from '@angular/core';
import { NgFor, NgIf, DatePipe } from '@angular/common';
import { SearchHistoryService } from '../../services/search-history.service';
import { SearchHistoryDto } from '../../models/search-history.model';

@Component({
  selector: 'app-search-history',
  standalone: true,
  imports: [NgFor, NgIf, DatePipe],
  templateUrl: './search-history.html'
})
export class SearchHistoryComponent implements OnInit {
  private historyService = inject(SearchHistoryService);
  histories: SearchHistoryDto[] = [];
  loading = false;
  error?: string;

  ngOnInit() {
    this.loading = true;
    this.historyService.getMyHistory().subscribe({
      next: (res) => {
        this.histories = res;
        this.loading = false;
      },
      error: (err) => {
        console.error('Không thể tải lịch sử', err);
        this.error = 'Không thể tải lịch sử tra cứu';
        this.loading = false;
      }
    });
  }
}
