import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import {
  ServiceCategoryService,
  ServiceCategoryDto,
  CreateServiceCategoryDto,
  UpdateServiceCategoryDto
} from '../../../service/service/service-category.service';
import { ServiceTypeService, ServiceTypeDto } from '../../../service/service/service-type.service';
import { HasUnsavedChanges } from '../../../core/guards/unsaved-changes.guard';

@Component({
  selector: 'app-service-category-form',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterLink],
  templateUrl: './service-category-form.component.html',
  styleUrls: ['./service-category-form.component.css']
})
export class ServiceCategoryFormComponent implements OnInit, HasUnsavedChanges {
  categoryForm: FormGroup;
  loading = false;
  saving = false;
  private formSubmitted = false;
  error = '';
  isEditMode = false;
  categoryId: string | null = null;

  categories: ServiceCategoryDto[] = []; // For parent category dropdown
  serviceTypes: ServiceTypeDto[] = []; // For service type dropdown

  constructor(
    private formBuilder: FormBuilder,
    private route: ActivatedRoute,
    private router: Router,
    private serviceCategoryService: ServiceCategoryService,
    private serviceTypeService: ServiceTypeService
  ) {
    this.categoryForm = this.createForm();
  }

  ngOnInit() {
    this.loadCategories();
    this.loadServiceTypes();

    this.categoryId = this.route.snapshot.paramMap.get('id');
    if (this.categoryId) {
      this.isEditMode = true;
      this.loadCategory(this.categoryId);
    }
  }

  private createForm(): FormGroup {
    return this.formBuilder.group({
      name: ['', [Validators.required, Validators.maxLength(200)]],
      description: ['', Validators.maxLength(1000)],
      serviceTypeId: [''],
      parentCategoryId: [''],
      icon: ['', Validators.maxLength(10)],
      color: ['', Validators.maxLength(20)],
      displayOrder: [0, [Validators.min(0)]],
      isActive: [true]
    });
  }

  loadServiceTypes() {
    this.serviceTypeService.getAllServiceTypes().subscribe({
      next: (serviceTypes) => {
        this.serviceTypes = serviceTypes;
      },
      error: (error) => {
        console.error('Error loading service types:', error);
      }
    });
  }

  loadCategories() {
    this.serviceCategoryService.getAllCategories().subscribe({
      next: (categories) => {
        // Filter out the current category if editing (can't be its own parent)
        this.categories = this.categoryId
          ? categories.filter(c => c.id !== this.categoryId)
          : categories;
      },
      error: (error) => {
        console.error('Error loading categories:', error);
      }
    });
  }

  loadCategory(categoryId: string) {
    this.loading = true;
    this.error = '';

    this.serviceCategoryService.getCategoryById(categoryId).subscribe({
      next: (category) => {
        this.populateForm(category);
        this.loading = false;
      },
      error: (error) => {
        this.error = error.message || 'Failed to load category';
        this.loading = false;
        console.error('Error loading category:', error);
      }
    });
  }

  populateForm(category: ServiceCategoryDto) {
    this.categoryForm.patchValue({
      name: category.name,
      description: category.description || '',
      serviceTypeId: category.serviceTypeId || '',
      parentCategoryId: category.parentCategoryId || '',
      icon: category.icon || '',
      color: category.color || '',
      displayOrder: category.displayOrder,
      isActive: category.isActive
    });
  }

  onSubmit() {
    if (this.categoryForm.invalid) {
      this.markFormGroupTouched(this.categoryForm);
      return;
    }

    this.saving = true;
    this.error = '';

    const formValue = this.categoryForm.value;

    if (this.isEditMode && this.categoryId) {
      const updateRequest: UpdateServiceCategoryDto = {
        name: formValue.name,
        description: formValue.description || undefined,
        serviceTypeId: formValue.serviceTypeId || undefined,
        parentCategoryId: formValue.parentCategoryId || undefined,
        icon: formValue.icon || undefined,
        color: formValue.color || undefined,
        displayOrder: formValue.displayOrder,
        isActive: formValue.isActive
      };

      this.serviceCategoryService.updateCategory(this.categoryId, updateRequest).subscribe({
        next: () => {
          this.formSubmitted = true;
          this.router.navigate(['/services/categories']);
        },
        error: (error) => {
          this.error = error.message || 'Failed to update category';
          this.saving = false;
          console.error('Error updating category:', error);
        }
      });
    } else {
      const createRequest: CreateServiceCategoryDto = {
        name: formValue.name,
        description: formValue.description || undefined,
        serviceTypeId: formValue.serviceTypeId || undefined,
        parentCategoryId: formValue.parentCategoryId || undefined,
        icon: formValue.icon || undefined,
        color: formValue.color || undefined,
        displayOrder: formValue.displayOrder,
        isActive: formValue.isActive
      };

      this.serviceCategoryService.createCategory(createRequest).subscribe({
        next: () => {
          this.formSubmitted = true;
          this.router.navigate(['/services/categories']);
        },
        error: (error) => {
          this.error = error.message || 'Failed to create category';
          this.saving = false;
          console.error('Error creating category:', error);
        }
      });
    }
  }

  hasUnsavedChanges(): boolean {
    return this.categoryForm?.dirty && !this.formSubmitted;
  }

  onCancel() {
    this.router.navigate(['/services/categories']);
  }

  private markFormGroupTouched(formGroup: FormGroup) {
    Object.keys(formGroup.controls).forEach(key => {
      const control = formGroup.get(key);
      control?.markAsTouched();
    });
  }

  // Validation helpers
  isFieldInvalid(fieldName: string): boolean {
    const field = this.categoryForm.get(fieldName);
    return !!(field && field.invalid && (field.dirty || field.touched));
  }

  getFieldError(fieldName: string): string {
    const field = this.categoryForm.get(fieldName);
    if (field?.errors) {
      if (field.errors['required']) return 'This field is required';
      if (field.errors['maxLength']) return `Maximum ${field.errors['maxLength'].requiredLength} characters`;
      if (field.errors['min']) return `Minimum value is ${field.errors['min'].min}`;
    }
    return '';
  }
}
