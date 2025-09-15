import { formatDate } from '@angular/common';
import { Component, Inject, OnInit, OnDestroy } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { MatDialogRef, MAT_DIALOG_DATA } from '@angular/material/dialog';
import { Observable, ReplaySubject, Subscription } from 'rxjs';import { CommentModel } from 'src/app/models/comment.model';
;
import { DemandeModel } from 'src/app/models/demande.model';
import { FileModel } from 'src/app/models/file.model';
import { OrganisationModel } from 'src/app/models/organisation.model';
import { DemandService } from 'src/app/services/demand.service';
import { OrganisationService } from 'src/app/services/organisation.service';
import { dateValidator } from 'src/app/validators/date.validator';

@Component({
  selector: 'app-modal-demand',
  templateUrl: './modal-demand.component.html',
  styleUrls: ['./modal-demand.component.css']
})
export class ModalDemandComponent implements OnInit, OnDestroy {

  currentFile!: string;
  item: DemandeModel = new DemandeModel();
  fileItem: FileModel = new FileModel();
  commentsItem: CommentModel[] = [];
  itemForm!: FormGroup;
  isReadOnly: boolean = false;
  isDisabled: boolean = false;
  organisations: OrganisationModel[] = [];
  states: any[] = [
    {
      'name': 'ENREGISTREMENT DE LA DEMANDE',
      'left': '0px',
      'scaleX': 0.08
    },
    {
      'name': 'ANALYSE DE CONFORMITE',
      'left': '192px',
      'scaleX': 0.25
    },
    {
      'name': 'VALIDATION',
      'left': '384px',
      'scaleX': 0.42
    },
    {
      'name': 'FACTURATION',
      'left': '576px',
      'scaleX': 0.58
    },
    {
      'name': 'PLANIFICATION',
      'left': '768px',
      'scaleX': 0.75
    },
    {
      'name': 'CLOTURE',
      'left': '960px',
      'scaleX': 1
    }
  ];
  currentState!: number;
  currentScaleX!: number;
  periodeMin: any = (new Date()).toISOString().substring(0,16);

  private unsubscribe: Subscription[] = [];

  constructor(private formBuilder: FormBuilder, private demandeService: DemandService, private organisationService: OrganisationService,
    public dialogRef: MatDialogRef<ModalDemandComponent>, @Inject(MAT_DIALOG_DATA) public data: any) { }

  ngOnInit(): void {

    if(this.data.key !== null) this.find(this.data.key);
    if(this.data.mode === 1){
      this.isReadOnly = true;
      this.isDisabled = true;
    }

    this.initForm();
    this.allOrganisations();
  }

  ngOnDestroy(): void {
    this.unsubscribe.forEach((sb) => sb.unsubscribe());
  }

  allOrganisations(): void {
    const orgSubscr = this.organisationService.all()
    .subscribe({
        next: (v) => {
          this.organisations = v;
        },
        error: (e) => {
        },
        complete: () => {}
    });

    this.unsubscribe.push(orgSubscr);
  }

  find(id: number): void{
    const findSubscr = this.demandeService.show(id)
    .subscribe(
      (response: any)  => {
        const controls = this.itemForm.controls;

        this.item = response["data"];
        this.fileItem = response["document"];
        this.commentsItem = response["comments"];

        controls['startAt'].setValue(formatDate(this.item.startAt, 'yyyy-MM-ddTHH:mm', 'en'));
        controls['endAt'].setValue(formatDate(this.item.endAt, 'yyyy-MM-ddTHH:mm', 'en'));
        controls['place'].setValue(this.item.place);
        controls['organisationId'].setValue(this.item.organisationId);
        controls['description'].setValue(this.item.description);

        this.states.map((state, i) => {
          if(state.name === this.item.task){
            this.currentState = i
            this.currentScaleX = state.scaleX
          };
        });
      }
    );

    this.unsubscribe.push(findSubscr);
  }

  initForm(): void {
    this.itemForm = this.formBuilder.group({
      send_date: [(new Date()).toISOString().substring(0,16), Validators.required],
      startAt: [null, [Validators.required, dateValidator()]],
      endAt: [null, [Validators.required, dateValidator()]],
      place: [null, Validators.required],
      description: [null, Validators.required],
      organisationId: [{value: null, disabled: this.isDisabled}],
      fileSource: [null],
    });
  }

  selectFile(event:any) {
    const file: File = event.target.files[0];

    const convSubscr = this.convertFile(file)
    .subscribe({
      next: (v: any) => {
        this.currentFile = v;
      }
    });

    this.unsubscribe.push(convSubscr);
  }

  convertFile(file : File) : Observable<string> {
    const result = new ReplaySubject<any>(1);
    const fileReader = new FileReader();
    fileReader.readAsDataURL(file);
    fileReader.onload = () => { result.next(fileReader.result) }
    return result;
  }

  onUpdate(): void{
    const controls = this.itemForm.controls;
    this.item.startAt = controls['startAt'].value;
    this.item.endAt = controls['endAt'].value;
    this.item.place = controls['place'].value;
    this.item.organisationId = controls['organisationId'].value === "" ? 0 : controls['organisationId'].value;
    this.item.description = controls['description'].value;

    const formSubscr = this.demandeService.update(this.item, this.currentFile)
    .subscribe(
      (response: DemandeModel)  => {
        this.dialogRef.close();
      }
    );

    this.unsubscribe.push(formSubscr);
  }

}
