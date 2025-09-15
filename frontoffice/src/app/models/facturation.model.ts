export class FacturationModel{
    id!: number;
    reference!: string;
    montant!: number;
    observation!: string;
    demande_id!: number;
    action_id!: number;
    state!: string;
    status!: boolean;
    created_at!: Date;
    updated_at!: Date;
    deleted_at!: Date;
}
