import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { ReportService, VisitReportDto, VisitStatsDto, ReportRequestDto } from '../../../service/report/report.service';
import { UserDto, UserService } from '../../../service/user/user.service';

@Component({
    selector: 'app-visit-report',
    standalone: true,
    imports: [CommonModule, FormsModule, RouterLink],
    templateUrl: './visit-report.component.html'
})
export class VisitReportComponent implements OnInit {
    loading = false;
    error = '';
    visits: VisitReportDto[] = [];
    stats: VisitStatsDto | null = null;

    fromDate = '';
    toDate = '';
    statusFilter = '';
    nextActionFilter = '';
    searchTerm = '';
    selectedUserId = '';
    users: UserDto[] = [];

    constructor(
        private reportService: ReportService,
        private userService: UserService
    ) {}

    ngOnInit(): void {
        const now = new Date();
        this.toDate = now.toISOString().split('T')[0];
        this.fromDate = new Date(now.getFullYear(), now.getMonth() - 1, 1).toISOString().split('T')[0];
        this.loadUsers();
        this.loadReport();
    }

    loadUsers(): void {
        this.userService.searchUsers({ page: 1, pageSize: 100, isActive: true }).subscribe({
            next: result => this.users = result.items,
            error: () => this.users = []
        });
    }

    loadReport(): void {
        this.loading = true;
        this.error = '';
        const request: ReportRequestDto = {
            fromDate: this.fromDate,
            toDate: this.toDate,
            userIds: this.selectedUserId ? [this.selectedUserId] : undefined
        };

        this.reportService.getVisitStats(this.fromDate, this.toDate).subscribe({
            next: (data) => this.stats = data,
            error: () => {}
        });

        this.reportService.getVisitReport(request).subscribe({
            next: (data) => { this.visits = data; this.loading = false; },
            error: (err) => { this.error = err.message || 'Failed to load report'; this.loading = false; }
        });
    }

    get filteredVisits(): VisitReportDto[] {
        return this.visits.filter(v => {
            if (this.statusFilter && v.status !== this.statusFilter) return false;
            if (this.nextActionFilter && v.nextAction !== this.nextActionFilter) return false;
            if (this.searchTerm) {
                const term = this.searchTerm.toLowerCase();
                return v.personName.toLowerCase().includes(term) ||
                       v.caseNumber.toLowerCase().includes(term) ||
                       (v.assistedByName || '').toLowerCase().includes(term) ||
                       (v.serviceTypeName || '').toLowerCase().includes(term) ||
                       (v.location || '').toLowerCase().includes(term);
            }
            return true;
        });
    }

    getStatusClass(status: string): string {
        const map: Record<string, string> = {
            'Scheduled': 'bg-blue-100 text-blue-800',
            'InProgress': 'bg-yellow-100 text-yellow-800',
            'Completed': 'bg-green-100 text-green-800',
            'Cancelled': 'bg-red-100 text-red-800'
        };
        return map[status] || 'bg-gray-100 text-gray-800';
    }

    getNextActionLabel(action: string): string {
        const map: Record<string, string> = {
            'None': 'None',
            'ReferToSpecialist': 'Refer to Specialist',
            'ScheduleFollowUp': 'Schedule Follow-up',
            'ProvideAssistiveDevice': 'Provide Device'
        };
        return map[action] || action;
    }

    getBarWidth(percentage: number): string {
        return `${Math.min(percentage, 100)}%`;
    }

    setDatePreset(preset: string): void {
        const now = new Date();
        this.toDate = now.toISOString().split('T')[0];
        switch (preset) {
            case 'today':
                this.fromDate = this.toDate;
                break;
            case 'week':
                this.fromDate = new Date(now.getTime() - 7 * 86400000).toISOString().split('T')[0];
                break;
            case 'month':
                this.fromDate = new Date(now.getFullYear(), now.getMonth(), 1).toISOString().split('T')[0];
                break;
            case 'quarter':
                this.fromDate = new Date(now.getFullYear(), now.getMonth() - 3, 1).toISOString().split('T')[0];
                break;
            case 'year':
                this.fromDate = new Date(now.getFullYear(), 0, 1).toISOString().split('T')[0];
                break;
        }
        this.loadReport();
    }
}
