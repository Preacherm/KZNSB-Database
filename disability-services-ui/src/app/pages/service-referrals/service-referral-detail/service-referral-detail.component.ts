import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, Router } from '@angular/router';
import {
  ServiceReferralService,
  ServiceReferralDto,
  ReferralStatus,
  ReferralPriority,
  ReferralUrgency
} from '../../../service/service/service-referral.service';
import { AuthService } from '../../../service/auth.service';

@Component({
  selector: 'app-service-referral-detail',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './service-referral-detail.component.html',
  styleUrl: './service-referral-detail.component.css'
})
export class ServiceReferralDetailComponent implements OnInit {
  referral: ServiceReferralDto | null = null;
  loading = false;
  error = '';

  // Expose enums to template
  ReferralStatus = ReferralStatus;

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private referralService: ServiceReferralService,
    private authService: AuthService
  ) {}

  ngOnInit() {
    const referralId = this.route.snapshot.paramMap.get('id');
    if (referralId) {
      this.loadReferral(referralId);
    } else {
      this.error = 'Invalid referral ID';
    }
  }

  loadReferral(referralId: string) {
    this.loading = true;
    this.error = '';

    this.referralService.getReferralById(referralId).subscribe({
      next: (referral) => {
        this.referral = referral;
        this.loading = false;
      },
      error: (error) => {
        this.error = error.message || 'Failed to load service referral';
        this.loading = false;
        console.error('Error loading referral:', error);
      }
    });
  }

  // Navigation methods
  onBack() {
    this.router.navigate(['/service-referrals']);
  }

  onEdit() {
    if (this.referral) {
      this.router.navigate(['/service-referrals', this.referral.id, 'edit']);
    }
  }

  onCancel() {
    if (!this.referral) return;

    const reason = prompt(`Cancel referral for ${this.referral.personName}?\n\nPlease provide a reason:`);
    if (reason) {
      this.referralService.cancelReferral(this.referral.id, { reason }).subscribe({
        next: () => {
          this.loadReferral(this.referral!.id);
        },
        error: (error) => {
          alert(error.message || 'Failed to cancel referral');
        }
      });
    }
  }

  onViewPerson() {
    if (this.referral && this.referral.personId) {
      this.router.navigate(['/persons', this.referral.personId]);
    }
  }

  onViewCase() {
    if (this.referral && this.referral.caseId) {
      this.router.navigate(['/cases', this.referral.caseId]);
    }
  }

  onViewService() {
    if (this.referral && this.referral.serviceId) {
      this.router.navigate(['/services', this.referral.serviceId]);
    }
  }

  // Permission checks
  canEditReferral(): boolean {
    if (!this.referral) return false;
    if (this.referral.status === ReferralStatus.Completed ||
        this.referral.status === ReferralStatus.Cancelled) {
      return false;
    }
    const user = this.authService.getCurrentUser();
    return user?.role === 'SuperAdmin' || user?.role === 'OrganizationAdmin' ||
           user?.role === 'SocialWorker' || user?.role === 'CaseManager' ||
           user?.role === 'ServiceCoordinator';
  }

  canCancelReferral(): boolean {
    if (!this.referral) return false;
    if (this.referral.status === ReferralStatus.Completed ||
        this.referral.status === ReferralStatus.Cancelled) {
      return false;
    }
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

  isOverdue(): boolean {
    if (!this.referral || !this.referral.expectedStartDate ||
        this.referral.status === ReferralStatus.Completed ||
        this.referral.status === ReferralStatus.Cancelled) {
      return false;
    }
    const expectedDate = new Date(this.referral.expectedStartDate);
    const today = new Date();
    return expectedDate < today && this.referral.status !== ReferralStatus.InProgress;
  }

  needsFollowUp(): boolean {
    if (!this.referral || !this.referral.followUpRequired || !this.referral.followUpDate) {
      return false;
    }
    const followUpDate = new Date(this.referral.followUpDate);
    const today = new Date();
    const daysUntilFollowUp = Math.ceil((followUpDate.getTime() - today.getTime()) / (1000 * 60 * 60 * 24));
    return daysUntilFollowUp <= 7 && daysUntilFollowUp >= 0;
  }

  getDaysSince(date: Date | string): number {
    if (!date) return 0;
    const d = new Date(date);
    const today = new Date();
    const diffTime = Math.abs(today.getTime() - d.getTime());
    return Math.ceil(diffTime / (1000 * 60 * 60 * 24));
  }

  formatDate(date: Date | string): string {
    if (!date) return '';
    const d = new Date(date);
    return d.toLocaleDateString('en-ZA', { year: 'numeric', month: 'short', day: 'numeric' });
  }

  formatDateTime(date: Date | string): string {
    if (!date) return '';
    const d = new Date(date);
    return d.toLocaleString('en-ZA', {
      year: 'numeric',
      month: 'short',
      day: 'numeric',
      hour: '2-digit',
      minute: '2-digit'
    });
  }
}
