import { Injectable } from '@angular/core';
import { BehaviorSubject } from 'rxjs';
import { DemandeurModel } from '../models/demandeur.model';

@Injectable({
  providedIn: 'root'
})
export class SharedService {

  initData: DemandeurModel | null = null;

  private userBehaviorSubject = new BehaviorSubject(this.initData);
  currentUser = this.userBehaviorSubject.asObservable();

  constructor() { }

  /*updateCurrentUser(user: DemandeurModel){
    this.userBehaviorSubject.next(user);
  }*/

  getUrlHome(){
    return location.origin + "" + location.pathname;
  }
}
