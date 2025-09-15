import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { ActiviteModel } from '../models/activite.model';
import { environment } from 'src/environments/environment';

@Injectable({
  providedIn: 'root'
})
export class ActiviteService {
  baseUrl = environment.baseUrl;
  headers = new HttpHeaders();

  constructor(private httpClient: HttpClient) {
  }

  all(): Observable<ActiviteModel[]>{
    return this.httpClient.get<ActiviteModel[]>(`${this.baseUrl}/Activite`, {headers: this.headers});
  }
}
