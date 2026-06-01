import { Component, OnInit, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { Subject, takeUntil } from 'rxjs';
import { IconModule } from '../../../shared/icon/icon.module';
import {
  CaseService,
  CaseDetailDto,
  CaseActivityDto,
  CaseStatus,
  Priority,
  CloseCaseRequest,
  DEFAULT_CASE_DTO
} from '../../../service/case/case.service';
import { AuthService } from '../../../service/auth.service';
import {
  CaseWorkflowService,
  InternalCaseReferralDto,
  InternalReferralStatus,
  CaseParticipantDto,
  CreateCaseActionRequest,
  CreateInternalReferralRequest
} from '../../../service/case/case-workflow.service';
import { UserDto, UserService } from '../../../service/user/user.service';
import { VisitService, VisitSummaryDto } from '../../../service/visit/visit.service';
import { ServiceDto, ServiceService } from '../../../service/service/service.service';
import {
  ServiceReferralDto,
  ServiceReferralService,
  ReferralPriority,
  ReferralUrgency
} from '../../../service/service/service-referral.service';
import { CaseDocumentDto, CaseDocumentService } from '../../../service/case-document/case-document.service';
import { CaseNoteDto, CaseNoteService } from '../../../service/case-note/case-note.service';
import { AssessmentDto, AssessmentService } from '../../../service/assessment/assessment.service';

interface ActionButton {
  label: string;
  icon: string;
  action: () => void;
  class: string;
  permissions?: string[];
  disabled?: boolean;
}

interface CaseModal {
  isOpen: boolean;
  type: 'status' | 'priority' | 'assign' | 'close' | 'reopen';
}

interface CaseTimelineItem {
  id: string;
  type: 'visit' | 'action' | 'achievement' | 'service-referral' | 'internal-referral' | 'note';
  title: string;
  description: string;
  actor: string;
  status?: string;
  date: Date;
}

@Component({
  selector: 'app-case-detail',
  standalone: true,
  imports: [CommonModule, RouterLink, FormsModule, IconModule],
  templateUrl: './case-detail.component.html',
  styleUrls: ['./case-detail.component.scss']
})
export class CaseDetailComponent implements OnInit, OnDestroy {
  private destroy$ = new Subject<void>();

  // Component state
  caseDetail: CaseDetailDto = DEFAULT_CASE_DTO as CaseDetailDto;
  caseId: string | null = null;
  loading = false;
  error: string | null = null;

  // UI state
  activeTab = 'overview';
  caseModal: CaseModal = { isOpen: false, type: 'status' };
  actionButtons: ActionButton[] = [];
  showActionMenu = false;
  showCloseCaseModal = false;
  showDeleteDocumentModal = false;
  documentPendingDelete: any | null = null;
  closureReason = '';
  closureOutcome = '';
  quickActionTitle = '';
  quickActionDescription = '';
  achievementTitle = '';
  achievementDescription = '';
  achievementOutcome = '';
  isRecordingQuickAction = false;
  isRecordingAchievement = false;
  internalReferralServiceArea = '';
  internalReferralInstructions = '';
  internalReferralToUserId = '';
  internalReferralDueDate = '';
  externalTransferServiceId = '';
  externalTransferReason = '';
  externalTransferPriority: ReferralPriority = ReferralPriority.Medium;
  externalTransferUrgency: ReferralUrgency = ReferralUrgency.Routine;
  externalTransferFollowUpDate = '';
  externalTransferConsentProvided = false;
  externalTransferError = '';
  externalTransferMessage = '';
  isCreatingExternalTransfer = false;
  workflowMessage = '';
  workflowError = '';
  assignmentPrimaryWorkerId = '';
  assignmentSecondaryWorkerId = '';
  reopenReason = '';
  internalReferrals: InternalCaseReferralDto[] = [];
  caseParticipants: CaseParticipantDto[] = [];
  caseVisits: VisitSummaryDto[] = [];
  caseActivities: CaseActivityDto[] = [];
  loadedServiceReferrals: ServiceReferralDto[] = [];
  loadedCaseNotes: CaseNoteDto[] = [];
  loadedDocuments: CaseDocumentDto[] = [];
  loadedAssessments: AssessmentDto[] = [];
  serviceReferralsLoaded = false;
  caseNotesLoaded = false;
  documentsLoaded = false;
  assessmentsLoaded = false;
  services: ServiceDto[] = [];
  users: UserDto[] = [];
  referralCompletionNotes: Record<string, string> = {};
  referralActionErrors: Record<string, string> = {};
  InternalReferralStatus = InternalReferralStatus;

  // Current user for permissions
  currentUser: any;

  // Tabs configuration
  tabs = [
    { id: 'overview', label: 'Overview', icon: 'info' },
    { id: 'referrals', label: 'Service Referrals', icon: 'send' },
    { id: 'notes', label: 'Case Notes', icon: 'sticky-note' },
    { id: 'documents', label: 'Documents', icon: 'file' },
    { id: 'assessments', label: 'Assessments', icon: 'clipboard-check' },
    { id: 'activities', label: 'Activities', icon: 'history' }
  ];

  // Getters for template compatibility
  get case() {
    return this.caseDetail;
  }

  get canEdit(): boolean {
    return this.canUpdateCase();
  }

  get canReopen(): boolean {
    return this.canReopenCase();
  }

  get canClose(): boolean {
    return this.canCloseCase();
  }

  get canDelete(): boolean {
    return this.canDeleteCase();
  }

  get canReassign(): boolean {
    return this.canAssignCase();
  }

  get serviceReferrals(): any[] {
    return this.serviceReferralsLoaded
      ? this.loadedServiceReferrals
      : (this.caseDetail?.serviceReferrals || []);
  }

  get caseNotes(): any[] {
    return this.caseNotesLoaded
      ? this.loadedCaseNotes
      : (this.caseDetail?.caseNotes || []);
  }

  get documents(): any[] {
    return this.documentsLoaded
      ? this.loadedDocuments
      : (this.caseDetail?.documents || []);
  }

  get assessments(): any[] {
    return this.assessmentsLoaded
      ? this.loadedAssessments
      : (this.caseDetail?.assessments || []);
  }

  get activityLog() {
    return this.caseActivities.length > 0
      ? this.caseActivities
      : (this.caseDetail?.activities || []);
  }

  // Dropdown options
  caseStatuses = this.caseService.getCaseStatuses();
  priorities = this.caseService.getPriorities();

  // Modal data
  selectedStatus: CaseStatus | null = null;
  selectedPriority: Priority | null = null;

  constructor(
    private caseService: CaseService,
    private caseWorkflowService: CaseWorkflowService,
    private userService: UserService,
    private visitService: VisitService,
    private serviceService: ServiceService,
    private serviceReferralService: ServiceReferralService,
    private caseDocumentService: CaseDocumentService,
    private caseNoteService: CaseNoteService,
    private assessmentService: AssessmentService,
    private authService: AuthService,
    private route: ActivatedRoute,
    private router: Router
  ) {
    this.currentUser = this.authService.getCurrentUser();
  }

  ngOnInit(): void {
    this.route.params.pipe(takeUntil(this.destroy$)).subscribe(params => {
      this.caseId = params['id'];
      if (this.caseId) {
        this.loadCase();
      }
    });

    this.route.queryParamMap.pipe(takeUntil(this.destroy$)).subscribe(params => {
      const tab = params.get('tab');
      if (tab) {
        this.activeTab = tab;
      }
    });
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  private loadCase(): void {
    if (!this.caseId) return;

    this.loading = true;
    this.error = null;
    this.loadedServiceReferrals = [];
    this.loadedCaseNotes = [];
    this.loadedDocuments = [];
    this.loadedAssessments = [];
    this.serviceReferralsLoaded = false;
    this.caseNotesLoaded = false;
    this.documentsLoaded = false;
    this.assessmentsLoaded = false;

    this.caseService.getCaseById(this.caseId)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: (caseDetail) => {
          this.caseDetail = caseDetail;
          this.setupActionButtons();
          this.loadWorkflowData();
          this.loadCaseVisits();
          this.loadCaseActivities();
          this.loadServiceReferrals();
          this.loadCaseNotes();
          this.loadDocuments();
          this.loadAssessments();
          this.loadServices();
          this.loadUsers();
          this.loading = false;
        },
        error: (error) => {
          this.error = error.message;
          this.loading = false;
          console.error('Error loading case:', error);
        }
      });
  }

  private loadWorkflowData(): void {
    if (!this.caseId) return;

    this.caseWorkflowService.getCaseInternalReferrals(this.caseId)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: referrals => this.internalReferrals = referrals,
        error: error => console.error('Error loading internal referrals:', error)
      });

    this.caseWorkflowService.getCaseParticipants(this.caseId)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: participants => this.caseParticipants = participants,
        error: error => console.error('Error loading case participants:', error)
      });
  }

  private loadCaseVisits(): void {
    if (!this.caseId) return;

    this.visitService.searchVisits({ caseId: this.caseId, page: 1, pageSize: 100 })
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: result => this.caseVisits = result.items,
        error: error => console.error('Error loading case visits:', error)
      });
  }

  private loadCaseActivities(): void {
    if (!this.caseId) return;

    this.caseWorkflowService.getCaseActivities(this.caseId)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: activities => this.caseActivities = activities,
        error: error => console.error('Error loading case activities:', error)
      });
  }

  private loadServiceReferrals(): void {
    if (!this.caseId) return;

    this.serviceReferralService.getReferralsByCase(this.caseId)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: referrals => {
          this.loadedServiceReferrals = referrals;
          this.serviceReferralsLoaded = true;
        },
        error: error => console.error('Error loading service referrals:', error)
      });
  }

  private loadCaseNotes(): void {
    if (!this.caseId) return;

    this.caseNoteService.getCaseNotesByCase(this.caseId)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: notes => {
          this.loadedCaseNotes = notes;
          this.caseNotesLoaded = true;
        },
        error: error => console.error('Error loading case notes:', error)
      });
  }

  private loadDocuments(): void {
    if (!this.caseId) return;

    this.caseDocumentService.getDocumentsByCase(this.caseId)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: documents => {
          this.loadedDocuments = documents;
          this.documentsLoaded = true;
        },
        error: error => console.error('Error loading case documents:', error)
      });
  }

  private loadAssessments(): void {
    if (!this.caseId) return;

    this.assessmentService.getAssessmentsByCase(this.caseId)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: assessments => {
          this.loadedAssessments = assessments;
          this.assessmentsLoaded = true;
        },
        error: error => console.error('Error loading case assessments:', error)
      });
  }

  private loadServices(): void {
    this.serviceService.searchServices({ page: 1, pageSize: 1000, isActive: true })
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: result => this.services = result.items,
        error: error => console.error('Error loading services:', error)
      });
  }

  private loadUsers(): void {
    this.userService.searchUsers({ page: 1, pageSize: 100, isActive: true })
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: result => this.users = result.items,
        error: error => console.error('Error loading users:', error)
      });
  }

  private setupActionButtons(): void {
    if (!this.caseDetail) return;

    this.actionButtons = [
      {
        label: 'Edit Case',
        icon: 'edit',
        action: () => this.editCase(),
        class: 'btn-primary',
        permissions: ['cases:update']
      },
      {
        label: 'Change Status',
        icon: 'info',
        action: () => this.openStatusModal(),
        class: 'btn-outline-primary',
        permissions: ['cases:update'],
        disabled: this.caseDetail.status === CaseStatus.Closed
      },
      {
        label: 'Set Priority',
        icon: 'star',
        action: () => this.openPriorityModal(),
        class: 'btn-outline-warning',
        permissions: ['cases:update']
      },
      {
        label: 'Assign Worker',
        icon: 'user',
        action: () => this.openAssignModal(),
        class: 'btn-outline-success',
        permissions: ['cases:assign']
      },
      {
        label: 'Add Referral',
        icon: 'send',
        action: () => this.addReferral(),
        class: 'btn-outline-info',
        permissions: ['referrals:create']
      },
      {
        label: 'Add Case Note',
        icon: 'sticky-note',
        action: () => this.addCaseNote(),
        class: 'btn-outline-secondary',
        permissions: ['case-notes:create']
      },
      {
        label: 'Close Case',
        icon: 'check',
        action: () => this.openCloseModal(),
        class: 'btn-danger',
        permissions: ['cases:close'],
        disabled: this.caseDetail.status === CaseStatus.Closed
      }
    ];
  }

  // =========================================================================
  // Tab Management
  // =========================================================================

  setActiveTab(tabId: string): void {
    this.activeTab = tabId;
  }

  isActiveTab(tabId: string): boolean {
    return this.activeTab === tabId;
  }

  // =========================================================================
  // Modal Management
  // =========================================================================

  openStatusModal(): void {
    this.selectedStatus = this.caseDetail.status;
    this.caseModal = { isOpen: true, type: 'status' };
  }

  openPriorityModal(): void {
    this.selectedPriority = this.caseDetail.priority;
    this.caseModal = { isOpen: true, type: 'priority' };
  }

  openAssignModal(): void {
    this.assignmentPrimaryWorkerId = this.caseDetail.primaryWorkerId || '';
    this.assignmentSecondaryWorkerId = this.caseDetail.secondaryWorkerId || '';
    this.caseModal = { isOpen: true, type: 'assign' };
  }

  openCloseModal(): void {
    this.caseModal = { isOpen: true, type: 'close' };
    this.showCloseCaseModal = true;
  }

  openReopenModal(): void {
    this.reopenReason = '';
    this.caseModal = { isOpen: true, type: 'reopen' };
  }

  closeModal(): void {
    this.caseModal = { isOpen: false, type: 'status' };
    this.showCloseCaseModal = false;
  }

  // =========================================================================
  // Case Actions
  // =========================================================================

  editCase(): void {
    if (this.caseId) {
      this.router.navigate(['/cases', this.caseId, 'edit']);
    }
  }

  updateCaseStatus(newStatus: CaseStatus): void {
    if (!this.caseId || !this.canUpdateCaseStatus()) return;

    this.caseService.updateCaseStatus(this.caseId, newStatus)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: () => {
          this.closeModal();
          this.loadCase();
        },
        error: (error) => {
          this.error = error.message;
          console.error('Error updating case status:', error);
        }
      });
  }

  updateCasePriority(newPriority: Priority): void {
    if (!this.caseId) return;

    this.caseService.updateCasePriority(this.caseId, newPriority)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: () => {
          this.closeModal();
          this.loadCase();
        },
        error: (error) => {
          this.error = error.message;
          console.error('Error updating case priority:', error);
        }
      });
  }

  assignWorker(primaryWorkerId: string, secondaryWorkerId?: string): void {
    if (!this.caseId) return;

    this.caseService.assignCase(this.caseId, primaryWorkerId, secondaryWorkerId)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: () => {
          this.closeModal();
          this.loadCase();
        },
        error: (error) => {
          this.error = error.message;
          console.error('Error assigning case:', error);
        }
      });
  }

  closeCase(reason: string, outcome?: string): void {
    if (!this.caseId) return;

    const request: CloseCaseRequest = { reason, outcome };

    this.caseService.closeCase(this.caseId, request)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: () => {
          this.closeModal();
          this.loadCase();
        },
        error: (error) => {
          this.error = error.message;
          console.error('Error closing case:', error);
        }
      });
  }

  reopenCase(reason: string): void {
    if (!this.caseId) return;

    this.caseService.reopenCase(this.caseId, reason)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: () => {
          this.closeModal();
          this.loadCase();
        },
        error: (error) => {
          this.error = error.message;
          console.error('Error reopening case:', error);
        }
      });
  }

  deleteCase(): void {
    if (!this.caseId || !this.canDeleteCase()) return;

    const confirmed = confirm(
      `Are you sure you want to delete case ${this.caseDetail.caseNumber}? This action cannot be undone.`
    );

    if (confirmed) {
      this.caseService.deleteCase(this.caseId)
        .pipe(takeUntil(this.destroy$))
        .subscribe({
          next: () => {
            this.router.navigate(['/cases'], {
              queryParams: { deleted: 'true' }
            });
          },
          error: (error) => {
            this.error = error.message;
            console.error('Error deleting case:', error);
          }
        });
    }
  }

  // =========================================================================
  // Navigation Actions
  // =========================================================================

  addReferral(): void {
    if (this.caseId) {
      this.router.navigate(['/service-referrals/create'], {
        queryParams: { caseId: this.caseId }
      });
    }
  }

  addCaseNote(): void {
    if (this.caseId) {
      this.router.navigate(['/case-notes/create'], {
        queryParams: { caseId: this.caseId }
      });
    }
  }

  recordQuickAction(): void {
    if (!this.caseId || this.isRecordingQuickAction) return;

    this.error = null;
    this.workflowError = '';
    this.workflowMessage = '';

    const title = this.quickActionTitle.trim();
    const description = this.quickActionDescription.trim();
    if (!title || !description) {
      this.workflowError = 'Please add an action title and description.';
      return;
    }

    const request: CreateCaseActionRequest = {
      activityType: 6, // ActivityType.ServiceDelivery
      title,
      description,
      outcome: description
    };

    this.isRecordingQuickAction = true;
    this.caseWorkflowService.addCaseAction(this.caseId, request)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: () => {
          this.quickActionTitle = '';
          this.quickActionDescription = '';
          this.workflowMessage = 'Action recorded.';
          this.isRecordingQuickAction = false;
          this.loadCase();
        },
        error: error => {
          this.workflowError = error?.message || error?.error?.title || 'Failed to record action';
          this.isRecordingQuickAction = false;
        }
      });
  }

  recordAchievement(): void {
    if (!this.caseId || this.isRecordingAchievement) return;

    this.error = null;
    this.workflowError = '';
    this.workflowMessage = '';

    const title = this.achievementTitle.trim();
    const description = this.achievementDescription.trim();
    const outcome = this.achievementOutcome.trim();
    if (!title || !description) {
      this.workflowError = 'Please add an achievement title and description.';
      return;
    }

    const request: CreateCaseActionRequest = {
      activityType: 14, // ActivityType.Achievement
      title,
      description,
      outcome: outcome || description
    };

    this.isRecordingAchievement = true;
    this.caseWorkflowService.addCaseAction(this.caseId, request)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: () => {
          this.achievementTitle = '';
          this.achievementDescription = '';
          this.achievementOutcome = '';
          this.workflowMessage = 'Achievement recorded on the case.';
          this.isRecordingAchievement = false;
          this.loadCase();
        },
        error: error => {
          this.workflowError = error?.message || error?.error?.title || 'Failed to record achievement';
          this.isRecordingAchievement = false;
        }
      });
  }

  createInternalReferral(): void {
    if (!this.caseId) return;

    if (!this.internalReferralToUserId || !this.internalReferralServiceArea.trim() || !this.internalReferralInstructions.trim()) {
      this.error = 'Please choose a staff member, service area, and instructions.';
      return;
    }

    const request: CreateInternalReferralRequest = {
      toUserId: this.internalReferralToUserId,
      serviceArea: this.internalReferralServiceArea.trim(),
      instructions: this.internalReferralInstructions.trim(),
      dueDate: this.internalReferralDueDate || undefined
    };

    this.caseWorkflowService.createInternalReferral(this.caseId, request)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: () => {
          this.internalReferralToUserId = '';
          this.internalReferralServiceArea = '';
          this.internalReferralInstructions = '';
          this.internalReferralDueDate = '';
          this.workflowMessage = 'Internal referral sent. The assigned user has been notified.';
          this.loadWorkflowData();
          this.loadCaseActivities();
        },
        error: error => this.error = error?.message || 'Failed to create internal referral'
      });
  }

  createExternalTransfer(): void {
    if (!this.caseId || this.isCreatingExternalTransfer) return;

    this.externalTransferError = '';
    this.externalTransferMessage = '';

    const selectedService = this.services.find(service => service.id === this.externalTransferServiceId);
    if (!selectedService || !this.externalTransferReason.trim()) {
      this.externalTransferError = 'Choose an external service and add the reason for transfer.';
      return;
    }

    if (!this.externalTransferConsentProvided) {
      this.externalTransferError = 'Confirm that client consent was provided for this external transfer.';
      return;
    }

    if (!selectedService.providerOrganizationId) {
      this.externalTransferError = 'The selected service has no provider organization configured.';
      return;
    }

    this.isCreatingExternalTransfer = true;
    this.serviceReferralService.createReferral({
      caseId: this.caseId,
      serviceId: selectedService.id,
      receivingOrganizationId: selectedService.providerOrganizationId,
      priority: this.externalTransferPriority,
      urgency: this.externalTransferUrgency,
      referralReason: this.externalTransferReason.trim(),
      notes: `External transfer to ${selectedService.providerOrganizationName || 'service provider'}`,
      followUpDate: this.normalizeDateForApi(this.externalTransferFollowUpDate),
      consentProvided: this.externalTransferConsentProvided
    })
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: () => {
          this.externalTransferServiceId = '';
          this.externalTransferReason = '';
          this.externalTransferPriority = ReferralPriority.Medium;
          this.externalTransferUrgency = ReferralUrgency.Routine;
          this.externalTransferFollowUpDate = '';
          this.externalTransferConsentProvided = false;
          this.externalTransferMessage = 'External transfer created and added to the case.';
          this.isCreatingExternalTransfer = false;
          this.loadCase();
        },
        error: error => {
          this.externalTransferError = error?.message || 'Failed to create external transfer';
          this.isCreatingExternalTransfer = false;
        }
      });
  }

  clearExternalTransferFeedback(): void {
    this.externalTransferError = '';
    this.externalTransferMessage = '';
  }

  private normalizeDateForApi(value: string): string | undefined {
    if (!value) return undefined;
    return value.replace(/\//g, '-');
  }

  startInternalReferral(referral: InternalCaseReferralDto): void {
    this.clearReferralActionError(referral.id);
    this.caseWorkflowService.updateInternalReferralStatus(referral.id, InternalReferralStatus.InProgress)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: () => {
          this.workflowMessage = 'Referral marked as in progress.';
          this.loadWorkflowData();
        },
        error: error => {
          this.referralActionErrors[referral.id] = error?.message || 'Failed to update referral';
        }
      });
  }

  completeInternalReferral(referral: InternalCaseReferralDto): void {
    this.clearReferralActionError(referral.id);
    const notes = (this.referralCompletionNotes[referral.id] || '').trim();
    if (!notes) {
      this.referralActionErrors[referral.id] = 'Add completion notes before completing this referral.';
      return;
    }

    this.caseWorkflowService.completeInternalReferral(referral.id, {
      completionNotes: notes,
      addCaseAction: true
    })
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: () => {
          this.referralCompletionNotes[referral.id] = '';
          this.workflowMessage = 'Referral completed and recorded on the case timeline.';
          this.loadCase();
        },
        error: error => {
          this.referralActionErrors[referral.id] = error?.message || 'Failed to complete referral';
        }
      });
  }

  cancelInternalReferral(referral: InternalCaseReferralDto): void {
    this.clearReferralActionError(referral.id);
    if (!confirm('Cancel this internal referral? This will remove it as a blocker for closing the case.')) {
      return;
    }

    this.caseWorkflowService.updateInternalReferralStatus(referral.id, InternalReferralStatus.Cancelled)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: () => {
          this.workflowMessage = 'Referral cancelled.';
          this.loadCase();
        },
        error: error => {
          this.referralActionErrors[referral.id] = error?.message || 'Failed to cancel referral';
        }
      });
  }

  clearReferralActionError(referralId: string): void {
    delete this.referralActionErrors[referralId];
  }

  canWorkInternalReferral(referral: InternalCaseReferralDto): boolean {
    return this.canCurrentUserManageInternalReferral(referral) &&
      !this.isClosedInternalReferralStatus(referral.status);
  }

  private canCurrentUserManageInternalReferral(referral: InternalCaseReferralDto): boolean {
    const userId = this.currentUser?.id;
    if (!userId) return false;
    return referral.toUserId === userId || referral.fromUserId === userId;
  }

  private isClosedInternalReferralStatus(status: InternalReferralStatus | number | string): boolean {
    const normalized = String(status);
    return [
      InternalReferralStatus.Completed,
      InternalReferralStatus.Cancelled,
      InternalReferralStatus.ReferredOn,
      '4',
      '5',
      '6'
    ].includes(normalized as InternalReferralStatus);
  }

  viewPerson(): void {
    if (this.caseDetail?.personId) {
      this.router.navigate(['/persons', this.caseDetail.personId]);
    }
  }

  goBack(): void {
    this.router.navigate(['/cases']);
  }

  // =========================================================================
  // Permission Checks
  // =========================================================================

  hasPermission(permissions: string[]): boolean {
    return permissions.every(permission => this.canPerform(permission));
  }

  private canPerform(permission: string): boolean {
    const role = this.currentUser?.role;
    if (!role) return false;

    const admins = ['SuperAdmin', 'OrganizationAdmin'];
    if (admins.includes(role)) return true;

    switch (permission) {
      case 'cases:update':
        return ['Supervisor', 'CaseManager', 'SocialWorker'].includes(role) && this.isCurrentUserOnCase();
      case 'cases:assign':
        return ['Supervisor', 'CaseManager', 'SocialWorker'].includes(role);
      case 'cases:close':
        return ['Supervisor', 'CaseManager', 'SocialWorker'].includes(role) && this.isCurrentUserOnCase();
      case 'cases:delete':
        return false;
      case 'referrals:create':
      case 'case-notes:create':
        return ['Supervisor', 'CaseManager', 'SocialWorker', 'ServiceCoordinator', 'Assessor'].includes(role) && this.isCurrentUserOnCaseOrReferralWorker();
      default:
        return false;
    }
  }

  private isCurrentUserOnCase(): boolean {
    const userId = this.currentUser?.id;
    if (!userId) return false;
    return this.caseDetail.primaryWorkerId === userId ||
      this.caseDetail.secondaryWorkerId === userId ||
      this.caseParticipants.some(participant => participant.userId === userId);
  }

  private isCurrentUserOnCaseOrReferralWorker(): boolean {
    const userId = this.currentUser?.id;
    if (!userId) return false;
    return this.isCurrentUserOnCase() ||
      this.internalReferrals.some(referral => referral.toUserId === userId || referral.fromUserId === userId);
  }

  canUpdateCase(): boolean {
    return this.hasPermission(['cases:update']);
  }

  canUpdateCaseStatus(): boolean {
    return this.hasPermission(['cases:update']) && this.caseService.canCloseCase(this.caseDetail.status);
  }

  canAssignCase(): boolean {
    return this.hasPermission(['cases:assign']) && this.caseService.canAssignCase(this.caseDetail.status);
  }

  canCloseCase(): boolean {
    return this.hasPermission(['cases:close']) && this.caseService.canCloseCase(this.caseDetail.status);
  }

  canReopenCase(): boolean {
    return this.hasPermission(['cases:update']) && this.caseService.canReopenCase(this.caseDetail.status);
  }

  canDeleteCase(): boolean {
    return this.hasPermission(['cases:delete']) && 
           ['SuperAdmin', 'OrganizationAdmin'].includes(this.currentUser?.role);
  }

  // =========================================================================
  // Utility Methods
  // =========================================================================

  formatDate(date: Date | string | undefined | null): string {
    if (!date) return 'N/A';
    return new Date(date).toLocaleDateString();
  }

  formatDateTime(date: Date | string | undefined | null): string {
    if (!date) return 'N/A';
    return new Date(date).toLocaleString();
  }

  getDaysSinceOpened(): number {
    return this.caseService.getDaysSinceOpened(this.caseDetail.openedDate);
  }

  getDaysSinceClosed(): number | null {
    if (!this.caseDetail.closedDate) return null;
    return this.caseService.getDaysSinceOpened(this.caseDetail.closedDate);
  }

  getStatusColor(status: CaseStatus): string {
    return this.caseService.getCaseStatusColor(status);
  }

  getPriorityColor(priority: Priority): string {
    return this.caseService.getPriorityColor(priority);
  }

  formatStatusLabel(status: CaseStatus): string {
    return this.caseService.formatEnumValue(status);
  }

  getCaseProgress(): number {
    if (!this.caseDetail) return 0;

    let progress = 0;
    const maxPoints = 10;

    // Has person info (2 points)
    if (this.caseDetail.personFullName) progress += 2;

    // Has primary staff member (2 points)
    if (this.caseDetail.primaryWorkerName) progress += 2;

    // Has case summary (2 points)
    if (this.caseDetail.caseSummary?.trim()) progress += 2;

    // Has goals (1 point)
    if (this.caseDetail.goals?.trim()) progress += 1;

    // Has referrals (1 point)
    if (this.getTotalReferralCount() > 0) progress += 1;

    // Case is closed (2 points)
    if (this.caseDetail.status === CaseStatus.Closed) progress += 2;

    return Math.round((progress / maxPoints) * 100);
  }

  // =========================================================================
  // Data Display Methods
  // =========================================================================

  getGoalsArray(): string[] {
    if (!this.caseDetail?.goals) return [];
    return this.caseDetail.goals.split(',').map(g => g.trim()).filter(g => g);
  }

  getServiceReferralCount(): number {
    return this.serviceReferralsLoaded
      ? this.loadedServiceReferrals.length
      : (this.caseDetail?.serviceReferralsCount || this.caseDetail?.serviceReferrals?.length || 0);
  }

  getInternalReferralCount(): number {
    return this.internalReferrals.length;
  }

  getTotalReferralCount(): number {
    return this.getServiceReferralCount() + this.getInternalReferralCount();
  }

  getReferralCount(): number {
    return this.getTotalReferralCount();
  }

  getCaseNoteCount(): number {
    return this.caseNotesLoaded
      ? this.loadedCaseNotes.length
      : (this.caseDetail?.activeCasesNotesCount || this.caseDetail?.caseNotes?.length || 0);
  }

  getDocumentCount(): number {
    return this.documentsLoaded
      ? this.loadedDocuments.length
      : (this.caseDetail?.documentsCount || this.caseDetail?.documents?.length || 0);
  }

  getAssessmentCount(): number {
    return this.assessmentsLoaded
      ? this.loadedAssessments.length
      : (this.caseDetail?.assessmentsCount || this.caseDetail?.assessments?.length || 0);
  }

  getActivityCount(): number {
    return this.caseDetail?.activities?.length || 0;
  }

  getAchievementCount(): number {
    return this.activityLog.filter(activity => this.isAchievementActivity(activity.activityType)).length;
  }

  getSelectedExternalServiceProvider(): string {
    const selectedService = this.services.find(service => service.id === this.externalTransferServiceId);
    return selectedService?.providerOrganizationName || '';
  }

  getCaseTimeline(): CaseTimelineItem[] {
    const visits: CaseTimelineItem[] = this.caseVisits.map(visit => ({
      id: visit.id,
      type: 'visit',
      title: visit.serviceTypeName || 'Client assistance visit',
      description: visit.nextAction && visit.nextAction !== 'None'
        ? `Next action: ${this.formatReadable(visit.nextAction)}`
        : visit.location || 'Assistance recorded',
      actor: visit.personName,
      status: visit.status,
      date: new Date(visit.visitDate)
    }));

    const activities: CaseTimelineItem[] = this.activityLog.map(activity => ({
      id: activity.id,
      type: this.isAchievementActivity(activity.activityType) ? 'achievement' : 'action',
      title: activity.title || this.formatReadable(activity.activityType),
      description: activity.outcome || activity.description || 'Action recorded',
      actor: activity.performedByName || activity.activityBy || 'Staff member',
      status: activity.status,
      date: new Date(activity.activityDate)
    }));

    const serviceReferrals: CaseTimelineItem[] = this.serviceReferrals.map((referral: any) => ({
      id: referral.id,
      type: 'service-referral',
      title: `Service referral: ${referral.serviceName}`,
      description: referral.completedDate
        ? `Completed on ${this.formatDate(referral.completedDate)}`
        : (referral.outcome || referral.reason || 'Service referral recorded'),
      actor: this.caseDetail.primaryWorkerName || 'Staff member',
      status: referral.status,
      date: new Date(referral.referredDate)
    }));

    const internalReferrals: CaseTimelineItem[] = this.internalReferrals.map(referral => ({
      id: referral.id,
      type: 'internal-referral',
      title: `Internal referral: ${referral.serviceArea}`,
      description: referral.completionNotes || referral.instructions,
      actor: `${referral.fromUserName} to ${referral.toUserName}`,
      status: this.formatReadable(referral.status),
      date: new Date(referral.completedAt || referral.referredAt)
    }));

    const notes: CaseTimelineItem[] = this.caseNotes.map(note => ({
      id: note.id,
      type: 'note',
      title: note.title,
      description: note.isApproved ? 'Approved case note' : 'Case note recorded',
      actor: note.authorName,
      status: note.isApproved ? 'Approved' : 'Draft',
      date: new Date(note.createdAt)
    }));

    return [...visits, ...activities, ...serviceReferrals, ...internalReferrals, ...notes]
      .sort((a, b) => b.date.getTime() - a.date.getTime());
  }

  getTimelineTypeLabel(type: CaseTimelineItem['type']): string {
    const labels: Record<CaseTimelineItem['type'], string> = {
      visit: 'Visit',
      action: 'Action',
      achievement: 'Achievement',
      'service-referral': 'Service',
      'internal-referral': 'Internal Referral',
      note: 'Note'
    };
    return labels[type];
  }

  formatReadable(value: string | number): string {
    if (!value) return '';
    const enumLabels: Record<string, string> = {
      '1': 'Pending',
      '2': 'Accepted',
      '3': 'In Progress',
      '4': 'Completed',
      '5': 'Cancelled',
      '6': 'Referred On'
    };
    const text = enumLabels[String(value)] || String(value);
    return text.replace(/([A-Z])/g, ' $1').replace(/^./, c => c.toUpperCase()).trim();
  }

  private isAchievementActivity(activityType: string | number): boolean {
    return String(activityType) === 'Achievement' || Number(activityType) === 14;
  }

  getParticipantInitials(participant: CaseParticipantDto): string {
    const names = (participant.userName || participant.userEmail || '?').trim().split(/\s+/);
    return names.slice(0, 2).map(name => name.charAt(0).toUpperCase()).join('');
  }

  formatParticipantRole(role: string | number): string {
    const roleLabels: Record<string, string> = {
      '1': 'Creator',
      '2': 'Primary Staff Member',
      '3': 'Collaborator',
      '4': 'Referred Staff Member',
      '5': 'Supervisor'
    };
    return roleLabels[String(role)] || this.formatReadable(role);
  }

  getUserRoleLabel(role: string): string {
    return this.userService.getUserRoleLabel(role as any);
  }

  // =========================================================================
  // Print & Export
  // =========================================================================

  printCase(): void {
    window.print();
  }

  exportCase(): void {
    const exportData = {
      caseNumber: this.caseDetail.caseNumber,
      title: this.caseDetail.title,
      client: this.caseDetail.personFullName,
      status: this.caseDetail.status,
      priority: this.caseDetail.priority,
      primaryWorker: this.caseDetail.primaryWorkerName,
      openedDate: this.caseDetail.openedDate,
      closedDate: this.caseDetail.closedDate,
      summary: this.caseDetail.caseSummary,
      goals: this.getGoalsArray(),
      participants: this.caseParticipants,
      timeline: this.getCaseTimeline()
    };
    const blob = new Blob([JSON.stringify(exportData, null, 2)], { type: 'application/json' });
    const url = URL.createObjectURL(blob);
    const anchor = document.createElement('a');
    anchor.href = url;
    anchor.download = `${this.caseDetail.caseNumber || 'case'}-export.json`;
    anchor.click();
    URL.revokeObjectURL(url);
  }

  // =========================================================================
  // Additional UI Methods
  // =========================================================================

  toggleActionMenu(): void {
    this.showActionMenu = !this.showActionMenu;
  }

  duplicateCase(): void {
    if (this.caseId) {
      this.router.navigate(['/cases/create'], {
        queryParams: { duplicateFrom: this.caseId }
      });
    }
  }

  confirmCloseCase(): void {
    if (!this.closureReason?.trim()) {
      this.error = 'Please provide a reason for closing the case';
      return;
    }

    this.closeCase(this.closureReason, this.closureOutcome);
    this.showCloseCaseModal = false;
    this.closureReason = '';
    this.closureOutcome = '';
  }

  addNote(): void {
    if (this.caseId) {
      this.router.navigate(['/case-notes/create'], {
        queryParams: { caseId: this.caseId }
      });
    }
  }

  uploadDocument(): void {
    if (this.caseId) {
      this.router.navigate(['/documents/upload'], {
        queryParams: { caseId: this.caseId }
      });
    }
  }

  createAssessment(): void {
    if (this.caseId) {
      this.router.navigate(['/assessments/create'], {
        queryParams: { caseId: this.caseId }
      });
    }
  }

  getDocumentIcon(fileName: string): string {
    const extension = fileName.split('.').pop()?.toLowerCase();
    const iconMap: { [key: string]: string } = {
      'pdf': 'icon-file-pdf',
      'doc': 'icon-file-word',
      'docx': 'icon-file-word',
      'xls': 'icon-file-excel',
      'xlsx': 'icon-file-excel',
      'jpg': 'icon-file-image',
      'jpeg': 'icon-file-image',
      'png': 'icon-file-image',
      'gif': 'icon-file-image',
      'txt': 'icon-file-text',
      'zip': 'icon-file-archive',
      'rar': 'icon-file-archive'
    };
    return iconMap[extension || ''] || 'icon-file';
  }

  formatFileSize(bytes: number): string {
    if (bytes === 0) return '0 Bytes';
    const k = 1024;
    const sizes = ['Bytes', 'KB', 'MB', 'GB'];
    const i = Math.floor(Math.log(bytes) / Math.log(k));
    return Math.round(bytes / Math.pow(k, i) * 100) / 100 + ' ' + sizes[i];
  }

  downloadDocument(docId: string): void {
    const doc = this.documents.find(d => d.id === docId);
    this.caseDocumentService.downloadDocument(docId)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: blob => {
          const url = URL.createObjectURL(blob);
          const anchor = document.createElement('a');
          anchor.href = url;
          anchor.download = doc?.documentName || 'case-document';
          anchor.click();
          URL.revokeObjectURL(url);
        },
        error: error => this.error = error?.message || 'Failed to download document'
      });
  }

  deleteDocument(docId: string): void {
    const doc = this.documents.find(d => d.id === docId);
    this.documentPendingDelete = doc || { id: docId, documentName: 'this document' };
    this.showDeleteDocumentModal = true;
  }

  cancelDeleteDocument(): void {
    this.showDeleteDocumentModal = false;
    this.documentPendingDelete = null;
  }

  confirmDeleteDocument(): void {
    if (!this.documentPendingDelete?.id) return;

    this.caseDocumentService.deleteCaseDocument(this.documentPendingDelete.id)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: () => {
          this.cancelDeleteDocument();
          this.loadDocuments();
          this.loadCase();
        },
        error: error => this.error = error?.message || 'Failed to delete document'
      });
  }
}
