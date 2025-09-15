import { Component } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { DemandeurService } from '../services/demandeur.service';

@Component({
  selector: 'app-forgot-password',
  templateUrl: './forgot-password.component.html'
})
export class ForgotPasswordComponent {
  form: FormGroup;
  message = '';
  error = '';
  loading: boolean = false;

  constructor(private fb: FormBuilder, private demandeurService: DemandeurService) {
    this.form = this.fb.group({
      email: ['', [Validators.required, Validators.email]]
    });
  }

  onSubmit() {
    if (this.form.valid) {
      this.loading = true;
      this.message = '';
      this.error = '';
  
      const email = this.form.value.email;
      this.demandeurService.forgotPassword(email).subscribe({
        next: () => {
          this.loading = false;
          this.message = 'Un lien de réinitialisation a été envoyé à votre adresse email.';
        },
        error: () => {
          this.loading = false;
          this.error = 'Une erreur est survenue, veuillez réessayer.';
        }
      });
    }
  }
  
}
