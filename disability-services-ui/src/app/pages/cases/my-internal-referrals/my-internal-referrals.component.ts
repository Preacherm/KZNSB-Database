import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import {
  CaseWorkflowService,
  InternalCaseReferralDto,
  InternalReferralStatus
} from '../../../service/case/case-workflow.service';

@Component({
  selector: 'app-my-internal-referrals',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink],
  templateUrl: './my-internal-referrals.component.html'
})
export class MyInternalReferralsComponent implements OnInit {
  referrals: InternalCaseReferralDto[] = [];
  loading = false;
  error = '';
  completionNotes: Record<string, string> = {};
  InternalReferralStatus = InternalReferralStatus;

  constructor(private workflowService: CaseWorkflowService) {}

  ngOnInit(): void {
    this.loadReferrals();
  }

  loadReferrals(): void {
    this.loading = true;
    this.error = '';
    this.workflowService.getMyInternalReferrals().subscribe({
      next: referrals => {
        this.referrals = referrals;
        this.loading = false;
      },
      error: err => {
        this.error = err?.message || 'Failed to load internal referrals';
        this.loading = false;
      }
    });
  }

  accept(referral: InternalCaseReferralDto): void {
    this.workflowService.updateInternalReferralStatus(referral.id, InternalReferralStatus.InProgress)
      .subscribe({ next: () => this.loadReferrals(), error: err => this.error = err?.message || 'Failed to update referral' });
  }

  complete(referral: InternalCaseReferralDto): void {
    const notes = (this.completionNotes[referral.id] || '').trim();
    if (!notes) {
      this.error = 'Please add completion notes before closing the referral.';
      return;
    }

    this.workflowService.completeInternalReferral(referral.id, {
      completionNotes: notes,
      addCaseAction: true
    }).subscribe({
      next: () => {
        this.completionNotes[referral.id] = '';
        this.loadReferrals();
      },
      error: err => this.error = err?.message || 'Failed to complete referral'
    });
  }

  canWork(referral: InternalCaseReferralDto): boolean {
    const normalized = String(referral.status);
    return ![
      InternalReferralStatus.Completed,
      InternalReferralStatus.Cancelled,
      InternalReferralStatus.ReferredOn,
      '4',
      '5',
      '6'
    ].includes(normalized as InternalReferralStatus);
  }
}
