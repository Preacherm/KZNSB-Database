import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, Router } from '@angular/router';
import { VisitService, VisitDto } from '../../../service/visit/visit.service';

@Component({
    selector: 'app-visit-detail',
    standalone: true,
    imports: [CommonModule],
    templateUrl: './visit-detail.component.html'
})
export class VisitDetailComponent implements OnInit {
    visit: VisitDto | null = null;
    isLoading = true;
    error = '';

    constructor(
        private route: ActivatedRoute,
        private router: Router,
        private visitService: VisitService
    ) {}

    ngOnInit(): void {
        const id = this.route.snapshot.paramMap.get('id');
        if (id) {
            this.loadVisit(id);
        }
    }

    loadVisit(id: string): void {
        this.isLoading = true;
        this.visitService.getVisitById(id).subscribe({
            next: (visit) => {
                this.visit = visit;
                this.isLoading = false;
            },
            error: (err) => {
                this.error = err.message || 'Failed to load visit';
                this.isLoading = false;
            }
        });
    }

    getStatusColor(status: string): string {
        return this.visitService.getStatusColor(status);
    }

    getNextActionColor(action: string): string {
        return this.visitService.getNextActionColor(action);
    }

    formatNextAction(action: string): string {
        return this.visitService.formatNextAction(action);
    }

    formatDate(dateStr: string): string {
        return new Date(dateStr).toLocaleDateString('en-ZA', { day: '2-digit', month: 'long', year: 'numeric' });
    }

    formatDateTime(dateStr: string): string {
        return new Date(dateStr).toLocaleString('en-ZA', { day: '2-digit', month: 'short', year: 'numeric', hour: '2-digit', minute: '2-digit' });
    }

    goToClient(): void {
        if (this.visit) this.router.navigate(['/persons', this.visit.personId]);
    }

    goToCase(): void {
        if (this.visit) this.router.navigate(['/cases', this.visit.caseId]);
    }

    goToTimeline(): void {
        if (this.visit) this.router.navigate(['/visits/person', this.visit.personId]);
    }

    goBack(): void {
        this.router.navigate(['/visits']);
    }
}
