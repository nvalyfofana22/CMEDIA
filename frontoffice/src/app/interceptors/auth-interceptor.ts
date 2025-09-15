import { catchError, switchMap } from 'rxjs/operators';
import { Injectable, Injector } from "@angular/core";
import { HttpEvent, HttpHandler, HttpInterceptor, HttpRequest } from "@angular/common/http";
import { Observable, throwError } from "rxjs";
import { DemandeurService } from "../services/demandeur.service";

@Injectable({
    providedIn: 'root'
})
export class AuthInterceptor implements HttpInterceptor {

    constructor(private injector: Injector) {}

    intercept(req: HttpRequest<any>, next: HttpHandler): Observable<HttpEvent<any>> {
        
        let demandeurService = this.injector.get(DemandeurService);

        let jwtToken = this.addTokenHeader(req, demandeurService.getToken());
        
        return  next.handle(jwtToken).pipe(
            catchError(errordata => {
                if(errordata.status === 401) return this.handleRefreshToken(req, next);
                return throwError(errordata);
            })
        );
    }

    addTokenHeader(req: HttpRequest<any>, token: string){
        return req.clone({
            setHeaders: {
                'Content-type': 'application/json',
                Authorization: token !== '' ? `Bearer ${token}` : ''
            }
        });
    }

    handleRefreshToken(req: HttpRequest<any>, next: HttpHandler){
        let demandeurService = this.injector.get(DemandeurService);
        return demandeurService.generateRefreshToken().pipe(
            switchMap((data: any) => {
                demandeurService.saveAuthData(data);
                return next.handle(this.addTokenHeader(req, data.token));
            }),
            catchError(errordata => {
                demandeurService.logout();
                return throwError(errordata); 
            })
        );
    }
}