import { Component } from '@angular/core';
import { Router } from '@angular/router';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

@Component({
    selector: 'app-home',
    standalone: true,
    imports: [CommonModule, FormsModule],
    templateUrl: './home.html',
    styleUrls: ['./home.css']
})
export class HomePage {
    quickSearchQuery = '';

    // Features and stats removed in favor of hardcoded HTML for precise styling


    constructor(private router: Router) { }

    navigateTo(route: string) {
        this.router.navigate([route]);
    }

    quickSearch() {
        const query = this.quickSearchQuery.trim();
        if (!query) {
            alert('Vui lòng nhập MST hoặc CCCD!');
            return;
        }

        if (!(/^\d{12}$/.test(query) || /^\d{10}$/.test(query))) {
            alert('CCCD phải là 12 chữ số, MST phải là 10 chữ số!');
            return;
        }

        // Lưu query vào sessionStorage
        sessionStorage.setItem('quickSearchQuery', query);

        // Chuyển sang trang tra cứu
        this.router.navigate(['/lookup/tax']);
    }
}
