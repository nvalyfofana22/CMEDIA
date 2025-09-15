import { Component, OnInit } from '@angular/core';
import { DemandeurModel } from 'src/app/models/demandeur.model';
import { DemandeurService } from 'src/app/services/demandeur.service';
import { SharedService } from 'src/app/services/shared.service';

@Component({
  selector: 'app-header',
  templateUrl: './header.component.html',
  styleUrls: ['./header.component.css']
})
export class HeaderComponent implements OnInit {

  urlAccueil!: string;
  currentUser!: DemandeurModel | null;

  constructor(private demandeurService: DemandeurService, private sharedService: SharedService) {
    this.urlAccueil = this.sharedService.getUrlHome();
  }

  ngOnInit(): void {
    this.currentUser = this.demandeurService.currentUser;
  }

  onLogOut(): void{
    this.demandeurService.logout();
  }

}
