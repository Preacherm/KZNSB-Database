import { Component, OnInit, OnDestroy } from '@angular/core';
import { FormBuilder, FormGroup, FormArray, Validators, AbstractControl, AsyncValidatorFn, ValidationErrors } from '@angular/forms';
import { Router, ActivatedRoute } from '@angular/router';
import { Subject, takeUntil, Observable, of } from 'rxjs';
import { map, catchError, debounceTime, first, switchMap } from 'rxjs/operators';
import {
  PersonService,
  PersonDto,
  CreatePersonRequest,
  UpdatePersonRequest,
  CreateDisabilityProfileRequest,
  DisabilityType,
  DisabilitySeverity,
  Province,
  Race,
  Qualification
} from '../../../service/person/person.service';
import { AuthService } from '../../../service/auth.service';
import { UserService, UserDto } from '../../../service/user/user.service';
import { HasUnsavedChanges } from '../../../core/guards/unsaved-changes.guard';

@Component({
  selector: 'app-person-form',
  templateUrl: './person-form.component.html',
  styleUrls: ['./person-form.component.scss']
})
export class PersonFormComponent implements OnInit, OnDestroy, HasUnsavedChanges {
  private destroy$ = new Subject<void>();
  private formSubmitted = false;

  // Form and state
  personForm!: FormGroup;
  isEditMode = false;
  personId: string | null = null;
  loading = false;
  saving = false;
  error: string | null = null;
  
  // Current step for multi-step form
  currentStep = 1;
  totalSteps = 3;
  
  // Worker assignment
  workers: UserDto[] = [];
  isAdmin = false;

  // Dropdown options
  titleOptions = this.personService.getTitles();
  raceOptions = this.personService.getRaces();
  qualificationOptions = this.personService.getQualifications();
  provinceOptions = this.personService.getProvinces();
  disabilityTypeOptions = this.personService.getDisabilityTypes();
  disabilitySeverityOptions = this.personService.getDisabilitySeverities();
  genderOptions = this.personService.getGenderOptions();
  
  // Validation messages
  validationMessages: { [key: string]: { [key: string]: string } } = {
    firstName: {
      required: 'First name is required',
      maxlength: 'First name cannot exceed 50 characters'
    },
    lastName: {
      required: 'Last name is required',
      maxlength: 'Last name cannot exceed 50 characters'
    },
    email: {
      email: 'Please enter a valid email address'
    },
    idNumber: {
      required: 'ID number is required',
      pattern: 'Please enter a valid 13-digit South African ID number',
      duplicateIdNumber: 'This ID number is already registered in the system'
    },
    phone: {
      required: 'Contact number is required',
      pattern: 'Please enter a valid phone number'
    },
    district: {
      required: 'District is required'
    },
    municipality: {
      required: 'Municipality is required'
    },
    dateOfBirth: {
      invalidDate: 'Please enter a valid date of birth'
    }
  };

  constructor(
    private fb: FormBuilder,
    private personService: PersonService,
    private authService: AuthService,
    private userService: UserService,
    private router: Router,
    private route: ActivatedRoute
  ) {
    this.isAdmin = this.authService.hasAnyRole(['SuperAdmin', 'OrganizationAdmin']);
    this.initializeForm();
  }

  ngOnInit(): void {
    if (this.isAdmin) {
      this.loadWorkers();
    }

    this.route.params.pipe(takeUntil(this.destroy$)).subscribe(params => {
      if (params['id']) {
        this.isEditMode = true;
        this.personId = params['id'];
        this.loadPerson();
      }
    });
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  private loadWorkers(): void {
    const orgId = this.authService.getUserOrganizationId();
    this.userService.searchUsers({ organizationId: orgId, pageSize: 100 })
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: (result) => {
          this.workers = result.items;
        },
        error: (err) => console.error('Error loading workers:', err)
      });
  }

  private initializeForm(): void {
    this.personForm = this.fb.group({
      // Personal Information
      firstName: ['', [Validators.required, Validators.maxLength(50)]],
      lastName: ['', [Validators.required, Validators.maxLength(50)]],
      title: [''],
      idNumber: ['', [Validators.required, this.southAfricanIdValidator()], [this.idNumberDuplicateValidator()]],
      dateOfBirth: [''],
      gender: [''],
      race: [''],

      // Contact Information
      phone: ['', [Validators.required, this.phoneValidator()]],
      email: ['', [Validators.email]],

      // Address Information
      address: [''],
      province: [''],
      district: ['', [Validators.required]],
      municipality: ['', [Validators.required]],
      ward: [''],
      
      // Emergency Contact
      emergencyContact: this.fb.group({
        name: [''],
        relationship: [''],
        phone: [''],
        email: ['']
      }),
      
      // Education
      highestQualification: [''],
      
      // Consent
      consentDataSharing: [false],

      // Worker assignment (admin only)
      assignedWorkerId: [''],

      // Disability Profiles
      disabilityProfiles: this.fb.array([])
    });
  }

  // Load existing person for editing
  private loadPerson(): void {
    if (!this.personId) return;
    
    this.loading = true;
    this.error = null;

    this.personService.getPersonById(this.personId)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: (person) => {
          this.populateForm(person);
          this.loading = false;
        },
        error: (error) => {
          this.error = error.message;
          this.loading = false;
          console.error('Error loading person:', error);
        }
      });
  }

  private populateForm(person: PersonDto): void {
    // Parse emergency contact from dictionary if it exists
    const emergencyContact = person.emergencyContact ? {
      name: person.emergencyContact['name'] || '',
      relationship: person.emergencyContact['relationship'] || '',
      phone: person.emergencyContact['phone'] || '',
      email: person.emergencyContact['email'] || ''
    } : {
      name: '',
      relationship: '',
      phone: '',
      email: ''
    };

    this.personForm.patchValue({
      firstName: person.firstName,
      lastName: person.lastName,
      title: person.title,
      idNumber: person.idNumber,
      dateOfBirth: person.dateOfBirth ? new Date(person.dateOfBirth).toISOString().split('T')[0] : '',
      gender: person.gender,
      race: person.race,
      phone: person.phone,
      email: person.email,
      address: person.address,
      province: person.province,
      district: person.district,
      municipality: person.municipality,
      ward: person.ward,
      emergencyContact: emergencyContact,
      highestQualification: person.highestQualification,
      consentDataSharing: person.consentDataSharing,
      assignedWorkerId: person.assignedWorkerId || ''
    });

    // Populate disability profiles
    const profilesArray = this.disabilityProfiles;
    profilesArray.clear();
    
    person.disabilityProfiles.forEach(profile => {
      profilesArray.push(this.createDisabilityProfileGroup(profile));
    });

    // Add at least one empty profile if none exist
    if (profilesArray.length === 0) {
      this.addDisabilityProfile();
    }
  }

  // Form array getters
  get disabilityProfiles(): FormArray {
    return this.personForm.get('disabilityProfiles') as FormArray;
  }

  get emergencyContact(): FormGroup {
    return this.personForm.get('emergencyContact') as FormGroup;
  }

  // Create disability profile form group
  createDisabilityProfileGroup(profile?: any): FormGroup {
    return this.fb.group({
      id: [profile?.id || ''],
      disabilityType: [profile?.disabilityType || '', Validators.required],
      severity: [profile?.severity || ''],
      diagnosisDate: [profile?.diagnosisDate ? new Date(profile.diagnosisDate).toISOString().split('T')[0] : ''],
      diagnosedBy: [profile?.diagnosedBy || ''],
      description: [profile?.description || ''],
      functionalLimitations: [profile?.functionalLimitations?.join(', ') || ''],
      assistiveDevices: [profile?.assistiveDevices?.join(', ') || ''],
      isPrimary: [profile?.isPrimary || false]
    });
  }

  // Add new disability profile
  addDisabilityProfile(): void {
    this.disabilityProfiles.push(this.createDisabilityProfileGroup());
  }

  // Remove disability profile
  removeDisabilityProfile(index: number): void {
    if (this.disabilityProfiles.length > 1) {
      this.disabilityProfiles.removeAt(index);
    }
  }

  // Step navigation
  nextStep(): void {
    if (this.currentStep < this.totalSteps && this.isCurrentStepValid()) {
      this.currentStep++;
    }
  }

  previousStep(): void {
    if (this.currentStep > 1) {
      this.currentStep--;
    }
  }

  goToStep(step: number): void {
    if (step < 1 || step > this.totalSteps) return;
    // Allow going back freely, but only forward if all preceding steps are valid
    if (step > this.currentStep) {
      for (let s = this.currentStep; s < step; s++) {
        if (!this.isStepValid(s)) return;
      }
    }
    this.currentStep = step;
  }

  isCurrentStepValid(): boolean {
    return this.isStepValid(this.currentStep);
  }

  isStepValid(step: number): boolean {
    const v = (path: string) => this.personForm.get(path)?.valid ?? false;

    switch (step) {
      case 1: // Personal Information
        return v('firstName') && v('lastName') && v('idNumber') && v('email');
      case 2: // Contact & Address
        return v('phone') && v('district') && v('municipality');
      case 3: // Disability & Consent
        return (this.disabilityProfiles?.valid ?? false);
      default:
        return true;
    }
  }

  // Form submission
  onSubmit(): void {
    if (this.personForm.invalid) {
      this.markAllFieldsAsTouched();
      this.error = 'Please correct the errors below';
      return;
    }

    this.saving = true;
    this.error = null;

    const formValue = this.personForm.value;
    
    if (this.isEditMode && this.personId) {
      this.updatePerson(formValue);
    } else {
      this.createPerson(formValue);
    }
  }

  private createPerson(formValue: any): void {
    const request: CreatePersonRequest = this.buildCreatePersonRequest(formValue);

    this.personService.createPerson(request)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: (person) => {
          this.saving = false;
          this.formSubmitted = true;
          this.router.navigate(['/persons'], {
            queryParams: { created: 'true' }
          });
        },
        error: (error) => {
          this.error = error.message;
          this.saving = false;
          console.error('Error creating person:', error);
        }
      });
  }

  private updatePerson(formValue: any): void {
    if (!this.personId) return;

    const request: UpdatePersonRequest = this.buildUpdatePersonRequest(formValue);

    this.personService.updatePerson(this.personId, request)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: (person) => {
          this.saving = false;
          this.formSubmitted = true;
          this.router.navigate(['/persons', person.id], {
            queryParams: { updated: 'true' }
          });
        },
        error: (error) => {
          this.error = error.message;
          this.saving = false;
          console.error('Error updating person:', error);
        }
      });
  }

  // CREATE
  private trimValue(val: any): string {
    return typeof val === 'string' ? val.trim() : val;
  }

  private buildCreatePersonRequest(formValue: any): CreatePersonRequest {
    const emergencyContact: { [key: string]: string } = {};
    if (formValue.emergencyContact.name) emergencyContact['name'] = this.trimValue(formValue.emergencyContact.name);
    if (formValue.emergencyContact.relationship) emergencyContact['relationship'] = this.trimValue(formValue.emergencyContact.relationship);
    if (formValue.emergencyContact.phone) emergencyContact['phone'] = this.trimValue(formValue.emergencyContact.phone);
    if (formValue.emergencyContact.email) emergencyContact['email'] = this.trimValue(formValue.emergencyContact.email);

    // disability profiles
    const disabilityProfiles: CreateDisabilityProfileRequest[] = Array.isArray(formValue.disabilityProfiles)
      ? formValue.disabilityProfiles.map((p: any) => ({
          disabilityType: p.disabilityType,
          severity: p.severity,
          diagnosisDate: p.diagnosisDate ? new Date(p.diagnosisDate) : undefined,
          diagnosedBy: this.trimValue(p.diagnosedBy) || undefined,
          description: this.trimValue(p.description) || undefined,
          functionalLimitations: p.functionalLimitations
            ? p.functionalLimitations.split(',').map((x: string) => x.trim()).filter(Boolean)
            : undefined,
          assistiveDevices: p.assistiveDevices
            ? p.assistiveDevices.split(',').map((x: string) => x.trim()).filter(Boolean)
            : undefined,
          isPrimary: !!p.isPrimary
        }))
      : [];

    return {
      firstName: this.trimValue(formValue.firstName),
      lastName: this.trimValue(formValue.lastName),
      title: formValue.title || undefined,
      idNumber: this.trimValue(formValue.idNumber)?.replace(/\s/g, '') || undefined,
      dateOfBirth: formValue.dateOfBirth ? new Date(formValue.dateOfBirth) : undefined,
      gender: formValue.gender || undefined,
      race: formValue.race || undefined,
      phone: this.trimValue(formValue.phone) || undefined,
      email: this.trimValue(formValue.email)?.toLowerCase() || undefined,
      address: this.trimValue(formValue.address) || undefined,
      province: formValue.province || undefined,
      district: this.trimValue(formValue.district) || undefined,
      municipality: this.trimValue(formValue.municipality) || undefined,
      ward: this.trimValue(formValue.ward) || undefined,
      emergencyContact: Object.keys(emergencyContact).length ? emergencyContact : undefined,
      highestQualification: formValue.highestQualification || undefined,
      consentDataSharing: !!formValue.consentDataSharing,      // required on CREATE
      assignedWorkerId: formValue.assignedWorkerId || undefined,
      disabilityProfiles: disabilityProfiles.length ? disabilityProfiles : undefined
    };
  }

  // UPDATE - FIXED: Sends values instead of undefined, includes disability profiles
  private buildUpdatePersonRequest(formValue: any): UpdatePersonRequest {
    const ecSrc = formValue.emergencyContact ?? {};
    const emergencyContact =
      ecSrc && Object.keys(ecSrc).some(k => !!ecSrc[k]) ? ecSrc : undefined;

    // Process disability profiles for update
    const disabilityProfiles: CreateDisabilityProfileRequest[] = Array.isArray(formValue.disabilityProfiles)
      ? formValue.disabilityProfiles.map((p: any) => ({
          disabilityType: p.disabilityType,
          severity: p.severity,
          diagnosisDate: p.diagnosisDate ? new Date(p.diagnosisDate) : undefined,
          diagnosedBy: p.diagnosedBy || undefined,
          description: p.description || undefined,
          functionalLimitations: p.functionalLimitations
            ? p.functionalLimitations.split(',').map((x: string) => x.trim()).filter(Boolean)
            : undefined,
          assistiveDevices: p.assistiveDevices
            ? p.assistiveDevices.split(',').map((x: string) => x.trim()).filter(Boolean)
            : undefined,
          isPrimary: !!p.isPrimary
        }))
      : [];

    return {
      firstName: this.trimValue(formValue.firstName) || undefined,
      lastName: this.trimValue(formValue.lastName) || undefined,
      title: formValue.title || '',
      idNumber: this.trimValue(formValue.idNumber)?.replace(/\s/g, '') || '',
      dateOfBirth: formValue.dateOfBirth ? new Date(formValue.dateOfBirth) : undefined,
      gender: formValue.gender || '',
      race: formValue.race || '',
      phone: this.trimValue(formValue.phone) || '',
      email: this.trimValue(formValue.email)?.toLowerCase() || '',
      address: this.trimValue(formValue.address) || '',
      province: formValue.province || '',
      district: this.trimValue(formValue.district) || '',
      municipality: this.trimValue(formValue.municipality) || '',
      ward: this.trimValue(formValue.ward) || '',
      emergencyContact,
      highestQualification: formValue.highestQualification || '',
      assignedWorkerId: formValue.assignedWorkerId || undefined,
      disabilityProfiles: disabilityProfiles.length ? disabilityProfiles : undefined
    };
  }

  // Validation helpers
  private markAllFieldsAsTouched(): void {
    Object.keys(this.personForm.controls).forEach(key => {
      const control = this.personForm.get(key);
      if (control) {
        control.markAsTouched();
        if (control instanceof FormGroup) {
          this.markFormGroupTouched(control);
        } else if (control instanceof FormArray) {
          control.controls.forEach(arrayControl => {
            if (arrayControl instanceof FormGroup) {
              this.markFormGroupTouched(arrayControl);
            }
          });
        }
      }
    });
  }

  private markFormGroupTouched(formGroup: FormGroup): void {
    Object.keys(formGroup.controls).forEach(key => {
      const control = formGroup.get(key);
      if (control) {
        control.markAsTouched();
      }
    });
  }

  // Custom validators
  private southAfricanIdValidator() {
    return (control: AbstractControl): { [key: string]: any } | null => {
      if (!control.value) return null;
      
      const idRegex = /^[0-9]{13}$/;
      if (!idRegex.test(control.value)) {
        return { pattern: true };
      }
      
      return null;
    };
  }

  private idNumberDuplicateValidator(): AsyncValidatorFn {
    return (control: AbstractControl): Observable<ValidationErrors | null> => {
      if (!control.value || control.value.length !== 13) {
        return of(null);
      }
      return of(control.value).pipe(
        debounceTime(500),
        switchMap(idNumber =>
          this.personService.checkIdNumberExists(idNumber, this.personId || undefined).pipe(
            map(result => result.exists ? { duplicateIdNumber: true } : null),
            catchError(() => of(null))
          )
        ),
        first()
      );
    };
  }

  private phoneValidator() {
    return (control: AbstractControl): { [key: string]: any } | null => {
      if (!control.value) return null;
      
      const phoneRegex = /^(\+27|0)[0-9]{9}$/;
      if (!phoneRegex.test(control.value.replace(/\s/g, ''))) {
        return { pattern: true };
      }
      
      return null;
    };
  }

  // Get validation errors for the current step only
  getCurrentStepErrors(): string[] {
    const errors: string[] = [];
    const check = (fieldName: string) => {
      const field = this.personForm.get(fieldName);
      if (field && field.invalid && (field.dirty || field.touched)) {
        const msg = this.getFieldError(fieldName);
        if (msg) errors.push(msg);
      }
    };

    switch (this.currentStep) {
      case 1:
        check('firstName');
        check('lastName');
        check('email');
        check('idNumber');
        break;
      case 2:
        check('phone');
        check('district');
        check('municipality');
        break;
      case 3:
        if (this.disabilityProfiles.invalid && this.disabilityProfiles.touched) {
          errors.push('Please complete all required disability profile fields');
        }
        break;
    }
    return errors;
  }

  // Field validation helpers
  isFieldInvalid(fieldName: string): boolean {
    const field = this.personForm.get(fieldName);
    return !!(field && field.invalid && (field.dirty || field.touched));
  }

  isFieldValid(fieldName: string): boolean {
    const field = this.personForm.get(fieldName);
    return !!(field && field.valid && (field.dirty || field.touched));
  }

  getFieldError(fieldName: string): string {
    const field = this.personForm.get(fieldName);
    if (field && field.errors && (field.dirty || field.touched)) {
      const errors = field.errors;
      const fieldMessages = this.validationMessages[fieldName];
      
      if (fieldMessages) {
        for (const errorType in errors) {
          if (fieldMessages[errorType]) {
            return fieldMessages[errorType];
          }
        }
      }
      
      // Fallback error messages
      if (errors['required']) return `${fieldName} is required`;
      if (errors['email']) return 'Please enter a valid email';
      if (errors['pattern']) return 'Please enter a valid format';
      if (errors['maxlength']) return `${fieldName} is too long`;
    }
    
    return '';
  }

  // Navigation
  cancel(): void {
    if (this.isEditMode && this.personId) {
      this.router.navigate(['/persons', this.personId]);
    } else {
      this.router.navigate(['/persons']);
    }
  }

  // Utility methods
  calculateAge(dateOfBirth: string): number | null {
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

  onDateOfBirthChange(e: Event): void {
    const value = (e.target as HTMLInputElement).value;
    const age = this.calculateAge(value);
  } // end onDateOfBirthChange()

  // Auto-generate ID number validation
  validateIdNumber(idNumber: string): boolean {
    if (!idNumber || idNumber.length !== 13) return false;
    
    // Basic South African ID validation
    const dateOfBirth = idNumber.substring(0, 6);
    const year = parseInt(dateOfBirth.substring(0, 2));
    const month = parseInt(dateOfBirth.substring(2, 4));
    const day = parseInt(dateOfBirth.substring(4, 6));
    
    // Validate date components
    if (month < 1 || month > 12) return false;
    if (day < 1 || day > 31) return false;
    
    return true;
  }

  // Extract date of birth from ID number
  extractDateFromId(idNumber: string): string | null {
    if (!this.validateIdNumber(idNumber)) return null;
    
    const dateStr = idNumber.substring(0, 6);
    const year = parseInt(dateStr.substring(0, 2));
    const month = parseInt(dateStr.substring(2, 4));
    const day = parseInt(dateStr.substring(4, 6));
    
    // Determine century (assuming people are not older than 100)
    const currentYear = new Date().getFullYear();
    const century = year > (currentYear % 100) ? 1900 : 2000;
    const fullYear = century + year;
    
    return `${fullYear}-${month.toString().padStart(2, '0')}-${day.toString().padStart(2, '0')}`;
  }

  hasUnsavedChanges(): boolean {
    return this.personForm?.dirty && !this.formSubmitted;
  }

  onIdNumberChange(): void {
    let idNumber = this.personForm.get('idNumber')?.value;
    if (idNumber) {
      // Strip all spaces from pasted values
      const cleaned = idNumber.replace(/\s/g, '');
      if (cleaned !== idNumber) {
        this.personForm.get('idNumber')?.setValue(cleaned, { emitEvent: false });
        idNumber = cleaned;
      }
    }
    if (idNumber && this.validateIdNumber(idNumber)) {
      const dateOfBirth = this.extractDateFromId(idNumber);
      if (dateOfBirth) {
        this.personForm.patchValue({ dateOfBirth });
      }
      // Extract gender: 7th digit (index 6), 0-4 = Female, 5-9 = Male
      const genderDigit = parseInt(idNumber.charAt(6), 10);
      const gender = genderDigit >= 5 ? 'Male' : 'Female';
      this.personForm.patchValue({ gender });
    }
  }
}