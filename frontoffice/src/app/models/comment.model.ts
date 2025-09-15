export enum TypeComments {
    MotifSup,
    MotifRejet,
    DemandeAnnulation,
    Commentaire
}

export class CommentModel {
    id!: number;
    subject!: string;
    type!: TypeComments;
    description!: string;
    demandeId!: number;
    createdAt!: Date;
    updatedAt!: Date;
}