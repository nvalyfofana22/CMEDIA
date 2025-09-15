import { Component, Inject, OnInit } from '@angular/core';
import { MatDialogRef, MAT_DIALOG_DATA } from '@angular/material/dialog';

@Component({
  selector: 'app-delete-demand',
  templateUrl: './delete-demand.component.html',
  styleUrls: ['./delete-demand.component.css']
})
export class DeleteDemandComponent implements OnInit {

  key: string = "";

  constructor(public dialogRef: MatDialogRef<DeleteDemandComponent>, @Inject(MAT_DIALOG_DATA) public data: any) { }

  ngOnInit(): void {
    this.key = this.data.key;
  }

  ngOnDestroy(): void {
  }

  onClose(): void {
    this.dialogRef.close();
  }

}
