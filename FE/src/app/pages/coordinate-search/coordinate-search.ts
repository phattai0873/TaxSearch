import { Component, OnInit, AfterViewInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import * as L from 'leaflet';
import { AddressService } from '../../services/address.service';
import { WardMapping } from '../../models/ward-mapping.model';
import { catchError, of } from 'rxjs';

@Component({
  selector: 'app-coordinate-search',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './coordinate-search.html',
  styles: [`
    #map {
      width: 100%;
      height: 600px;
    }
    
    .leaflet-control-zoom {
      border: 2px solid rgba(0, 0, 0, 0.1) !important;
      border-radius: 0.5rem !important;
    }
    
    .leaflet-popup-content-wrapper {
      border-radius: 0.75rem !important;
      box-shadow: 0 4px 6px -1px rgba(0, 0, 0, 0.1) !important;
    }
  `]
})
export class CoordinateSearchComponent implements OnInit, AfterViewInit {
  private map!: L.Map;
  private marker?: L.Marker;
  private addressService = inject(AddressService);

  selectedLat: number = 10.8231; // Default: TP.HCM
  selectedLng: number = 106.6297;
  locationInfo: WardMapping | null = null;
  loading = false;
  error: string | null = null;

  ngOnInit() {
    // Leaflet will use default icons from CDN
  }

  ngAfterViewInit() {
    this.initMap();
  }

  initMap() {
    // Initialize map centered on Vietnam
    this.map = L.map('map', {
      maxBounds: [
        [8.0, 102.0], // Southwest coordinates
        [24.0, 110.0]  // Northeast coordinates
      ],
      maxBoundsViscosity: 1.0, // Prevent dragging outside bounds
      minZoom: 5
    }).setView([16.0, 108.0], 6);

    // Add OpenStreetMap tiles (Vietnam focused)
    L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', {
      attribution: '© OpenStreetMap contributors',
      maxZoom: 18,
      minZoom: 5,
      bounds: [
        [8.0, 102.0],
        [24.0, 110.0]
      ]
    }).addTo(this.map);

    // Click to get coordinates
    this.map.on('click', (e: L.LeafletMouseEvent) => {
      this.selectedLat = e.latlng.lat;
      this.selectedLng = e.latlng.lng;
      this.addMarker(e.latlng.lat, e.latlng.lng);
      this.lookupLocation(e.latlng.lat, e.latlng.lng);
    });

    // Set initial marker
    this.addMarker(this.selectedLat, this.selectedLng);
  }

  addMarker(lat: number, lng: number) {
    if (this.marker) {
      this.map.removeLayer(this.marker);
    }
    this.marker = L.marker([lat, lng]).addTo(this.map);
    this.marker.bindPopup(`<b>Vị trí đã chọn</b><br>Lat: ${lat.toFixed(6)}<br>Lng: ${lng.toFixed(6)}`).openPopup();
  }

  lookupLocation(lat: number, lng: number) {
    this.loading = true;
    this.locationInfo = null;
    this.error = null;

    this.addressService.reverseAndConvert(lat, lng)
      .pipe(
        catchError((err) => {
          console.error('Error fetching location:', err);
          this.error = 'Không thể lấy thông tin địa điểm hoặc chưa có dữ liệu cho tọa độ này.';
          this.loading = false;
          return of(null);
        })
      )
      .subscribe((res) => {
        this.loading = false;
        if (res) {
          this.locationInfo = res;
        } else if (!this.error) {
          this.error = 'Không tìm thấy thông tin hành chính cho tọa độ này.';
        }
      });
  }

  searchByCoordinates() {
    if (this.selectedLat && this.selectedLng) {
      this.map.setView([this.selectedLat, this.selectedLng], 15);
      this.addMarker(this.selectedLat, this.selectedLng);
      this.lookupLocation(this.selectedLat, this.selectedLng);
    }
  }

  // Copy text vào clipboard
  copyToClipboard(text: string | undefined, type: string) {
    if (!text) {
      alert('❌ Không có dữ liệu để copy!');
      return;
    }

    navigator.clipboard.writeText(text).then(() => {
      const typeNames: { [key: string]: string } = {
        'ward': 'Phường/Xã',
        'district': 'Quận/Huyện',
        'province': 'Tỉnh/Thành phố'
      };
      alert(`✅ Đã copy ${typeNames[type]}: ${text}`);
    }).catch(err => {
      console.error('Lỗi copy:', err);
      alert('❌ Không thể copy. Vui lòng thử lại!');
    });
  }

  // Copy toàn bộ địa chỉ
  copyAllAddress() {
    if (!this.locationInfo) return;

    // Địa chỉ mới
    const fullAddress = `Phường/Xã: ${this.locationInfo.newWardName}\nTỉnh/Thành phố: ${this.locationInfo.newProvinceName}`;

    navigator.clipboard.writeText(fullAddress).then(() => {
      alert('✅ Đã copy toàn bộ địa chỉ mới!');
    }).catch(err => {
      console.error('Lỗi copy:', err);
      alert('❌ Không thể copy. Vui lòng thử lại!');
    });
  }
}
