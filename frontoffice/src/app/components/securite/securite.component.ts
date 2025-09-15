import { Component, OnInit, OnDestroy } from '@angular/core';
import { FormBuilder, FormControl, FormGroup, Validators } from '@angular/forms';
import { Subscription } from 'rxjs';
import { DemandeurModel } from 'src/app/models/demandeur.model';
import { DemandeurService } from 'src/app/services/demandeur.service';
import { passwordMatchvalidator } from 'src/app/validators/password-match.validator';

@Component({
  selector: 'app-securite',
  templateUrl: './securite.component.html',
  styleUrls: ['./securite.component.css']
})
export class SecuriteComponent implements OnInit, OnDestroy {

  error: string = "";
  item!: DemandeurModel;
  formGroup!: FormGroup;
  disabled: Boolean = false;
  alert: Boolean | null = null;

  private unsubscribe: Subscription[] = [];

  constructor(private formBuilder: FormBuilder, private demandeurService: DemandeurService) { }

  ngOnInit(): void {
    this.initForm();
    this.findUser();
  }

  ngOnDestroy(): void {
    this.unsubscribe.forEach((sb) => sb.unsubscribe());
  }

  initForm(): void {
    this.formGroup = this.formBuilder.group({
      oldPassword: new FormControl('', Validators.compose([
        Validators.required,
        Validators.minLength(8)
      ])),
      password: new FormControl('', Validators.compose([
        Validators.required,
        Validators.minLength(8)
      ])),
      password_confirmation: new FormControl('', Validators.compose([
        Validators.required,
        passwordMatchvalidator()
      ])),
    });
  }

  findUser(): void {
    const detailsSubscr = this.demandeurService.getUser()
    .subscribe({
      next: (v) => {
        this.item = v;
      },
      error: (e) => {
      },
      complete: () => {}
    });

    this.unsubscribe.push(detailsSubscr);
  }

  onUpdate(): void{
    const controls = this.formGroup.controls;
    if(this.formGroup.invalid) {
      Object.keys(controls).forEach(controlName => controls[controlName].markAllAsTouched());
      return;
    }

    this.disabled = true;
    const passSubscr = this.demandeurService.updatePassword(this.item.id, this.formGroup.value)
    .subscribe({
        next: (v) => {
          this.alert = true;
          this.disabled = false;
          this.formGroup.reset();
        },
        error: (e) => {
          this.error = e.error;
          this.disabled = false;
          this.alert = false;
        },
        complete: () => {}
    });

    this.unsubscribe.push(passSubscr);
  }
}
