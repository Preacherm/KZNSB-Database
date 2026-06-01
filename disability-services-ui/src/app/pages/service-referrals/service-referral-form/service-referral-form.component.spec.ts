import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ServiceReferralFormComponent } from './service-referral-form.component';

describe('ServiceReferralFormComponent', () => {
  let component: ServiceReferralFormComponent;
  let fixture: ComponentFixture<ServiceReferralFormComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ServiceReferralFormComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(ServiceReferralFormComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
