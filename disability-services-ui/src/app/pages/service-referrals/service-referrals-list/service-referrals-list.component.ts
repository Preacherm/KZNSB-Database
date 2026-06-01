import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { FormBuilder, FormGroup, ReactiveFormsModule } from '@angular/forms';
import {
  ServiceReferralService,
  ServiceReferralDto,
  ReferralStatus,
  ReferralPriority,
  ReferralUrgency,
  ServiceReferralSearchDto
} from '../../../service/service/service-referral.service';
import { AuthService } from '../../../service/auth.service';
import { debounceTime, distinctUntilChanged } from 'rxjs/operators';

@Component({
  selector: 'app-service-referrals-list',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './service-referrals-list.component.html',
  styleUrl: './service-referrals-list.component.css'
})
export class ServiceReferralsListComponent implements OnInit {
  referrals: ServiceReferralDto[] = [];
  filteredReferrals: ServiceReferralDto[] = [];
  loading = false;
  error = '';

  searchForm: FormGroup;

  statuses: { value: ReferralStatus; label: string }[] = [];
  priorities: { value: ReferralPriority; label: string }[] = [];
  urgencies: { value: ReferralUrgency; label: string }[] = [];

  // Pagination
  currentPage = 1;
  itemsPerPage = 12;
  totalItems = 0;

  // View mode
  viewMode: 'grid' | 'list' = 'grid';

  // Add Math to component for template access
  Math = Math;

  constructor(
    private router: Router,
    private formBuilder: FormBuilder,
    private referralService: ServiceReferralService,
    private authService: AuthService
  ) {
    this.searchForm = this.createSearchForm();
    this.statuses = this.referralService.getReferralStatuses();
    this.priorities = this.referralService.getReferralPriorities();
    this.urgencies = this.referralService.getReferralUrgencies();
  }

  ngOnInit() {
    this.loadReferrals();
    this.setupSearchFormSubscription();
  }

  private createSearchForm(): FormGroup {
    return this.formBuilder.group({
      searchTerm: [''],
      status: [''],
      priority: [''],
      urgency: [''],
      overdueOnly: [false]
    });
  }

  private setupSearchFormSubscription() {
    this.searchForm.valueChanges
      .pipe(
        debounceTime(300),
        distinctUntilChanged()
      )
      .subscribe(() => {
        this.currentPage = 1;
        this.applyFilters();
      });
  }

  loadReferrals() {
    this.loading = true;
    this.error = '';

    const searchRequest: ServiceReferralSearchDto = {
      page: 1,
      pageSize: 1000 // Load all for client-side filtering
    };

    this.referralService.searchReferrals(searchRequest).subscribe({
      next: (response) => {
        this.referrals = response.items;
        this.applyFilters();
        this.loading = false;
      },
      error: (error) => {
        this.error = error.message || 'Failed to load service referrals';
        this.loading = false;
        console.error('Error loading referrals:', error);
      }
    });
  }

  applyFilters() {
    const formValue = this.searchForm.value;

    this.filteredReferrals = this.referrals.filter(referral => {
      // Search term filter
      if (formValue.searchTerm) {
        const searchLower = formValue.searchTerm.toLowerCase();
        const matchesSearch =
          referral.personName?.toLowerCase().includes(searchLower) ||
          referral.caseNumber?.toLowerCase().includes(searchLower) ||
          referral.serviceName?.toLowerCase().includes(searchLower) ||
          referral.receivingOrganizationName?.toLowerCase().includes(searchLower) ||
          referral.reason?.toLowerCase().includes(searchLower);

        if (!matchesSearch) return false;
      }

      // Status filter
      if (formValue.status && referral.status !== formValue.status) {
        return false;
      }

      // Priority filter
      if (formValue.priority && referral.priority !== formValue.priority) {
        return false;
      }

      // Urgency filter
      if (formValue.urgency && referral.urgency !== formValue.urgency) {
        return false;
      }

      // Overdue filter
      if (formValue.overdueOnly) {
        const isOverdue = this.isOverdue(referral);
        if (!isOverdue) return false;
      }

      return true;
    });

    this.totalItems = this.filteredReferrals.length;
  }

  get totalPages(): number {
    return Math.ceil(this.totalItems / this.itemsPerPage);
  }

  get paginatedReferrals(): ServiceReferralDto[] {
    const startIndex = (this.currentPage - 1) * this.itemsPerPage;
    const endIndex = startIndex + this.itemsPerPage;
    return this.filteredReferrals.slice(startIndex, endIndex);
  }

  onPageChange(page: number) {
    if (page >= 1 && page <= this.totalPages) {
      this.currentPage = page;
    }
  }

  toggleViewMode() {
    this.viewMode = this.viewMode === 'grid' ? 'list' : 'grid';
  }

  clearFilters() {
    this.searchForm.reset({
      searchTerm: '',
      status: '',
      priority: '',
      urgency: '',
      overdueOnly: false
    });
  }

  // Navigation methods
  onViewReferral(referral: ServiceReferralDto) {
    this.router.navigate(['/service-referrals', referral.id]);
  }

  onCreateReferral() {
    this.router.navigate(['/service-referrals/create']);
  }

  onEditReferral(referral: ServiceReferralDto, event: Event) {
    event.stopPropagation();
    this.router.navigate(['/service-referrals', referral.id, 'edit']);
  }

  onCancelReferral(referral: ServiceReferralDto, event: Event) {
    event.stopPropagation();

    const reason = prompt(`Cancel referral for ${referral.personName}?\n\nPlease provide a reason:`);
    if (reason) {
      this.referralService.cancelReferral(referral.id, { reason }).subscribe({
        next: () => {
          this.loadReferrals();
        },
        error: (error) => {
          alert(error.message || 'Failed to cancel referral');
        }
      });
    }
  }

  // Permission checks
  canCreateReferral(): boolean {
    const user = this.authService.getCurrentUser();
    return user?.role === 'SuperAdmin' || user?.role === 'OrganizationAdmin' ||
           user?.role === 'SocialWorker' || user?.role === 'CaseManager' ||
           user?.role === 'ServiceCoordinator';
  }

  canEditReferral(): boolean {
    const user = this.authService.getCurrentUser();
    return user?.role === 'SuperAdmin' || user?.role === 'OrganizationAdmin' ||
           user?.role === 'SocialWorker' || user?.role === 'CaseManager' ||
           user?.role === 'ServiceCoordinator';
  }

  canCancelReferral(): boolean {
    return this.canEditReferral();
  }

  // Utility methods
  getStatusLabel(status: ReferralStatus): string {
    return this.referralService.getReferralStatusLabel(status);
  }

  getStatusColorClass(status: ReferralStatus): string {
    return this.referralService.getReferralStatusColorClass(status);
  }

  getPriorityLabel(priority: ReferralPriority): string {
    return this.referralService.getReferralPriorityLabel(priority);
  }

  getPriorityColorClass(priority: ReferralPriority): string {
    return this.referralService.getReferralPriorityColorClass(priority);
  }

  getUrgencyLabel(urgency: ReferralUrgency): string {
    return this.referralService.getReferralUrgencyLabel(urgency);
  }

  getReferralInitial(name: string): string {
    return name ? name.charAt(0).toUpperCase() : '?';
  }

  isOverdue(referral: ServiceReferralDto): boolean {
    if (!referral.expectedStartDate || referral.status === ReferralStatus.Completed ||
        referral.status === ReferralStatus.Cancelled) {
      return false;
    }
    const expectedDate = new Date(referral.expectedStartDate);
    const today = new Date();
    return expectedDate < today && referral.status !== ReferralStatus.InProgress;
  }

  needsFollowUp(referral: ServiceReferralDto): boolean {
    if (!referral.followUpRequired || !referral.followUpDate) return false;
    const followUpDate = new Date(referral.followUpDate);
    const today = new Date();
    const daysUntilFollowUp = Math.ceil((followUpDate.getTime() - today.getTime()) / (1000 * 60 * 60 * 24));
    return daysUntilFollowUp <= 7 && daysUntilFollowUp >= 0;
  }

  formatDate(date: Date | string): string {
    if (!date) return '';
    const d = new Date(date);
    return d.toLocaleDateString('en-ZA', { year: 'numeric', month: 'short', day: 'numeric' });
  }

  getDaysSince(date: Date | string): number {
    if (!date) return 0;
    const d = new Date(date);
    const today = new Date();
    const diffTime = Math.abs(today.getTime() - d.getTime());
    return Math.ceil(diffTime / (1000 * 60 * 60 * 24));
  }
}
