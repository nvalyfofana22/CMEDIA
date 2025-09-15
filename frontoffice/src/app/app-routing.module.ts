import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { AboutComponent } from './components/about/about.component';
import { ContactusComponent } from './components/contactus/contactus.component';
import { DemandFormComponent } from './components/demands/demand-form/demand-form.component';
import { DemandsListComponent } from './components/demands/demands-list/demands-list.component';
import { HomeComponent } from './components/home/home.component';
import { ProfilComponent } from './components/profil/profil.component';
import { RegisterComponent } from './components/register/register.component';
import { SecuriteComponent } from './components/securite/securite.component';
import { AuthGuard } from './services/auth.guard';
import { ForgotPasswordComponent } from './forgot-password/forgot-password.component';
import { ResetPasswordComponent } from './reset-password/reset-password.component';

const routes: Routes = [
  {
    path: 'accueil',
    component: HomeComponent
  },
  {
    path: 'contactus',
    component: ContactusComponent
  },
  {
    path: 'aboutus',
    component: AboutComponent
  },
  {
    path: 'register',
    component: RegisterComponent
  },
  {
    canActivate: [AuthGuard],
    path: 'newdemand',
    component: DemandFormComponent
  },
  {
    canActivate: [AuthGuard],
    path: 'listdemands',
    component: DemandsListComponent
  },
  {
    canActivate: [AuthGuard],
    path: 'profil',
    component: ProfilComponent
  },
  {
    canActivate: [AuthGuard],
    path: 'securite',
    component: SecuriteComponent
  },
  {
    path: '',
    pathMatch: 'full',
    redirectTo: 'accueil'
  },
  {
    path: 'forgot-password',
    component: ForgotPasswordComponent
  },
  {
    path: 'reset-password',
    component: ResetPasswordComponent
  },
  {
    path: '**',
    redirectTo: 'reset-password'
  }
];

@NgModule({
  imports: [RouterModule.forRoot(routes, { useHash: false })],
  exports: [RouterModule]
})
export class AppRoutingModule { }
