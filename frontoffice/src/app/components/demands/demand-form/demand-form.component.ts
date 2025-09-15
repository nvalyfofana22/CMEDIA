import { Component, OnDestroy, OnInit } from '@angular/core';
import { AbstractControl, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { MatDialog, MatDialogConfig } from '@angular/material/dialog';
import { Router } from '@angular/router';
import { Observable, ReplaySubject, Subscription } from 'rxjs';
import { ActiviteModel } from 'src/app/models/activite.model';
import { ChannelModel } from 'src/app/models/channel.model';
import { DemandeModel } from 'src/app/models/demande.model';
import { OrganisationModel } from 'src/app/models/organisation.model';
import { ActiviteService } from 'src/app/services/activite.service';
import { ChannelService } from 'src/app/services/channel.service';
import { DemandService } from 'src/app/services/demand.service';
import { OrganisationService } from 'src/app/services/organisation.service';
import { dateValidator } from 'src/app/validators/date.validator';
import { activiteOrganisationValidator,
  addressOrganisationValidator,
  emailOrganisationValidator,
  geolocalisationOrganisationValidator,
  nameOrganisationValidator,
  phoneOrganisationValidator,
  selectOrganisationValidator
} from 'src/app/validators/new-organisation.validator';
import { NewOrganisationComponent } from '../../new-organisation/new-organisation.component';

@Component({
  selector: 'app-demand-form',
  templateUrl: './demand-form.component.html',
  styleUrls: ['./demand-form.component.css']
})
export class DemandFormComponent implements OnInit, OnDestroy {

  channelId!: number;
  currentFile!: string;
  formGroup!: FormGroup;
  disabled: boolean = false;
  organisations: OrganisationModel[] = [];
  isPubliReportage: boolean = false;

  private unsubscribe: Subscription[] = [];

  constructor(private formBuilder: FormBuilder, private router: Router, private demandService: DemandService,
        private channelService: ChannelService, private organisationService: OrganisationService, public dialog: MatDialog) {
  }

  ngOnInit(): void {
    this.initForm();
    this.getChannel();
    this.allOrganisations();
  }

  ngOnDestroy(): void {
    this.unsubscribe.forEach((sb) => sb.unsubscribe());
  }

  getChannel(): void {
    const channelSubscr = this.channelService.findDefault()
    .subscribe({
        next: (v) => {
          this.channelId = v.id;
        },
        error: (e) => {
        },
        complete: () => {}
    });

    this.unsubscribe.push(channelSubscr);
  }

  allOrganisations(id: number =0): void {
    const controls = this.formGroup.controls;

    const organisationSubscr = this.organisationService.all()
    .subscribe({
        next: (v) => {
          this.organisations = v;
          if(id !== 0) controls['organisationId'].setValue(id);
        },
        error: (e) => {
        },
        complete: () => {}
    });

    this.unsubscribe.push(organisationSubscr);
  }

  initForm(): void {
    this.formGroup = this.formBuilder.group({
      identifiant: [null],
      send_date: [(new Date()).toISOString().substring(0,16), Validators.required],
      startAt: [null, [Validators.required, dateValidator()]],
      endAt: [null, [Validators.required, dateValidator()]],
      place: [null, Validators.required],
      description: [null, Validators.required],
      fileSource: [null],
      organisationId: [null],
      isPubliReportage: [false],
    });
  }

  onNewOrganisation(){
    const dialogConfig = new MatDialogConfig();
    dialogConfig.width = '500px';

    const dialogRef = this.dialog.open(NewOrganisationComponent, dialogConfig);

    dialogRef.afterClosed().subscribe((resp) => {
      if(resp !== null && resp !== ""){
        this.allOrganisations(resp['id']);
      }
    });
  }

  selectFile(event:any) {
    const file: File = event.target.files[0];

    const convertFileSubscr = this.convertFile(file)
    .subscribe({
      next: (v: any) => {
        this.currentFile = v;
      }
    });

    this.unsubscribe.push(convertFileSubscr);
  }

  convertFile(file : File) : Observable<string> {
    const result = new ReplaySubject<any>(1);
    const fileReader = new FileReader();
    fileReader.readAsDataURL(file);
    fileReader.onload = () => { result.next(fileReader.result) }
    return result;
  }

  onStore(): void {
    const controls = this.formGroup.controls;
    if(this.formGroup.invalid) {
      Object.keys(controls).forEach(controlName => controls[controlName].markAllAsTouched());
      return;
    }

    this.disabled = true;

    var demande = new DemandeModel();
    demande = this.formGroup.value;
    demande.channelId = this.channelId;

    demande.organisationId = controls['organisationId'].value === "" ? 0 : controls['organisationId'].value;

    const formSubscr = this.demandService.store(demande, this.currentFile)
    .subscribe({
        next: (v) => {
          this.disabled = false;
          this.router.navigate(['listdemands']);
        },
        error: (e) => {
          this.disabled = false;
        },
        complete: () => {}
    });

    this.unsubscribe.push(formSubscr);
  }
}
