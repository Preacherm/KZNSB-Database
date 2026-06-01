import { Component, OnInit, Input } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, Router } from '@angular/router';
import { VisitService, VisitSummaryDto } from '../../../service/visit/visit.service';

@Component({
    selector: 'app-client-timeline',
    standalone: true,
    imports: [CommonModule],
    templateUrl: './client-timeline.component.html'
})
export class ClientTimelineComponent implements OnInit {
    @Input() personId: string = '';
    @Input() embedded = false;

    visits: VisitSummaryDto[] = [];
    isLoading = true;
    error = '';
    personName = '';

    constructor(
        private route: ActivatedRoute,
        private router: Router,
        private visitService: VisitService
    ) {}

    ngOnInit(): void {
        if (!this.personId) {
            this.personId = this.route.snapshot.paramMap.get('personId') || '';
        }
        if (this.personId) {
            this.loadTimeline();
        }
    }

    loadTimeline(): void {
        this.isLoading = true;
        this.visitService.getVisitsByPerson(this.personId).subscribe({
            next: (visits) => {
                this.visits = visits;
                if (visits.length > 0) {
                    this.personName = visits[0].personName;
                }
                this.isLoading = false;
            },
            error: (err) => {
                this.error = err.message || 'Failed to load timeline';
                this.isLoading = false;
            }
        });
    }

    getStatusColor(status: string): string {
        return this.visitService.getStatusColor(status);
    }

    formatNextAction(action: string): string {
        return this.visitService.formatNextAction(action);
    }

    formatDate(dateStr: string): string {
        return new Date(dateStr).toLocaleDateString('en-ZA', { day: '2-digit', month: 'long', year: 'numeric' });
    }

    viewVisit(id: string): void {
        this.router.navigate(['/visits', id]);
    }

    newVisit(): void {
        this.router.navigate(['/visits/new']);
    }

    goBack(): void {
        this.router.navigate(['/persons', this.personId]);
    }
}
