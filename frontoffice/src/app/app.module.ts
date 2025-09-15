import { NgModule } from '@angular/core';
import { BrowserModule } from '@angular/platform-browser';

import { MatTableModule } from '@angular/material/table';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatSelectModule } from '@angular/material/select';
import { MatDialogModule } from '@angular/material/dialog';
import { MatTabsModule } from '@angular/material/tabs';
import { MatCardModule } from '@angular/material/card';
import { MatGridListModule } from '@angular/material/grid-list';
import { MatInputModule } from '@angular/material/input';
import { MatPaginatorModule } from '@angular/material/paginator';
import { MatSlideToggleModule } from '@angular/material/slide-toggle';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';

import { AppRoutingModule } from './app-routing.module';
import { AppComponent } from './app.component';
import { BrowserAnimationsModule } from '@angular/platform-browser/animations';
import { HeaderComponent } from './layouts/header/header.component';
import { FooterComponent } from './layouts/footer/footer.component';
import { HomeComponent } from './components/home/home.component';
import { AuthComponent } from './components/auth/auth.component';
import { ContactusComponent } from './components/contactus/contactus.component';
import { BreadcrumbComponent } from './layouts/breadcrumb/breadcrumb.component';
import { AboutComponent } from './components/about/about.component';
import { RegisterComponent } from './components/register/register.component';
import { DemandFormComponent } from './components/demands/demand-form/demand-form.component';
import { HttpClientModule, HTTP_INTERCEPTORS } from '@angular/common/http';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { AlertComponent } from './layouts/alert/alert.component';
import { DemandsListComponent } from './components/demands/demands-list/demands-list.component';
import { ProfilComponent } from './components/profil/profil.component';
import { ModalComponent } from './layouts/modal/modal.component';
import { ModalDemandComponent } from './components/demands/modal-demand/modal-demand.component';
import { DeleteDemandComponent } from './components/demands/delete-demand/delete-demand.component';
import { AuthInterceptor } from './interceptors/auth-interceptor';
import { APP_BASE_HREF, HashLocationStrategy, LocationStrategy } from '@angular/common';
import { CustomLocationStrategy } from './providers/CustomLocationStrategy ';
import { SecuriteComponent } from './components/securite/securite.component';
import { ModalDemandAnnulationComponent } from './components/demands/modal-demand-annulation/modal-demand-annulation.component';
import { NewOrganisationComponent } from './components/new-organisation/new-organisation.component';
import { ForgotPasswordComponent } from './forgot-password/forgot-password.component';
import { ResetPasswordComponent } from './reset-password/reset-password.component';

@NgModule({
  declarations: [
    AppComponent,
    HeaderComponent,
    FooterComponent,
    HomeComponent,
    AuthComponent,
    ContactusComponent,
    BreadcrumbComponent,
    AboutComponent,
    RegisterComponent,
    DemandFormComponent,
    AlertComponent,
    DemandsListComponent,
    ProfilComponent,
    ModalComponent,
    ModalDemandComponent,
    DeleteDemandComponent,
    SecuriteComponent,
    ModalDemandAnnulationComponent,
    NewOrganisationComponent,
    ForgotPasswordComponent,
    ResetPasswordComponent
  ],
  imports: [
    HttpClientModule,
    BrowserModule,
    AppRoutingModule,
    BrowserAnimationsModule,
    FormsModule,
    ReactiveFormsModule,
    MatProgressSpinnerModule,
    MatTableModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule,
    MatIconModule,
    MatSelectModule,
    MatDialogModule,
    MatTabsModule,
    MatCardModule,
    MatGridListModule,
    MatPaginatorModule,
    MatSlideToggleModule
  ],
  providers: [
    {
      provide: HTTP_INTERCEPTORS,
      useClass: AuthInterceptor,
      multi: true
    },
    {
      provide: LocationStrategy,
      useClass: HashLocationStrategy
    }
  ],
  bootstrap: [AppComponent]
})
export class AppModule { }
