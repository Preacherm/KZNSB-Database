import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ServiceReferralsListComponent } from './service-referrals-list.component';

describe('ServiceReferralsListComponent', () => {
  let component: ServiceReferralsListComponent;
  let fixture: ComponentFixture<ServiceReferralsListComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ServiceReferralsListComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(ServiceReferralsListComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
