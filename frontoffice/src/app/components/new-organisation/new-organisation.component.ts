import { Component, OnDestroy, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { MatDialogRef } from '@angular/material/dialog';
import { Subscription } from 'rxjs';
import { ActiviteModel } from 'src/app/models/activite.model';
import { OrganisationModel } from 'src/app/models/organisation.model';
import { ActiviteService } from 'src/app/services/activite.service';
import { OrganisationService } from 'src/app/services/organisation.service';

@Component({
  selector: 'app-new-organisation',
  templateUrl: './new-organisation.component.html',
  styleUrls: ['./new-organisation.component.css']
})
export class NewOrganisationComponent implements OnInit, OnDestroy {

  formGroup!: FormGroup;
  disabled: boolean = false;
  activites: ActiviteModel[] = [];
  errors: string[] = [];
  alert: Boolean | null = null;

  private unsubscribe: Subscription[] = [];

  constructor(private formBuilder: FormBuilder, private organisationService: OrganisationService, public dialogRef: MatDialogRef<NewOrganisationComponent>, private activiteService: ActiviteService) { }

  ngOnInit(): void {
    this.initForm();
    this.allActivities();
  }

  ngOnDestroy(): void {
    this.unsubscribe.forEach((sb) => sb.unsubscribe());
  }

  initForm(): void {
    this.formGroup = this.formBuilder.group({
      name: [null, Validators.required],
      activite: [null, Validators.required],
      email: ['', [Validators.required, Validators.email]],
      address: [null, Validators.required],
      phone: [null, Validators.required]
    });
  }

  allActivities(): void {
    const activiteSubscr = this.activiteService.all()
    .subscribe({
        next: (v) => {
          this.activites = v;
        },
        error: (e) => {
        },
        complete: () => {}
    });

    this.unsubscribe.push(activiteSubscr);
  }

  onStore(){
    const controls = this.formGroup.controls;
    if(this.formGroup.invalid) {
      Object.keys(controls).forEach(controlName => controls[controlName].markAllAsTouched());
      return;
    }

    this.disabled = true;

    var organisation = new OrganisationModel();
    organisation.activites = [];

    organisation.name = controls['name'].value;
    organisation.email = controls['email'].value;
    organisation.address = controls['address'].value;
    organisation.phone = controls['phone'].value;
    organisation.activites.push(controls['activite'].value);

    const formSubscr = this.organisationService.store(organisation)
    .subscribe({
        next: (v) => {
          this.disabled = false;
          this.dialogRef.close(v);
        },
        error: (e) => {
          this.disabled = false;
          this.errors = e['error'];
          this.alert = false;
        },
        complete: () => {}
    });

    this.unsubscribe.push(formSubscr);
  }
}
