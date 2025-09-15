import { Injectable } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { OrganisationModel } from '../models/organisation.model';
import { Observable } from 'rxjs';
import { environment } from 'src/environments/environment';

@Injectable({
  providedIn: 'root'
})
export class OrganisationService {

  baseUrl = environment.baseUrl;
  headers = new HttpHeaders();

  constructor(private httpClient: HttpClient) {
  }

  all(): Observable<OrganisationModel[]>{
    return this.httpClient.get<OrganisationModel[]>(`${this.baseUrl}/Organisation`, {headers: this.headers});
  }

  store(item: OrganisationModel): Observable<OrganisationModel>{
    return this.httpClient.post<OrganisationModel>(`${this.baseUrl}/Organisation`, item, {headers: this.headers});
  }

}
