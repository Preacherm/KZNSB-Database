import { Component, OnInit, OnDestroy } from '@angular/core';
import { Router } from '@angular/router';
import { Subject, takeUntil } from 'rxjs';
import { AuthService } from 'src/app/service/auth.service';
import { OrganizationService } from 'src/app/service/organization/organization.service';
import { CaseService } from 'src/app/service/case/case.service';
import { CategoryStatDto, ClientUserAllocationDto, DashboardSummaryDto, MonthlyStatDto, ReportService, UserWorkloadDto } from 'src/app/service/report/report.service';

interface DashboardStats {
  totalClients: number;
  totalCases: number;
  activeCases: number;
  overdueCases: number;
  closedCases: number;
  totalVisits: number;
  totalServices: number;
  activeServices: number;
  pendingReferrals: number;
  openInternalReferrals: number;
  completedInternalReferrals: number;
  openExternalTransfers: number;
  completedExternalTransfers: number;
  collaborativeCases: number;
  achievementsRecorded: number;
  overdueActivities: number;
  completedAssessments: number;
  pendingApprovals: number;
}

interface DashboardMetric {
  title: string;
  value: number;
  description: string;
  route: string;
  queryParams?: Record<string, string>;
  tone: 'primary' | 'success' | 'warning' | 'danger' | 'info' | 'purple' | 'gray';
}

interface QuickAction {
  title: string;
  description: string;
  icon: string;
  route: string;
  color: string;
  permission: string;
}

interface AttentionItem {
  title: string;
  value: number;
  description: string;
  route: string;
  tone: 'warning' | 'danger' | 'info';
}

@Component({
  selector: 'app-organization-dashboard',
  templateUrl: './organization-dashboard.component.html',
  styleUrls: ['./organization-dashboard.component.scss']
})
export class OrganizationDashboardComponent implements OnInit, OnDestroy {
  private destroy$ = new Subject<void>();
  
  currentUser: any;
  organization: any;
  loading = true;
  
  stats: DashboardStats = {
    totalClients: 0,
    totalCases: 0,
    activeCases: 0,
    overdueCases: 0,
    closedCases: 0,
    totalVisits: 0,
    totalServices: 0,
    activeServices: 0,
    pendingReferrals: 0,
    openInternalReferrals: 0,
    completedInternalReferrals: 0,
    openExternalTransfers: 0,
    completedExternalTransfers: 0,
    collaborativeCases: 0,
    achievementsRecorded: 0,
    overdueActivities: 0,
    completedAssessments: 0,
    pendingApprovals: 0
  };

  summary: DashboardSummaryDto | null = null;
  quickActions: QuickAction[] = [];
  maleClients = 0;
  femaleClients = 0;
  private readonly disabilityChartColors = ['#c0392b', '#e67e22', '#0ea5e9', '#10b981', '#8b5cf6', '#f59e0b'];

  constructor(
    private authService: AuthService,
    private organizationService: OrganizationService,
    private caseService: CaseService,
    private reportService: ReportService,
    public router: Router
  ) {}

  ngOnInit(): void {
    this.currentUser = this.authService.getCurrentUser();
    if (!this.currentUser) {
      this.router.navigate(['/auth/cover-login']);
      return;
    }

    this.initializeQuickActions();
    this.loadDashboardData();
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  private loadDashboardData(): void {
    this.loading = true;

    if (this.currentUser.organizationId) {
      this.organizationService.getOrganizationById(this.currentUser.organizationId)
        .pipe(takeUntil(this.destroy$))
        .subscribe({
          next: (org) => {
            this.organization = org;
            this.loadStats();
          },
          error: (error) => {
            console.error('Error loading organization:', error);
            this.loading = false;
          }
      });
    } else {
      this.loadStats();
    }
  }

  private loadStats(): void {
    this.caseService.getDashboardStats()
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: (dashboardStats) => {
          this.stats.totalClients = dashboardStats.totalClients;
          this.stats.totalCases = dashboardStats.totalCases;
          this.stats.activeCases = dashboardStats.activeCases;
          this.stats.overdueCases = dashboardStats.overdueCases;

          this.stats.totalServices = this.organization?.services?.length || 0;
          this.stats.activeServices = this.organization?.services?.filter((s: any) => s.isActive).length || 0;

          this.loadDashboardSummary();
        },
        error: (error) => {
          console.error('Error loading dashboard stats:', error);
          this.loading = false;
        }
      });
  }

  private loadDashboardSummary(): void {
    const workerId = this.isPersonalDashboard ? this.currentUser?.id : undefined;

    this.reportService.getDashboardSummary(workerId)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: (summary) => {
          try {
            this.summary = summary;
            this.stats.totalClients = summary.totalPersons ?? this.stats.totalClients;
            this.stats.totalVisits = summary.totalVisits ?? 0;
            this.stats.activeCases = summary.activeCases ?? this.stats.activeCases;
            this.stats.closedCases = summary.closedCases ?? 0;
            this.stats.totalCases = this.stats.activeCases + this.stats.closedCases;
            this.stats.totalServices = summary.totalServices ?? this.stats.totalServices;
            this.stats.activeServices = summary.totalServices ?? this.stats.activeServices;
            this.stats.pendingReferrals = summary.activeReferrals;
            this.stats.openInternalReferrals = summary.openInternalReferrals;
            this.stats.completedInternalReferrals = summary.completedInternalReferrals;
            this.stats.openExternalTransfers = summary.openExternalTransfers;
            this.stats.completedExternalTransfers = summary.completedExternalTransfers;
            this.stats.collaborativeCases = summary.collaborativeCases;
            this.stats.achievementsRecorded = summary.achievementsRecorded;
            this.stats.overdueActivities = summary.overdueActivities;
            this.stats.completedAssessments = summary.completedAssessments;
            this.stats.pendingApprovals = summary.pendingApprovals;
            this.updateClientGenderCounts(summary.clientsByGender ?? []);
          } finally {
            this.loading = false;
          }
        },
        error: (error) => {
          console.error('Error loading dashboard summary:', error);
          this.loading = false;
        }
      });
  }

  private initializeQuickActions(): void {
    const adminActions: QuickAction[] = [
      { title: 'Assist Client', description: 'Record a walk-in visit and continue the client journey', icon: 'briefcase', route: '/visits/new', color: 'primary', permission: 'cases:view' },
      { title: 'View Reports', description: 'Review cases, visits, services, workload and performance', icon: 'chart-bar', route: '/reports', color: 'orange', permission: 'reports:view' },
      { title: 'Manage Users', description: 'Add staff and maintain user access', icon: 'users', route: '/users', color: 'blue', permission: 'users:manage' },
      { title: 'Case Assignments', description: 'Monitor assigned and shared case work', icon: 'briefcase', route: '/cases/assignments', color: 'green', permission: 'cases:view' },
      { title: 'Manage Services', description: 'Update services, types and categories', icon: 'heart', route: '/services', color: 'purple', permission: 'services:manage' },
      { title: 'Organization Profile', description: 'Maintain organization reporting details', icon: 'building', route: `/organizations/${this.currentUser?.organizationId}`, color: 'indigo', permission: 'organization:manage' }
    ];

    const staffActions: QuickAction[] = [
      { title: 'Assist Client', description: 'Start a visit and capture the help provided', icon: 'briefcase', route: '/visits/new', color: 'primary', permission: 'cases:view' },
      { title: 'My Cases', description: 'See cases where you are responsible or participating', icon: 'briefcase', route: '/cases/my-cases', color: 'green', permission: 'cases:view' },
      { title: 'My Internal Referrals', description: 'Handle work referred to you by another staff member', icon: 'users', route: '/cases/internal-referrals', color: 'orange', permission: 'cases:view' },
      { title: 'Create Case', description: 'Open a case when the client needs ongoing support', icon: 'briefcase', route: '/cases/create', color: 'info', permission: 'cases:view' },
      { title: 'Create Referral', description: 'Refer a client for services or external support', icon: 'heart', route: '/service-referrals/create', color: 'purple', permission: 'cases:view' },
      { title: 'My Reports', description: 'Review your visits, cases, actions and achievements', icon: 'chart-bar', route: '/reports', color: 'gray', permission: 'reports:view' }
    ];

    this.quickActions = this.isPersonalDashboard ? staffActions : adminActions;
  }

  // Navigation methods
  navigateToAction(action: QuickAction): void {
    if (this.hasPermission(action.permission)) {
      this.router.navigate([action.route]);
    }
  }

  navigateToUsers(): void {
    this.router.navigate(['/users'], { 
      queryParams: { organizationId: this.currentUser.organizationId } 
    });
  }

  navigateToCases(): void {
    this.router.navigate(['/cases'], { 
      queryParams: { organizationId: this.currentUser.organizationId } 
    });
  }

  navigateToServices(): void {
    this.router.navigate(['/services'], { 
      queryParams: { organizationId: this.currentUser.organizationId } 
    });
  }

  navigateToReports(): void {
    this.router.navigate(['/reports']);
  }

  viewAllActivities(): void {
    this.router.navigate(['/activities'], { 
      queryParams: { organizationId: this.currentUser.organizationId } 
    });
  }

  // Utility methods
  hasPermission(permission: string): boolean {
    if (!this.currentUser) return false;

    const role = this.currentUser.role;

    // OrganizationAdmin and SuperAdmin have all permissions
    if (this.isAdminRole(role)) {
      return true;
    }

    // Map permissions to allowed roles
    const permissionRoleMap: { [key: string]: string[] } = {
      'cases:view': ['SocialWorker', 'CaseManager', 'Supervisor', 'Assessor'],
      'services:manage': ['ServiceCoordinator'],
      'reports:view': ['Supervisor', 'SocialWorker', 'CaseManager', 'Assessor', 'ServiceCoordinator'],
      'users:manage': [],
      'organization:manage': [],
    };

    const allowedRoles = permissionRoleMap[permission] || [];
    return allowedRoles.includes(role);
  }

  private isAdminRole(role: string): boolean {
    return ['OrganizationAdmin', 'SuperAdmin', 'Admin'].includes(role);
  }

  get isPersonalDashboard(): boolean {
    return !this.isAdminRole(this.currentUser?.role);
  }

  get dashboardTitle(): string {
    return this.isPersonalDashboard ? 'My Work Dashboard' : 'Organization Operations Dashboard';
  }

  get dashboardSubtitle(): string {
    if (this.isPersonalDashboard) {
      return 'Your cases, visits, referrals and follow-up work';
    }

    return 'Organization-wide clients, services, cases, staff workload and reporting indicators';
  }

  get primaryMetrics(): DashboardMetric[] {
    if (this.isPersonalDashboard) {
      return [
        { title: 'My Active Cases', value: this.stats.activeCases, description: 'Cases currently open for your work', route: '/cases/my-cases', tone: 'success' },
        { title: 'Visits Recorded', value: this.stats.totalVisits, description: 'Client assistance records captured by you', route: '/visits', tone: 'primary' },
        { title: 'Internal Referrals', value: this.stats.openInternalReferrals, description: 'Open internal work assigned to you', route: '/cases/internal-referrals', tone: 'warning' },
        { title: 'Achievements', value: this.stats.achievementsRecorded, description: 'Client outcomes recorded from your work', route: '/reports/cases', tone: 'purple' }
      ];
    }

    return [
      { title: 'Total Clients', value: this.stats.totalClients, description: 'Registered people available for reporting', route: '/persons', tone: 'primary' },
      { title: 'Active Cases', value: this.stats.activeCases, description: 'Open client journeys being managed', route: '/cases', queryParams: { status: 'Open' }, tone: 'success' },
      { title: 'Visits Recorded', value: this.stats.totalVisits, description: 'Client assistance records captured', route: '/visits', tone: 'info' },
      { title: 'Active Services', value: this.stats.activeServices, description: 'Services available for referrals', route: '/services', tone: 'warning' }
    ];
  }

  get hasClientGenderData(): boolean {
    return this.maleClients + this.femaleClients > 0;
  }

  get clientGenderKnownTotal(): number {
    return this.maleClients + this.femaleClients;
  }

  get maleClientPercentage(): number {
    return this.percent(this.maleClients, this.clientGenderKnownTotal);
  }

  get femaleClientPercentage(): number {
    return this.percent(this.femaleClients, this.clientGenderKnownTotal);
  }

  get clientGenderGradient(): string {
    if (!this.hasClientGenderData) {
      return 'conic-gradient(#e5e7eb 0deg 360deg)';
    }

    const maleDegrees = this.maleClientPercentage * 3.6;
    return `conic-gradient(#2563eb 0deg ${maleDegrees}deg, #ec4899 ${maleDegrees}deg 360deg)`;
  }

  get clientsByDisabilityType(): CategoryStatDto[] {
    return this.summary?.clientsByDisabilityType?.slice(0, 6) ?? [];
  }

  get hasClientDisabilityData(): boolean {
    return this.clientDisabilityTotal > 0;
  }

  get clientDisabilityTotal(): number {
    return this.clientsByDisabilityType.reduce((total, item) => total + item.count, 0);
  }

  get clientDisabilityGradient(): string {
    if (!this.hasClientDisabilityData) {
      return 'conic-gradient(#e5e7eb 0deg 360deg)';
    }

    let currentDegrees = 0;
    const segments = this.clientsByDisabilityType.map((item, index) => {
      const start = currentDegrees;
      currentDegrees += (item.count / this.clientDisabilityTotal) * 360;
      return `${this.getClientDisabilityColor(index)} ${start}deg ${currentDegrees}deg`;
    });

    return `conic-gradient(${segments.join(', ')})`;
  }

  get secondaryMetrics(): DashboardMetric[] {
    return [
      { title: 'Closed Cases', value: this.stats.closedCases, description: 'Completed client journeys', route: '/cases', queryParams: { status: 'Closed' }, tone: 'gray' },
      { title: 'Shared Cases', value: this.stats.collaborativeCases, description: 'Cases with multiple staff involved', route: '/cases', tone: 'primary' },
      { title: 'Open Internal', value: this.stats.openInternalReferrals, description: 'Internal referrals still in progress', route: '/cases/internal-referrals', tone: 'warning' },
      { title: 'Internal Done', value: this.stats.completedInternalReferrals, description: 'Internal referrals completed', route: '/cases/internal-referrals', tone: 'success' },
      { title: 'Open External', value: this.stats.openExternalTransfers, description: 'External transfers still open', route: '/service-referrals', tone: 'info' },
      { title: 'External Done', value: this.stats.completedExternalTransfers, description: 'External transfers completed', route: '/service-referrals', tone: 'success' },
      { title: 'Active Referrals', value: this.stats.pendingReferrals, description: 'Service referrals still active', route: '/service-referrals', tone: 'info' },
      { title: 'Achievements', value: this.stats.achievementsRecorded, description: 'Client outcomes recorded', route: '/reports/cases', tone: 'purple' },
      { title: 'Overdue Work', value: this.stats.overdueActivities + this.stats.overdueCases, description: 'Follow-ups or cases needing attention', route: '/reports/performance', tone: 'danger' },
      { title: 'Assessments', value: this.stats.completedAssessments, description: 'Completed assessments', route: '/reports/cases', tone: 'purple' },
      { title: 'Optional Approvals', value: this.stats.pendingApprovals, description: 'Items flagged for review when approval is used', route: '/reports/cases', tone: 'danger' }
    ];
  }

  get attentionItems(): AttentionItem[] {
    const items: AttentionItem[] = [
      { title: 'Overdue Activities', value: this.stats.overdueActivities + this.stats.overdueCases, description: 'Follow-ups or cases that need attention', route: '/reports/performance', tone: 'danger' },
      { title: 'Open Internal Referrals', value: this.stats.openInternalReferrals, description: 'Staff-to-staff work not completed yet', route: '/cases/internal-referrals', tone: 'warning' },
      { title: 'Open External Transfers', value: this.stats.openExternalTransfers, description: 'External service handovers not completed yet', route: '/service-referrals', tone: 'info' },
      { title: 'Optional Approvals', value: this.stats.pendingApprovals, description: 'Case notes or documents flagged for review', route: '/reports/cases', tone: 'warning' }
    ];

    return items.filter(item => item.value > 0);
  }

  get workloadRows(): UserWorkloadDto[] {
    return this.summary?.userWorkloads?.slice(0, 8) ?? [];
  }

  get clientsByUser(): ClientUserAllocationDto[] {
    return this.summary?.clientsByUser?.slice(0, 8) ?? [];
  }

  get maxClientAllocationCount(): number {
    if (!this.clientsByUser.length) return 1;
    return Math.max(...this.clientsByUser.map(item => item.clientCount), 1);
  }

  get casesByMonth(): MonthlyStatDto[] {
    return this.summary?.casesByMonth?.slice(-6) ?? [];
  }

  get casesByDisabilityType(): CategoryStatDto[] {
    return this.summary?.casesByDisabilityType?.slice(0, 6) ?? [];
  }

  get servicesByType(): CategoryStatDto[] {
    return this.summary?.servicesByType?.slice(0, 6) ?? [];
  }

  get maxCaseCount(): number {
    if (!this.casesByMonth.length) return 1;
    return Math.max(...this.casesByMonth.map(m => m.count), 1);
  }

  get activeCaseRate(): number {
    return this.percent(this.stats.activeCases, this.stats.totalCases);
  }

  get caseCompletionRate(): number {
    return this.percent(this.stats.closedCases, this.stats.totalCases);
  }

  get serviceAvailabilityRate(): number {
    return this.percent(this.stats.activeServices, this.stats.totalServices);
  }

  getBarWidth(value: number): string {
    return `${Math.min(Math.max(value, 0), 100)}%`;
  }

  getClientDisabilityColor(index: number): string {
    return this.disabilityChartColors[index % this.disabilityChartColors.length];
  }

  formatDisabilityLabel(disabilityType: string): string {
    const labels: Record<string, string> = {
      PartiallyBlind: 'Partially Blind',
      PartiallySighted: 'Partially Sighted',
      PhysicallyDisabled: 'Physically Disabled',
      BlindAndDeaf: 'Blind and Deaf',
      IntellectualImpairment: 'Intellectual Impairment'
    };

    return labels[disabilityType] || disabilityType.replace(/([a-z])([A-Z])/g, '$1 $2');
  }

  getMetricToneClasses(tone: string): string {
    const classes: Record<string, string> = {
      primary: 'bg-primary/10 text-primary',
      success: 'bg-success/10 text-success',
      warning: 'bg-warning/10 text-warning',
      danger: 'bg-danger/10 text-danger',
      info: 'bg-info/10 text-info',
      purple: 'bg-purple-100 text-purple-700',
      gray: 'bg-gray-100 text-gray-700'
    };

    return classes[tone] || classes['gray'];
  }

  getAttentionClasses(tone: string): string {
    const classes: Record<string, string> = {
      danger: 'border-l-danger bg-danger/5',
      warning: 'border-l-warning bg-warning/5',
      info: 'border-l-info bg-info/5'
    };

    return classes[tone] || classes['info'];
  }

  viewWorkerCases(userId: string): void {
    this.router.navigate(['/cases'], { queryParams: { workerId: userId } });
  }

  getActivityIcon(type: string): string {
    const icons: { [key: string]: string } = {
      case: 'briefcase',
      user: 'user',
      service: 'heart',
      referral: 'arrow-right'
    };
    return icons[type] || 'info';
  }

  getActivityColor(priority?: string): string {
    if (!priority) return 'text-gray-600';
    
    const colors: { [key: string]: string } = {
      high: 'text-red-600',
      medium: 'text-yellow-600',
      low: 'text-green-600'
    };
    return colors[priority] || 'text-gray-600';
  }

  formatDate(date: Date): string {
    const now = new Date();
    const diffMs = now.getTime() - date.getTime();
    const diffHours = Math.floor(diffMs / (1000 * 60 * 60));
    const diffMinutes = Math.floor(diffMs / (1000 * 60));

    if (diffMinutes < 60) {
      return `${diffMinutes} minutes ago`;
    } else if (diffHours < 24) {
      return `${diffHours} hours ago`;
    } else {
      return date.toLocaleDateString();
    }
  }

  refreshDashboard(): void {
    this.loadDashboardData();
  }

  navigateToOrganizationProfile(): void {
    if (this.organization?.id) {
      this.router.navigate(['/organizations', this.organization.id]);
    }
  }

  private percent(value: number, total: number): number {
    if (!total) return 0;
    return Math.round((value / total) * 100);
  }

  private updateClientGenderCounts(clientsByGender: CategoryStatDto[]): void {
    this.maleClients = clientsByGender.find(g => g.category === 'Male')?.count ?? 0;
    this.femaleClients = clientsByGender.find(g => g.category === 'Female')?.count ?? 0;
  }
}
