import { Component, OnInit, OnDestroy } from '@angular/core';
import { Router } from '@angular/router';
import { Subject } from 'rxjs';
import { takeUntil } from 'rxjs/operators';
import {
  CaseService,
  Priority,
  CaseStatus,
  ChartDataPoint
} from '../../../service/case/case.service';

/**
 * Sample Chart Component demonstrating how to integrate chart data
 * with case creation functionality
 */
@Component({
  selector: 'app-disability-distribution-chart',
  templateUrl: './disability-distribution-chart.component.html',
  styleUrls: ['./disability-distribution-chart.component.scss']
})
export class DisabilityDistributionChartComponent implements OnInit, OnDestroy {
  private destroy$ = new Subject<void>();

  // Chart data
  chartData: any[] = [];
  selectedDataPoint: ChartDataPoint | null = null;
  showCreateCaseModal = false;
  newCaseTitle = '';
  isCreatingCase = false;

  // Chart configuration
  chartConfig: any = {
    type: 'bar',
    options: {
      responsive: true,
      plugins: {
        legend: {
          display: true,
          position: 'top'
        },
        title: {
          display: true,
          text: 'Disability Types Distribution'
        }
      }
    }
  };

  constructor(
    private caseService: CaseService,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.loadChartData();
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  /**
   * Load chart data from service
   * In real scenario, this would come from a backend API
   */
  private loadChartData(): void {
    // Sample data
    this.chartData = [
      {
        id: 'data-1',
        personId: 'person-123',
        personName: 'John Doe',
        disabilityType: 'Blind',
        caseCount: 3,
        priority: Priority.High,
        x: 'Blind',
        y: 245
      },
      {
        id: 'data-2',
        personId: 'person-456',
        personName: 'Jane Smith',
        disabilityType: 'PartiallySighted',
        caseCount: 12,
        priority: Priority.Urgent,
        x: 'Partially Sighted',
        y: 189
      },
      {
        id: 'data-3',
        personId: 'person-789',
        personName: 'Bob Johnson',
        disabilityType: 'Deaf',
        caseCount: 5,
        priority: Priority.Medium,
        x: 'Deaf',
        y: 156
      },
      {
        id: 'data-4',
        personId: 'person-101',
        personName: 'Alice Wilson',
        disabilityType: 'Autism',
        caseCount: 18,
        priority: Priority.Urgent,
        x: 'Autism',
        y: 267
      },
      {
        id: 'data-5',
        personId: 'person-202',
        personName: 'Charlie Brown',
        disabilityType: 'IntellectualImpairment',
        caseCount: 7,
        priority: Priority.High,
        x: 'Intellectual Impairment',
        y: 198
      }
    ];

    this.chartConfig.data = {
      labels: this.chartData.map(d => d.x),
      datasets: [
        {
          label: 'Number of Cases',
          data: this.chartData.map(d => d.y),
          backgroundColor: [
            'rgba(255, 99, 132, 0.5)',
            'rgba(54, 162, 235, 0.5)',
            'rgba(255, 206, 86, 0.5)',
            'rgba(75, 192, 192, 0.5)',
            'rgba(153, 102, 255, 0.5)'
          ],
          borderColor: [
            'rgba(255, 99, 132, 1)',
            'rgba(54, 162, 235, 1)',
            'rgba(255, 206, 86, 1)',
            'rgba(75, 192, 192, 1)',
            'rgba(153, 102, 255, 1)'
          ],
          borderWidth: 1
        }
      ]
    };
  }

  /**
   * Handle chart bar click - Navigate to case creation with chart data
   * This demonstrates the primary use case for chart integration
   */
  onChartBarClick(dataIndex: number): void {
    const dataPoint = this.chartData[dataIndex];

    // Method 1: Navigate to case form with chart data in URL
    this.navigateToCaseFormWithChartData(dataPoint);
  }

  /**
   * Method 1: Navigate to case form with chart data pre-populated
   * URL includes encoded chart data for form to parse
   */
  private navigateToCaseFormWithChartData(dataPoint: ChartDataPoint): void {
    const caseUrl = this.caseService.generateChartDataUrl(
      dataPoint.personId,
      dataPoint.priority || Priority.Medium,
      CaseStatus.Open,
      'disability-distribution'
    );

    this.router.navigateByUrl(caseUrl);
  }

  /**
   * Method 2: Show modal for user to confirm case creation
   * Gives user more control before creating the case
   */
  onChartBarClickWithConfirmation(dataIndex: number): void {
    this.selectedDataPoint = this.chartData[dataIndex];
    this.showCreateCaseModal = true;
    // Pre-fill case title suggestion
    this.newCaseTitle = `Support Plan for ${this.selectedDataPoint?.personName}`;
  }

  /**
   * Create case directly from chart data
   * Shows alternative to navigating to form
   */
  confirmCreateCase(): void {
    if (!this.selectedDataPoint || !this.newCaseTitle.trim()) {
      return;
    }

    this.isCreatingCase = true;

    this.caseService.createCaseFromChartData(
      this.selectedDataPoint,
      this.newCaseTitle,
      'disability-distribution'
    )
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: (newCase) => {
          console.log('Case created successfully:', newCase);
          this.showCreateCaseModal = false;
          this.isCreatingCase = false;

          // Navigate to new case detail page
          this.router.navigate(['/cases', newCase.id]);
        },
        error: (error) => {
          console.error('Error creating case:', error);
          this.isCreatingCase = false;
          // Show error message to user
          alert('Failed to create case: ' + error.message);
        }
      });
  }

  /**
   * Create multiple cases from selected data points
   * Useful for bulk case creation based on analysis
   */
  bulkCreateCases(selectedIndices: number[]): void {
    if (selectedIndices.length === 0) return;

    this.isCreatingCase = true;
    let createdCount = 0;
    const totalCount = selectedIndices.length;

    selectedIndices.forEach((index, position) => {
      const dataPoint = this.chartData[index];

      this.caseService.createCaseFromChartData(
        dataPoint,
        `${dataPoint.personName} - Case ${position + 1}`,
        'disability-distribution'
      )
        .pipe(takeUntil(this.destroy$))
        .subscribe({
          next: (newCase) => {
            createdCount++;
            console.log(`Case ${createdCount}/${totalCount} created:`, newCase);

            if (createdCount === totalCount) {
              this.isCreatingCase = false;
              alert(`Successfully created ${createdCount} cases`);
            }
          },
          error: (error) => {
            console.error(`Error creating case for ${dataPoint.personName}:`, error);
          }
        });
    });
  }

  /**
   * Get priority color for display
   */
  getPriorityColor(priority: Priority): string {
    const colors: { [key in Priority]: string } = {
      [Priority.Low]: 'badge-success',
      [Priority.Medium]: 'badge-warning',
      [Priority.High]: 'badge-danger',
      [Priority.Urgent]: 'badge-critical'
    };
    return colors[priority] || 'badge-default';
  }

  /**
   * Get priority label
   */
  getPriorityLabel(priority: Priority): string {
    return this.caseService.formatEnumValue(priority);
  }

  getDisabilityTypeLabel(disabilityType?: string | null): string {
    const labels: Record<string, string> = {
      Blind: 'Blind',
      PartiallySighted: 'Partially Sighted',
      PartiallyBlind: 'Partially Blind',
      Deaf: 'Deaf',
      PhysicallyDisabled: 'Physically Disabled',
      Autism: 'Autism',
      BlindAndDeaf: 'Blind and Deaf',
      IntellectualImpairment: 'Intellectual Impairment',
      Other: 'Other'
    };

    return disabilityType ? labels[disabilityType] || disabilityType : '';
  }

  /**
   * Close case creation modal
   */
  closeModal(): void {
    this.showCreateCaseModal = false;
    this.selectedDataPoint = null;
    this.newCaseTitle = '';
  }

  /**
   * Export chart data with case creation metadata
   */
  exportChartDataWithCaseInfo(): void {
    const exportData = this.chartData.map(point => ({
      ...point,
      suggestedPriority: this.caseService.getPriorityRecommendation(
        point.disabilityType,
        point.caseCount
      ),
      caseCreationUrl: this.caseService.generateChartDataUrl(
        point.personId,
        point.priority,
        CaseStatus.Open,
        'disability-distribution'
      )
    }));

    console.log('Chart data with case creation info:', exportData);

    // Download as JSON
    const dataStr = JSON.stringify(exportData, null, 2);
    const dataBlob = new Blob([dataStr], { type: 'application/json' });
    const url = URL.createObjectURL(dataBlob);
    const link = document.createElement('a');
    link.href = url;
    link.download = 'chart-data-export.json';
    link.click();
  }
}
