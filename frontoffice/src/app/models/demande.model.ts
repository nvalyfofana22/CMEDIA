import { ChannelModel } from "./channel.model";
import { OrganisationModel } from "./organisation.model";

//import { UserModel as AdminModel } from "../modules/auth";
export class DemandeModel {
  id!: number;
  identifiant!: string;
  startAt!: Date;
  endAt!: Date;
  clotureAt!: Date;
  place!: string;
  description!: string;
  task!: string;
  userAttachId!: number;
  userAttachType!: string;
  processId!: string;
  isPubliReportage!: boolean;
  IsRealiser!: boolean;
  channelId!: number;
  demandeurId!: number;
  organisationId!: number;
  organisation!: OrganisationModel;
  status!: boolean;
  createdAt!: Date;
  updatedAt!: Date;
  deletedAt!: Date;
}
