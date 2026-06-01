import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { ReportService, CaseReportDto, ReportRequestDto } from '../../../service/report/report.service';

@Component({
    selector: 'app-case-report',
    standalone: true,
    imports: [CommonModule, FormsModule, RouterLink],
    templateUrl: './case-report.component.html'
})
export class CaseReportComponent implements OnInit {
    loading = false;
    error = '';
    cases: CaseReportDto[] = [];
    filteredCases: CaseReportDto[] = [];

    fromDate = '';
    toDate = '';
    statusFilter = '';
    searchTerm = '';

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
        const request: ReportRequestDto = {
            fromDate: this.fromDate,
            toDate: this.toDate
        };
        this.reportService.getCaseReport(request).subscribe({
            next: (data) => { this.cases = data; this.applyFilters(); this.loading = false; },
            error: (err) => { this.error = err.message || 'Failed to load report'; this.loading = false; }
        });
    }

    applyFilters(): void {
        this.filteredCases = this.cases.filter(c => {
            if (this.statusFilter && c.status !== this.statusFilter) return false;
            if (this.searchTerm) {
                const term = this.searchTerm.toLowerCase();
                return c.caseNumber.toLowerCase().includes(term) ||
                       c.personName.toLowerCase().includes(term) ||
                       c.assignedSocialWorker.toLowerCase().includes(term) ||
                       (c.participants || '').toLowerCase().includes(term);
            }
            return true;
        });
    }

    getStatusClass(status: string): string {
        const map: Record<string, string> = {
            'Open': 'bg-blue-100 text-blue-800',
            'InProgress': 'bg-yellow-100 text-yellow-800',
            'Closed': 'bg-green-100 text-green-800',
            'Transferred': 'bg-purple-100 text-purple-800'
        };
        return map[status] || 'bg-gray-100 text-gray-800';
    }

    get totalOpen(): number { return this.filteredCases.filter(c => c.status === 'Open').length; }
    get totalClosed(): number { return this.filteredCases.filter(c => c.status === 'Closed').length; }
    get totalSharedCases(): number { return this.filteredCases.filter(c => c.participantCount > 1).length; }
    get totalOpenInternalReferrals(): number {
        return this.filteredCases.reduce((sum, c) => sum + (c.openInternalReferrals || 0), 0);
    }
    get totalExternalTransfers(): number {
        return this.filteredCases.reduce((sum, c) => sum + (c.externalTransfers || 0), 0);
    }
    get totalAchievements(): number {
        return this.filteredCases.reduce((sum, c) => sum + (c.achievementsRecorded || 0), 0);
    }
    get avgDaysOpen(): number {
        if (!this.filteredCases.length) return 0;
        return Math.round(this.filteredCases.reduce((sum, c) => sum + c.daysOpen, 0) / this.filteredCases.length);
    }
}
