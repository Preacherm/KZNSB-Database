import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ServiceReferralDetailComponent } from './service-referral-detail.component';

describe('ServiceReferralDetailComponent', () => {
  let component: ServiceReferralDetailComponent;
  let fixture: ComponentFixture<ServiceReferralDetailComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ServiceReferralDetailComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(ServiceReferralDetailComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
