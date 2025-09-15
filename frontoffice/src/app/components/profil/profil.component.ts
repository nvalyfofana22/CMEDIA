import { Component, OnInit, OnDestroy } from '@angular/core';
import { FormBuilder, FormControl, FormGroup, Validators } from '@angular/forms';
import { Subscription } from 'rxjs';
import { DemandeurModel } from 'src/app/models/demandeur.model';
import { DemandeurService } from 'src/app/services/demandeur.service';
import { passwordMatchvalidator } from 'src/app/validators/password-match.validator';

@Component({
  selector: 'app-profil',
  templateUrl: './profil.component.html',
  styleUrls: ['./profil.component.css']
})
export class ProfilComponent implements OnInit, OnDestroy {

  errors: string[] = [];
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
      name: new FormControl('', Validators.compose([
        Validators.required
      ])),
      login: ['', Validators.required],
      email: ['', [Validators.required, Validators.email]],
      address: ['']
    });
  }

  findUser(): void {
    const detailsSubscr = this.demandeurService.getUser()
    .subscribe({
      next: (v) => {
        this.item = v;
        
        const controls = this.formGroup.controls;
        controls['name'].setValue(this.item.name);
        controls['login'].setValue(this.item.login);
        controls['email'].setValue(this.item.email);
        controls['address'].setValue(this.item.address);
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

    this.item.name = controls['name'].value;
    this.item.login = controls['login'].value;
    this.item.email = controls['email'].value;
    this.item.address = controls['address'].value;

    this.disabled = true;
    const updateSubscr = this.demandeurService.update(this.item)
    .subscribe({
        next: (v) => {
          this.alert = true;
          this.disabled = false;
          this.demandeurService.saveAuthDemandeur(v);
          window.location.reload();
        },
        error: (e) => {
          this.errors = e.error;
          this.disabled = false;
          this.alert = false;
        },
        complete: () => {}
    });

    this.unsubscribe.push(updateSubscr);
  }
}
