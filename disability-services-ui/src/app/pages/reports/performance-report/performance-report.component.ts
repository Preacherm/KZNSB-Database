import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { ReportService, PerformanceMetricsDto, UserWorkloadDto, OrganizationStatDto } from '../../../service/report/report.service';

@Component({
    selector: 'app-performance-report',
    standalone: true,
    imports: [CommonModule, FormsModule, RouterLink],
    templateUrl: './performance-report.component.html'
})
export class PerformanceReportComponent implements OnInit {
    loading = false;
    error = '';
    metrics: PerformanceMetricsDto | null = null;
    workloads: UserWorkloadDto[] = [];
    orgStats: OrganizationStatDto[] = [];

    fromDate = '';
    toDate = '';

    constructor(private reportService: ReportService) {}

    ngOnInit(): void {
        const now = new Date();
        this.toDate = now.toISOString().split('T')[0];
        this.fromDate = new Date(now.getFullYear(), now.getMonth() - 3, 1).toISOString().split('T')[0];
        this.loadReport();
    }

    loadReport(): void {
        this.loading = true;
        this.error = '';

        this.reportService.getPerformanceMetrics(this.fromDate, this.toDate).subscribe({
            next: (data) => { this.metrics = data; this.loading = false; },
            error: (err) => { this.error = err.message || 'Failed to load metrics'; this.loading = false; }
        });

        this.reportService.getUserWorkload().subscribe({
            next: (data) => this.workloads = data,
            error: () => {}
        });

        this.reportService.getOrganizationPerformance().subscribe({
            next: (data) => this.orgStats = data,
            error: () => {}
        });
    }

    getScoreColor(score: number): string {
        if (score >= 80) return 'text-green-600';
        if (score >= 60) return 'text-yellow-600';
        return 'text-red-600';
    }

    getScoreBg(score: number): string {
        if (score >= 80) return 'bg-green-100 dark:bg-green-900/30';
        if (score >= 60) return 'bg-yellow-100 dark:bg-yellow-900/30';
        return 'bg-red-100 dark:bg-red-900/30';
    }
}
