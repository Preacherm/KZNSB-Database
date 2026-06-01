import { Component, OnDestroy, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { Subject, takeUntil, debounceTime, distinctUntilChanged } from 'rxjs';
import {
  CaseService,
  CaseDto,
  CreateCaseRequest,
  UpdateCaseRequest,
  Guid
} from '../../../service/case/case.service';
import {
  PersonService,
  PersonLookupDto,
  PersonDto
} from '../../../service/person/person.service';
import { AuthService } from '../../../service/auth.service';
import { UserService } from '../../../service/user/user.service';
import { HasUnsavedChanges } from '../../../core/guards/unsaved-changes.guard';

interface LookupWorker {
  id: Guid;
  name: string;
  email: string;
}

@Component({
  selector: 'app-case-form',
  templateUrl: './case-form.component.html',
  styleUrls: ['./case-form.component.scss']
})
export class CaseFormComponent implements OnInit, OnDestroy, HasUnsavedChanges {
  caseForm!: FormGroup;

  isEditMode = false;
  isLoading = true;
  isSubmitting = false;
  private formSubmitted = false;

  caseId: Guid | null = null;

  // template vars
  chartDataSource?: string;
  duplicateCaseModal = false;
  duplicateCaseTitle = '';

  // ============================================================================
  // PERSON SEARCH - CORRECTED IMPLEMENTATION
  // ============================================================================
  personSearchTerm = '';
  personSearchResults: PersonLookupDto[] = [];
  persons: PersonLookupDto[] = []; // Fallback list (optional)
  person: PersonLookupDto | null = null;
  personSearchError = '';
  isSearchingPersons = false;

  // Debounce subject for person search
  private personSearch$ = new Subject<string>();

  // staff members
  workers: LookupWorker[] = [];
  currentUser: any; // Store current logged-in user

  // goals
  goals: string[] = [];
  goalInput = '';

  // messages
  successMessage = '';
  errorMessage = '';

  // dropdowns
  caseStatuses = [
    { value: 'Open', label: 'Open' },
    { value: 'InProgress', label: 'In Progress' },
    { value: 'OnHold', label: 'On Hold' },
    { value: 'Closed', label: 'Closed' },
    { value: 'Transferred', label: 'Transferred' }
  ];
  priorities = [
    { value: 'Low', label: 'Low' },
    { value: 'Medium', label: 'Medium' },
    { value: 'High', label: 'High' }
  ];

  private destroy$ = new Subject<void>();

  constructor(
    private fb: FormBuilder,
    private route: ActivatedRoute,
    private router: Router,
    private caseService: CaseService,
    private personService: PersonService,
    private authService: AuthService,
    private userService: UserService
  ) {}

  ngOnInit(): void {
    this.buildForm();

    // Setup debounced person search
    this.setupPersonSearchDebounce();

    // route mode
    this.caseId = this.route.snapshot.paramMap.get('id') as Guid | null;
    this.isEditMode = !!this.caseId;

    // Get current logged-in user
    this.currentUser = this.authService.getCurrentUser();

    // preload data in parallel
    this.loadWorkers();
    this.loadInitialPersons();

    if (this.isEditMode && this.caseId) {
      this.loadCaseForEdit(this.caseId);
    } else {
      // Set defaults in create mode
      this.caseForm.patchValue({
        status: 'Open',
        priority: 'Medium',
        openedDate: new Date().toISOString().substring(0, 10)
      });

      // AUTO-POPULATE PRIMARY WORKER with logged-in user
      this.setCurrentUserAsPrimaryWorker();

      // Auto-select person if personId is provided in query params
      const personId = this.route.snapshot.queryParamMap.get('personId');
      if (personId) {
        this.loadPersonById(personId);
      }

      this.isLoading = false;
    }
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  // ============================================================================
  // AUTO-POPULATE CURRENT USER AS PRIMARY WORKER
  // ============================================================================
  
  /**
   * Sets the current logged-in user as the primary staff member
   * This is called during form initialization in create mode
   */
  private setCurrentUserAsPrimaryWorker(): void {
    if (!this.currentUser || !this.currentUser.id) {
      console.warn('No current user available to set as primary staff member');
      return;
    }

    // Check if current user exists in staff list
    const currentUserWorker = this.workers.find(w => w.id === this.currentUser.id);
    
    if (currentUserWorker) {
      // Set the current user as primary staff member
      this.caseForm.get('primaryWorkerId')?.setValue(currentUserWorker.id);
      console.log(`Primary worker set to: ${currentUserWorker.name}`);
    } else {
      console.warn('Current user not found in staff list');
      // You can add the current user to the staff list if needed
      this.addCurrentUserToWorkersList();
    }
  }

  /**
   * Adds current logged-in user to the staff list if not already present
   */
  private addCurrentUserToWorkersList(): void {
    if (!this.currentUser) return;

    const userExists = this.workers.some(w => w.id === this.currentUser.id);
    
    if (!userExists) {
      const currentUserWorker: LookupWorker = {
        id: this.currentUser.id,
        name: `${this.currentUser.firstName} ${this.currentUser.lastName}`,
        email: this.currentUser.email
      };
      
      // Add to beginning of staff list for visibility
      this.workers.unshift(currentUserWorker);
      
      // Now set as primary staff member
      this.caseForm.get('primaryWorkerId')?.setValue(currentUserWorker.id);
      console.log(`Added and set current user as primary staff member: ${currentUserWorker.name}`);
    }
  }

  // ============================================================================
  // FORM BUILDING & HYDRATION
  // ============================================================================

  private buildForm(): void {
    this.caseForm = this.fb.group({
      personId: ['', [Validators.required]],
      title: ['', [Validators.required, Validators.maxLength(200)]],
      description: [''],
      caseSummary: [''],
      status: ['', Validators.required],
      priority: ['', Validators.required],
      openedDate: [{ value: new Date().toISOString().substring(0, 10), disabled: true }],
      estimatedCompletionDate: [''],
      primaryWorkerId: ['', Validators.required],
      notes: ['']
    });
  }

  private hydrateFormFromDto(dto: CaseDto): void {
    // Normalize goals from various formats
    const rawGoals: unknown = (dto as any).goals;
    const normalizedGoals: string[] =
      Array.isArray(rawGoals)
        ? (rawGoals as string[]).map((s: string) => s.trim()).filter(Boolean)
        : typeof rawGoals === 'string'
          ? rawGoals.split(',').map((s: string) => s.trim()).filter(Boolean)
          : [];

    this.goals = normalizedGoals;

    // Set person info
    this.person = {
      id: dto.personId,
      fullName: dto.personFullName || 'Selected client'
    } as PersonLookupDto;

    // Patch form values
    this.caseForm.patchValue({
      personId: dto.personId,
      title: dto.title,
      description: dto.description ?? '',
      caseSummary: dto.caseSummary ?? '',
      status: dto.status,
      priority: dto.priority,
      openedDate: dto.openedDate ? dto.openedDate.substring(0, 10) : '',
      estimatedCompletionDate: dto.estimatedCompletionDate 
        ? dto.estimatedCompletionDate.substring(0, 10) 
        : '',
      primaryWorkerId: dto.primaryWorkerId,
      notes: dto.notes ?? ''
    });

    // Disable person field in edit mode
    this.caseForm.get('personId')?.disable();
  }

  // ============================================================================
  // TEMPLATE BINDINGS & GETTERS
  // ============================================================================

  getFormTitle(): string {
    return this.isEditMode ? 'Edit Case' : 'Create New Case';
  }

  getFormSubtitle(): string {
    return this.isEditMode 
      ? 'Update case details and save changes' 
      : 'Capture a new case for a client';
  }

  isFieldInvalid(ctrl: string): boolean {
    const c = this.caseForm.get(ctrl);
    return !!c && c.invalid && (c.dirty || c.touched);
  }

  getFieldError(ctrl: string): string {
    const c = this.caseForm.get(ctrl);
    if (!c) return '';
    if (c.errors?.['required']) return 'This field is required';
    if (c.errors?.['maxlength']) return 'Too long';
    return 'Invalid value';
  }

  canSubmit(): boolean {
    return this.caseForm.valid && !this.isSubmitting;
  }

  getPersonDisplay(): string {
    if (!this.person) return '';
    const parts = [this.person.fullName, this.person.idNumber, this.person.province]
      .filter(Boolean);
    return parts.join(' • ');
  }

  // ============================================================================
  // PERSON SEARCH & SELECTION - CORRECTED
  // ============================================================================

  /**
   * Sets up debouncing for person search to reduce API calls
   */
  private setupPersonSearchDebounce(): void {
    this.personSearch$
      .pipe(
        debounceTime(300), // Wait 300ms after user stops typing
        distinctUntilChanged(), // Only emit if value changed
        takeUntil(this.destroy$)
      )
      .subscribe(term => {
        this.performPersonSearch(term);
      });
  }

  /**
   * Called when user types in the person search input
   * Emits to debounced subject
   */
  searchPersons(term: string): void {
    this.personSearchTerm = term;
    this.personSearchError = '';
    
    // Clear results if term is too short
    if (!term || term.trim().length < 2) {
      this.personSearchResults = [];
      return;
    }

    // Emit to debounced search subject
    this.personSearch$.next(term);
  }

  /**
   * Performs the actual API call to search for persons
   * Called by debounced subject after 300ms of inactivity
   */
  private performPersonSearch(term: string): void {
    if (!term || term.trim().length < 2) {
      this.personSearchResults = [];
      return;
    }

    this.isSearchingPersons = true;
    this.personSearchError = '';

    // CALL: PersonService.lookupPersons(term)
    // This calls: GET /api/persons/lookup?term={term}
    this.personService.lookupPersons(term)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: (results: PersonLookupDto[]) => {
          this.personSearchResults = results;
          this.isSearchingPersons = false;
        },
        error: (err) => {
          console.error('Person search error:', err);
          this.personSearchError = err?.message 
            || 'Failed to search persons. Please try again.';
          this.personSearchResults = [];
          this.isSearchingPersons = false;
        }
      });
  }

  /**
   * Called when user clicks on a search result
   * Populates the form with the selected person
   */
  selectPerson(person: PersonLookupDto): void {
    this.person = person;
    this.caseForm.get('personId')?.setValue(person.id);
    this.caseForm.get('personId')?.markAsDirty();
    this.caseForm.get('personId')?.markAsTouched();
    this.personSearchResults = [];
    this.personSearchTerm = '';
    this.personSearchError = '';
  }

  clearSelectedPerson(): void {
    this.person = null;
    this.personSearchTerm = '';
    this.personSearchResults = [];
    this.personSearchError = '';
    this.caseForm.get('personId')?.setValue('');
    this.caseForm.get('personId')?.markAsDirty();
    this.caseForm.get('personId')?.markAsTouched();
  }

  changeSelectedPerson(): void {
    this.clearSelectedPerson();
    setTimeout(() => document.getElementById('personSearch')?.focus());
  }

  // ============================================================================
  // GOALS MANAGEMENT
  // ============================================================================

  onGoalKeyPress(evt: KeyboardEvent): void {
    if (evt.key === 'Enter') {
      evt.preventDefault();
      this.addGoal();
    }
  }

  addGoal(): void {
    const g = (this.goalInput || '').trim();
    if (g) {
      this.goals.push(g);
      this.goalInput = '';
    }
  }

  removeGoal(i: number): void {
    this.goals.splice(i, 1);
  }

  // ============================================================================
  // ACTIONS
  // ============================================================================

  saveAsDraft(): void {
    // TODO: Implement draft saving if needed
    console.log('Save as draft - not yet implemented');
  }

  hasUnsavedChanges(): boolean {
    return this.caseForm?.dirty && !this.formSubmitted;
  }

  cancel(): void {
    this.router.navigate(['/cases']);
  }

  submitForm(): void {
    if (!this.canSubmit()) {
      return;
    }

    this.isSubmitting = true;
    this.successMessage = '';
    this.errorMessage = '';

    if (this.isEditMode && this.caseId) {
      // UPDATE existing case
      const payload: UpdateCaseRequest = this.buildUpdatePayload();
      this.caseService.updateCase(this.caseId, payload)
        .pipe(takeUntil(this.destroy$))
        .subscribe({
          next: (dto: CaseDto) => {
            this.successMessage = 'Case updated successfully';
            this.isSubmitting = false;
            this.formSubmitted = true;
            this.hydrateFormFromDto(dto);
            setTimeout(() => {
              this.router.navigate(['/cases', dto.id]);
            }, 1500);
          },
          error: (err) => {
            console.error('Update error:', err);
            this.errorMessage = 'Failed to update case';
            this.isSubmitting = false;
          }
        });
    } else {
      // CREATE new case
      const payload: CreateCaseRequest = this.buildCreatePayload();
      this.caseService.createCase(payload)
        .pipe(takeUntil(this.destroy$))
        .subscribe({
          next: (dto: CaseDto) => {
            this.successMessage = 'Case created successfully';
            this.isSubmitting = false;
            this.formSubmitted = true;
            setTimeout(() => {
              this.router.navigate(['/cases']);
            }, 1500);
          },
          error: (err) => {
            console.error('Create error:', err);
            this.errorMessage = 'Failed to create case';
            this.isSubmitting = false;
          }
        });
    }
  }

  // ============================================================================
  // PAYLOAD BUILDERS
  // ============================================================================

  private buildCreatePayload(): CreateCaseRequest {
    const v = this.caseForm.getRawValue();
    return {
      personId: v.personId,
      title: (v.title ?? '').trim(),
      description: (v.description ?? '').trim() || undefined,
      caseSummary: (v.caseSummary ?? '').trim() || undefined,
      status: v.status,
      priority: v.priority,
      estimatedCompletionDate: v.estimatedCompletionDate
        ? new Date(v.estimatedCompletionDate)
        : undefined,
      primaryWorkerId: v.primaryWorkerId,
      goals: this.goals.length ? [...this.goals] : undefined,
      notes: (v.notes ?? '').trim() || undefined
    };
  }

  private buildUpdatePayload(): UpdateCaseRequest {
    const v = this.caseForm.getRawValue();
    return {
      title: (v.title ?? '').trim() || undefined,
      description: (v.description ?? '').trim() || undefined,
      caseSummary: (v.caseSummary ?? '').trim() || undefined,
      status: v.status,
      priority: v.priority,
      estimatedCompletionDate: v.estimatedCompletionDate 
        ? this.toIsoDate(v.estimatedCompletionDate) 
        : undefined,
      primaryWorkerId: v.primaryWorkerId,
      goals: this.goals.length ? this.goals : [],
      notes: (v.notes ?? '').trim() || undefined
    };
  }

  private toIsoDate(yyyyMmDd: string): string {
    const d = new Date(yyyyMmDd);
    const pad = (n: number) => (n < 10 ? '0' + n : String(n));
    return `${d.getUTCFullYear()}-${pad(d.getUTCMonth() + 1)}-${pad(d.getUTCDate())}`;
  }

  // ============================================================================
  // DATA LOADING
  // ============================================================================

  /**
   * Load a specific person by ID (used when personId is passed via query params)
   */
  private loadPersonById(personId: string): void {
    this.personService.getPersonById(personId)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: (personDto: PersonDto) => {
          const person: PersonLookupDto = {
            id: personDto.id,
            fullName: personDto.fullName || `${personDto.firstName} ${personDto.lastName}`,
            idNumber: personDto.idNumber,
            province: personDto.province
          };
          this.selectPerson(person);
        },
        error: (err) => {
          console.error('Failed to load person by ID:', err);
          this.personSearchError = 'Failed to load the selected person.';
        }
      });
  }

  /**
   * Load initial person list (optional - used for fallback/empty dropdown)
   * If not needed, leave empty
   */
  private loadInitialPersons(): void {
    // Option 1: Leave empty - user must search to find persons
    this.persons = [];

    // Option 2: Load a limited set of recent/common persons
    // this.personService.searchPersons({ pageSize: 50, page: 1 })
    //   .pipe(takeUntil(this.destroy$))
    //   .subscribe({
    //     next: (result) => {
    //       this.persons = result.items.map(p => ({
    //         id: p.id,
    //         fullName: p.fullName,
    //         idNumber: p.idNumber,
    //         email: p.email,
    //         province: p.province
    //       }));
    //     },
    //     error: (err) => {
    //       console.error('Failed to load initial persons:', err);
    //       this.persons = [];
    //     }
    //   });
  }

  /**
   * Load case for edit mode
   * TODO: Verify the correct CaseService method name (getCaseById, getCase, etc.)
   */
  private loadCaseForEdit(caseId: Guid): void {
    this.caseService.getCaseById(caseId)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: (dto: CaseDto) => {
          this.hydrateFormFromDto(dto);
          this.isLoading = false;
        },
        error: (err: any) => {
          console.error('Failed to load case:', err);
          this.errorMessage = 'Failed to load case.';
          this.isLoading = false;
        }
      });
  }

  /**
   * Load case workers/staff
   */
  private loadWorkers(): void {
    this.userService.searchUsers({ page: 1, pageSize: 100, isActive: true })
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: result => {
          this.workers = result.items.map(user => ({
            id: user.id,
            name: `${user.firstName} ${user.lastName}`.trim() || user.email,
            email: user.email
          }));
          if (!this.isEditMode) {
            this.setCurrentUserAsPrimaryWorker();
          }
        },
        error: (err) => {
          console.error('Failed to load workers:', err);
          this.workers = [];
        }
      });
  }

  // ============================================================================
  // DUPLICATE MODAL
  // ============================================================================

  confirmDuplicate(): void {
    // TODO: Implement case duplication logic
    console.log('Duplicate case:', this.duplicateCaseTitle);
    this.duplicateCaseModal = false;
  }
}
