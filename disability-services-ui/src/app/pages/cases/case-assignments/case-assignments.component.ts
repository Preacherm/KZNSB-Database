import { Component, OnInit, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router, RouterLink } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { Subject, takeUntil } from 'rxjs';
import {
  CaseService,
  CaseDto,
  CaseStatus,
  Priority,
  CaseSearchRequest
} from '../../../service/case/case.service';
import { AuthService } from '../../../service/auth.service';

interface WorkerStats {
  userId: string;
  userName: string;
  totalCases: number;
  openCases: number;
  inProgressCases: number;
  onHoldCases: number;
  highPriorityCases: number;
  urgentCases: number;
}

@Component({
  selector: 'app-case-assignments',
  standalone: true,
  imports: [CommonModule, RouterLink, FormsModule],
  templateUrl: './case-assignments.component.html',
  styleUrls: ['./case-assignments.component.scss']
})
export class CaseAssignmentsComponent implements OnInit, OnDestroy {
  private destroy$ = new Subject<void>();

  // Component state
  allCases: CaseDto[] = [];
  unassignedCases: CaseDto[] = [];
  workerStats: WorkerStats[] = [];
  loading = false;
  error: string | null = null;

  // View mode
  viewMode: 'unassigned' | 'by-worker' | 'workload' = 'unassigned';

  // Selected items
  selectedCases: Set<string> = new Set();
  selectedWorkerId: string | null = null;

  // Current user
  currentUser: any;

  // Filter options
  statusFilter: CaseStatus | '' = '';
  priorityFilter: Priority | '' = '';

  constructor(
    private caseService: CaseService,
    private authService: AuthService,
    private router: Router
  ) {
    this.currentUser = this.authService.getCurrentUser();
  }

  ngOnInit(): void {
    this.loadData();
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  private loadData(): void {
    this.loading = true;
    this.error = null;

    const searchRequest: CaseSearchRequest = {
      page: 1,
      pageSize: 1000 // Load all for assignment view
    };

    this.caseService.searchCases(searchRequest)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: (result) => {
          this.allCases = result.items;
          this.processData();
          this.loading = false;
        },
        error: (error) => {
          this.error = error.message || 'Failed to load cases';
          this.loading = false;
          console.error('Error loading cases:', error);
        }
      });
  }

  private processData(): void {
    // Find unassigned cases (no primary staff member)
    this.unassignedCases = this.allCases.filter(c => !c.primaryWorkerId);

    // Calculate worker statistics
    const workerMap = new Map<string, WorkerStats>();

    this.allCases.forEach(caseItem => {
      if (caseItem.primaryWorkerId) {
        const workerId = caseItem.primaryWorkerId;

        if (!workerMap.has(workerId)) {
          workerMap.set(workerId, {
            userId: workerId,
            userName: caseItem.primaryWorkerName || 'Unknown Worker',
            totalCases: 0,
            openCases: 0,
            inProgressCases: 0,
            onHoldCases: 0,
            highPriorityCases: 0,
            urgentCases: 0
          });
        }

        const stats = workerMap.get(workerId)!;
        stats.totalCases++;

        if (caseItem.status === CaseStatus.Open) stats.openCases++;
        if (caseItem.status === CaseStatus.InProgress) stats.inProgressCases++;
        if (caseItem.status === CaseStatus.OnHold) stats.onHoldCases++;
        if (caseItem.priority === Priority.High) stats.highPriorityCases++;
        if (caseItem.priority === Priority.Urgent) stats.urgentCases++;
      }
    });

    this.workerStats = Array.from(workerMap.values()).sort((a, b) => b.totalCases - a.totalCases);
  }

  // =========================================================================
  // View Management
  // =========================================================================

  setViewMode(mode: 'unassigned' | 'by-worker' | 'workload'): void {
    this.viewMode = mode;
  }

  // =========================================================================
  // Selection Management
  // =========================================================================

  toggleCaseSelection(caseId: string): void {
    if (this.selectedCases.has(caseId)) {
      this.selectedCases.delete(caseId);
    } else {
      this.selectedCases.add(caseId);
    }
  }

  selectAllUnassigned(): void {
    this.unassignedCases.forEach(c => this.selectedCases.add(c.id));
  }

  clearSelection(): void {
    this.selectedCases.clear();
  }

  isSelected(caseId: string): boolean {
    return this.selectedCases.has(caseId);
  }

  // =========================================================================
  // Assignment Actions
  // =========================================================================

  bulkAssign(): void {
    if (this.selectedCases.size === 0) {
      alert('Please select at least one case to assign');
      return;
    }

    if (!this.selectedWorkerId) {
      alert('Please select a worker to assign cases to');
      return;
    }

    const caseIds = Array.from(this.selectedCases);
    const confirmMessage = `Are you sure you want to assign ${caseIds.length} case(s) to this worker?`;

    if (confirm(confirmMessage)) {
      // TODO: Implement bulk assignment API call
      console.log('Assigning cases:', caseIds, 'to worker:', this.selectedWorkerId);

      // For now, simulate success
      alert(`Successfully assigned ${caseIds.length} case(s)`);
      this.clearSelection();
      this.selectedWorkerId = null;
      this.loadData();
    }
  }

  assignSingleCase(caseId: string, workerId: string): void {
    this.caseService.assignCase(caseId, workerId)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: () => {
          this.loadData();
        },
        error: (error) => {
          this.error = error.message;
          console.error('Error assigning case:', error);
        }
      });
  }

  unassignCase(caseId: string): void {
    // TODO: Implement unassign functionality
    console.log('Unassigning case:', caseId);
  }

  // =========================================================================
  // Navigation
  // =========================================================================

  viewCase(caseId: string): void {
    this.router.navigate(['/cases', caseId]);
  }

  viewWorkerCases(workerId: string): void {
    this.router.navigate(['/cases'], {
      queryParams: { workerId: workerId }
    });
  }

  // =========================================================================
  // Utility Methods
  // =========================================================================

  getStatusColor(status: CaseStatus): string {
    return this.caseService.getCaseStatusColor(status);
  }

  getPriorityColor(priority: Priority): string {
    return this.caseService.getPriorityColor(priority);
  }

  formatDate(date: Date | string): string {
    return new Date(date).toLocaleDateString();
  }

  getWorkloadStatus(stats: WorkerStats): 'low' | 'normal' | 'high' | 'overloaded' {
    if (stats.totalCases < 5) return 'low';
    if (stats.totalCases < 15) return 'normal';
    if (stats.totalCases < 25) return 'high';
    return 'overloaded';
  }

  getWorkloadColor(stats: WorkerStats): string {
    const status = this.getWorkloadStatus(stats);
    const colors = {
      low: 'bg-blue-100 text-blue-800',
      normal: 'bg-green-100 text-green-800',
      high: 'bg-yellow-100 text-yellow-800',
      overloaded: 'bg-red-100 text-red-800'
    };
    return colors[status];
  }

  getFilteredUnassignedCases(): CaseDto[] {
    return this.unassignedCases.filter(c => {
      if (this.statusFilter && c.status !== this.statusFilter) return false;
      if (this.priorityFilter && c.priority !== this.priorityFilter) return false;
      return true;
    });
  }

  // =========================================================================
  // Permission Checks
  // =========================================================================

  canAssignCases(): boolean {
    return ['SuperAdmin', 'OrganizationAdmin', 'Supervisor', 'SocialWorker'].includes(this.currentUser?.role);
  }
}
