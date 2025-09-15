import { Component, OnDestroy, OnInit } from '@angular/core';
import { MatDialog, MatDialogConfig } from '@angular/material/dialog';
import { PageEvent } from '@angular/material/paginator';
import { Subscription } from 'rxjs';
import { DemandeModel } from 'src/app/models/demande.model';
import { DemandService } from 'src/app/services/demand.service';
import { DeleteDemandComponent } from '../delete-demand/delete-demand.component';
import { ModalDemandAnnulationComponent } from '../modal-demand-annulation/modal-demand-annulation.component';
import { ModalDemandComponent } from '../modal-demand/modal-demand.component';

@Component({
  selector: 'app-demands-list',
  templateUrl: './demands-list.component.html',
  styleUrls: ['./demands-list.component.css']
})
export class DemandsListComponent implements OnInit, OnDestroy {
  dataSource: DemandeModel[] = [];
  pageEvent!: PageEvent;
  length!: number;
  pageSize = 10;
  pageSizeOptions: number[] = [5, 10, 25, 100];
  displayedColumns: string[] = ['identifiant', 'createdAt', 'period', 'place', 'organisation', 'state', 'action'];

  private unsubscribe: Subscription[] = [];

  constructor(private demandService: DemandService, public dialog: MatDialog) { }

  ngOnInit(): void {
    this.loadDataSource();
  }

  ngOnDestroy(): void {
    this.unsubscribe.forEach((sb) => sb.unsubscribe());
  }

  loadDataSource(page: number=1): void{
    const listSubscr = this.demandService.list(page, this.pageSize)
    .subscribe({
      next: (v) => {
        this.length = v.total;
        this.dataSource = v.datas;
      },
      error: (e) => {
      },
      complete: () => {}
    });

    this.unsubscribe.push(listSubscr);
  }

  refreshDataSource(event:PageEvent): void{
    this.pageSize = event.pageSize;
    this.loadDataSource(event.pageIndex + 1);
  }

  configDialog(key: string, mode: number | null = null, width: string = "300px"): MatDialogConfig{
    const dialogConfig = new MatDialogConfig();

    dialogConfig.width = width;

    dialogConfig.data = {
      key: key,
      mode: mode
    };

    return dialogConfig;
  }

  onShow(id: string){
    const dialogConfig = this.configDialog(id, 1, '1200px');

    const dialogRef = this.dialog.open(ModalDemandComponent, dialogConfig);

    dialogRef.afterClosed().subscribe(() => {});
  }

  onEdit(id: string){
    const dialogConfig = this.configDialog(id, 2, '1200px');

    const dialogRef = this.dialog.open(ModalDemandComponent, dialogConfig);

    dialogRef.afterClosed().subscribe(() => {
      this.loadDataSource();
    });
  }

  onDelete(id: number): void{
    const showSubscr = this.demandService.show(id)
    .subscribe({
      next: (v) => {
        const dialogConfig = this.configDialog(v.data.identifiant);
        const dialogRef = this.dialog.open(DeleteDemandComponent, dialogConfig);
        dialogRef.afterClosed().subscribe((response) => {
          if(response === true){
            this.demandService.delete(v.data.id).subscribe({
              next: (v) => {
                this.loadDataSource();
              },
              error: (e) => {
              },
              complete: () =>{}
            });
          }
        });
      },
      error: (e) => {
      },
      complete: () => {}
    });

    this.unsubscribe.push(showSubscr);
  }

  onCancel(id: string){
    const dialogConfig = this.configDialog(id, 1, '800px');

    const dialogRef = this.dialog.open(ModalDemandAnnulationComponent, dialogConfig);

    dialogRef.afterClosed().subscribe(() => {});
  }
}
