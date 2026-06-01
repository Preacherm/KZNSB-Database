import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { ReportService, DashboardSummaryDto } from '../../../service/report/report.service';
import { AuthService } from '../../../service/auth.service';
import { UserService, UserDto } from '../../../service/user/user.service';

@Component({
    selector: 'app-report-dashboard',
    standalone: true,
    imports: [CommonModule, RouterLink, FormsModule],
    templateUrl: './report-dashboard.component.html'
})
export class ReportDashboardComponent implements OnInit {
    loading = true;
    error = '';
    summary: DashboardSummaryDto | null = null;

    // Worker filter for org admins
    isOrgAdmin = false;
    workers: UserDto[] = [];
    selectedWorkerId: string = '';

    constructor(
        private reportService: ReportService,
        private authService: AuthService,
        private userService: UserService,
        private router: Router
    ) {
        const user = this.authService.getCurrentUser();
        this.isOrgAdmin = this.authService.hasAnyRole(['OrganizationAdmin', 'SuperAdmin']);
    }

    ngOnInit(): void {
        if (this.isOrgAdmin) {
            this.loadWorkers();
        }
        this.loadDashboard();
    }

    private loadWorkers(): void {
        const orgId = this.authService.getUserOrganizationId();
        this.userService.searchUsers({ organizationId: orgId, pageSize: 100 }).subscribe({
            next: (result) => { this.workers = result.items; },
            error: () => {}
        });
    }

    onWorkerFilterChange(): void {
        this.loadDashboard();
    }

    loadDashboard(): void {
        this.loading = true;
        this.error = '';
        this.reportService.getDashboardSummary(this.selectedWorkerId || undefined).subscribe({
            next: (data) => {
                this.summary = data;
                this.loading = false;
            },
            error: (err) => {
                this.error = err.message || 'Failed to load dashboard';
                this.loading = false;
            }
        });
    }

    getStatusColor(category: string): string {
        const colors: Record<string, string> = {
            'Pending': 'bg-yellow-100 text-yellow-800',
            'Completed': 'bg-green-100 text-green-800',
            'InProgress': 'bg-blue-100 text-blue-800',
            'Cancelled': 'bg-red-100 text-red-800',
            'Open': 'bg-blue-100 text-blue-800',
            'Closed': 'bg-gray-100 text-gray-800',
        };
        return colors[category] || 'bg-gray-100 text-gray-800';
    }

    get maxCaseCount(): number {
        if (!this.summary?.casesByMonth?.length) return 1;
        return Math.max(...this.summary.casesByMonth.map(m => m.count), 1);
    }

    getBarWidth(percentage: number): string {
        return `${Math.min(percentage, 100)}%`;
    }

    viewWorkerCases(userId: string): void {
        this.router.navigate(['/cases'], { queryParams: { workerId: userId } });
    }

    viewOrganizationServices(organizationId: string): void {
        this.router.navigate(['/services'], { queryParams: { organizationId } });
    }
}
