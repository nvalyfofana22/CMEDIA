import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from 'src/environments/environment';
import { ContactusModel } from '../models/contactus.model';

@Injectable({
  providedIn: 'root'
})
export class ContactusService {
  baseUrl = environment.baseUrl;
  headers = new HttpHeaders();

  constructor(private httpClient: HttpClient) {
  }

  save(item: ContactusModel): any{
    return this.httpClient.post<ContactusModel>(`${this.baseUrl}/Contactus`, item, {headers: this.headers});
  }
}
