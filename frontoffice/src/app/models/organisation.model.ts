import { ActiviteModel } from 'src/app/models/activite.model';
export class OrganisationModel {
    id!: number;
    name!: string;
    email!: string;
    address!: string;
    phone!: number;
    geolocalisation!: string;
    status!: boolean;
    activites!: ActiviteModel[];
    createdAt!: Date;
    updatedAt!: Date;
}
