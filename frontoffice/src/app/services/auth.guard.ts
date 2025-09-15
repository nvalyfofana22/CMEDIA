import { Injectable } from '@angular/core';
import { ActivatedRouteSnapshot, CanActivate, RouterStateSnapshot } from '@angular/router';
import { DemandeurService } from './demandeur.service';

@Injectable({
  providedIn: 'root'
})
export class AuthGuard implements CanActivate {

  constructor(private demandeurService: DemandeurService) {}

  canActivate (route: ActivatedRouteSnapshot, state: RouterStateSnapshot): any {
    if(this.demandeurService.isAuth()){
      return true;
    }
    this.demandeurService.logout();
    return false;
  }
}
