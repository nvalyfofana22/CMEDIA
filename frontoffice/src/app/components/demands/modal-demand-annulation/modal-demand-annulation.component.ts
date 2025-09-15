import { CommentModel } from './../../../models/comment.model';
import { formatDate } from '@angular/common';
import { Component, Inject, OnInit, OnDestroy } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { MatDialogRef, MAT_DIALOG_DATA } from '@angular/material/dialog';
import { Observable, ReplaySubject, Subscription } from 'rxjs';;
import { DemandeModel } from 'src/app/models/demande.model';
import { FileModel } from 'src/app/models/file.model';
import { CommentService } from 'src/app/services/comment.service';

@Component({
  selector: 'app-modal-demand-annulation',
  templateUrl: './modal-demand-annulation.component.html',
  styleUrls: ['./modal-demand-annulation.component.css']
})
export class ModalDemandAnnulationComponent implements OnInit, OnDestroy {

  item: DemandeModel = new DemandeModel();
  fileItem: FileModel = new FileModel();
  formGroup!: FormGroup;
  disabled: boolean = false;

  private unsubscribe: Subscription[] = [];

  constructor(private formBuilder: FormBuilder, public dialogRef: MatDialogRef<ModalDemandAnnulationComponent>, @Inject(MAT_DIALOG_DATA) public data: any, private commentService: CommentService) { }

  ngOnInit(): void {
    this.initForm();
  }

  ngOnDestroy(): void {
    this.unsubscribe.forEach((sb) => sb.unsubscribe());
  }

  initForm(): void {
    this.formGroup = this.formBuilder.group({
      subject: [null, Validators.required],
      description: [null, Validators.required]
    });
  }

  onStore(): void{
    const controls = this.formGroup.controls;
    if(this.formGroup.invalid) {
      Object.keys(controls).forEach(controlName => controls[controlName].markAllAsTouched());
      return;
    }

    this.disabled = true;

    var comment = new CommentModel();
    comment.demandeId = this.data.key;
    comment.subject = controls['subject'].value;
    comment.description = controls['description'].value;

    const formSubscr = this.commentService.store(comment)
    .subscribe({
        next: (v) => {
          this.disabled = false;
          this.dialogRef.close();
        },
        error: (e) => {
          this.disabled = false;
        },
        complete: () => {}
    });

    this.unsubscribe.push(formSubscr);
  }
}
