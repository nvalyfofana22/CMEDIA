import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from 'src/environments/environment';
import { CommentModel } from '../models/comment.model';

@Injectable({
  providedIn: 'root'
})
export class CommentService {

  baseUrl = environment.baseUrl;
  headers = new HttpHeaders();

  constructor(private httpClient: HttpClient) {
  }

  store(item: CommentModel): Observable<CommentModel>{
    return this.httpClient.post<CommentModel>(`${this.baseUrl}/Comment`, item, {headers: this.headers});
  }
}
