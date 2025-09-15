import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ModalDemandComponent } from './modal-demand.component';

describe('ModalDemandComponent', () => {
  let component: ModalDemandComponent;
  let fixture: ComponentFixture<ModalDemandComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ ModalDemandComponent ]
    })
    .compileComponents();

    fixture = TestBed.createComponent(ModalDemandComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
