import { CookieService } from 'ngx-cookie-service';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { finalize, map, Observable, Subject, switchMap } from 'rxjs';
import { environment } from 'src/environments/environment';
import { DemandeurModel } from '../models/demandeur.model';
import { SharedService } from './shared.service';


@Injectable({
  providedIn: 'root'
})
export class DemandeurService {
  baseUrl = environment.baseUrl;
  headers = new HttpHeaders();
  urlAccueil!: string;

  constructor(private httpClient: HttpClient, private cookieService: CookieService, private sharedService: SharedService) {
    this.urlAccueil = this.sharedService.getUrlHome();
  }

  get currentUser(): DemandeurModel | null {
    const response = this.getUserByToken();
    return response;
  }

  register(item: DemandeurModel){
    return this.httpClient.post<DemandeurModel>(`${this.baseUrl}/Demandeur`, item, {headers: this.headers});
  }

  login(credential: any) {
    return this.httpClient.post(`${this.baseUrl}/Demandeur/Login`, credential, {headers: this.headers});
  }

  generateRefreshToken(){
    let input = {
      "token": this.getToken(),
      "refreshToken": this.getRefreshToken()
    };
    return this.httpClient.post(`${this.baseUrl}/Demandeur/RefreshToken`, input);
  }

  update(data: DemandeurModel){
    return this.httpClient.put(`${this.baseUrl}/Demandeur/${data.id}`, data, {headers: this.headers});
  }

  updatePassword(id: number, data: any){
    return this.httpClient.put(`${this.baseUrl}/Demandeur/${id}/Password`, data, {headers: this.headers});
  }

  logout() {
    localStorage.removeItem("fratmat-couvmediat-060822");
    localStorage.removeItem("fratmat-couvmediat-060823");
    localStorage.removeItem("fratmat-couvmediat-060824");
    this.cookieService.delete('refreshToken');
    window.location.href = this.urlAccueil;
  }

  getToken(){
    const token = localStorage.getItem("fratmat-couvmediat-060824");

    if(token === null) return '';


    return token || '';
  }

  getRefreshToken(){
    return this.cookieService.get('refreshToken');
  }

  isAuth(){
    const auth = localStorage.getItem("fratmat-couvmediat-060822");
    if(auth === null) return '';

    return JSON.parse(auth as string)['token'] !== null;
  }

  saveAuthData(resp: any){
    localStorage.setItem("fratmat-couvmediat-060822", JSON.stringify(resp["demandeur"]));
    localStorage.setItem("fratmat-couvmediat-060823", JSON.stringify(resp["refreshToken"]));
    localStorage.setItem("fratmat-couvmediat-060824", resp["token"]);

    if(resp["refreshToken"] !== null) this.cookieService.set('refreshToken', resp["refreshToken"]["token"], new Date(resp["refreshToken"]['expires']));
  }

  getUserByToken(): any {
    const auth = localStorage.getItem("fratmat-couvmediat-060822");
    if (!auth) {
      return null;
    }

    const demandeur = JSON.parse(localStorage.getItem("fratmat-couvmediat-060822") as string);
    return demandeur;
  }

  getUser(): Observable<DemandeurModel> {
    return this.httpClient.get<DemandeurModel>(`${this.baseUrl}/Demandeur/GetMe`, {headers: this.headers});
  }

  saveAuthDemandeur(resp: any){
    localStorage.setItem("fratmat-couvmediat-060822", JSON.stringify(resp));
  }

  forgotPassword(email: string) {
    return this.httpClient.post(`${this.baseUrl}/Demandeur/ForgotPassword`, { email });
  }
  
  resetPassword(token: string, newPassword: string) {
    return this.httpClient.post(`${this.baseUrl}/Demandeur/ResetPassword`, {
      token,
      newPassword
    });
  }
  

}
