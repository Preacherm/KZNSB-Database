import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule, ReactiveFormsModule, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { DomSanitizer, SafeHtml } from '@angular/platform-browser';
import { VisitService, QuickVisitRequest, QuickVisitResultDto } from '../../../service/visit/visit.service';
import { ServiceService, ServiceDto } from '../../../service/service/service.service';
import { PersonService, PersonLookupDto } from '../../../service/person/person.service';
import { CaseWorkflowService, CreateInternalReferralRequest, InternalCaseReferralDto } from '../../../service/case/case-workflow.service';
import { UserDto, UserService } from '../../../service/user/user.service';
import { HasUnsavedChanges } from '../../../core/guards/unsaved-changes.guard';

@Component({
    selector: 'app-quick-visit-wizard',
    standalone: true,
    imports: [CommonModule, FormsModule, ReactiveFormsModule],
    templateUrl: './quick-visit-wizard.component.html'
})
export class QuickVisitWizardComponent implements OnInit, HasUnsavedChanges {
    currentStep = 1;
    totalSteps = 4;
    isSubmitting = false;
    submitError = '';
    submitSuccess = false;
    result: QuickVisitResultDto | null = null;
    internalReferral: InternalCaseReferralDto | null = null;
    internalReferralError = '';

    // Form
    visitForm!: FormGroup;

    // Data
    services: ServiceDto[] = [];
    users: UserDto[] = [];
    usersLoadError = '';
    personResults: PersonLookupDto[] = [];
    searchTerm = '';
    isSearching = false;
    selectedPerson: PersonLookupDto | null = null;
    isNewPerson = false;

    // Next action options
    nextActions = [
        { value: 'None', label: 'No further action needed' },
        { value: 'ReferToSpecialist', label: 'Refer to specialist' },
        { value: 'ReferToStaffMember', label: 'Refer to staff member' },
        { value: 'ScheduleFollowUp', label: 'Schedule follow-up visit' },
        { value: 'ProvideAssistiveDevice', label: 'Provide assistive device' }
    ];

    constructor(
        private fb: FormBuilder,
        private router: Router,
        private sanitizer: DomSanitizer,
        private visitService: VisitService,
        private serviceService: ServiceService,
        private personService: PersonService,
        private caseWorkflowService: CaseWorkflowService,
        private userService: UserService
    ) {}

    ngOnInit(): void {
        this.initForm();
        this.loadServices();
        this.loadUsers();
    }

    initForm(): void {
        const today = new Date().toISOString().split('T')[0];
        this.visitForm = this.fb.group({
            // Step 1: Client
            isNewPerson: [false],
            personId: [''],
            firstName: [''],
            lastName: [''],
            phone: [''],
            email: [''],
            idNumber: [''],

            // Step 2: Service
            serviceId: ['', Validators.required],
            serviceTypeId: ['', Validators.required],
            visitDate: [today, Validators.required],
            location: [''],

            // Step 3: Assessment
            assessmentNotes: [''],
            results: [''],
            nextAction: ['None'],
            referralNotes: [''],
            followUpDate: [''],
            internalReferralUserId: [''],
            internalReferralServiceArea: [''],
            internalReferralInstructions: [''],
            internalReferralDueDate: ['']
        });
    }

    loadServices(): void {
        this.serviceService.searchServices({ page: 1, pageSize: 1000, isActive: true }).subscribe({
            next: (result) => {
                this.services = result.items;
            },
            error: (err) => console.error('Error loading services:', err)
        });
    }

    loadUsers(): void {
        this.usersLoadError = '';
        this.userService.searchUsers({ page: 1, pageSize: 100, isActive: true }).subscribe({
            next: result => {
                this.users = result.items;
                if (!this.users.length) {
                    this.usersLoadError = 'No active staff members were found for your organization.';
                }
            },
            error: (err) => {
                this.users = [];
                this.usersLoadError = err?.message || 'Staff members could not be loaded.';
            }
        });
    }

    // =========================================================================
    // Step 1: Client search
    // =========================================================================

    searchClients(): void {
        if (!this.searchTerm || this.searchTerm.trim().length < 2) {
            this.personResults = [];
            return;
        }
        this.isSearching = true;
        this.personService.lookupPersons(this.searchTerm.trim()).subscribe({
            next: (results) => {
                this.personResults = results;
                this.isSearching = false;
            },
            error: () => {
                this.personResults = [];
                this.isSearching = false;
            }
        });
    }

    selectPerson(person: PersonLookupDto): void {
        this.selectedPerson = person;
        this.isNewPerson = false;
        this.visitForm.patchValue({
            isNewPerson: false,
            personId: person.id
        });
        this.personResults = [];
        this.searchTerm = '';
    }

    clearSelectedPerson(): void {
        this.selectedPerson = null;
        this.visitForm.patchValue({
            personId: '',
            isNewPerson: false
        });
    }

    switchToNewPerson(): void {
        this.isNewPerson = true;
        this.selectedPerson = null;
        this.personResults = [];
        this.searchTerm = '';
        this.visitForm.patchValue({
            isNewPerson: true,
            personId: ''
        });
    }

    switchToExistingPerson(): void {
        this.isNewPerson = false;
        this.visitForm.patchValue({
            isNewPerson: false,
            firstName: '',
            lastName: '',
            phone: '',
            email: '',
            idNumber: ''
        });
    }

    // =========================================================================
    // Step Navigation
    // =========================================================================

    canProceedToStep(step: number): boolean {
        switch (step) {
            case 2:
                if (this.isNewPerson) {
                    return !!(this.visitForm.get('firstName')?.value?.trim() &&
                              this.visitForm.get('lastName')?.value?.trim());
                }
                return !!this.selectedPerson;
            case 3:
                return !!this.visitForm.get('serviceId')?.value;
            case 4:
                if (this.isStaffReferralSelected()) {
                    return !!(
                        this.visitForm.get('internalReferralUserId')?.value &&
                        this.visitForm.get('internalReferralInstructions')?.value?.trim()
                    );
                }
                return true;
            default:
                return true;
        }
    }

    nextStep(): void {
        if (this.currentStep < this.totalSteps && this.canProceedToStep(this.currentStep + 1)) {
            this.currentStep++;
        }
    }

    prevStep(): void {
        if (this.currentStep > 1) {
            this.currentStep--;
        }
    }

    goToStep(step: number): void {
        if (step <= this.currentStep || this.canProceedToStep(step)) {
            this.currentStep = step;
        }
    }

    // =========================================================================
    // Submit
    // =========================================================================

    getServiceTypeIcon(iconName: string | undefined): SafeHtml {
        const icons: Record<string, string> = {
            'school': '<svg xmlns="http://www.w3.org/2000/svg" class="w-7 h-7" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="1.5"><path stroke-linecap="round" stroke-linejoin="round" d="M4.26 10.147a60.438 60.438 0 0 0-.491 6.347A48.62 48.62 0 0 1 12 20.904a48.62 48.62 0 0 1 8.232-4.41 60.46 60.46 0 0 0-.491-6.347m-15.482 0a50.636 50.636 0 0 0-2.658-.813A59.906 59.906 0 0 1 12 3.493a59.903 59.903 0 0 1 10.399 5.84c-.896.248-1.783.52-2.658.814m-15.482 0A50.717 50.717 0 0 1 12 13.489a50.702 50.702 0 0 1 7.74-3.342M6.75 15a.75.75 0 1 0 0-1.5.75.75 0 0 0 0 1.5Zm0 0v-3.675A55.378 55.378 0 0 1 12 8.443m-7.007 11.55A5.981 5.981 0 0 0 6.75 15.75v-1.5" /></svg>',
            'people': '<svg xmlns="http://www.w3.org/2000/svg" class="w-7 h-7" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="1.5"><path stroke-linecap="round" stroke-linejoin="round" d="M18 18.72a9.094 9.094 0 0 0 3.741-.479 3 3 0 0 0-4.682-2.72m.94 3.198.001.031c0 .225-.012.447-.037.666A11.944 11.944 0 0 1 12 21c-2.17 0-4.207-.576-5.963-1.584A6.062 6.062 0 0 1 6 18.719m12 0a5.971 5.971 0 0 0-.941-3.197m0 0A5.995 5.995 0 0 0 12 12.75a5.995 5.995 0 0 0-5.058 2.772m0 0a3 3 0 0 0-4.681 2.72 8.986 8.986 0 0 0 3.74.477m.94-3.197a5.971 5.971 0 0 0-.94 3.197M15 6.75a3 3 0 1 1-6 0 3 3 0 0 1 6 0Zm6 3a2.25 2.25 0 1 1-4.5 0 2.25 2.25 0 0 1 4.5 0Zm-13.5 0a2.25 2.25 0 1 1-4.5 0 2.25 2.25 0 0 1 4.5 0Z" /></svg>',
            'heart-pulse': '<svg xmlns="http://www.w3.org/2000/svg" class="w-7 h-7" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="1.5"><path stroke-linecap="round" stroke-linejoin="round" d="M21 8.25c0-2.485-2.099-4.5-4.688-4.5-1.935 0-3.597 1.126-4.312 2.733-.715-1.607-2.377-2.733-4.313-2.733C5.1 3.75 3 5.765 3 8.25c0 7.22 9 12 9 12s9-4.78 9-12Z" /><path stroke-linecap="round" stroke-linejoin="round" d="M3.5 12h3l1.5-3 3 6 1.5-3h3" /></svg>',
            'house': '<svg xmlns="http://www.w3.org/2000/svg" class="w-7 h-7" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="1.5"><path stroke-linecap="round" stroke-linejoin="round" d="m2.25 12 8.954-8.955c.44-.439 1.152-.439 1.591 0L21.75 12M4.5 9.75v10.125c0 .621.504 1.125 1.125 1.125H9.75v-4.875c0-.621.504-1.125 1.125-1.125h2.25c.621 0 1.125.504 1.125 1.125V21h4.125c.621 0 1.125-.504 1.125-1.125V9.75M8.25 21h8.25" /></svg>',
            'book': '<svg xmlns="http://www.w3.org/2000/svg" class="w-7 h-7" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="1.5"><path stroke-linecap="round" stroke-linejoin="round" d="M12 6.042A8.967 8.967 0 0 0 6 3.75c-1.052 0-2.062.18-3 .512v14.25A8.987 8.987 0 0 1 6 18c2.305 0 4.408.867 6 2.292m0-14.25a8.966 8.966 0 0 1 6-2.292c1.052 0 2.062.18 3 .512v14.25A8.987 8.987 0 0 0 18 18a8.967 8.967 0 0 0-6 2.292m0-14.25v14.25" /></svg>',
            'briefcase': '<svg xmlns="http://www.w3.org/2000/svg" class="w-7 h-7" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="1.5"><path stroke-linecap="round" stroke-linejoin="round" d="M20.25 14.15v4.25c0 1.094-.787 2.036-1.872 2.18-2.087.277-4.216.42-6.378.42s-4.291-.143-6.378-.42c-1.085-.144-1.872-1.086-1.872-2.18v-4.25m16.5 0a2.18 2.18 0 0 0 .75-1.661V8.706c0-1.081-.768-2.015-1.837-2.175a48.114 48.114 0 0 0-3.413-.387m4.5 8.006c-.194.165-.42.295-.673.38A23.978 23.978 0 0 1 12 15.75c-2.648 0-5.195-.429-7.577-1.22a2.016 2.016 0 0 1-.673-.38m0 0A2.18 2.18 0 0 1 3 12.489V8.706c0-1.081.768-2.015 1.837-2.175a48.111 48.111 0 0 1 3.413-.387m7.5 0V5.25A2.25 2.25 0 0 0 13.5 3h-3a2.25 2.25 0 0 0-2.25 2.25v.894m7.5 0a48.667 48.667 0 0 0-7.5 0" /></svg>',
        };
        const fallback = '<svg xmlns="http://www.w3.org/2000/svg" class="w-7 h-7" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="1.5"><path stroke-linecap="round" stroke-linejoin="round" d="M9.568 3H5.25A2.25 2.25 0 0 0 3 5.25v4.318c0 .597.237 1.17.659 1.591l9.581 9.581c.699.699 1.78.872 2.607.33a18.095 18.095 0 0 0 5.223-5.223c.542-.827.369-1.908-.33-2.607L11.16 3.66A2.25 2.25 0 0 0 9.568 3Z" /><path stroke-linecap="round" stroke-linejoin="round" d="M6 6h.008v.008H6V6Z" /></svg>';
        return this.sanitizer.bypassSecurityTrustHtml(icons[iconName || ''] || fallback);
    }

    getSelectedServiceTypeName(): string {
        const id = this.visitForm.get('serviceTypeId')?.value;
        const selectedService = this.getSelectedService();
        return selectedService?.serviceTypeName || selectedService?.categoryName || id || 'Not selected';
    }

    getSelectedServiceName(): string {
        return this.getSelectedService()?.name || 'Not selected';
    }

    getSelectedService(): ServiceDto | undefined {
        const id = this.visitForm.get('serviceId')?.value;
        return this.services.find(service => service.id === id);
    }

    selectService(service: ServiceDto): void {
        this.visitForm.patchValue({
            serviceId: service.id,
            serviceTypeId: service.serviceTypeId || ''
        });
    }

    getSelectedNextActionLabel(): string {
        const value = this.visitForm.get('nextAction')?.value;
        return this.nextActions.find(a => a.value === value)?.label || 'None';
    }

    isStaffReferralSelected(): boolean {
        return this.visitForm.get('nextAction')?.value === 'ReferToStaffMember';
    }

    getUserRoleLabel(role: string): string {
        return this.userService.getUserRoleLabel(role as any);
    }

    getClientDisplayName(): string {
        if (this.selectedPerson) {
            return this.selectedPerson.fullName;
        }
        if (this.isNewPerson) {
            const fn = this.visitForm.get('firstName')?.value || '';
            const ln = this.visitForm.get('lastName')?.value || '';
            return `${fn} ${ln} (New)`;
        }
        return 'Not selected';
    }

    submit(): void {
        if (this.isSubmitting) return;

        this.isSubmitting = true;
        this.submitError = '';
        this.internalReferral = null;
        this.internalReferralError = '';

        const formValue = this.visitForm.value;

        const request: QuickVisitRequest = {
            isNewPerson: this.isNewPerson,
            personId: this.isNewPerson ? undefined : formValue.personId,
            firstName: this.isNewPerson ? formValue.firstName?.trim() : undefined,
            lastName: this.isNewPerson ? formValue.lastName?.trim() : undefined,
            phone: this.isNewPerson ? formValue.phone?.trim() : undefined,
            email: this.isNewPerson ? formValue.email?.trim() : undefined,
            idNumber: this.isNewPerson ? formValue.idNumber?.trim() : undefined,
            serviceId: formValue.serviceId,
            serviceTypeId: formValue.serviceTypeId,
            visitDate: new Date(formValue.visitDate).toISOString(),
            location: formValue.location?.trim() || undefined,
            assessmentNotes: formValue.assessmentNotes?.trim() || undefined,
            results: formValue.results?.trim() || undefined,
            nextAction: formValue.nextAction || 'None',
            referralNotes: formValue.referralNotes?.trim() || undefined,
            followUpDate: formValue.followUpDate ? new Date(formValue.followUpDate).toISOString() : undefined
        };

        this.visitService.quickCreate(request).subscribe({
            next: (result) => {
                if (this.isStaffReferralSelected()) {
                    const referralRequest = this.buildInternalReferralRequest(result);
                    this.caseWorkflowService.createInternalReferral(result.caseId, referralRequest).subscribe({
                        next: referral => {
                            this.internalReferral = referral;
                            this.result = result;
                            this.submitSuccess = true;
                            this.isSubmitting = false;
                        },
                        error: err => {
                            this.result = result;
                            this.internalReferralError = err.message || 'Assistance was recorded, but the staff referral notification could not be created.';
                            this.submitSuccess = true;
                            this.isSubmitting = false;
                        }
                    });
                    return;
                }

                this.result = result;
                this.submitSuccess = true;
                this.isSubmitting = false;
            },
            error: (err) => {
                this.submitError = err.message || 'An error occurred while creating the visit';
                this.isSubmitting = false;
            }
        });
    }

    private buildInternalReferralRequest(result: QuickVisitResultDto): CreateInternalReferralRequest {
        const formValue = this.visitForm.value;
        const serviceArea = formValue.internalReferralServiceArea?.trim() ||
            this.getSelectedServiceName() ||
            'Client assistance';
        const instructions = formValue.internalReferralInstructions?.trim() ||
            formValue.referralNotes?.trim() ||
            formValue.results?.trim() ||
            `Please assist with case ${result.caseNumber}.`;

        return {
            toUserId: formValue.internalReferralUserId,
            serviceArea,
            instructions,
            dueDate: formValue.internalReferralDueDate
                ? new Date(formValue.internalReferralDueDate).toISOString()
                : undefined
        };
    }

    // =========================================================================
    // Navigation after success
    // =========================================================================

    hasUnsavedChanges(): boolean {
        return this.visitForm?.dirty && !this.submitSuccess;
    }

    viewVisit(): void {
        if (this.result) {
            this.router.navigate(['/visits', this.result.visit.id]);
        }
    }

    viewClient(): void {
        if (this.result) {
            this.router.navigate(['/persons', this.result.personId]);
        }
    }

    viewCase(): void {
        if (this.result) {
            this.router.navigate(['/cases', this.result.caseId]);
        }
    }

    createAnother(): void {
        this.submitSuccess = false;
        this.result = null;
        this.internalReferral = null;
        this.internalReferralError = '';
        this.currentStep = 1;
        this.selectedPerson = null;
        this.isNewPerson = false;
        this.searchTerm = '';
        this.personResults = [];
        this.initForm();
    }

    goToVisitsList(): void {
        this.router.navigate(['/visits']);
    }
}
