import { ComponentFixture, TestBed } from '@angular/core/testing';

import { DisabilityDistributionChartComponent } from './disability-distribution-chart.component';

describe('DisabilityDistributionChartComponent', () => {
  let component: DisabilityDistributionChartComponent;
  let fixture: ComponentFixture<DisabilityDistributionChartComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [DisabilityDistributionChartComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(DisabilityDistributionChartComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
