import { Component, OnInit, OnDestroy } from '@angular/core';
import { FormBuilder, FormControl, FormGroup, Validators } from '@angular/forms';
import { Subscription } from 'rxjs';
import { DemandeurModel } from 'src/app/models/demandeur.model';
import { DemandeurService } from 'src/app/services/demandeur.service';
import { SharedService } from 'src/app/services/shared.service';
import { passwordMatchvalidator } from 'src/app/validators/password-match.validator';

@Component({
  selector: 'app-register',
  templateUrl: './register.component.html',
  styleUrls: ['./register.component.css']
})
export class RegisterComponent implements OnInit, OnDestroy {
  errors: string[] = [];
  urlAccueil!: string;
  formGroup!: FormGroup;
  item!: DemandeurModel;
  disabled: Boolean = false;
  alert: Boolean | null = null;

  private unsubscribe: Subscription[] = [];

  constructor(private formBuilder: FormBuilder, private demandeurService: DemandeurService, private sharedService: SharedService) {
    this.urlAccueil = this.sharedService.getUrlHome();
  }

  ngOnInit(): void {
    this.initForm();
  }

  ngOnDestroy(): void {
    this.unsubscribe.forEach((sb) => sb.unsubscribe());
  }

  initForm(): void {
    this.formGroup = this.formBuilder.group({
      name: new FormControl('', Validators.compose([
        Validators.required
      ])),
      login: ['', Validators.required],
      email: ['', [Validators.required, Validators.email]],
      password: new FormControl('', Validators.compose([
        Validators.required,
        Validators.minLength(8)
      ])),
      password_confirmation: new FormControl('', Validators.compose([
        Validators.required,
        passwordMatchvalidator()
      ])),
      address: [''],
      phone: ['']
    });
  }

  onStore(){
    const controls = this.formGroup.controls;

    if(this.formGroup.invalid) {
      Object.keys(controls).forEach(controlName => controls[controlName].markAllAsTouched());
      return;
    }
    
    this.disabled = true;
    
    const registerSubscr = this.demandeurService.register(this.formGroup.value)
    .subscribe({
        next: (v) => {
          this.alert = true;
          this.disabled = false;
          this.formGroup.reset();
        },
        error: (e) => {
          this.errors = e['error'];
          this.disabled = false;
          this.alert = false;
        },
        complete: () => this.disabled = false
    });

    this.unsubscribe.push(registerSubscr);
  }
}
