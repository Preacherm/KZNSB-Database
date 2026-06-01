import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { VisitService, VisitSummaryDto, VisitSearchRequest, PagedResult } from '../../../service/visit/visit.service';

@Component({
    selector: 'app-visits-list',
    standalone: true,
    imports: [CommonModule, FormsModule],
    templateUrl: './visits-list.component.html'
})
export class VisitsListComponent implements OnInit {
    visits: VisitSummaryDto[] = [];
    totalCount = 0;
    currentPage = 1;
    pageSize = 20;
    totalPages = 0;
    isLoading = false;
    error = '';

    // Filters
    searchTerm = '';
    statusFilter = '';
    dateFrom = '';
    dateTo = '';
    showTodayOnly = true;

    statuses = [
        { value: '', label: 'All Statuses' },
        { value: 'Scheduled', label: 'Scheduled' },
        { value: 'InProgress', label: 'In Progress' },
        { value: 'Completed', label: 'Completed' },
        { value: 'Cancelled', label: 'Cancelled' }
    ];

    constructor(
        private router: Router,
        private visitService: VisitService
    ) {}

    ngOnInit(): void {
        this.loadVisits();
    }

    loadVisits(): void {
        this.isLoading = true;
        this.error = '';

        if (this.showTodayOnly) {
            this.visitService.getTodaysVisits().subscribe({
                next: (visits) => {
                    this.visits = visits;
                    this.totalCount = visits.length;
                    this.totalPages = 1;
                    this.isLoading = false;
                },
                error: (err) => {
                    this.error = err.message || 'Failed to load visits';
                    this.isLoading = false;
                }
            });
        } else {
            const request: VisitSearchRequest = {
                searchTerm: this.searchTerm || undefined,
                status: this.statusFilter || undefined,
                dateFrom: this.dateFrom || undefined,
                dateTo: this.dateTo || undefined,
                page: this.currentPage,
                pageSize: this.pageSize
            };

            this.visitService.searchVisits(request).subscribe({
                next: (result) => {
                    this.visits = result.items;
                    this.totalCount = result.totalCount;
                    this.totalPages = result.totalPages;
                    this.isLoading = false;
                },
                error: (err) => {
                    this.error = err.message || 'Failed to load visits';
                    this.isLoading = false;
                }
            });
        }
    }

    toggleTodayFilter(): void {
        this.showTodayOnly = !this.showTodayOnly;
        this.currentPage = 1;
        this.loadVisits();
    }

    applyFilters(): void {
        this.currentPage = 1;
        this.showTodayOnly = false;
        this.loadVisits();
    }

    clearFilters(): void {
        this.searchTerm = '';
        this.statusFilter = '';
        this.dateFrom = '';
        this.dateTo = '';
        this.showTodayOnly = true;
        this.currentPage = 1;
        this.loadVisits();
    }

    goToPage(page: number): void {
        if (page >= 1 && page <= this.totalPages) {
            this.currentPage = page;
            this.loadVisits();
        }
    }

    newVisit(): void {
        this.router.navigate(['/visits/new']);
    }

    viewVisit(id: string): void {
        this.router.navigate(['/visits', id]);
    }

    getStatusColor(status: string): string {
        return this.visitService.getStatusColor(status);
    }

    formatNextAction(action: string): string {
        return this.visitService.formatNextAction(action);
    }

    formatDate(dateStr: string): string {
        const date = new Date(dateStr);
        return date.toLocaleDateString('en-ZA', { day: '2-digit', month: 'short', year: 'numeric' });
    }

    formatTime(dateStr: string): string {
        const date = new Date(dateStr);
        return date.toLocaleTimeString('en-ZA', { hour: '2-digit', minute: '2-digit' });
    }
}
