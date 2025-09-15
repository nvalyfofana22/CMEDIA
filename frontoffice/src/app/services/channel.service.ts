import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from 'src/environments/environment';
import { ChannelModel } from '../models/channel.model';

@Injectable({
  providedIn: 'root'
})
export class ChannelService {
  baseUrl = environment.baseUrl;
  headers = new HttpHeaders();

  constructor(private httpClient: HttpClient) {
  }

  findDefault(): Observable<ChannelModel>{
    return this.httpClient.get<ChannelModel>(`${this.baseUrl}/Channel`, {headers: this.headers});
  }
}
