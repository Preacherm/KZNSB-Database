import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router, RouterLink } from '@angular/router';
import { ServiceCategoryService, ServiceCategoryDto } from '../../../service/service/service-category.service';
import { AuthService } from '../../../service/auth.service';
import { ConfirmModalService } from '../../../shared/confirm-modal/confirm-modal.service';
import { IconModule } from '../../../shared/icon/icon.module';

@Component({
  selector: 'app-service-categories-list',
  standalone: true,
  imports: [CommonModule, RouterLink, IconModule],
  templateUrl: './service-categories-list.component.html',
  styleUrls: ['./service-categories-list.component.css']
})
export class ServiceCategoriesListComponent implements OnInit {
  categories: ServiceCategoryDto[] = [];
  loading = false;
  error = '';

  constructor(
    private serviceCategoryService: ServiceCategoryService,
    private authService: AuthService,
    private router: Router,
    private confirmModal: ConfirmModalService
  ) {}

  ngOnInit() {
    this.loadCategories();
  }

  loadCategories() {
    this.loading = true;
    this.error = '';

    this.serviceCategoryService.getAllCategories().subscribe({
      next: (categories) => {
        this.categories = categories;
        this.loading = false;
      },
      error: (error) => {
        this.error = error.message || 'Failed to load service categories';
        this.loading = false;
        console.error('Error loading categories:', error);
      }
    });
  }

  onCreateCategory() {
    this.router.navigate(['/services/categories/create']);
  }

  onEditCategory(category: ServiceCategoryDto, event: Event) {
    event.stopPropagation();
    this.router.navigate(['/services/categories', category.id, 'edit']);
  }

  async onDeleteCategory(category: ServiceCategoryDto, event: Event) {
    event.stopPropagation();

    const confirmed = await this.confirmModal.confirm({
      title: 'Delete Category',
      message: `Are you sure you want to delete "${category.name}"? This action cannot be undone.`,
      confirmText: 'Delete category',
      cancelText: 'Cancel',
      type: 'danger'
    });

    if (!confirmed) {
      return;
    }

    this.error = '';
    this.serviceCategoryService.deleteCategory(category.id).subscribe({
      next: () => {
        this.loadCategories(); // Reload the list
      },
      error: (error) => {
        this.error = error.message || 'Failed to delete category';
        console.error('Error deleting category:', error);
      }
    });
  }

  canCreateCategory(): boolean {
    return this.authService.hasAnyRole(['SuperAdmin', 'OrganizationAdmin']);
  }

  canEditCategory(): boolean {
    return this.authService.hasAnyRole(['SuperAdmin', 'OrganizationAdmin']);
  }

  canDeleteCategory(): boolean {
    return this.authService.hasAnyRole(['SuperAdmin', 'OrganizationAdmin']);
  }

  formatDate(date: Date | undefined): string {
    if (!date) return '-';
    return new Date(date).toLocaleDateString('en-ZA');
  }

  getStatusBadgeClass(isActive: boolean): string {
    return this.serviceCategoryService.getCategoryStatusBadgeClass(isActive);
  }
}
