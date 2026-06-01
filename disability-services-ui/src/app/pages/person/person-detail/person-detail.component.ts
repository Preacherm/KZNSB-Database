import { Component, OnInit, OnDestroy, ViewChild, ElementRef } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { Subject, takeUntil } from 'rxjs';
import { 
  PersonService, 
  PersonDto, 
  DisabilityProfileDto,
  CaseSummaryDto,
  GrantConsentRequest,
  RevokeConsentRequest, 
  DEFAULT_PERSON_DTO
} from '../../../service/person/person.service';
import {
  CaseService,
  CaseDto,
  PagedResult
} from '../../../service/case/case.service';
import { AuthService } from '../../../service/auth.service';

interface ActionButton {
  label: string;
  icon: string;
  action: () => void;
  class: string;
  permissions?: string[];
  disabled?: boolean;
}

interface ConsentModal {
  isOpen: boolean;
  type: 'grant' | 'revoke';
  data?: any;
}

@Component({
  selector: 'app-person-detail',
  templateUrl: './person-detail.component.html',
  styleUrls: ['./person-detail.component.scss']
})
export class PersonDetailComponent implements OnInit, OnDestroy {
  @ViewChild('revokeReasonTextarea') revokeReasonTextarea!: ElementRef<HTMLTextAreaElement>;
  
  private destroy$ = new Subject<void>();
  
  // Component state
  person: PersonDto = DEFAULT_PERSON_DTO;
  personId: string | null = null;
  loading = false;
  error: string | null = null;
  
  // =========================================================================
  // CASES STATE
  // =========================================================================
  cases: CaseDto[] = [];
  casesLoading = false;
  casesError: string | null = null;
  
  // Cases pagination
  currentCasePage = 1;
  casesPageSize = 10;
  totalCases = 0;
  totalCasePages = 0;
  
  // UI state
  activeTab = 'overview';
  consentModal: ConsentModal = { isOpen: false, type: 'grant' };
  
  // Current user for permissions
  currentUser: any;
  
  // Action buttons
  actionButtons: ActionButton[] = [];
  
  // Tabs configuration
  tabs = [
    { id: 'overview', label: 'Overview', icon: 'user' },
    { id: 'disability', label: 'Disability Profiles', icon: 'medical' },
    { id: 'cases', label: 'Cases', icon: 'folder' },
    { id: 'documents', label: 'Documents', icon: 'file' },
    { id: 'consent', label: 'Consent & Privacy', icon: 'shield' }
  ];

  get Math() {
    return Math;
  }

  constructor(
    private personService: PersonService,
    public caseService: CaseService,
    private authService: AuthService,
    private route: ActivatedRoute,
    private router: Router
  ) {
    this.currentUser = this.authService.getCurrentUser();
  }

  ngOnInit(): void {
    this.route.params.pipe(takeUntil(this.destroy$)).subscribe(params => {
      this.personId = params['id'];
      if (this.personId) {
        this.loadPerson();
      }
    });

    // Check for success messages from query params
    this.route.queryParams.pipe(takeUntil(this.destroy$)).subscribe(params => {
      if (params['created']) {
        console.log('Person created successfully');
      } else if (params['updated']) {
        console.log('Person updated successfully');
      }
    });
  }

  getPersonInitials(): string {
    const first = this.person?.firstName?.charAt(0) ?? '';
    const last = this.person?.lastName?.charAt(0) ?? '';
    return first + last;
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  // =========================================================================
  // PERSON LOADING
  // =========================================================================

  private loadPerson(): void {
    if (!this.personId) return;
    
    this.loading = true;
    this.error = null;

    this.personService.getPersonById(this.personId)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: (person) => {
          this.person = person;
          this.setupActionButtons();
          this.loading = false;
          
          // Load cases for this person
          this.loadCases();
        },
        error: (error) => {
          this.error = error.message;
          this.loading = false;
          console.error('Error loading person:', error);
        }
      });
  }

  // =========================================================================
  // CASES LOADING
  // =========================================================================

  /**
   * Load cases for the current person
   */
  private loadCases(): void {
    if (!this.personId) return;

    this.casesLoading = true;
    this.casesError = null;

    this.caseService.getCasesByPersonId(
      this.personId,
      this.currentCasePage,
      this.casesPageSize
    )
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: (result: PagedResult<CaseDto>) => {
          this.cases = result.items;
          this.totalCases = result.totalCount;
          this.totalCasePages = result.totalPages;
          this.currentCasePage = result.page;
          this.casesLoading = false;
        },
        error: (error) => {
          this.casesError = error?.message || 'Failed to load cases';
          this.casesLoading = false;
          console.error('Error loading cases:', error);
        }
      });
  }

  /**
   * Refresh cases list
   */
  refreshCases(): void {
    this.currentCasePage = 1;
    this.loadCases();
  }

  /**
   * Go to specific case page
   */
  goToCasePage(page: number): void {
    if (page < 1 || page > this.totalCasePages) return;
    this.currentCasePage = page;
    this.loadCases();
  }

  /**
   * Next page of cases
   */
  nextCasePage(): void {
    if (this.currentCasePage < this.totalCasePages) {
      this.goToCasePage(this.currentCasePage + 1);
    }
  }

  /**
   * Previous page of cases
   */
  previousCasePage(): void {
    if (this.currentCasePage > 1) {
      this.goToCasePage(this.currentCasePage - 1);
    }
  }

  /**
   * Get page numbers for pagination
   */
  getCasePageNumbers(): (number | string)[] {
    const pages: (number | string)[] = [];
    const maxPagesToShow = 5;
    let startPage = Math.max(1, this.currentCasePage - Math.floor(maxPagesToShow / 2));
    let endPage = Math.min(this.totalCasePages, startPage + maxPagesToShow - 1);

    if (endPage - startPage + 1 < maxPagesToShow) {
      startPage = Math.max(1, endPage - maxPagesToShow + 1);
    }

    if (startPage > 1) {
      pages.push(1);
      if (startPage > 2) {
        pages.push('...');
      }
    }

    for (let i = startPage; i <= endPage; i++) {
      pages.push(i);
    }

    if (endPage < this.totalCasePages) {
      if (endPage < this.totalCasePages - 1) {
        pages.push('...');
      }
      pages.push(this.totalCasePages);
    }

    return pages;
  }

  // =========================================================================
  // ACTION SETUP
  // =========================================================================

  private setupActionButtons(): void {
    if (!this.person) return;

    this.actionButtons = [
      {
        label: 'Edit Person',
        icon: 'edit',
        action: () => this.editPerson(),
        class: 'btn-primary',
        permissions: ['persons:edit']
      },
      {
        label: 'Create Case',
        icon: 'plus',
        action: () => this.createCase(),
        class: 'btn-success',
        permissions: ['cases:create']
      },
      {
        label: 'View Cases',
        icon: 'folder-open',
        action: () => this.viewAllCases(),
        class: 'btn-outline-primary',
        disabled: this.totalCases === 0
      },
      {
        label: 'Grant Consent',
        icon: 'shield-check',
        action: () => this.openGrantConsentModal(),
        class: 'btn-outline-success',
        permissions: ['consent:manage']
      },
      {
        label: 'Export Profile',
        icon: 'download',
        action: () => this.exportProfile(),
        class: 'btn-outline-secondary'
      }
    ];
  }

  // =========================================================================
  // TAB MANAGEMENT
  // =========================================================================

  setActiveTab(tabId: string): void {
    this.activeTab = tabId;
    
    // Load cases when switching to cases tab
    if (tabId === 'cases' && this.cases.length === 0 && !this.casesLoading) {
      this.loadCases();
    }
  }

  isActiveTab(tabId: string): boolean {
    return this.activeTab === tabId;
  }

  // =========================================================================
  // NAVIGATION ACTIONS
  // =========================================================================

  editPerson(): void {
    if (this.personId) {
      this.router.navigate(['/persons/register', this.personId]);
    }
  }

  createCase(): void {
    this.router.navigate(['/cases/create'], {
      queryParams: { personId: this.personId }
    });
  }

  viewCases(): void {
    this.router.navigate(['/cases'], {
      queryParams: { personId: this.personId }
    });
  }

  viewAllCases(): void {
    this.viewCases();
  }

  goBack(): void {
    this.router.navigate(['/persons']);
  }

  viewCaseDetail(caseId: string): void {
    this.router.navigate(['/cases', caseId]);
  }

  // =========================================================================
  // CONSENT MANAGEMENT
  // =========================================================================

  openGrantConsentModal(): void {
    this.consentModal = {
      isOpen: true,
      type: 'grant'
    };
  }

  openRevokeConsentModal(consentId: string): void {
    this.consentModal = {
      isOpen: true,
      type: 'revoke',
      data: { consentId }
    };
  }

  closeConsentModal(): void {
    this.consentModal = {
      isOpen: false,
      type: 'grant'
    };
  }

  handleConsentAction(): void {
    if (this.consentModal.type === 'grant') {
      this.grantConsent([]);
    } else {
      const reason = this.revokeReasonTextarea?.nativeElement?.value || '';
      this.revokeConsent(this.consentModal.data?.consentId || '', reason);
    }
  }

  grantConsent(permissions: any[]): void {
    if (!this.personId) return;

    const request: GrantConsentRequest = {
      permissions: permissions.map(p => ({
        userId: p.userId,
        organizationId: p.organizationId,
        permissionType: p.permissionType,
        dataCategories: p.dataCategories,
        expiryDate: p.expiryDate
      }))
    };

    this.personService.grantConsent(this.personId, request)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: () => {
          this.closeConsentModal();
          this.loadPerson();
          console.log('Consent granted successfully');
        },
        error: (error) => {
          console.error('Error granting consent:', error);
        }
      });
  }

  revokeConsent(consentId: string, reason: string): void {
    if (!this.personId) return;

    const request: RevokeConsentRequest = {
      consentId,
      reason
    };

    this.personService.revokeConsent(this.personId, request)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: () => {
          this.closeConsentModal();
          this.loadPerson();
          console.log('Consent revoked successfully');
        },
        error: (error) => {
          console.error('Error revoking consent:', error);
        }
      });
  }

  // =========================================================================
  // EXPORT & PRINT
  // =========================================================================

  exportProfile(): void {
    console.log('Exporting person profile...');
  }

  printProfile(): void {
    window.print();
  }

  // =========================================================================
  // PERMISSION CHECKS
  // =========================================================================

  hasPermission(permissions: string[]): boolean {
    if (!this.currentUser || !this.currentUser.role) {
      return false;
    }
    return true;
  }

  canEdit(): boolean {
    return this.hasPermission(['persons:edit']);
  }

  canDelete(): boolean {
    return this.hasPermission(['persons:delete']) && 
           ['SuperAdmin', 'OrganizationAdmin'].includes(this.currentUser?.role);
  }

  canManageConsent(): boolean {
    return this.hasPermission(['consent:manage']);
  }

  canCreateCase(): boolean {
    return this.hasPermission(['cases:create']);
  }

  // =========================================================================
  // FORMATTERS & UTILITIES
  // =========================================================================

  private provinceLabelMap: Record<string, string> = Object.fromEntries(
    this.personService.getProvinces().map(p => [p.value, p.label])
  );

  getProvinceLabel(province: string): string {
    return this.provinceLabelMap[province] || province;
  }

  formatDate(date: Date | string | undefined | null): string {
    if (!date) return 'N/A';
    return new Date(date).toLocaleDateString();
  }

  formatDateTime(date: Date | string | undefined | null): string {
    if (!date) return 'N/A';
    return new Date(date).toLocaleString();
  }

  calculateAge(dateOfBirth: Date | string | undefined | null): number | null {
    if (!dateOfBirth) return null;
    
    const today = new Date();
    const birthDate = new Date(dateOfBirth);
    let age = today.getFullYear() - birthDate.getFullYear();
    const monthDiff = today.getMonth() - birthDate.getMonth();
    
    if (monthDiff < 0 || (monthDiff === 0 && today.getDate() < birthDate.getDate())) {
      age--;
    }
    
    return age;
  }

  getStatusBadgeClass(isActive: boolean): string {
    return isActive ? 'badge-success' : 'badge-secondary';
  }

  getPriorityBadgeClass(priority: string): string {
    switch (priority?.toLowerCase()) {
      case 'high':
        return 'badge-danger';
      case 'medium':
        return 'badge-warning';
      case 'low':
        return 'badge-info';
      default:
        return 'badge-secondary';
    }
  }

  getDisabilityTypeColor(type: string): string {
    const colors: { [key: string]: string } = {
      'Physical': 'bg-blue-100 text-blue-800 dark:bg-blue-900 dark:text-blue-200',
      'Visual': 'bg-green-100 text-green-800 dark:bg-green-900 dark:text-green-200',
      'PartiallySighted': 'bg-teal-100 text-teal-800 dark:bg-teal-900 dark:text-teal-200',
      'Hearing': 'bg-yellow-100 text-yellow-800 dark:bg-yellow-900 dark:text-yellow-200',
      'Deaf': 'bg-yellow-100 text-yellow-800 dark:bg-yellow-900 dark:text-yellow-200',
      'Cognitive': 'bg-purple-100 text-purple-800 dark:bg-purple-900 dark:text-purple-200',
      'Intellectual': 'bg-pink-100 text-pink-800 dark:bg-pink-900 dark:text-pink-200',
      'IntellectualImpairment': 'bg-pink-100 text-pink-800 dark:bg-pink-900 dark:text-pink-200',
      'Mental': 'bg-red-100 text-red-800 dark:bg-red-900 dark:text-red-200',
      'Multiple': 'bg-indigo-100 text-indigo-800 dark:bg-indigo-900 dark:text-indigo-200',
      'PhysicallyDisabled': 'bg-blue-100 text-blue-800 dark:bg-blue-900 dark:text-blue-200',
      'Autism': 'bg-purple-100 text-purple-800 dark:bg-purple-900 dark:text-purple-200',
      'BlindAndDeaf': 'bg-indigo-100 text-indigo-800 dark:bg-indigo-900 dark:text-indigo-200',
      'Other': 'bg-gray-100 text-gray-800 dark:bg-gray-900 dark:text-gray-200'
    };
    return colors[type] || colors['Other'];
  }

  getDisabilityTypeLabel(type: string): string {
    return this.personService.getDisabilityTypeLabel(type);
  }

  getSeverityColor(severity: string): string {
    const colors: { [key: string]: string } = {
      'Mild': 'bg-green-100 text-green-800 dark:bg-green-900 dark:text-green-200',
      'Moderate': 'bg-yellow-100 text-yellow-800 dark:bg-yellow-900 dark:text-yellow-200',
      'Severe': 'bg-orange-100 text-orange-800 dark:bg-orange-900 dark:text-orange-200',
      'Profound': 'bg-red-100 text-red-800 dark:bg-red-900 dark:text-red-200'
    };
    return colors[severity] || colors['Moderate'];
  }

  getEmergencyContactValue(key: string): string {
    if (!this.person?.emergencyContact) return 'N/A';
    return this.person.emergencyContact[key] || 'N/A';
  }

  hasEmergencyContact(): boolean {
    if (!this.person?.emergencyContact) return false;
    return Object.keys(this.person.emergencyContact).some(key => 
      this.person!.emergencyContact![key]?.trim()
    );
  }

  getPrimaryDisability(): DisabilityProfileDto | null {
    if (!this.person?.disabilityProfiles) return null;
    return this.person.disabilityProfiles.find(profile => profile.isPrimary) || 
           this.person.disabilityProfiles[0] || null;
  }

  getSecondaryDisabilities(): DisabilityProfileDto[] {
    if (!this.person?.disabilityProfiles) return [];
    return this.person.disabilityProfiles.filter(profile => !profile.isPrimary);
  }

  /**
   * Get recent cases (displayed on Cases tab)
   */
  getRecentCases(limit: number = 5): CaseDto[] {
    return this.cases.slice(0, limit);
  }

  getCaseStatusColor(status: string): string {
    const colors: { [key: string]: string } = {
      'Open': 'bg-green-100 text-green-800 dark:bg-green-900 dark:text-green-200',
      'InProgress': 'bg-blue-100 text-blue-800 dark:bg-blue-900 dark:text-blue-200',
      'OnHold': 'bg-yellow-100 text-yellow-800 dark:bg-yellow-900 dark:text-yellow-200',
      'Closed': 'bg-gray-100 text-gray-800 dark:bg-gray-900 dark:text-gray-200',
      'Transferred': 'bg-purple-100 text-purple-800 dark:bg-purple-900 dark:text-purple-200'
    };
    return colors[status] || colors['Open'];
  }

  hasValidEmail(): boolean {
    const email = this.person?.email;
    if (!email) return false;
    const emailRegex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
    return emailRegex.test(email);
  }

  hasValidPhone(): boolean {
    const phone = this.person?.phone;
    if (!phone) return false;
    const phoneRegex = /^(\+27|0)[0-9]{9}$/;
    return phoneRegex.test(phone.replace(/\s/g, ''));
  }

  getFormattedAddress(): string {
    if (!this.person) return 'No address provided';
    
    const parts = [
      this.person.address,
      this.person.ward,
      this.person.municipality,
      this.person.district,
      this.person.province
    ].filter(part => part && part.trim());
    
    return parts.length > 0 ? parts.join(', ') : 'No address provided';
  }

  hasDataSharingConsent(): boolean {
    return this.person?.consentDataSharing || false;
  }

  getConsentStatusColor(): string {
    return this.hasDataSharingConsent() ? 
      'text-green-600 dark:text-green-400' : 
      'text-red-600 dark:text-red-400';
  }

  getConsentDate(): string {
    if (!this.person?.consentTimestamp) return 'N/A';
    return this.formatDateTime(this.person.consentTimestamp);
  }

  calculateProfileCompleteness(): number {
    if (!this.person) return 0;
    
    const fields = [
      this.person.firstName,
      this.person.lastName,
      this.person.idNumber,
      this.person.dateOfBirth,
      this.person.gender,
      this.person.title,
      this.person.race,
      this.person.highestQualification,
      this.person.phone,
      this.person.email,
      this.person.address,
      this.person.province,
      this.person.consentDataSharing
    ];
    
    const completedFields = fields.filter(field => 
      field !== null && field !== undefined && field !== ''
    ).length;
    
    const hasDisabilityProfile = this.person.disabilityProfiles.length > 0;
    const totalFields = fields.length + (hasDisabilityProfile ? 1 : 0);
    const totalCompleted = completedFields + (hasDisabilityProfile ? 1 : 0);
    
    return Math.round((totalCompleted / totalFields) * 100);
  }

  getCompletenessColor(percentage: number): string {
    if (percentage >= 80) return 'text-green-600 dark:text-green-400';
    if (percentage >= 60) return 'text-yellow-600 dark:text-yellow-400';
    return 'text-red-600 dark:text-red-400';
  }

  confirmDelete(): void {
    if (!this.person || !this.canDelete()) return;
    
    const confirmed = confirm(
      `Are you sure you want to delete ${this.person.fullName}? This action cannot be undone.`
    );
    
    if (confirmed) {
      this.deletePerson();
    }
  }

  private deletePerson(): void {
    if (!this.personId) return;
    
    this.personService.deletePerson(this.personId)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: () => {
          console.log('Person deleted successfully');
          this.router.navigate(['/persons'], {
            queryParams: { deleted: 'true' }
          });
        },
        error: (error) => {
          console.error('Error deleting person:', error);
          this.error = error.message;
        }
      });
  }
}
