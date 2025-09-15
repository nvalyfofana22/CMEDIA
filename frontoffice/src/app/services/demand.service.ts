import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from 'src/environments/environment';
import { DemandeModel } from '../models/demande.model';

@Injectable({
  providedIn: 'root'
})
export class DemandService {

  baseUrl = environment.baseUrl;
  headers = new HttpHeaders();

  constructor(private httpClient: HttpClient) {
  }

  list(page: number = 1, perPage: number = 10): Observable<any>{
    return this.httpClient.get<any>(`${this.baseUrl}/Demande/${page}/${perPage}`, {headers: this.headers});
  }

  store(item: DemandeModel, file: string): Observable<DemandeModel>{
    let formData = {
      "demande": item,
      "file": file
    };
    return this.httpClient.post<DemandeModel>(`${this.baseUrl}/Demande`, formData, {headers: this.headers});
  }

  update(item: DemandeModel, file: string): Observable<DemandeModel>{
    let formData = {
      "demande": item,
      "file": file
    };
    return this.httpClient.put<DemandeModel>(`${this.baseUrl}/Demande/${item.id}`, formData, {headers: this.headers});
  }

  show(id: number): Observable<any>{
    return this.httpClient.get<any>(`${this.baseUrl}/Demande/${id}`, {headers: this.headers});
  }

  delete(id: number): Observable<DemandeModel>{
    return this.httpClient.delete<DemandeModel>(`${this.baseUrl}/Demande/${id}`, {headers: this.headers});
  }
}
