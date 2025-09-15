import { Component, Input, OnInit } from '@angular/core';
import { SharedService } from 'src/app/services/shared.service';

@Component({
  selector: 'app-breadcrumb',
  templateUrl: './breadcrumb.component.html',
  styleUrls: ['./breadcrumb.component.css']
})
export class BreadcrumbComponent implements OnInit {

  urlAccueil!: string;
  @Input() title: string = '';

  constructor(private sharedService: SharedService) { 
    this.urlAccueil = this.sharedService.getUrlHome();
  }

  ngOnInit(): void {
  }

}
