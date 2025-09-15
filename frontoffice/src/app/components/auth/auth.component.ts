import { SharedService } from './../../services/shared.service';
import { Component, OnDestroy, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { Subscription } from 'rxjs';
import { DemandeurModel } from 'src/app/models/demandeur.model';
import { DemandeurService } from 'src/app/services/demandeur.service';

@Component({
  selector: 'app-auth',
  templateUrl: './auth.component.html',
  styleUrls: ['./auth.component.css']
})
export class AuthComponent implements OnInit, OnDestroy {

  urlAccueil!: string;
  formGroup!: FormGroup;
  error: Boolean = false;
  disabled: Boolean = false;
  currentUser!: DemandeurModel | null;

  private unsubscribe: Subscription[] = [];

  constructor(private formBuilder: FormBuilder, private demandeurService: DemandeurService, private sharedService: SharedService) {
    this.urlAccueil = this.sharedService.getUrlHome();
  }

  ngOnInit(): void {
    this.initForm();
    this.currentUser = this.demandeurService.currentUser;
    
  }

  ngOnDestroy(): void {
    this.unsubscribe.forEach((sb) => sb.unsubscribe());
  }

  initForm(): void {
    this.formGroup = this.formBuilder.group({
      username: ['', Validators.required],
      password: ['', Validators.required]
    });
  }

  onLogin(): any {
    this.disabled = true;

    const loginSubscr = this.demandeurService.login(this.formGroup.value)
    .subscribe({
        next: (v) => {
          this.demandeurService.saveAuthData(v);
          window.location.href = this.urlAccueil;
        },
        error: (e) => {
          this.error = true;
          this.disabled = false;
        },
        complete: () => this.disabled = false
    });

    this.unsubscribe.push(loginSubscr);
  }

}
