import { Component, inject, ViewChild, ChangeDetectorRef, OnInit, ElementRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { SearchService, SearchResult } from '../../services/search.service';
import { OllamaService, ChatResponse } from '../../services/ollama.service';
import { catchError, of, switchMap } from 'rxjs';

@Component({
  selector: 'app-chatbot-search',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './chatbot-search.html',
})
export class ChatbotSearchComponent implements OnInit {
  private searchService = inject(SearchService);
  private ollamaService = inject(OllamaService);
  private cdr = inject(ChangeDetectorRef);

  chatOpen = false;
  chatInput = '';
  messages: string[] = [];
  loading = false;

  @ViewChild('chatBottom') private chatBottom!: ElementRef;

  ngOnInit() {
    // Load lịch sử chat
    const savedChat = localStorage.getItem('chatHistory');
    if (savedChat) {
      try {
        this.messages = JSON.parse(savedChat);
      } catch {
        this.messages = [];
      }
    }
  }

  toggleChat() {
    this.chatOpen = !this.chatOpen;
    if (this.chatOpen) {
      this.scrollToBottom();
    }
  }

  sendMessage() {
    if (this.loading) return;
    const prompt = this.chatInput.trim();
    if (!prompt) return;

    // 1. Hiển thị tin nhắn của user
    this.messages.push(`Bạn: ${prompt}`);
    this.saveHistory();
    this.chatInput = '';
    this.scrollToBottom();

    this.loading = true;

    // 2. Logic xử lý (giống logic cũ)
    const cccdMatch = prompt.match(/\b\d{12}\b/);
    const taxIdMatch = prompt.match(/\b\d{10}\b/);

    if (cccdMatch || taxIdMatch) {
      const query = cccdMatch ? cccdMatch[0] : taxIdMatch![0];

      this.searchService.search(query)
        .pipe(
          catchError(err => {
            return of(null);
          }),
          switchMap((res: SearchResult | null) => {
            let aiPrompt: string;
            if (!res) {
              aiPrompt = `Không tìm thấy thông tin cho "${query}". Hãy trả lời người dùng một cách thân thiện.`;
            } else {
              const searchSummary = res.found
                ? `Tìm thấy thông tin: ${JSON.stringify(res.data, null, 2)}`
                : 'Không tìm thấy thông tin';
              aiPrompt = `Dựa trên kết quả tra cứu này, hãy trả lời người dùng bằng ngôn ngữ tự nhiên:\n${searchSummary}`;
            }
            return this.ollamaService.ask(aiPrompt);
          })
        )
        .subscribe({
          next: (aiRes: ChatResponse) => this.handleResponse(aiRes.answer),
          error: (err) => this.handleError('Có lỗi xảy ra')
        });

    } else {
      // Hỏi trực tiếp Ollama
      this.ollamaService.ask(prompt)
        .subscribe({
          next: (res) => this.handleResponse(res.answer),
          error: (err) => this.handleError('Có lỗi kết nối AI')
        });
    }
  }

  private handleResponse(answer: string) {
    this.messages.push(`Ollama: ${answer}`);
    this.saveHistory();
    this.loading = false;
    this.scrollToBottom();
  }

  private handleError(msg: string) {
    this.messages.push(`❌ ${msg}`);
    this.saveHistory();
    this.loading = false;
    this.scrollToBottom();
  }

  private saveHistory() {
    localStorage.setItem('chatHistory', JSON.stringify(this.messages));
  }

  private scrollToBottom() {
    this.cdr.detectChanges();
    setTimeout(() => {
      if (this.chatBottom) {
        this.chatBottom.nativeElement.scrollIntoView({ behavior: 'smooth', block: 'end' });
      }
    }, 100);
  }

  trackByIndex(index: number): number {
    return index;
  }
}
