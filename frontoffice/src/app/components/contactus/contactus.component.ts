import { Component, Inject, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { MatDialogRef, MAT_DIALOG_DATA } from '@angular/material/dialog';
import { Subscription } from 'rxjs';
import { ContactusModel } from 'src/app/models/contactus.model';
import { ContactusService } from 'src/app/services/contactus.service';

@Component({
  selector: 'app-contactus',
  templateUrl: './contactus.component.html',
  styleUrls: ['./contactus.component.css']
})
export class ContactusComponent implements OnInit {

  disabled: Boolean = false;
  formGroup!: FormGroup;
  alert: Boolean | null = null;

  private unsubscribe: Subscription[] = [];

  constructor(private formBuilder: FormBuilder, private contactusService: ContactusService) { }

  ngOnInit(): void {
    this.initForm();
  }

  ngOnDestroy(): void {
    this.unsubscribe.forEach((sb) => sb.unsubscribe());
  }

  initForm(): void {
    this.formGroup = this.formBuilder.group({
      name: [null, Validators.required],
      email: [null, Validators.required],
      phone: [null, Validators.required],
      message: [null, Validators.required]
    });
  }

  onSave(){
    const controls = this.formGroup.controls;
    if(this.formGroup.invalid) {
      Object.keys(controls).forEach(controlName => controls[controlName].markAllAsTouched());
      return;
    }

    this.disabled = true;

    const formSubscr = this.contactusService.save(this.formGroup.value)
    .subscribe({
        next: () => {
          this.alert = true;
          this.disabled = false;
          this.formGroup.reset();
        },
        error: () => {
          this.disabled = false;
          this.alert = false;
        },
        complete: () => this.disabled = false
    });

    this.unsubscribe.push(formSubscr);
  }
}
