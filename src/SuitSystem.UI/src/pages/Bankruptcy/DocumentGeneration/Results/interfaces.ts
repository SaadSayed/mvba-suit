import { IListOption } from "../../../../app/interfaces/IListOption";
import { Alert } from "../../../../TypeScript/Alert";

export interface IDocumentGenerationResult {
    id: string;
    claimant: IListOption;
    documentType: IListOption;
    status: Alert;
}