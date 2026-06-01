import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import {
  GeographicStatDto,
  MunicipalityStatDto,
  ReportService
} from '../../../service/report/report.service';

interface MunicipalityRow extends MunicipalityStatDto {
  provinceName: string;
}

@Component({
  selector: 'app-location-report',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink],
  templateUrl: './location-report.component.html'
})
export class LocationReportComponent implements OnInit {
  loading = false;
  error = '';
  searchTerm = '';
  selectedProvince = '';
  stats: GeographicStatDto[] = [];

  constructor(private reportService: ReportService) {}

  ngOnInit(): void {
    this.loadReport();
  }

  loadReport(): void {
    this.loading = true;
    this.error = '';

    this.reportService.getGeographicStats().subscribe({
      next: data => {
        this.stats = data || [];
        this.loading = false;
      },
      error: err => {
        this.error = err.message || 'Failed to load location report';
        this.loading = false;
      }
    });
  }

  get provinces(): string[] {
    return this.stats.map(stat => stat.provinceName).filter(Boolean);
  }

  get filteredProvinceStats(): GeographicStatDto[] {
    return this.stats.filter(stat => {
      const provinceMatches = !this.selectedProvince || stat.provinceName === this.selectedProvince;
      const term = this.searchTerm.trim().toLowerCase();

      if (!term) return provinceMatches;

      const municipalityMatches = (stat.municipalities || []).some(item =>
        item.districtName.toLowerCase().includes(term) ||
        item.municipalityName.toLowerCase().includes(term)
      );

      return provinceMatches && (
        stat.provinceName.toLowerCase().includes(term) ||
        municipalityMatches
      );
    });
  }

  get municipalityRows(): MunicipalityRow[] {
    return this.filteredProvinceStats
      .flatMap(stat => (stat.municipalities || []).map(item => ({
        ...item,
        provinceName: stat.provinceName
      })))
      .filter(row => {
        const term = this.searchTerm.trim().toLowerCase();
        if (!term) return true;

        return row.provinceName.toLowerCase().includes(term) ||
          row.districtName.toLowerCase().includes(term) ||
          row.municipalityName.toLowerCase().includes(term);
      });
  }

  get totalClients(): number {
    return this.filteredProvinceStats.reduce((sum, stat) => sum + stat.totalPersons, 0);
  }

  get totalActiveCases(): number {
    return this.filteredProvinceStats.reduce((sum, stat) => sum + stat.activeCases, 0);
  }

  get totalServiceProviders(): number {
    return this.filteredProvinceStats.reduce((sum, stat) => sum + stat.serviceProviders, 0);
  }

  get totalMunicipalities(): number {
    return this.municipalityRows.length;
  }
}
