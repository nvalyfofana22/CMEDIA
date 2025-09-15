import { Component, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { HttpClient } from '@angular/common/http';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { environment } from 'src/environments/environment';

@Component({
  selector: 'app-reset-password',
  templateUrl: './reset-password.component.html'
})
export class ResetPasswordComponent implements OnInit {
  form: FormGroup;
  token: string = '';
  errorMessage: string = '';
  successMessage: string = '';
  baseUrl = environment.baseUrl;
  loading: boolean = false;

  constructor(
    private fb: FormBuilder,
    private route: ActivatedRoute,
    private http: HttpClient,
    private router: Router
  ) {
    this.form = this.fb.group({
      newPassword: ['', Validators.required],
      confirmPassword: ['', Validators.required]
    });
  }

  ngOnInit(): void {
    this.token = this.route.snapshot.queryParamMap.get('token') || '';
  }

  submit() {
    this.errorMessage = '';
    this.successMessage = '';

    if (!this.form.valid) {
      this.errorMessage = 'Tous les champs sont obligatoires';
      return;
    }

    const { newPassword, confirmPassword } = this.form.value;

    if (newPassword !== confirmPassword) {
      this.errorMessage = 'Les mots de passe ne correspondent pas';
      return;
    }

    this.loading = true;

    this.http.post(`${this.baseUrl}/Demandeur/ResetPassword`, {
      token: this.token,
      newPassword
    }).subscribe({
      next: () => {
        this.loading = false;
        this.successMessage = 'Mot de passe réinitialisé avec succès';
        setTimeout(() => this.router.navigate(['/login']), 3000);
      },
      error: err => {
        this.loading = false;
        this.errorMessage = err.error.message || 'Une erreur est survenue';
      }
    });
  }
}
