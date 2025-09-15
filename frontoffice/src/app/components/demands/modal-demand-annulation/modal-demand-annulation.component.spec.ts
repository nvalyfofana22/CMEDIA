import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ModalDemandAnnulationComponent } from './modal-demand-annulation.component';

describe('ModalDemandAnnulationComponent', () => {
  let component: ModalDemandAnnulationComponent;
  let fixture: ComponentFixture<ModalDemandAnnulationComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ ModalDemandAnnulationComponent ]
    })
    .compileComponents();

    fixture = TestBed.createComponent(ModalDemandAnnulationComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
