import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, Router } from '@angular/router';
import {
  ServiceService,
  ServiceDto
} from '../../../service/service/service.service';
import { ServiceCategoryService, ServiceCategoryDto } from '../../../service/service/service-category.service';
import { AuthService } from '../../../service/auth.service';

@Component({
  selector: 'app-service-detail',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './service-detail.component.html',
  styleUrl: './service-detail.component.css'
})
export class ServiceDetailComponent implements OnInit {
  service: ServiceDto | null = null;
  category: ServiceCategoryDto | null = null;
  loading = false;
  error = '';

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private serviceService: ServiceService,
    private serviceCategoryService: ServiceCategoryService,
    private authService: AuthService
  ) {}

  ngOnInit() {
    const serviceId = this.route.snapshot.paramMap.get('id');
    if (serviceId) {
      this.loadService(serviceId);
    } else {
      this.error = 'Invalid service ID';
    }
  }

  loadService(serviceId: string) {
    this.loading = true;
    this.error = '';

    this.serviceService.getServiceById(serviceId).subscribe({
      next: (service) => {
        this.service = service;
        this.loading = false;

        // Load category if available
        if (service.categoryId) {
          this.loadCategory(service.categoryId);
        }
      },
      error: (error) => {
        this.error = error.message || 'Failed to load service';
        this.loading = false;
        console.error('Error loading service:', error);
      }
    });
  }

  loadCategory(categoryId: string) {
    this.serviceCategoryService.getCategoryById(categoryId).subscribe({
      next: (category) => {
        this.category = category;
      },
      error: (error) => {
        console.error('Error loading category:', error);
      }
    });
  }

  // Navigation methods
  onBack() {
    this.router.navigate(['/services']);
  }

  onEdit() {
    if (this.service) {
      this.router.navigate(['/services', this.service.id, 'edit']);
    }
  }

  onDelete() {
    if (!this.service) return;

    if (confirm(`Are you sure you want to delete the service "${this.service.name}"?`)) {
      this.serviceService.deleteService(this.service.id).subscribe({
        next: () => {
          this.router.navigate(['/services']);
        },
        error: (error) => {
          alert(error.message || 'Failed to delete service');
        }
      });
    }
  }

  onCreateReferral() {
    if (this.service) {
      this.router.navigate(['/service-referrals/create'], {
        queryParams: { serviceId: this.service.id }
      });
    }
  }

  // Permission checks
  canEditService(): boolean {
    const user = this.authService.getCurrentUser();
    return user?.role === 'SuperAdmin' || user?.role === 'OrganizationAdmin';
  }

  canDeleteService(): boolean {
    const user = this.authService.getCurrentUser();
    return user?.role === 'SuperAdmin';
  }

  canCreateReferral(): boolean {
    const user = this.authService.getCurrentUser();
    return user?.role === 'SuperAdmin' || user?.role === 'OrganizationAdmin' ||
           user?.role === 'SocialWorker' || user?.role === 'CaseManager' ||
           user?.role === 'ServiceCoordinator';
  }

  // Utility methods
  getServiceColorClass(): string {
    return 'bg-primary';
  }

  getProvinceLabel(province: string): string {
    const provinceMap: { [key: string]: string } = {
      'EC': 'Eastern Cape',
      'FS': 'Free State',
      'GP': 'Gauteng',
      'KZN': 'KwaZulu-Natal',
      'LP': 'Limpopo',
      'MP': 'Mpumalanga',
      'NC': 'Northern Cape',
      'NW': 'North West',
      'WC': 'Western Cape'
    };
    return provinceMap[province] || province;
  }

  getCapacityStatus(): string {
    if (!this.service || !this.service.capacity) return 'No capacity limit';
    const available = this.service.capacity - (this.service.currentWaitingList || 0);
    if (available <= 0) return 'Full - No spaces available';
    if (available === 1) return '1 space available';
    return `${available} spaces available`;
  }

  getCapacityColorClass(): string {
    if (!this.service || !this.service.capacity) return 'text-gray-500';
    const available = this.service.capacity - (this.service.currentWaitingList || 0);
    const percentage = (available / this.service.capacity) * 100;

    if (percentage <= 0) return 'text-red-500';
    if (percentage <= 25) return 'text-orange-500';
    if (percentage <= 50) return 'text-yellow-500';
    return 'text-green-500';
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
