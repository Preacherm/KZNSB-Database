import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { ReportService, ServiceReportDto, ReportRequestDto } from '../../../service/report/report.service';
import { UserDto, UserService } from '../../../service/user/user.service';

@Component({
    selector: 'app-service-report',
    standalone: true,
    imports: [CommonModule, FormsModule, RouterLink],
    templateUrl: './service-report.component.html'
})
export class ServiceReportComponent implements OnInit {
    loading = false;
    error = '';
    services: ServiceReportDto[] = [];
    searchTerm = '';
    fromDate = '';
    toDate = '';
    selectedUserId = '';
    users: UserDto[] = [];

    constructor(
        private reportService: ReportService,
        private userService: UserService
    ) {}

    ngOnInit(): void {
        const now = new Date();
        this.toDate = now.toISOString().split('T')[0];
        this.fromDate = new Date(now.getFullYear() - 1, now.getMonth(), 1).toISOString().split('T')[0];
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
        this.reportService.getServiceReport(request).subscribe({
            next: (data) => { this.services = data; this.loading = false; },
            error: (err) => { this.error = err.message || 'Failed to load report'; this.loading = false; }
        });
    }

    get filteredServices(): ServiceReportDto[] {
        if (!this.searchTerm) return this.services;
        const term = this.searchTerm.toLowerCase();
        return this.services.filter(s =>
            s.serviceName.toLowerCase().includes(term) ||
            s.organizationName.toLowerCase().includes(term) ||
            (s.serviceTypeName || '').toLowerCase().includes(term)
        );
    }

    get totalReferrals(): number { return this.filteredServices.reduce((s, r) => s + r.totalReferrals, 0); }
    get totalCompleted(): number { return this.filteredServices.reduce((s, r) => s + r.completedReferrals, 0); }
    get avgCompletionRate(): number {
        const svc = this.filteredServices.filter(s => s.totalReferrals > 0);
        if (!svc.length) return 0;
        return Math.round(svc.reduce((s, r) => s + r.completionRate, 0) / svc.length);
    }
}
